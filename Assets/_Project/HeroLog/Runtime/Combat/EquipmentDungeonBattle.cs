using System;
using UnityEngine;

namespace HeroLog.Combat
{
    public enum EquipmentDungeonBattleOutcome
    {
        Inactive,
        Active,
        WaveTransition,
        Cleared,
        PartyDefeated,
        TimedOut
    }

    [Serializable]
    public sealed class EquipmentDungeonWaveConfig
    {
        public string monsterId = string.Empty;
        public string monsterName = string.Empty;
        public int count;
        public float healthMultiplier = 1f;
        public float attackMultiplier = 1f;
        public float attackIntervalSeconds = 1.15f;
    }

    [Serializable]
    public sealed class EquipmentDungeonRewardTable
    {
        public int minimumTier;
        public int maximumTier;
        public float rare;
        public float epic;
        public float legendary;
        public float mythic;

        public float Total => rare + epic + legendary + mythic;
    }

    [Serializable]
    public sealed class EquipmentDungeonBattleConfig
    {
        private const string ResourcePath =
            "Data/EquipmentDungeonBattle_v001";

        public string version = "v001";
        public string source = string.Empty;
        public int unlockHighestClearedStage = 10;
        public int dailyTicketMaximum = 3;
        public float durationSeconds = 60f;
        public float waveTransitionSeconds = 0.8f;
        public float partyAttackIntervalSeconds = 0.55f;
        public int baseMonsterHealth = 33;
        public int monsterHealthPerStage = 9;
        public int baseMonsterAttackDamage = 8;
        public int monsterAttackDamagePerStage = 4;
        public EquipmentDungeonWaveConfig[] waves =
            Array.Empty<EquipmentDungeonWaveConfig>();
        public EquipmentDungeonRewardTable[] rewardTables =
            Array.Empty<EquipmentDungeonRewardTable>();

        public static EquipmentDungeonBattleConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                throw new MissingReferenceException(
                    $"Equipment dungeon resource not found: {ResourcePath}");
            }

            EquipmentDungeonBattleConfig config =
                JsonUtility.FromJson<EquipmentDungeonBattleConfig>(
                    asset.text);
            config?.Validate();
            return config;
        }

        public void Validate()
        {
            if (unlockHighestClearedStage < 1 ||
                dailyTicketMaximum <= 0 ||
                durationSeconds <= 0f ||
                waveTransitionSeconds < 0f ||
                partyAttackIntervalSeconds <= 0f ||
                baseMonsterHealth <= 0 ||
                monsterHealthPerStage < 0 ||
                baseMonsterAttackDamage <= 0 ||
                monsterAttackDamagePerStage < 0 ||
                waves == null ||
                waves.Length != 3 ||
                rewardTables == null ||
                rewardTables.Length != 3)
            {
                throw new InvalidOperationException(
                    "Equipment Dungeon Battle v001 resource is invalid.");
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
                        $"Equipment dungeon wave {index + 1} is invalid.");
                }
            }

            for (int index = 0; index < rewardTables.Length; index++)
            {
                EquipmentDungeonRewardTable table = rewardTables[index];
                if (table == null ||
                    table.minimumTier < 1 ||
                    table.maximumTier < table.minimumTier ||
                    table.rare < 0f ||
                    table.epic < 0f ||
                    table.legendary < 0f ||
                    table.mythic < 0f ||
                    Math.Abs(table.Total - 1f) > 0.0001f)
                {
                    throw new InvalidOperationException(
                        $"Equipment dungeon reward table {index + 1} is invalid.");
                }
            }
        }

        public int CalculateTier(int highestClearedStage)
        {
            int safeStage = Math.Max(1, highestClearedStage);
            return Math.Clamp((safeStage - 1) / 10 + 1, 1, 10);
        }

        public int GetReferenceStage(int tier)
        {
            return Math.Clamp(tier, 1, 10) * 10;
        }

        public int GetMonsterHealth(int tier, int waveIndex)
        {
            EquipmentDungeonWaveConfig wave = GetWave(waveIndex);
            int stage = GetReferenceStage(tier);
            long baseHealth = baseMonsterHealth +
                ((long)stage - 1L) * monsterHealthPerStage;
            return RoundPositive(baseHealth * wave.healthMultiplier);
        }

        public int GetMonsterAttackDamage(int tier, int waveIndex)
        {
            EquipmentDungeonWaveConfig wave = GetWave(waveIndex);
            int stage = GetReferenceStage(tier);
            long baseDamage = baseMonsterAttackDamage +
                ((long)stage - 1L) * monsterAttackDamagePerStage;
            return RoundPositive(baseDamage * wave.attackMultiplier);
        }

        public EquipmentDungeonWaveConfig GetWave(int waveIndex)
        {
            if (waveIndex < 0 || waveIndex >= waves.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(waveIndex));
            }

            return waves[waveIndex];
        }

        public EquipmentDungeonRewardTable GetRewardTable(int tier)
        {
            int clampedTier = Math.Clamp(tier, 1, 10);
            for (int index = 0; index < rewardTables.Length; index++)
            {
                EquipmentDungeonRewardTable table = rewardTables[index];
                if (clampedTier >= table.minimumTier &&
                    clampedTier <= table.maximumTier)
                {
                    return table;
                }
            }

            throw new InvalidOperationException(
                $"No equipment dungeon reward table for tier {tier}.");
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

    public readonly struct EquipmentDungeonBattleStepResult
    {
        public EquipmentDungeonBattleStepResult(
            int partyAttackCount,
            int enemiesDefeated,
            int monsterAttackCount,
            int monsterAttackDamage,
            bool waveAdvanced,
            bool cleared,
            bool timedOut)
        {
            PartyAttackCount = partyAttackCount;
            EnemiesDefeated = enemiesDefeated;
            MonsterAttackCount = monsterAttackCount;
            MonsterAttackDamage = monsterAttackDamage;
            WaveAdvanced = waveAdvanced;
            Cleared = cleared;
            TimedOut = timedOut;
        }

        public int PartyAttackCount { get; }

        public int EnemiesDefeated { get; }

        public int MonsterAttackCount { get; }

        public int MonsterAttackDamage { get; }

        public bool WaveAdvanced { get; }

        public bool Cleared { get; }

        public bool TimedOut { get; }
    }

    public sealed class EquipmentDungeonBattleSimulation
    {
        private const int MaximumAttacksPerStep = 10000;

        private readonly EquipmentDungeonBattleConfig config;
        private double partyAttackElapsedSeconds;
        private double monsterAttackElapsedSeconds;
        private float transitionRemainingSeconds;

        public EquipmentDungeonBattleSimulation(
            EquipmentDungeonBattleConfig config)
        {
            this.config = config ??
                throw new ArgumentNullException(nameof(config));
            Reset();
        }

        public EquipmentDungeonBattleOutcome Outcome { get; private set; }

        public int Tier { get; private set; }

        public int WaveIndex { get; private set; }

        public int WaveNumber => WaveIndex + 1;

        public int WaveCount => config.waves.Length;

        public int EnemiesRemaining { get; private set; }

        public int TotalEnemiesDefeated { get; private set; }

        public int CurrentEnemyHealth { get; private set; }

        public int CurrentEnemyMaxHealth { get; private set; }

        public float TimeRemainingSeconds { get; private set; }

        public float DurationSeconds => config.durationSeconds;

        public float TransitionRemainingSeconds =>
            transitionRemainingSeconds;

        public bool IsRunning =>
            Outcome == EquipmentDungeonBattleOutcome.Active ||
            Outcome == EquipmentDungeonBattleOutcome.WaveTransition;

        public EquipmentDungeonWaveConfig CurrentWave =>
            config.GetWave(WaveIndex);

        public void Start(int tier)
        {
            Tier = Math.Clamp(tier, 1, 10);
            WaveIndex = 0;
            TimeRemainingSeconds = config.durationSeconds;
            TotalEnemiesDefeated = 0;
            partyAttackElapsedSeconds = 0d;
            monsterAttackElapsedSeconds = 0d;
            transitionRemainingSeconds = 0f;
            BeginWave();
        }

        public void Reset()
        {
            Tier = 1;
            WaveIndex = 0;
            EnemiesRemaining = 0;
            TotalEnemiesDefeated = 0;
            CurrentEnemyHealth = 0;
            CurrentEnemyMaxHealth = 0;
            TimeRemainingSeconds = config.durationSeconds;
            partyAttackElapsedSeconds = 0d;
            monsterAttackElapsedSeconds = 0d;
            transitionRemainingSeconds = 0f;
            Outcome = EquipmentDungeonBattleOutcome.Inactive;
        }

        public EquipmentDungeonBattleStepResult Advance(
            float deltaTimeSeconds,
            int partyDamagePerAttack)
        {
            if (deltaTimeSeconds < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(deltaTimeSeconds));
            }

            if (partyDamagePerAttack < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(partyDamagePerAttack));
            }

            if (!IsRunning || deltaTimeSeconds == 0f)
            {
                return default;
            }

            float activeDelta = Math.Min(
                deltaTimeSeconds,
                TimeRemainingSeconds);
            TimeRemainingSeconds = Math.Max(
                0f,
                TimeRemainingSeconds - activeDelta);

            if (Outcome ==
                EquipmentDungeonBattleOutcome.WaveTransition)
            {
                transitionRemainingSeconds = Math.Max(
                    0f,
                    transitionRemainingSeconds - activeDelta);
                bool waveAdvanced = transitionRemainingSeconds <= 0f;
                if (waveAdvanced)
                {
                    WaveIndex++;
                    BeginWave();
                }

                bool transitionTimedOut =
                    TimeRemainingSeconds <= 0f;
                if (transitionTimedOut)
                {
                    Outcome =
                        EquipmentDungeonBattleOutcome.TimedOut;
                }

                return new EquipmentDungeonBattleStepResult(
                    0,
                    0,
                    0,
                    0,
                    waveAdvanced,
                    cleared: false,
                    timedOut: transitionTimedOut);
            }

            partyAttackElapsedSeconds += activeDelta;
            int partyAttackCount = (int)Math.Min(
                MaximumAttacksPerStep,
                Math.Floor(
                    (partyAttackElapsedSeconds + 0.0000001d) /
                    config.partyAttackIntervalSeconds));
            if (partyAttackCount > 0)
            {
                partyAttackElapsedSeconds -=
                    partyAttackCount *
                    config.partyAttackIntervalSeconds;
            }

            int defeated = 0;
            for (int index = 0;
                 index < partyAttackCount &&
                 Outcome == EquipmentDungeonBattleOutcome.Active;
                 index++)
            {
                CurrentEnemyHealth = Math.Max(
                    0,
                    CurrentEnemyHealth - partyDamagePerAttack);
                if (CurrentEnemyHealth > 0)
                {
                    continue;
                }

                defeated++;
                TotalEnemiesDefeated++;
                EnemiesRemaining--;
                if (EnemiesRemaining > 0)
                {
                    CurrentEnemyHealth = CurrentEnemyMaxHealth;
                    continue;
                }

                if (WaveIndex >= config.waves.Length - 1)
                {
                    Outcome =
                        EquipmentDungeonBattleOutcome.Cleared;
                    break;
                }

                Outcome =
                    EquipmentDungeonBattleOutcome.WaveTransition;
                transitionRemainingSeconds =
                    config.waveTransitionSeconds;
            }

            // 마지막 적과 타이머가 같은 Step에서 0이면 클리어 우선.
            if (Outcome == EquipmentDungeonBattleOutcome.Cleared)
            {
                return new EquipmentDungeonBattleStepResult(
                    partyAttackCount,
                    defeated,
                    0,
                    0,
                    false,
                    cleared: true,
                    timedOut: false);
            }

            int monsterAttackCount = 0;
            int monsterAttackDamage = 0;
            if (Outcome == EquipmentDungeonBattleOutcome.Active)
            {
                EquipmentDungeonWaveConfig wave = CurrentWave;
                monsterAttackElapsedSeconds += activeDelta;
                monsterAttackCount = (int)Math.Min(
                    MaximumAttacksPerStep,
                    Math.Floor(
                        (monsterAttackElapsedSeconds + 0.0000001d) /
                        wave.attackIntervalSeconds));
                if (monsterAttackCount > 0)
                {
                    monsterAttackElapsedSeconds -=
                        monsterAttackCount *
                        wave.attackIntervalSeconds;
                    monsterAttackDamage =
                        config.GetMonsterAttackDamage(
                            Tier,
                            WaveIndex);
                }
            }

            bool timedOut = TimeRemainingSeconds <= 0f;
            if (timedOut)
            {
                Outcome = EquipmentDungeonBattleOutcome.TimedOut;
            }

            return new EquipmentDungeonBattleStepResult(
                partyAttackCount,
                defeated,
                monsterAttackCount,
                monsterAttackDamage,
                false,
                cleared: false,
                timedOut);
        }

        public bool ReportPartyDefeated()
        {
            if (!IsRunning)
            {
                return false;
            }

            Outcome = EquipmentDungeonBattleOutcome.PartyDefeated;
            return true;
        }

        public EquipmentDungeonBattleStepResult ApplySkillDamage(
            int damage,
            int maximumTargets)
        {
            if (damage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage));
            }

            if (maximumTargets < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maximumTargets));
            }

            if (Outcome != EquipmentDungeonBattleOutcome.Active ||
                damage == 0)
            {
                return default;
            }

            int defeated = 0;
            for (int index = 0;
                 index < maximumTargets &&
                 Outcome == EquipmentDungeonBattleOutcome.Active;
                 index++)
            {
                CurrentEnemyHealth = Math.Max(
                    0,
                    CurrentEnemyHealth - damage);
                if (CurrentEnemyHealth > 0)
                {
                    break;
                }

                defeated++;
                TotalEnemiesDefeated++;
                EnemiesRemaining--;
                if (EnemiesRemaining > 0)
                {
                    CurrentEnemyHealth = CurrentEnemyMaxHealth;
                    continue;
                }

                if (WaveIndex >= config.waves.Length - 1)
                {
                    Outcome =
                        EquipmentDungeonBattleOutcome.Cleared;
                    break;
                }

                Outcome =
                    EquipmentDungeonBattleOutcome.WaveTransition;
                transitionRemainingSeconds =
                    config.waveTransitionSeconds;
            }

            return new EquipmentDungeonBattleStepResult(
                1,
                defeated,
                0,
                0,
                false,
                Outcome == EquipmentDungeonBattleOutcome.Cleared,
                timedOut: false);
        }

        private void BeginWave()
        {
            EquipmentDungeonWaveConfig wave =
                config.GetWave(WaveIndex);
            EnemiesRemaining = wave.count;
            CurrentEnemyMaxHealth =
                config.GetMonsterHealth(Tier, WaveIndex);
            CurrentEnemyHealth = CurrentEnemyMaxHealth;
            partyAttackElapsedSeconds = 0d;
            monsterAttackElapsedSeconds = 0d;
            transitionRemainingSeconds = 0f;
            Outcome = EquipmentDungeonBattleOutcome.Active;
        }
    }
}
