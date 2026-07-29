using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeroLog.Pets
{
    [Serializable]
    public sealed class OwnedPetSaveRecord
    {
        public string petId = string.Empty;
        public int level = 1;
        public string acquiredAtUtc = string.Empty;
    }

    [Serializable]
    public sealed class PetSaveData
    {
        public OwnedPetSaveRecord[] ownedPets =
            Array.Empty<OwnedPetSaveRecord>();
        public string equippedPetId = string.Empty;
        public int companionEssence;
        public bool hasCompletedTutorialSummon;
        public int pullsSinceEpicOrHigher;
        public int pullsSinceLegendaryOrHigher;
        public bool hasPendingGacha;
        public string pendingTransactionId = string.Empty;
        public string pendingSummonType = string.Empty;
        public int pendingDiamondCost;
        public string pendingCatalogVersion = string.Empty;
        public string pendingSeed = string.Empty;
        public string[] pendingResultPetIds = Array.Empty<string>();
        public bool[] pendingResultWasDuplicate = Array.Empty<bool>();
        public int[] pendingResultEssence = Array.Empty<int>();
        public int pendingPityEpicAfter;
        public int pendingPityLegendaryAfter;
        public string pendingCreatedAtUtc = string.Empty;
        public bool resultCommitted;
        public string lastResultCode = string.Empty;
        public string[] recentGachaTransactionIds =
            Array.Empty<string>();
    }

    public enum PetSummonStatus
    {
        Success,
        Locked,
        InsufficientDiamonds,
        TutorialAlreadyCompleted,
        PendingTransactionExists,
        InvalidRequest
    }

    public enum PetGrowthStatus
    {
        Success,
        UnknownPet,
        NotOwned,
        MaximumLevel,
        InsufficientGold,
        InsufficientEssence
    }

    public enum PetEquipStatus
    {
        Success,
        UnknownPet,
        NotOwned,
        AlreadyEquipped
    }

    public enum PetRecoveryStatus
    {
        None,
        Committed,
        AlreadyCommitted,
        Refunded
    }

    public readonly struct PetSnapshot
    {
        public PetSnapshot(
            string petId,
            string koreanName,
            PetRarity rarity,
            int level,
            int attack,
            int maxHealth,
            float criticalChance,
            int combatPower,
            bool isEquipped)
        {
            PetId = petId;
            KoreanName = koreanName;
            Rarity = rarity;
            Level = level;
            Attack = attack;
            MaxHealth = maxHealth;
            CriticalChance = criticalChance;
            CombatPower = combatPower;
            IsEquipped = isEquipped;
        }

        public string PetId { get; }
        public string KoreanName { get; }
        public PetRarity Rarity { get; }
        public int Level { get; }
        public int Attack { get; }
        public int MaxHealth { get; }
        public float CriticalChance { get; }
        public int CombatPower { get; }
        public bool IsEquipped { get; }
    }

    public readonly struct PetSummonBeginResult
    {
        public PetSummonBeginResult(
            PetSummonStatus status,
            int spentDiamonds,
            int remainingDiamonds)
        {
            Status = status;
            SpentDiamonds = spentDiamonds;
            RemainingDiamonds = remainingDiamonds;
        }

        public PetSummonStatus Status { get; }
        public int SpentDiamonds { get; }
        public int RemainingDiamonds { get; }
        public bool Succeeded => Status == PetSummonStatus.Success;
    }

    public readonly struct PetGachaCommitResult
    {
        public PetGachaCommitResult(
            bool succeeded,
            string transactionId,
            string[] petIds,
            bool[] wasDuplicate,
            int[] essence,
            int totalEssence)
        {
            Succeeded = succeeded;
            TransactionId = transactionId;
            PetIds = petIds;
            WasDuplicate = wasDuplicate;
            Essence = essence;
            TotalEssence = totalEssence;
        }

        public bool Succeeded { get; }
        public string TransactionId { get; }
        public string[] PetIds { get; }
        public bool[] WasDuplicate { get; }
        public int[] Essence { get; }
        public int TotalEssence { get; }
    }

    public readonly struct PetGrowthResult
    {
        public PetGrowthResult(
            PetGrowthStatus status,
            int spentGold,
            int spentEssence,
            int remainingGold)
        {
            Status = status;
            SpentGold = spentGold;
            SpentEssence = spentEssence;
            RemainingGold = remainingGold;
        }

        public PetGrowthStatus Status { get; }
        public int SpentGold { get; }
        public int SpentEssence { get; }
        public int RemainingGold { get; }
        public bool Succeeded => Status == PetGrowthStatus.Success;
    }

    public readonly struct PetRecoveryResult
    {
        public PetRecoveryResult(
            PetRecoveryStatus status,
            int diamondRefund,
            PetGachaCommitResult commitResult)
        {
            Status = status;
            DiamondRefund = diamondRefund;
            CommitResult = commitResult;
        }

        public PetRecoveryStatus Status { get; }
        public int DiamondRefund { get; }
        public PetGachaCommitResult CommitResult { get; }
    }

    public interface IPetRandom
    {
        float Next01();
        int NextIndex(int exclusiveMaximum);
    }

    public interface IPetRandomFactory
    {
        IPetRandom Create(ulong seed);
    }

    public sealed class SeededPetRandomFactory : IPetRandomFactory
    {
        public IPetRandom Create(ulong seed)
        {
            return new SeededPetRandom(seed);
        }
    }

    public sealed class SeededPetRandom : IPetRandom
    {
        private ulong state;

        public SeededPetRandom(ulong seed)
        {
            state = seed == 0UL
                ? 0x9E3779B97F4A7C15UL
                : seed;
        }

        public float Next01()
        {
            return (NextUInt64() >> 40) / 16777216f;
        }

        public int NextIndex(int exclusiveMaximum)
        {
            if (exclusiveMaximum <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(exclusiveMaximum));
            }

            return (int)(NextUInt64() % (uint)exclusiveMaximum);
        }

        private ulong NextUInt64()
        {
            state += 0x9E3779B97F4A7C15UL;
            ulong value = state;
            value = (value ^ (value >> 30)) *
                0xBF58476D1CE4E5B9UL;
            value = (value ^ (value >> 27)) *
                0x94D049BB133111EBUL;
            return value ^ (value >> 31);
        }
    }

    public sealed class PetCollectionService
    {
        private readonly PetGachaGrowthConfig config;
        private readonly IPetRandomFactory randomFactory;
        private PetSaveData state = new PetSaveData();

        public PetCollectionService(
            PetGachaGrowthConfig config,
            IPetRandomFactory randomFactory = null)
        {
            this.config = config ??
                throw new ArgumentNullException(nameof(config));
            this.randomFactory = randomFactory ??
                new SeededPetRandomFactory();
        }

        public int CompanionEssence => state.companionEssence;
        public string EquippedPetId => state.equippedPetId;
        public bool HasCompletedTutorialSummon =>
            state.hasCompletedTutorialSummon;
        public bool HasPendingGacha => state.hasPendingGacha;
        public int PullsSinceEpicOrHigher =>
            state.pullsSinceEpicOrHigher;
        public int PullsSinceLegendaryOrHigher =>
            state.pullsSinceLegendaryOrHigher;
        public int OwnedCount => state.ownedPets.Length;
        public int MaximumLevel => config.maximumLevel;
        public int UnlockStage => config.unlockStage;

        public void GrantCompanionEssence(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            state.companionEssence =
                checked(state.companionEssence + amount);
        }

        public bool IsFeatureUnlocked(int highestClearedStage)
        {
            return highestClearedStage >= config.unlockStage;
        }

        public void Restore(PetSaveData saveData)
        {
            state = Clone(saveData ?? new PetSaveData());
            NormalizeArrays(state);
        }

        public PetSaveData Capture()
        {
            return Clone(state);
        }

        public PetSnapshot[] GetOwnedPets()
        {
            PetSnapshot[] result =
                new PetSnapshot[state.ownedPets.Length];
            for (int index = 0; index < state.ownedPets.Length; index++)
            {
                result[index] = CreateSnapshot(
                    state.ownedPets[index]);
            }

            Array.Sort(
                result,
                (left, right) =>
                {
                    int rarity = right.Rarity.CompareTo(left.Rarity);
                    return rarity != 0
                        ? rarity
                        : string.CompareOrdinal(
                            left.PetId,
                            right.PetId);
                });
            return result;
        }

        public PetSnapshot? GetEquippedPet()
        {
            OwnedPetSaveRecord record =
                FindOwned(state.equippedPetId);
            return record == null
                ? null
                : CreateSnapshot(record);
        }

        public PetSnapshot GetPet(string petId)
        {
            OwnedPetSaveRecord record = FindOwned(petId);
            if (record == null)
            {
                throw new InvalidOperationException(
                    $"보유하지 않은 펫입니다: {petId}");
            }

            return CreateSnapshot(record);
        }

        public PetEquipStatus TryEquip(string petId)
        {
            if (!config.TryGetPet(petId, out _))
            {
                return PetEquipStatus.UnknownPet;
            }

            if (FindOwned(petId) == null)
            {
                return PetEquipStatus.NotOwned;
            }

            if (string.Equals(
                state.equippedPetId,
                petId,
                StringComparison.Ordinal))
            {
                return PetEquipStatus.AlreadyEquipped;
            }

            state.equippedPetId = petId;
            return PetEquipStatus.Success;
        }

        public bool Unequip()
        {
            if (string.IsNullOrEmpty(state.equippedPetId))
            {
                return false;
            }

            state.equippedPetId = string.Empty;
            return true;
        }

        public PetSummonBeginResult TryBeginSummon(
            PetSummonType summonType,
            int availableDiamonds,
            int highestClearedStage,
            string localPlayerId,
            string transactionId,
            DateTimeOffset now)
        {
            if (!IsFeatureUnlocked(highestClearedStage))
            {
                return BeginFailure(
                    PetSummonStatus.Locked,
                    availableDiamonds);
            }

            if (state.hasPendingGacha)
            {
                return BeginFailure(
                    PetSummonStatus.PendingTransactionExists,
                    availableDiamonds);
            }

            bool isTutorial =
                summonType == PetSummonType.TutorialTen;
            if (isTutorial && state.hasCompletedTutorialSummon)
            {
                return BeginFailure(
                    PetSummonStatus.TutorialAlreadyCompleted,
                    availableDiamonds);
            }

            int count = summonType == PetSummonType.Single ? 1 : 10;
            int cost = isTutorial
                ? 0
                : summonType == PetSummonType.Single
                    ? config.singleCost
                    : config.tenCost;
            if (availableDiamonds < cost)
            {
                return BeginFailure(
                    PetSummonStatus.InsufficientDiamonds,
                    availableDiamonds);
            }

            if (string.IsNullOrWhiteSpace(localPlayerId) ||
                string.IsNullOrWhiteSpace(transactionId))
            {
                return BeginFailure(
                    PetSummonStatus.InvalidRequest,
                    availableDiamonds);
            }

            ulong seed = StableHash64(
                $"{localPlayerId}:{transactionId}");
            IPetRandom random = randomFactory.Create(seed);
            string[] petIds = new string[count];
            bool[] duplicates = new bool[count];
            int[] essence = new int[count];
            HashSet<string> owned = new HashSet<string>(
                StringComparer.Ordinal);
            for (int index = 0; index < state.ownedPets.Length; index++)
            {
                owned.Add(state.ownedPets[index].petId);
            }

            int epicPity = state.pullsSinceEpicOrHigher;
            int legendaryPity =
                state.pullsSinceLegendaryOrHigher;
            for (int index = 0; index < count; index++)
            {
                PetCatalogEntry selected;
                if (isTutorial && index == 0)
                {
                    selected = config.GetPet(
                        config.tutorialFirstPetId);
                }
                else
                {
                    PetRarity minimum = DetermineMinimumRarity(
                        epicPity,
                        legendaryPity,
                        isTenPull: count == 10,
                        pullIndex: index);
                    PetRarity rarity =
                        SelectRarity(minimum, random.Next01());
                    PetCatalogEntry[] candidates =
                        config.GetPets(rarity);
                    selected = candidates[
                        random.NextIndex(candidates.Length)];
                }

                PetRarity selectedRarity =
                    PetGachaGrowthConfig.ParseRarity(
                        selected.rarity);
                petIds[index] = selected.petId;
                duplicates[index] = !owned.Add(selected.petId);
                essence[index] = duplicates[index]
                    ? config.GetRule(
                        selectedRarity).duplicateEssence
                    : 0;
                UpdatePity(
                    selectedRarity,
                    ref epicPity,
                    ref legendaryPity);
            }

            state.hasPendingGacha = true;
            state.pendingTransactionId = transactionId;
            state.pendingSummonType = summonType.ToString();
            state.pendingDiamondCost = cost;
            state.pendingCatalogVersion = config.version;
            state.pendingSeed = seed.ToString("x16");
            state.pendingResultPetIds = petIds;
            state.pendingResultWasDuplicate = duplicates;
            state.pendingResultEssence = essence;
            state.pendingPityEpicAfter = epicPity;
            state.pendingPityLegendaryAfter = legendaryPity;
            state.pendingCreatedAtUtc =
                now.UtcDateTime.ToString("O");
            state.resultCommitted = false;
            state.lastResultCode = string.Empty;
            return new PetSummonBeginResult(
                PetSummonStatus.Success,
                cost,
                availableDiamonds - cost);
        }

        public PetGachaCommitResult CommitPending()
        {
            if (!IsPendingSnapshotValid())
            {
                return default;
            }

            string transactionId = state.pendingTransactionId;
            if (ContainsRecentTransaction(transactionId))
            {
                state.resultCommitted = true;
                state.lastResultCode = "already_committed";
                return SnapshotCommitResult(
                    succeeded: false,
                    transactionId);
            }

            int totalEssence = 0;
            List<OwnedPetSaveRecord> owned =
                new List<OwnedPetSaveRecord>(state.ownedPets);
            for (int index = 0;
                 index < state.pendingResultPetIds.Length;
                 index++)
            {
                string petId = state.pendingResultPetIds[index];
                if (state.pendingResultWasDuplicate[index])
                {
                    int amount = state.pendingResultEssence[index];
                    totalEssence += amount;
                    continue;
                }

                owned.Add(new OwnedPetSaveRecord
                {
                    petId = petId,
                    level = 1,
                    acquiredAtUtc = state.pendingCreatedAtUtc
                });
            }

            state.ownedPets = owned.ToArray();
            state.companionEssence += totalEssence;
            state.pullsSinceEpicOrHigher =
                state.pendingPityEpicAfter;
            state.pullsSinceLegendaryOrHigher =
                state.pendingPityLegendaryAfter;
            if (Enum.TryParse(
                state.pendingSummonType,
                ignoreCase: false,
                out PetSummonType summonType) &&
                summonType == PetSummonType.TutorialTen)
            {
                state.hasCompletedTutorialSummon = true;
                AutoEquipTutorialResult();
            }

            AddRecentTransaction(transactionId);
            state.resultCommitted = true;
            state.lastResultCode = "committed";
            return SnapshotCommitResult(
                succeeded: true,
                transactionId,
                totalEssence);
        }

        public PetRecoveryResult RecoverPending()
        {
            if (!state.hasPendingGacha)
            {
                return default;
            }

            if (!IsPendingSnapshotValid())
            {
                int refund = Math.Max(0, state.pendingDiamondCost);
                ClearPendingFields();
                state.lastResultCode = "recovered_refund";
                return new PetRecoveryResult(
                    PetRecoveryStatus.Refunded,
                    refund,
                    default);
            }

            if (ContainsRecentTransaction(
                state.pendingTransactionId))
            {
                state.resultCommitted = true;
                state.lastResultCode = "already_committed";
                return new PetRecoveryResult(
                    PetRecoveryStatus.AlreadyCommitted,
                    0,
                    SnapshotCommitResult(
                        succeeded: false,
                        state.pendingTransactionId));
            }

            if (state.resultCommitted)
            {
                return new PetRecoveryResult(
                    PetRecoveryStatus.AlreadyCommitted,
                    0,
                    SnapshotCommitResult(
                        succeeded: false,
                        state.pendingTransactionId));
            }

            PetGachaCommitResult result = CommitPending();
            state.lastResultCode = "recovered";
            return new PetRecoveryResult(
                PetRecoveryStatus.Committed,
                0,
                result);
        }

        public void ClearCommittedResult()
        {
            if (state.hasPendingGacha && state.resultCommitted)
            {
                ClearPendingFields();
            }
        }

        public PetGrowthResult TryLevelUp(
            string petId,
            int availableGold)
        {
            if (!config.TryGetPet(petId, out _))
            {
                return GrowthFailure(
                    PetGrowthStatus.UnknownPet,
                    availableGold);
            }

            OwnedPetSaveRecord record = FindOwned(petId);
            if (record == null)
            {
                return GrowthFailure(
                    PetGrowthStatus.NotOwned,
                    availableGold);
            }

            if (record.level >= config.maximumLevel)
            {
                return GrowthFailure(
                    PetGrowthStatus.MaximumLevel,
                    availableGold);
            }

            int goldCost = GetLevelUpGoldCost(record.level);
            int essenceCost =
                GetLevelUpEssenceCost(record.level);
            if (availableGold < goldCost)
            {
                return GrowthFailure(
                    PetGrowthStatus.InsufficientGold,
                    availableGold);
            }

            if (state.companionEssence < essenceCost)
            {
                return GrowthFailure(
                    PetGrowthStatus.InsufficientEssence,
                    availableGold);
            }

            record.level++;
            state.companionEssence -= essenceCost;
            return new PetGrowthResult(
                PetGrowthStatus.Success,
                goldCost,
                essenceCost,
                availableGold - goldCost);
        }

        public static int GetLevelUpEssenceCost(int level)
        {
            if (level < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(level));
            }

            double raw = 8d + 2d * level +
                0.12d * level * level;
            return (int)Math.Ceiling(raw / 5d) * 5;
        }

        public static int GetLevelUpGoldCost(int level)
        {
            if (level < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(level));
            }

            double raw = 80d + 25d * level +
                4d * level * level;
            return (int)Math.Ceiling(raw / 10d) * 10;
        }

        public static ulong StableHash64(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            const ulong offset = 14695981039346656037UL;
            const ulong prime = 1099511628211UL;
            ulong hash = offset;
            for (int index = 0; index < value.Length; index++)
            {
                char character = value[index];
                hash ^= (byte)(character & 0xff);
                hash *= prime;
                hash ^= (byte)(character >> 8);
                hash *= prime;
            }

            return hash;
        }

        private PetSnapshot CreateSnapshot(
            OwnedPetSaveRecord record)
        {
            PetCatalogEntry entry = config.GetPet(record.petId);
            PetRarity rarity =
                PetGachaGrowthConfig.ParseRarity(entry.rarity);
            float growth =
                config.GetRule(rarity).growthMultiplier;
            float multiplier = 1f +
                0.03f * (record.level - 1) * growth;
            int attack = Mathf.RoundToInt(
                entry.baseAttack * multiplier);
            int health = Mathf.RoundToInt(
                entry.baseHealth * multiplier);
            float critical = Mathf.Min(
                0.10f,
                entry.baseCriticalChance +
                0.00015f * (record.level - 1) * growth);
            int power = Mathf.RoundToInt(
                attack * 10f +
                health * 0.2f +
                critical * 1000f);
            return new PetSnapshot(
                entry.petId,
                entry.koreanName,
                rarity,
                record.level,
                attack,
                health,
                critical,
                power,
                string.Equals(
                    state.equippedPetId,
                    entry.petId,
                    StringComparison.Ordinal));
        }

        private PetRarity DetermineMinimumRarity(
            int epicPity,
            int legendaryPity,
            bool isTenPull,
            int pullIndex)
        {
            if (legendaryPity >= config.legendaryPity - 1)
            {
                return PetRarity.Legendary;
            }

            if (epicPity >= config.epicPity - 1)
            {
                return PetRarity.Epic;
            }

            return isTenPull && pullIndex == 9
                ? PetRarity.Rare
                : PetRarity.Common;
        }

        private PetRarity SelectRarity(
            PetRarity minimum,
            float roll)
        {
            float total = 0f;
            for (int value = (int)minimum;
                 value <= (int)PetRarity.Mythic;
                 value++)
            {
                total += config.GetRule(
                    (PetRarity)value).probability;
            }

            float threshold = Mathf.Clamp01(roll) * total;
            float cumulative = 0f;
            for (int value = (int)minimum;
                 value <= (int)PetRarity.Mythic;
                 value++)
            {
                cumulative += config.GetRule(
                    (PetRarity)value).probability;
                if (threshold < cumulative ||
                    value == (int)PetRarity.Mythic)
                {
                    return (PetRarity)value;
                }
            }

            return PetRarity.Mythic;
        }

        private static void UpdatePity(
            PetRarity rarity,
            ref int epic,
            ref int legendary)
        {
            if (rarity >= PetRarity.Legendary)
            {
                epic = 0;
                legendary = 0;
                return;
            }

            legendary++;
            if (rarity >= PetRarity.Epic)
            {
                epic = 0;
            }
            else
            {
                epic++;
            }
        }

        private bool IsPendingSnapshotValid()
        {
            int count = state.pendingResultPetIds?.Length ?? 0;
            if (!state.hasPendingGacha ||
                string.IsNullOrWhiteSpace(
                    state.pendingTransactionId) ||
                string.IsNullOrWhiteSpace(
                    state.pendingCreatedAtUtc) ||
                !string.Equals(
                    state.pendingCatalogVersion,
                    config.version,
                    StringComparison.Ordinal) ||
                !Enum.TryParse(
                    state.pendingSummonType,
                    ignoreCase: false,
                    out PetSummonType summonType) ||
                state.pendingResultWasDuplicate == null ||
                state.pendingResultEssence == null ||
                state.pendingResultWasDuplicate.Length != count ||
                state.pendingResultEssence.Length != count ||
                count != (summonType == PetSummonType.Single ? 1 : 10))
            {
                return false;
            }

            int expectedCost = summonType ==
                PetSummonType.TutorialTen
                    ? 0
                    : summonType == PetSummonType.Single
                        ? config.singleCost
                        : config.tenCost;
            if (state.pendingDiamondCost != expectedCost)
            {
                return false;
            }

            for (int index = 0; index < count; index++)
            {
                if (!config.TryGetPet(
                    state.pendingResultPetIds[index],
                    out _) ||
                    state.pendingResultEssence[index] < 0)
                {
                    return false;
                }
            }

            return state.pendingPityEpicAfter >= 0 &&
                state.pendingPityLegendaryAfter >= 0;
        }

        private void AutoEquipTutorialResult()
        {
            if (!string.IsNullOrEmpty(state.equippedPetId))
            {
                return;
            }

            string selectedId = string.Empty;
            PetRarity selectedRarity = PetRarity.Common;
            for (int index = 0;
                 index < state.pendingResultPetIds.Length;
                 index++)
            {
                string petId = state.pendingResultPetIds[index];
                PetRarity rarity =
                    PetGachaGrowthConfig.ParseRarity(
                        config.GetPet(petId).rarity);
                if (string.IsNullOrEmpty(selectedId) ||
                    rarity > selectedRarity)
                {
                    selectedId = petId;
                    selectedRarity = rarity;
                }
            }

            state.equippedPetId = selectedId;
        }

        private void AddRecentTransaction(string transactionId)
        {
            List<string> recent =
                new List<string>(
                    state.recentGachaTransactionIds);
            recent.Remove(transactionId);
            recent.Add(transactionId);
            int overflow =
                recent.Count - config.maximumRecentTransactions;
            if (overflow > 0)
            {
                recent.RemoveRange(0, overflow);
            }

            state.recentGachaTransactionIds = recent.ToArray();
        }

        private bool ContainsRecentTransaction(string transactionId)
        {
            for (int index = 0;
                 index < state.recentGachaTransactionIds.Length;
                 index++)
            {
                if (string.Equals(
                    state.recentGachaTransactionIds[index],
                    transactionId,
                    StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private OwnedPetSaveRecord FindOwned(string petId)
        {
            if (string.IsNullOrEmpty(petId))
            {
                return null;
            }

            for (int index = 0; index < state.ownedPets.Length; index++)
            {
                if (string.Equals(
                    state.ownedPets[index].petId,
                    petId,
                    StringComparison.Ordinal))
                {
                    return state.ownedPets[index];
                }
            }

            return null;
        }

        private void ClearPendingFields()
        {
            state.hasPendingGacha = false;
            state.pendingTransactionId = string.Empty;
            state.pendingSummonType = string.Empty;
            state.pendingDiamondCost = 0;
            state.pendingCatalogVersion = string.Empty;
            state.pendingSeed = string.Empty;
            state.pendingResultPetIds = Array.Empty<string>();
            state.pendingResultWasDuplicate = Array.Empty<bool>();
            state.pendingResultEssence = Array.Empty<int>();
            state.pendingPityEpicAfter = 0;
            state.pendingPityLegendaryAfter = 0;
            state.pendingCreatedAtUtc = string.Empty;
            state.resultCommitted = false;
        }

        private PetGachaCommitResult SnapshotCommitResult(
            bool succeeded,
            string transactionId,
            int totalEssence = 0)
        {
            return new PetGachaCommitResult(
                succeeded,
                transactionId,
                (string[])state.pendingResultPetIds.Clone(),
                (bool[])state.pendingResultWasDuplicate.Clone(),
                (int[])state.pendingResultEssence.Clone(),
                totalEssence);
        }

        private static PetSaveData Clone(PetSaveData source)
        {
            return JsonUtility.FromJson<PetSaveData>(
                JsonUtility.ToJson(source ?? new PetSaveData()));
        }

        private static void NormalizeArrays(PetSaveData value)
        {
            value.ownedPets ??= Array.Empty<OwnedPetSaveRecord>();
            value.equippedPetId ??= string.Empty;
            value.pendingTransactionId ??= string.Empty;
            value.pendingSummonType ??= string.Empty;
            value.pendingCatalogVersion ??= string.Empty;
            value.pendingSeed ??= string.Empty;
            value.pendingResultPetIds ??= Array.Empty<string>();
            value.pendingResultWasDuplicate ??= Array.Empty<bool>();
            value.pendingResultEssence ??= Array.Empty<int>();
            value.pendingCreatedAtUtc ??= string.Empty;
            value.lastResultCode ??= string.Empty;
            value.recentGachaTransactionIds ??= Array.Empty<string>();
        }

        private static PetSummonBeginResult BeginFailure(
            PetSummonStatus status,
            int availableDiamonds)
        {
            return new PetSummonBeginResult(
                status,
                0,
                availableDiamonds);
        }

        private static PetGrowthResult GrowthFailure(
            PetGrowthStatus status,
            int availableGold)
        {
            return new PetGrowthResult(
                status,
                0,
                0,
                availableGold);
        }
    }
}
