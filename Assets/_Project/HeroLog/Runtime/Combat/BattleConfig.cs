using System;

namespace HeroLog.Combat
{
    public sealed class BattleConfig
    {
        public BattleConfig(
            int heroDamage,
            float attackIntervalSeconds,
            int baseMonsterHealth,
            int monsterHealthPerStage,
            int killsPerStage)
        {
            if (heroDamage <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(heroDamage));
            }

            if (attackIntervalSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(attackIntervalSeconds));
            }

            if (baseMonsterHealth <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseMonsterHealth));
            }

            if (monsterHealthPerStage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(monsterHealthPerStage));
            }

            if (killsPerStage <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(killsPerStage));
            }

            HeroDamage = heroDamage;
            AttackIntervalSeconds = attackIntervalSeconds;
            BaseMonsterHealth = baseMonsterHealth;
            MonsterHealthPerStage = monsterHealthPerStage;
            KillsPerStage = killsPerStage;
        }

        public int HeroDamage { get; }

        public float AttackIntervalSeconds { get; }

        public int BaseMonsterHealth { get; }

        public int MonsterHealthPerStage { get; }

        public int KillsPerStage { get; }

        public int GetMonsterMaxHealth(int stage)
        {
            if (stage <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(stage));
            }

            long health = BaseMonsterHealth + ((long)stage - 1L) * MonsterHealthPerStage;
            return health >= int.MaxValue ? int.MaxValue : (int)health;
        }
    }
}
