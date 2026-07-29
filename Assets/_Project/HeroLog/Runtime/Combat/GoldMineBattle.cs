using System;
using UnityEngine;

namespace HeroLog.Combat
{
    public enum GoldMineBattleOutcome
    {
        Inactive,
        Active,
        WaveTransition,
        Cleared,
        PartyDefeated,
        TimedOut
    }

    [Serializable]
    public sealed class GoldMineBattleConfig
    {
        private const string ResourcePath =
            "Data/GoldMineBattle_v001";

        public string version = "v001";
        public string source = string.Empty;
        public int unlockHighestClearedStage = 15;
        public int dailyEntryMaximum = 2;
        public int dailyResetUtcHour;
        public float durationSeconds = 60f;
        public float waveTransitionSeconds = 0.8f;
        public float partyAttackIntervalSeconds = 0.55f;
        public int tierStageStep = 10;
        public int maximumTier = 10;
        public int baseMonsterHealth = 45;
        public int monsterHealthPerTier = 38;
        public int baseMonsterAttackDamage = 10;
        public int monsterAttackDamagePerTier = 7;
        public float[] checkpointShares = Array.Empty<float>();
        public int[] rewardGoldByTier = Array.Empty<int>();
        public int[] recommendedPartyPowerByTier = Array.Empty<int>();
        public EquipmentDungeonWaveConfig[] waves =
            Array.Empty<EquipmentDungeonWaveConfig>();
        public string[] resultCodes = Array.Empty<string>();
        public int recentTransactionMaximum = 64;

        public static GoldMineBattleConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                throw new MissingReferenceException(
                    $"Gold mine resource not found: {ResourcePath}");
            }

            GoldMineBattleConfig config =
                JsonUtility.FromJson<GoldMineBattleConfig>(asset.text);
            config?.Validate();
            return config;
        }

        public void Validate()
        {
            if (unlockHighestClearedStage < 1 ||
                dailyEntryMaximum <= 0 ||
                dailyResetUtcHour != 0 ||
                durationSeconds <= 0f ||
                waveTransitionSeconds < 0f ||
                partyAttackIntervalSeconds <= 0f ||
                tierStageStep <= 0 ||
                maximumTier <= 0 ||
                baseMonsterHealth <= 0 ||
                monsterHealthPerTier < 0 ||
                baseMonsterAttackDamage <= 0 ||
                monsterAttackDamagePerTier < 0 ||
                checkpointShares == null ||
                checkpointShares.Length != 3 ||
                rewardGoldByTier == null ||
                rewardGoldByTier.Length != maximumTier ||
                recommendedPartyPowerByTier == null ||
                recommendedPartyPowerByTier.Length != maximumTier ||
                waves == null ||
                waves.Length != 3 ||
                resultCodes == null ||
                resultCodes.Length != 4 ||
                recentTransactionMaximum != 64)
            {
                throw new InvalidOperationException(
                    "Gold Mine Battle v001 resource is invalid.");
            }

            float shareTotal = 0f;
            for (int index = 0; index < checkpointShares.Length; index++)
            {
                if (checkpointShares[index] <= 0f)
                {
                    throw new InvalidOperationException(
                        "Gold mine checkpoint share is invalid.");
                }

                shareTotal += checkpointShares[index];
            }

            if (Math.Abs(shareTotal - 1f) > 0.0001f)
            {
                throw new InvalidOperationException(
                    "Gold mine checkpoint shares must total 1.");
            }

            for (int index = 0; index < maximumTier; index++)
            {
                if (rewardGoldByTier[index] <= 0 ||
                    recommendedPartyPowerByTier[index] <= 0)
                {
                    throw new InvalidOperationException(
                        $"Gold mine tier {index + 1} is invalid.");
                }
            }

            for (int index = 0; index < waves.Length; index++)
            {
                EquipmentDungeonWaveConfig wave = waves[index];
                if (wave == null ||
                    string.IsNullOrWhiteSpace(wave.monsterId) ||
                    string.IsNullOrWhiteSpace(wave.monsterName) ||
                    wave.count <= 0 ||
                    wave.healthMultiplier <= 0f ||
                    wave.attackMultiplier <= 0f ||
                    wave.attackIntervalSeconds <= 0f)
                {
                    throw new InvalidOperationException(
                        $"Gold mine wave {index + 1} is invalid.");
                }
            }
        }

        public int CalculateTier(int highestClearedStage)
        {
            int offset = Math.Max(
                0,
                highestClearedStage - unlockHighestClearedStage);
            return Math.Clamp(
                offset / tierStageStep + 1,
                1,
                maximumTier);
        }

        public int GetRewardGold(int tier)
        {
            return rewardGoldByTier[
                Math.Clamp(tier, 1, maximumTier) - 1];
        }

        public int GetRecommendedPartyPower(int tier)
        {
            return recommendedPartyPowerByTier[
                Math.Clamp(tier, 1, maximumTier) - 1];
        }

        public int GetCheckpointGold(int tier, int clearedWave)
        {
            int wave = Math.Clamp(clearedWave, 0, 3);
            if (wave == 0)
            {
                return 0;
            }

            int total = GetRewardGold(tier);
            if (wave == 3)
            {
                return total;
            }

            int secured = 0;
            for (int index = 0; index < wave; index++)
            {
                secured += (int)Math.Floor(
                    total * checkpointShares[index]);
            }

            return Math.Clamp(secured, 0, total);
        }

        public int GetCheckpointIncrement(int tier, int clearedWave)
        {
            int wave = Math.Clamp(clearedWave, 0, 3);
            return wave == 0
                ? 0
                : GetCheckpointGold(tier, wave) -
                    GetCheckpointGold(tier, wave - 1);
        }

        public int GetMonsterHealth(int tier, int waveIndex)
        {
            return RoundPositive(
                GetBaseMonsterHealth(tier) *
                GetWave(waveIndex).healthMultiplier);
        }

        public int GetMonsterAttackDamage(int tier, int waveIndex)
        {
            return RoundPositive(
                GetBaseMonsterAttackDamage(tier) *
                GetWave(waveIndex).attackMultiplier);
        }

        public EquipmentDungeonWaveConfig GetWave(int waveIndex)
        {
            if (waveIndex < 0 || waveIndex >= waves.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(waveIndex));
            }

            return waves[waveIndex];
        }

        internal EquipmentDungeonBattleConfig CreateSimulationConfig(
            int tier)
        {
            return new EquipmentDungeonBattleConfig
            {
                unlockHighestClearedStage =
                    unlockHighestClearedStage,
                dailyTicketMaximum = dailyEntryMaximum,
                durationSeconds = durationSeconds,
                waveTransitionSeconds = waveTransitionSeconds,
                partyAttackIntervalSeconds =
                    partyAttackIntervalSeconds,
                baseMonsterHealth = GetBaseMonsterHealth(tier),
                monsterHealthPerStage = 0,
                baseMonsterAttackDamage =
                    GetBaseMonsterAttackDamage(tier),
                monsterAttackDamagePerStage = 0,
                waves = waves,
                rewardTables = new[]
                {
                    DummyReward(1, 3),
                    DummyReward(4, 6),
                    DummyReward(7, 10)
                }
            };
        }

        private int GetBaseMonsterHealth(int tier)
        {
            return baseMonsterHealth +
                (Math.Clamp(tier, 1, maximumTier) - 1) *
                monsterHealthPerTier;
        }

        private int GetBaseMonsterAttackDamage(int tier)
        {
            return baseMonsterAttackDamage +
                (Math.Clamp(tier, 1, maximumTier) - 1) *
                monsterAttackDamagePerTier;
        }

        private static EquipmentDungeonRewardTable DummyReward(
            int minimum,
            int maximum)
        {
            return new EquipmentDungeonRewardTable
            {
                minimumTier = minimum,
                maximumTier = maximum,
                rare = 1f
            };
        }

        private static int RoundPositive(double value)
        {
            double rounded = Math.Round(
                value,
                MidpointRounding.AwayFromZero);
            return rounded >= int.MaxValue
                ? int.MaxValue
                : Math.Max(1, (int)rounded);
        }
    }

    public readonly struct GoldMineBattleStepResult
    {
        public GoldMineBattleStepResult(
            EquipmentDungeonBattleStepResult battleStep,
            int completedWave)
        {
            BattleStep = battleStep;
            CompletedWave = completedWave;
        }

        public EquipmentDungeonBattleStepResult BattleStep { get; }

        public int CompletedWave { get; }

        public bool HasCheckpoint => CompletedWave > 0;
    }

    public sealed class GoldMineBattleSimulation
    {
        private readonly GoldMineBattleConfig config;
        private EquipmentDungeonBattleSimulation simulation;

        public GoldMineBattleSimulation(GoldMineBattleConfig config)
        {
            this.config = config ??
                throw new ArgumentNullException(nameof(config));
        }

        public GoldMineBattleOutcome Outcome =>
            simulation == null
                ? GoldMineBattleOutcome.Inactive
                : (GoldMineBattleOutcome)simulation.Outcome;

        public int Tier { get; private set; } = 1;

        public int WaveIndex => simulation?.WaveIndex ?? 0;

        public int WaveNumber => simulation?.WaveNumber ?? 1;

        public int EnemiesRemaining =>
            simulation?.EnemiesRemaining ?? 0;

        public int TotalEnemiesDefeated =>
            simulation?.TotalEnemiesDefeated ?? 0;

        public int CurrentEnemyHealth =>
            simulation?.CurrentEnemyHealth ?? 0;

        public int CurrentEnemyMaxHealth =>
            simulation?.CurrentEnemyMaxHealth ?? 0;

        public float TimeRemainingSeconds =>
            simulation?.TimeRemainingSeconds ??
            config.durationSeconds;

        public bool IsRunning => simulation?.IsRunning ?? false;

        public EquipmentDungeonWaveConfig CurrentWave =>
            config.GetWave(WaveIndex);

        public void Start(int tier)
        {
            Tier = Math.Clamp(tier, 1, config.maximumTier);
            simulation = new EquipmentDungeonBattleSimulation(
                config.CreateSimulationConfig(Tier));
            simulation.Start(1);
        }

        public GoldMineBattleStepResult Advance(
            float deltaTimeSeconds,
            int partyDamagePerAttack)
        {
            if (simulation == null)
            {
                return default;
            }

            EquipmentDungeonBattleOutcome before =
                simulation.Outcome;
            int beforeWave = simulation.WaveNumber;
            EquipmentDungeonBattleStepResult step =
                simulation.Advance(
                    deltaTimeSeconds,
                    partyDamagePerAttack);
            return new GoldMineBattleStepResult(
                step,
                GetCompletedWave(before, beforeWave));
        }

        public GoldMineBattleStepResult ApplySkillDamage(
            int damage,
            int maximumTargets)
        {
            if (simulation == null)
            {
                return default;
            }

            EquipmentDungeonBattleOutcome before =
                simulation.Outcome;
            int beforeWave = simulation.WaveNumber;
            EquipmentDungeonBattleStepResult step =
                simulation.ApplySkillDamage(
                    damage,
                    maximumTargets);
            return new GoldMineBattleStepResult(
                step,
                GetCompletedWave(before, beforeWave));
        }

        public bool ReportPartyDefeated()
        {
            return simulation?.ReportPartyDefeated() ?? false;
        }

        private int GetCompletedWave(
            EquipmentDungeonBattleOutcome before,
            int beforeWave)
        {
            if (before != EquipmentDungeonBattleOutcome.Active)
            {
                return 0;
            }

            return simulation.Outcome ==
                EquipmentDungeonBattleOutcome.WaveTransition ||
                simulation.Outcome ==
                EquipmentDungeonBattleOutcome.Cleared
                    ? beforeWave
                    : 0;
        }
    }
}
