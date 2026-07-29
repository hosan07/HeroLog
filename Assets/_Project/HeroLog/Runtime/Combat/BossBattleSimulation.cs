using System;

namespace HeroLog.Combat
{
    public enum BossBattleOutcome
    {
        Inactive,
        Active,
        Victory,
        TimedOut
    }

    public readonly struct BossBattleStepResult
    {
        public BossBattleStepResult(
            int attackCount,
            int damageDealt,
            bool bossDefeated,
            bool timedOut)
        {
            AttackCount = attackCount;
            DamageDealt = damageDealt;
            BossDefeated = bossDefeated;
            TimedOut = timedOut;
        }

        public int AttackCount { get; }

        public int DamageDealt { get; }

        public bool BossDefeated { get; }

        public bool TimedOut { get; }

        public bool OutcomeChanged => BossDefeated || TimedOut;
    }

    public sealed class BossBattleSimulation
    {
        private const int MaxAttacksPerStep = 10000;

        private readonly Stage10BossConfig config;
        private double attackElapsedSeconds;

        public BossBattleSimulation(Stage10BossConfig config)
        {
            this.config = config ??
                throw new ArgumentNullException(nameof(config));
            Reset();
        }

        public int StageNumber => config.stageNumber;

        public string StageId => config.stageId;

        public string BossId => config.bossId;

        public string BossName => config.bossName;

        public int MaxHealth => config.maxHealth;

        public int CurrentHealth { get; private set; }

        public float DurationSeconds => config.battleDurationSeconds;

        public float TimeRemainingSeconds { get; private set; }

        public int BossAttackDamage => config.bossAttackDamage;

        public BossBattleOutcome Outcome { get; private set; }

        public bool IsActive => Outcome == BossBattleOutcome.Active;

        public float HealthRatio =>
            MaxHealth <= 0 ? 0f : (float)CurrentHealth / MaxHealth;

        public float TimeRatio =>
            DurationSeconds <= 0f
                ? 0f
                : TimeRemainingSeconds / DurationSeconds;

        public void Start()
        {
            CurrentHealth = MaxHealth;
            TimeRemainingSeconds = DurationSeconds;
            attackElapsedSeconds = 0d;
            Outcome = BossBattleOutcome.Active;
        }

        public void Reset()
        {
            CurrentHealth = MaxHealth;
            TimeRemainingSeconds = DurationSeconds;
            attackElapsedSeconds = 0d;
            Outcome = BossBattleOutcome.Inactive;
        }

        public BossBattleStepResult Advance(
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

            if (!IsActive || deltaTimeSeconds == 0f)
            {
                return default;
            }

            float activeDelta = Math.Min(
                deltaTimeSeconds,
                TimeRemainingSeconds);
            attackElapsedSeconds += activeDelta;
            int scheduledAttacks = (int)Math.Min(
                MaxAttacksPerStep,
                Math.Floor(
                    (attackElapsedSeconds + 0.0000001d) /
                    config.partyAttackIntervalSeconds));
            if (scheduledAttacks > 0)
            {
                attackElapsedSeconds -=
                    scheduledAttacks *
                    config.partyAttackIntervalSeconds;
            }

            int damageDealt = 0;
            int performedAttacks = 0;
            for (int index = 0;
                 index < scheduledAttacks && CurrentHealth > 0;
                 index++)
            {
                performedAttacks++;
                int appliedDamage = Math.Min(
                    CurrentHealth,
                    partyDamagePerAttack);
                CurrentHealth -= appliedDamage;
                damageDealt += appliedDamage;
            }

            TimeRemainingSeconds = Math.Max(
                0f,
                TimeRemainingSeconds - activeDelta);

            // HP와 타이머가 같은 Step에서 0이 되면 기획에 따라 승리 우선.
            bool defeated = CurrentHealth <= 0;
            if (defeated)
            {
                Outcome = BossBattleOutcome.Victory;
                return new BossBattleStepResult(
                    performedAttacks,
                    damageDealt,
                    bossDefeated: true,
                    timedOut: false);
            }

            bool timedOut = TimeRemainingSeconds <= 0f;
            if (timedOut)
            {
                Outcome = BossBattleOutcome.TimedOut;
            }

            return new BossBattleStepResult(
                performedAttacks,
                damageDealt,
                bossDefeated: false,
                timedOut);
        }

        public BossBattleStepResult ApplySkillDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage));
            }

            if (!IsActive || damage == 0)
            {
                return default;
            }

            int applied = Math.Min(CurrentHealth, damage);
            CurrentHealth -= applied;
            bool defeated = CurrentHealth <= 0;
            if (defeated)
            {
                Outcome = BossBattleOutcome.Victory;
            }

            return new BossBattleStepResult(
                1,
                applied,
                defeated,
                timedOut: false);
        }
    }
}
