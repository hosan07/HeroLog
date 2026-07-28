using System;
using System.Collections.Generic;
using HeroLog.Combat;
using HeroLog.Party;
using UnityEngine;

namespace HeroLog.Acquisition
{
    public enum EquipmentAcquisitionSource
    {
        NormalMonster,
        BossFirstClear,
        BossRepeat,
        EquipmentDungeon,
        OfflineReward,
        Tutorial
    }

    public enum EquipmentAcquisitionStatus
    {
        NoDrop,
        AddedToInventory,
        UpgradedExisting,
        AutoDismantled,
        DuplicateConvertedToDust,
        FirstClearAlreadyClaimed,
        NoEligibleItem
    }

    public readonly struct EquipmentAcquisitionResult
    {
        public EquipmentAcquisitionResult(
            EquipmentAcquisitionSource source,
            EquipmentAcquisitionStatus status,
            EquipmentItemSnapshot item,
            int gainedForgeDust)
        {
            Source = source;
            Status = status;
            Item = item;
            GainedForgeDust = gainedForgeDust;
        }

        public EquipmentAcquisitionSource Source { get; }

        public EquipmentAcquisitionStatus Status { get; }

        public EquipmentItemSnapshot Item { get; }

        public int GainedForgeDust { get; }

        public bool HasItem =>
            Status != EquipmentAcquisitionStatus.NoDrop &&
            Status != EquipmentAcquisitionStatus.FirstClearAlreadyClaimed &&
            Status != EquipmentAcquisitionStatus.NoEligibleItem;

        public bool WasDismantled =>
            Status == EquipmentAcquisitionStatus.AutoDismantled ||
            Status == EquipmentAcquisitionStatus.DuplicateConvertedToDust;
    }

    public readonly struct OfflineEquipmentReward
    {
        public OfflineEquipmentReward(
            TimeSpan requestedElapsed,
            TimeSpan appliedElapsed,
            int expectedKills,
            int gold,
            int experience,
            EquipmentAcquisitionResult[] equipmentResults)
        {
            RequestedElapsed = requestedElapsed;
            AppliedElapsed = appliedElapsed;
            ExpectedKills = expectedKills;
            Gold = gold;
            Experience = experience;
            EquipmentResults =
                equipmentResults ?? Array.Empty<EquipmentAcquisitionResult>();

            int kept = 0;
            int dismantled = 0;
            int dust = 0;
            EquipmentItemSnapshot representative = default;
            bool hasRepresentative = false;
            for (int index = 0;
                 index < EquipmentResults.Length;
                 index++)
            {
                EquipmentAcquisitionResult result =
                    EquipmentResults[index];
                if (!result.HasItem)
                {
                    continue;
                }

                if (!hasRepresentative)
                {
                    representative = result.Item;
                    hasRepresentative = true;
                }

                if (result.WasDismantled)
                {
                    dismantled++;
                    dust += result.GainedForgeDust;
                }
                else
                {
                    kept++;
                }
            }

            KeptEquipmentCount = kept;
            AutoDismantledCount = dismantled;
            GainedForgeDust = dust;
            RepresentativeItem = representative;
            HasRepresentativeItem = hasRepresentative;
        }

        public TimeSpan RequestedElapsed { get; }

        public TimeSpan AppliedElapsed { get; }

        public int ExpectedKills { get; }

        public int Gold { get; }

        public int Experience { get; }

        public EquipmentAcquisitionResult[] EquipmentResults { get; }

        public int KeptEquipmentCount { get; }

        public int AutoDismantledCount { get; }

        public int GainedForgeDust { get; }

        public EquipmentItemSnapshot RepresentativeItem { get; }

        public bool HasRepresentativeItem { get; }
    }

    public interface IEquipmentRandom
    {
        float Next01();

        int NextIndex(int exclusiveMaximum);
    }

    public sealed class SeededEquipmentRandom : IEquipmentRandom
    {
        private readonly System.Random random;

        public SeededEquipmentRandom(int seed)
        {
            random = new System.Random(seed);
        }

        public float Next01()
        {
            return (float)random.NextDouble();
        }

        public int NextIndex(int exclusiveMaximum)
        {
            if (exclusiveMaximum <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(exclusiveMaximum));
            }

            return random.Next(exclusiveMaximum);
        }
    }

    [Serializable]
    public sealed class EquipmentFlowSaveData
    {
        public string version = "v001";
        public string[] firstClearStages = Array.Empty<string>();
        public bool tutorialGranted;
        public int autoDismantleMaximum = -1;
        public int selectedDungeonSlot;
        public string lastSafeStageId = "2-1";
        public long lastSeenUnixSeconds;
        public long lastOfflineSettlementUnixSeconds;
        public string[] recentRewardTransactionIds =
            Array.Empty<string>();
        public EquipmentInventorySaveData equipment =
            new EquipmentInventorySaveData();
    }

    public sealed class EquipmentAcquisitionService
    {
        private const string ArcherTutorialWeapon =
            "eqp.archer.starter.weapon";
        private const string WarriorTutorialWeapon =
            "eqp.warrior.starter.weapon";

        private readonly AdventurerParty party;
        private readonly EquipmentFlowConfig config;
        private readonly IEquipmentRandom random;
        private readonly EquipmentDungeonBattleConfig dungeonConfig;
        private readonly EquipmentItemSnapshot[] catalog;
        private readonly HashSet<string> firstClearStages =
            new HashSet<string>();
        private readonly HashSet<string> recentRewardTransactionIds =
            new HashSet<string>();
        private readonly Queue<string> rewardTransactionOrder =
            new Queue<string>();
        private const int MaximumRewardTransactions = 64;

        public EquipmentAcquisitionService(
            AdventurerParty party,
            EquipmentFlowConfig config,
            IEquipmentRandom random)
        {
            this.party = party ??
                throw new ArgumentNullException(nameof(party));
            this.config = config ??
                throw new ArgumentNullException(nameof(config));
            this.random = random ??
                throw new ArgumentNullException(nameof(random));
            dungeonConfig = EquipmentDungeonBattleConfig.Load();
            catalog = party.GetEquipmentCatalog();
            AutoDismantleMaximum = EquipmentRarity.Common;
            SelectedDungeonSlot = EquipmentSlot.Weapon;
            LastSafeStageId = "2-1";
        }

        public EquipmentRarity? AutoDismantleMaximum { get; set; }

        public EquipmentSlot SelectedDungeonSlot { get; set; }

        public string LastSafeStageId { get; set; }

        public long LastSeenUnixSeconds { get; set; }

        public long LastOfflineSettlementUnixSeconds { get; set; }

        public bool TutorialGranted { get; private set; }

        public int FirstClearCount => firstClearStages.Count;

        public bool HasClaimedBossFirstClear(string stageId)
        {
            return !string.IsNullOrWhiteSpace(stageId) &&
                firstClearStages.Contains(stageId);
        }

        public EquipmentAcquisitionResult[] GrantTutorialEquipment()
        {
            if (TutorialGranted)
            {
                return Array.Empty<EquipmentAcquisitionResult>();
            }

            TutorialGranted = true;
            RecordRewardTransaction("tutorial:v001");
            return new[]
            {
                Grant(
                    EquipmentAcquisitionSource.Tutorial,
                    FindCatalogItem(ArcherTutorialWeapon),
                    EquipmentRarity.Common,
                    autoDismantleMaximum: null,
                    protectFromDismantle: true),
                Grant(
                    EquipmentAcquisitionSource.Tutorial,
                    FindCatalogItem(WarriorTutorialWeapon),
                    EquipmentRarity.Common,
                    autoDismantleMaximum: null,
                    protectFromDismantle: true)
            };
        }

        public EquipmentAcquisitionResult TryNormalMonsterDrop(
            string stageId)
        {
            return TryProbabilisticDrop(
                EquipmentAcquisitionSource.NormalMonster,
                stageId,
                probabilityMultiplier: 1f);
        }

        public EquipmentAcquisitionResult TryRepeatBossDrop(
            string stageId)
        {
            return TryProbabilisticDrop(
                EquipmentAcquisitionSource.BossRepeat,
                stageId,
                config.bossRepeatDropMultiplier);
        }

        public EquipmentAcquisitionResult ClaimBossFirstClear(
            string stageId)
        {
            if (string.IsNullOrWhiteSpace(stageId))
            {
                throw new ArgumentException(
                    "Stage id is required.",
                    nameof(stageId));
            }

            if (firstClearStages.Contains(stageId))
            {
                return new EquipmentAcquisitionResult(
                    EquipmentAcquisitionSource.BossFirstClear,
                    EquipmentAcquisitionStatus.FirstClearAlreadyClaimed,
                    default,
                    0);
            }

            EquipmentItemSnapshot[] candidates =
                GetEligibleItems(
                    stageId,
                    slot: null,
                    minimumRarity: null);
            AdventurerClass[] activeClasses =
                FilterClassesWithCandidates(
                    party.GetDeployedClasses(),
                    candidates);
            if (activeClasses.Length == 0)
            {
                return NoEligible(
                    EquipmentAcquisitionSource.BossFirstClear);
            }

            AdventurerClass selectedClass =
                activeClasses[random.NextIndex(activeClasses.Length)];
            EquipmentItemSnapshot[] classCandidates =
                FilterItemsByClass(candidates, selectedClass);
            EquipmentItemSnapshot item =
                classCandidates[random.NextIndex(classCandidates.Length)];
            firstClearStages.Add(stageId);
            RecordRewardTransaction($"boss-first:{stageId}");
            LastSafeStageId = stageId;
            return Grant(
                EquipmentAcquisitionSource.BossFirstClear,
                item,
                item.Rarity,
                AutoDismantleMaximum,
                protectFromDismantle: false);
        }

        public EquipmentAcquisitionResult RunEquipmentDungeon(
            EquipmentSlot selectedSlot)
        {
            return RunEquipmentDungeonInternal(
                selectedSlot,
                tier: 1,
                useTierRewardTable: false);
        }

        public EquipmentAcquisitionResult RunEquipmentDungeon(
            EquipmentSlot selectedSlot,
            int tier)
        {
            return RunEquipmentDungeonInternal(
                selectedSlot,
                tier,
                useTierRewardTable: true);
        }

        public bool TryClaimEquipmentDungeonReward(
            EquipmentSlot selectedSlot,
            int tier,
            string transactionId,
            out EquipmentAcquisitionResult result)
        {
            if (string.IsNullOrWhiteSpace(transactionId) ||
                HasProcessedRewardTransaction(transactionId))
            {
                result = NoEligible(
                    EquipmentAcquisitionSource.EquipmentDungeon);
                return false;
            }

            result = RunEquipmentDungeon(selectedSlot, tier);
            RecordRewardTransaction(transactionId);
            return result.HasItem;
        }

        public static EquipmentRarity SelectDungeonRewardRarity(
            EquipmentDungeonRewardTable table,
            float roll)
        {
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }

            float clamped = Mathf.Clamp01(roll);
            if (clamped < table.rare)
            {
                return EquipmentRarity.Rare;
            }

            if (clamped < table.rare + table.epic)
            {
                return EquipmentRarity.Epic;
            }

            if (clamped <
                table.rare + table.epic + table.legendary)
            {
                return EquipmentRarity.Legendary;
            }

            return EquipmentRarity.Mythic;
        }

        private EquipmentAcquisitionResult RunEquipmentDungeonInternal(
            EquipmentSlot selectedSlot,
            int tier,
            bool useTierRewardTable)
        {
            SelectedDungeonSlot = selectedSlot;
            EquipmentRarity minimumRarity = ParseRarity(
                config.dungeonMinimumRarity,
                EquipmentRarity.Rare);
            EquipmentItemSnapshot[] candidates =
                GetEligibleItems(
                    stageId: null,
                    selectedSlot,
                    minimumRarity: null);
            if (candidates.Length == 0)
            {
                return NoEligible(
                    EquipmentAcquisitionSource.EquipmentDungeon);
            }

            AdventurerClass[] candidateClasses =
                GetSmartCandidateClasses(candidates);
            if (candidateClasses.Length == 0)
            {
                return NoEligible(
                    EquipmentAcquisitionSource.EquipmentDungeon);
            }

            AdventurerClass selectedClass = SelectSmartDropClass(
                FilterClassesWithCandidates(
                    party.GetDeployedClasses(),
                    candidates),
                candidateClasses,
                random.Next01(),
                SmartActiveWeight);
            EquipmentItemSnapshot[] classCandidates =
                FilterItemsByClass(candidates, selectedClass);
            EquipmentItemSnapshot item =
                classCandidates[random.NextIndex(classCandidates.Length)];
            EquipmentRarity rewardRarity = useTierRewardTable
                ? SelectDungeonRewardRarity(
                    dungeonConfig.GetRewardTable(tier),
                    random.Next01())
                : item.Rarity < minimumRarity
                    ? minimumRarity
                    : item.Rarity;
            return Grant(
                EquipmentAcquisitionSource.EquipmentDungeon,
                item,
                rewardRarity,
                AutoDismantleMaximum,
                protectFromDismantle: false);
        }

        public OfflineEquipmentReward CalculateOfflineReward(
            string stageId,
            TimeSpan elapsed)
        {
            double cappedHours = Math.Min(
                Math.Max(0d, elapsed.TotalHours),
                config.offlineCapHours);
            TimeSpan appliedElapsed =
                TimeSpan.FromHours(cappedHours);
            int expectedKills = (int)Math.Floor(
                cappedHours * config.offlineKillsPerHour);
            List<EquipmentAcquisitionResult> equipmentResults =
                new List<EquipmentAcquisitionResult>();
            for (int index = 0; index < expectedKills; index++)
            {
                EquipmentAcquisitionResult result =
                    TryProbabilisticDrop(
                        EquipmentAcquisitionSource.OfflineReward,
                        stageId,
                        probabilityMultiplier: 1f);
                if (result.HasItem)
                {
                    equipmentResults.Add(result);
                }
            }

            int stageNumber = Math.Max(1, ParseStage(stageId) % 1000);
            int gold = expectedKills * (5 + stageNumber * 2);
            int experience = expectedKills * (12 + stageNumber * 3);
            return new OfflineEquipmentReward(
                elapsed,
                appliedElapsed,
                expectedKills,
                gold,
                experience,
                equipmentResults.ToArray());
        }

        public bool TryClaimOfflineReward(
            string stageId,
            TimeSpan elapsed,
            string transactionId,
            out OfflineEquipmentReward reward)
        {
            if (string.IsNullOrWhiteSpace(transactionId) ||
                recentRewardTransactionIds.Contains(transactionId))
            {
                reward = default;
                return false;
            }

            reward = CalculateOfflineReward(stageId, elapsed);
            RecordRewardTransaction(transactionId);
            LastOfflineSettlementUnixSeconds =
                DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return true;
        }

        public string[] GetFirstClearStages()
        {
            string[] result =
                new List<string>(firstClearStages).ToArray();
            Array.Sort(result, StringComparer.Ordinal);
            return result;
        }

        public string[] GetRecentRewardTransactionIds()
        {
            return rewardTransactionOrder.ToArray();
        }

        public bool HasProcessedRewardTransaction(string transactionId)
        {
            return !string.IsNullOrWhiteSpace(transactionId) &&
                recentRewardTransactionIds.Contains(transactionId);
        }

        public bool TryRecordRewardTransaction(string transactionId)
        {
            if (string.IsNullOrWhiteSpace(transactionId) ||
                recentRewardTransactionIds.Contains(transactionId))
            {
                return false;
            }

            RecordRewardTransaction(transactionId);
            return true;
        }

        public string CaptureJson()
        {
            return JsonUtility.ToJson(CaptureState());
        }

        public EquipmentFlowSaveData CaptureState()
        {
            return new EquipmentFlowSaveData
            {
                version = config.version,
                firstClearStages = GetFirstClearStages(),
                tutorialGranted = TutorialGranted,
                autoDismantleMaximum =
                    AutoDismantleMaximum.HasValue
                        ? (int)AutoDismantleMaximum.Value
                        : -1,
                selectedDungeonSlot = (int)SelectedDungeonSlot,
                lastSafeStageId = LastSafeStageId,
                lastSeenUnixSeconds = LastSeenUnixSeconds,
                lastOfflineSettlementUnixSeconds =
                    LastOfflineSettlementUnixSeconds,
                recentRewardTransactionIds =
                    GetRecentRewardTransactionIds(),
                equipment = party.CaptureEquipmentState()
            };
        }

        public void RestoreJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            EquipmentFlowSaveData saveData =
                JsonUtility.FromJson<EquipmentFlowSaveData>(json);
            RestoreState(saveData);
        }

        public void RestoreState(EquipmentFlowSaveData saveData)
        {
            if (saveData == null)
            {
                return;
            }

            firstClearStages.Clear();
            if (saveData.firstClearStages != null)
            {
                for (int index = 0;
                     index < saveData.firstClearStages.Length;
                     index++)
                {
                    string stageId = saveData.firstClearStages[index];
                    if (!string.IsNullOrWhiteSpace(stageId))
                    {
                        firstClearStages.Add(stageId);
                    }
                }
            }

            TutorialGranted = saveData.tutorialGranted;
            recentRewardTransactionIds.Clear();
            rewardTransactionOrder.Clear();
            if (saveData.recentRewardTransactionIds != null)
            {
                for (int index = 0;
                     index < saveData.recentRewardTransactionIds.Length;
                     index++)
                {
                    RecordRewardTransaction(
                        saveData.recentRewardTransactionIds[index]);
                }
            }

            AutoDismantleMaximum =
                Enum.IsDefined(
                    typeof(EquipmentRarity),
                    saveData.autoDismantleMaximum)
                        ? (EquipmentRarity)saveData.autoDismantleMaximum
                        : null;
            SelectedDungeonSlot =
                Enum.IsDefined(
                    typeof(EquipmentSlot),
                    saveData.selectedDungeonSlot)
                        ? (EquipmentSlot)saveData.selectedDungeonSlot
                        : EquipmentSlot.Weapon;
            LastSafeStageId = string.IsNullOrWhiteSpace(
                saveData.lastSafeStageId)
                    ? "2-1"
                    : saveData.lastSafeStageId;
            LastSeenUnixSeconds = saveData.lastSeenUnixSeconds;
            LastOfflineSettlementUnixSeconds =
                saveData.lastOfflineSettlementUnixSeconds;
            party.RestoreEquipmentState(saveData.equipment);
        }

        private void RecordRewardTransaction(string transactionId)
        {
            if (string.IsNullOrWhiteSpace(transactionId) ||
                !recentRewardTransactionIds.Add(transactionId))
            {
                return;
            }

            rewardTransactionOrder.Enqueue(transactionId);
            while (rewardTransactionOrder.Count >
                   MaximumRewardTransactions)
            {
                string expired = rewardTransactionOrder.Dequeue();
                recentRewardTransactionIds.Remove(expired);
            }
        }

        public static AdventurerClass SelectSmartDropClass(
            IReadOnlyList<AdventurerClass> activeClasses,
            IReadOnlyList<AdventurerClass> ownedClasses,
            float roll01,
            float activeWeight = 0.8f)
        {
            List<AdventurerClass> active =
                UniqueIntersection(activeClasses, ownedClasses);
            List<AdventurerClass> other =
                UniqueExcept(ownedClasses, active);
            if (active.Count == 0 && other.Count == 0)
            {
                throw new InvalidOperationException(
                    "No owned class is eligible for smart drop.");
            }

            float roll = Mathf.Clamp01(roll01);
            if (active.Count == 0)
            {
                return other[SelectNormalizedIndex(roll, other.Count)];
            }

            if (other.Count == 0)
            {
                return active[SelectNormalizedIndex(roll, active.Count)];
            }

            float groupWeight = Mathf.Clamp01(activeWeight);
            if (roll < groupWeight)
            {
                float normalized = groupWeight <= 0f
                    ? 0f
                    : roll / groupWeight;
                return active[
                    SelectNormalizedIndex(normalized, active.Count)];
            }

            float otherWeight = 1f - groupWeight;
            float otherNormalized = otherWeight <= 0f
                ? 0f
                : (roll - groupWeight) / otherWeight;
            return other[
                SelectNormalizedIndex(otherNormalized, other.Count)];
        }

        private EquipmentAcquisitionResult TryProbabilisticDrop(
            EquipmentAcquisitionSource source,
            string stageId,
            float probabilityMultiplier)
        {
            EquipmentItemSnapshot[] candidates =
                GetEligibleItems(
                    stageId,
                    slot: null,
                    minimumRarity: null);
            AdventurerClass[] candidateClasses =
                GetSmartCandidateClasses(candidates);
            if (candidateClasses.Length == 0)
            {
                return NoEligible(source);
            }

            AdventurerClass selectedClass = SelectSmartDropClass(
                FilterClassesWithCandidates(
                    party.GetDeployedClasses(),
                    candidates),
                candidateClasses,
                random.Next01(),
                SmartActiveWeight);
            EquipmentItemSnapshot[] classCandidates =
                FilterItemsByClass(candidates, selectedClass);
            EquipmentItemSnapshot item =
                classCandidates[random.NextIndex(classCandidates.Length)];
            float probability = Mathf.Clamp01(
                item.DropChance * probabilityMultiplier);
            if (random.Next01() >= probability)
            {
                return new EquipmentAcquisitionResult(
                    source,
                    EquipmentAcquisitionStatus.NoDrop,
                    default,
                    0);
            }

            return Grant(
                source,
                item,
                item.Rarity,
                AutoDismantleMaximum,
                protectFromDismantle: false);
        }

        private EquipmentAcquisitionResult Grant(
            EquipmentAcquisitionSource source,
            EquipmentItemSnapshot item,
            EquipmentRarity rarity,
            EquipmentRarity? autoDismantleMaximum,
            bool protectFromDismantle)
        {
            if (string.IsNullOrEmpty(item.Id))
            {
                return NoEligible(source);
            }

            EquipmentGrantResult grant = party.GrantEquipment(
                item.Id,
                rarity,
                autoDismantleMaximum,
                protectFromDismantle);
            EquipmentAcquisitionStatus status = grant.Status switch
            {
                EquipmentGrantStatus.AddedToInventory =>
                    EquipmentAcquisitionStatus.AddedToInventory,
                EquipmentGrantStatus.UpgradedExisting =>
                    EquipmentAcquisitionStatus.UpgradedExisting,
                EquipmentGrantStatus.AutoDismantled =>
                    EquipmentAcquisitionStatus.AutoDismantled,
                EquipmentGrantStatus.DuplicateConvertedToDust =>
                    EquipmentAcquisitionStatus.DuplicateConvertedToDust,
                _ => EquipmentAcquisitionStatus.NoEligibleItem
            };
            return new EquipmentAcquisitionResult(
                source,
                status,
                grant.Item,
                grant.GainedForgeDust);
        }

        private EquipmentItemSnapshot[] GetEligibleItems(
            string stageId,
            EquipmentSlot? slot,
            EquipmentRarity? minimumRarity)
        {
            int maximumStage = string.IsNullOrWhiteSpace(stageId)
                ? int.MaxValue
                : ParseStage(stageId);
            List<EquipmentItemSnapshot> result =
                new List<EquipmentItemSnapshot>();
            for (int index = 0; index < catalog.Length; index++)
            {
                EquipmentItemSnapshot item = catalog[index];
                if (ParseStage(item.DropStage) > maximumStage ||
                    (slot.HasValue && item.Slot != slot.Value) ||
                    (minimumRarity.HasValue &&
                     item.Rarity < minimumRarity.Value))
                {
                    continue;
                }

                result.Add(item);
            }

            return result.ToArray();
        }

        private float SmartActiveWeight
        {
            get
            {
                float total =
                    config.activePartyWeight +
                    config.otherOwnedWeight;
                return total <= 0f
                    ? 1f
                    : config.activePartyWeight / total;
            }
        }

        private AdventurerClass[] GetSmartCandidateClasses(
            EquipmentItemSnapshot[] candidates)
        {
            return FilterClassesWithCandidates(
                party.GetUnlockedClasses(),
                candidates);
        }

        private static AdventurerClass[] FilterClassesWithCandidates(
            IReadOnlyList<AdventurerClass> classes,
            EquipmentItemSnapshot[] candidates)
        {
            List<AdventurerClass> result =
                new List<AdventurerClass>();
            for (int classIndex = 0;
                 classIndex < classes.Count;
                 classIndex++)
            {
                AdventurerClass adventurerClass = classes[classIndex];
                bool hasCandidate = false;
                for (int itemIndex = 0;
                     itemIndex < candidates.Length;
                     itemIndex++)
                {
                    if (candidates[itemIndex].RequiredClass ==
                        adventurerClass)
                    {
                        hasCandidate = true;
                        break;
                    }
                }

                if (hasCandidate && !result.Contains(adventurerClass))
                {
                    result.Add(adventurerClass);
                }
            }

            return result.ToArray();
        }

        private static EquipmentItemSnapshot[] FilterItemsByClass(
            EquipmentItemSnapshot[] candidates,
            AdventurerClass adventurerClass)
        {
            List<EquipmentItemSnapshot> result =
                new List<EquipmentItemSnapshot>();
            for (int index = 0; index < candidates.Length; index++)
            {
                if (candidates[index].RequiredClass == adventurerClass)
                {
                    result.Add(candidates[index]);
                }
            }

            return result.ToArray();
        }

        private EquipmentItemSnapshot FindCatalogItem(string itemId)
        {
            for (int index = 0; index < catalog.Length; index++)
            {
                if (catalog[index].Id == itemId)
                {
                    return catalog[index];
                }
            }

            return default;
        }

        private static EquipmentAcquisitionResult NoEligible(
            EquipmentAcquisitionSource source)
        {
            return new EquipmentAcquisitionResult(
                source,
                EquipmentAcquisitionStatus.NoEligibleItem,
                default,
                0);
        }

        private static int ParseStage(string stageId)
        {
            if (string.IsNullOrWhiteSpace(stageId))
            {
                return 0;
            }

            string[] parts = stageId.Split('-');
            if (parts.Length == 2 &&
                int.TryParse(parts[0], out int chapter) &&
                int.TryParse(parts[1], out int stage))
            {
                return chapter * 1000 + stage;
            }

            return 0;
        }

        private static EquipmentRarity ParseRarity(
            string value,
            EquipmentRarity fallback)
        {
            return Enum.TryParse(
                value,
                ignoreCase: false,
                out EquipmentRarity rarity)
                    ? rarity
                    : fallback;
        }

        private static List<AdventurerClass> UniqueIntersection(
            IReadOnlyList<AdventurerClass> source,
            IReadOnlyList<AdventurerClass> allowed)
        {
            List<AdventurerClass> result =
                new List<AdventurerClass>();
            for (int index = 0; index < source.Count; index++)
            {
                AdventurerClass value = source[index];
                if (!Contains(allowed, value) ||
                    result.Contains(value))
                {
                    continue;
                }

                result.Add(value);
            }

            return result;
        }

        private static List<AdventurerClass> UniqueExcept(
            IReadOnlyList<AdventurerClass> source,
            IReadOnlyList<AdventurerClass> excluded)
        {
            List<AdventurerClass> result =
                new List<AdventurerClass>();
            for (int index = 0; index < source.Count; index++)
            {
                AdventurerClass value = source[index];
                if (Contains(excluded, value) ||
                    result.Contains(value))
                {
                    continue;
                }

                result.Add(value);
            }

            return result;
        }

        private static bool Contains(
            IReadOnlyList<AdventurerClass> values,
            AdventurerClass value)
        {
            for (int index = 0; index < values.Count; index++)
            {
                if (values[index] == value)
                {
                    return true;
                }
            }

            return false;
        }

        private static int SelectNormalizedIndex(
            float normalized,
            int count)
        {
            if (count <= 1)
            {
                return 0;
            }

            float clamped = Mathf.Clamp(
                normalized,
                0f,
                0.999999f);
            return Mathf.FloorToInt(clamped * count);
        }
    }
}
