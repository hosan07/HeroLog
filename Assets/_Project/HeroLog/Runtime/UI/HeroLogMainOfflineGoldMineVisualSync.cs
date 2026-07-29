using System;
using HeroLog.Acquisition;
using HeroLog.Combat;
using HeroLog.Party;
using UnityEngine;

namespace HeroLog.UI
{
    public readonly struct MainCombatPresentation
    {
        public MainCombatPresentation(
            string chapter,
            string stage,
            string battleState)
        {
            Chapter = chapter;
            Stage = stage;
            BattleState = battleState;
        }

        public string Chapter { get; }
        public string Stage { get; }
        public string BattleState { get; }
    }

    public readonly struct OfflineRewardPresentation
    {
        public OfflineRewardPresentation(
            string duration,
            string gold,
            string experience,
            string equipment,
            string dismantle,
            string smartDrop)
        {
            Duration = duration;
            Gold = gold;
            Experience = experience;
            Equipment = equipment;
            Dismantle = dismantle;
            SmartDrop = smartDrop;
        }

        public string Duration { get; }
        public string Gold { get; }
        public string Experience { get; }
        public string Equipment { get; }
        public string Dismantle { get; }
        public string SmartDrop { get; }
    }

    public readonly struct GoldMineSelectionPresentation
    {
        public GoldMineSelectionPresentation(
            int tier,
            int remainingEntries,
            int entryMaximum,
            int recommendedPower,
            int totalGold,
            string[] checkpoints)
        {
            Tier = tier;
            RemainingEntries = remainingEntries;
            EntryMaximum = entryMaximum;
            RecommendedPower = recommendedPower;
            TotalGold = totalGold;
            Checkpoints = checkpoints ?? Array.Empty<string>();
        }

        public int Tier { get; }
        public int RemainingEntries { get; }
        public int EntryMaximum { get; }
        public int RecommendedPower { get; }
        public int TotalGold { get; }
        public string[] Checkpoints { get; }
    }

    public readonly struct GoldMineBattlePresentation
    {
        public GoldMineBattlePresentation(
            int wave,
            int completedWave,
            int securedGold,
            int remainingSeconds,
            string actorName,
            int enemiesRemaining,
            int enemyCount,
            int currentHealth,
            int maximumHealth)
        {
            Wave = wave;
            CompletedWave = completedWave;
            SecuredGold = securedGold;
            RemainingSeconds = remainingSeconds;
            ActorName = actorName ?? string.Empty;
            EnemiesRemaining = enemiesRemaining;
            EnemyCount = enemyCount;
            CurrentHealth = currentHealth;
            MaximumHealth = maximumHealth;
        }

        public int Wave { get; }
        public int CompletedWave { get; }
        public int SecuredGold { get; }
        public int RemainingSeconds { get; }
        public string ActorName { get; }
        public int EnemiesRemaining { get; }
        public int EnemyCount { get; }
        public int CurrentHealth { get; }
        public int MaximumHealth { get; }

        public string Header =>
            $"채굴 구역 {Wave} / 3  ·  확보한 골드 {SecuredGold:N0}";

        public string Timer =>
            $"남은 시간 {RemainingSeconds / 60:00}:" +
            $"{RemainingSeconds % 60:00}";

        public string Actor =>
            $"{ActorName} · 남은 적 {EnemiesRemaining}/{EnemyCount}\n" +
            $"HP {CurrentHealth:N0}/{MaximumHealth:N0}";

        public string Checkpoint =>
            $"채굴 구역 {CompletedWave}/3 완료 · " +
            $"확보한 골드 {SecuredGold:N0}";
    }

    public static class HeroLogMainOfflineGoldMineVisualSync
    {
        public const float DungeonSelectionCardActionGap = 8f;
        public const float BottomNavigationGap = 12f;
        public const float SkillEquipActionHeight = 44f;
        public const float SkillComparePanelHeight = 92f;
        public const float OfflineModalWidth = 350f;
        public const float OfflineActionHeight = 52f;
        public const float GoldMineActionHeight = 52f;
        public const float GoldMineBattleFieldMinimumHeight = 300f;

        public static MainCombatPresentation GetMainCombat(
            int globalStage,
            int currentWave,
            int maximumWave,
            int killCount)
        {
            string stageId = StageIdMappingPolicy.ToContentStageId(
                Math.Max(1, globalStage));
            string chapter = globalStage >= 41
                ? "5장 · 바람 사막"
                : globalStage >= 21
                    ? "3장 · 수정 동굴"
                    : "2장 · 새싹 숲";
            return new MainCombatPresentation(
                chapter,
                $"스테이지 {stageId} · 웨이브 " +
                $"{Math.Max(1, currentWave)} / {Math.Max(1, maximumWave)}",
                $"자동 전투 · 누적 처치 {Math.Max(0, killCount):N0}");
        }

        public static OfflineRewardPresentation GetOfflineReward(
            OfflineEquipmentReward reward,
            AdventurerClass[] deployedClasses)
        {
            int partyItems = 0;
            int otherItems = 0;
            for (int index = 0;
                 index < reward.EquipmentResults.Length;
                 index++)
            {
                EquipmentAcquisitionResult result =
                    reward.EquipmentResults[index];
                if (!result.HasItem)
                {
                    continue;
                }

                if (Contains(
                        deployedClasses,
                        result.Item.RequiredClass))
                {
                    partyItems++;
                }
                else
                {
                    otherItems++;
                }
            }

            int hours = (int)reward.AppliedElapsed.TotalHours;
            int minutes = reward.AppliedElapsed.Minutes;
            return new OfflineRewardPresentation(
                $"{hours}시간 {minutes}분",
                $"골드 {reward.Gold:N0}",
                $"경험치 {reward.Experience:N0}",
                $"장비 {reward.KeptEquipmentCount}개",
                $"자동 분해 {reward.AutoDismantledCount}개\n" +
                $"강화 가루 +{reward.GainedForgeDust:N0}",
                "스마트 드롭 적용\n" +
                $"출전 직업 장비 {partyItems}개 · " +
                $"다른 보유 직업 장비 {otherItems}개");
        }

        public static GoldMineSelectionPresentation GetGoldMineSelection(
            GoldMineBattleConfig config,
            int tier,
            int remainingEntries)
        {
            int safeTier = Mathf.Clamp(tier, 1, config.maximumTier);
            int total = config.GetRewardGold(safeTier);
            return new GoldMineSelectionPresentation(
                safeTier,
                Mathf.Clamp(
                    remainingEntries,
                    0,
                    config.dailyEntryMaximum),
                config.dailyEntryMaximum,
                config.GetRecommendedPartyPower(safeTier),
                total,
                new[]
                {
                    $"구역 1\n25% · " +
                    $"{config.GetCheckpointGold(safeTier, 1):N0}G",
                    $"구역 2\n+30% · " +
                    $"{config.GetCheckpointGold(safeTier, 2):N0}G",
                    $"광맥\n+45% · " +
                    $"{config.GetCheckpointGold(safeTier, 3):N0}G"
                });
        }

        public static GoldMineBattlePresentation GetGoldMineBattle(
            int wave,
            int completedWave,
            int securedGold,
            float remainingSeconds,
            EquipmentDungeonWaveConfig actor,
            int enemiesRemaining,
            int currentHealth,
            int maximumHealth)
        {
            return new GoldMineBattlePresentation(
                Mathf.Clamp(wave, 1, 3),
                Mathf.Clamp(completedWave, 0, 3),
                Math.Max(0, securedGold),
                Math.Max(0, Mathf.CeilToInt(remainingSeconds)),
                actor?.monsterName ?? string.Empty,
                Math.Max(0, enemiesRemaining),
                Math.Max(0, actor?.count ?? 0),
                Math.Max(0, currentHealth),
                Math.Max(0, maximumHealth));
        }

        public static bool HasVerticalGap(
            float upperBottom,
            float lowerTop,
            float requiredGap)
        {
            return upperBottom - lowerTop >= requiredGap;
        }

        private static bool Contains(
            AdventurerClass[] values,
            AdventurerClass expected)
        {
            if (values == null)
            {
                return false;
            }

            for (int index = 0; index < values.Length; index++)
            {
                if (values[index] == expected)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
