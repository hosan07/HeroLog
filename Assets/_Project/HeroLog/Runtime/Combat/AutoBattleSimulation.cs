using System;

namespace HeroLog.Combat
{
    public sealed class AutoBattleSimulation
    {
        private const int MaxAttacksPerStep = 10000;

        private readonly BattleConfig config;
        private double attackElapsedSeconds;

        public AutoBattleSimulation(BattleConfig config)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            Stage = 1;
            MonsterMaxHealth = config.GetMonsterMaxHealth(Stage);
            MonsterHealth = MonsterMaxHealth;
        }

        public int Stage { get; private set; }

        public int KillsInStage { get; private set; }

        public int TotalKills { get; private set; }

        public int KillsRequiredForStage => config.KillsPerStage;

        public int MonsterHealth { get; private set; }

        public int MonsterMaxHealth { get; private set; }

        public BattleStepResult Advance(float deltaTimeSeconds)
        {
            if (deltaTimeSeconds < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTimeSeconds));
            }

            if (deltaTimeSeconds == 0f)
            {
                return default;
            }

            attackElapsedSeconds += deltaTimeSeconds;

            int attacks = (int)Math.Min(
                MaxAttacksPerStep,
                Math.Floor(attackElapsedSeconds / config.AttackIntervalSeconds));

            if (attacks == 0)
            {
                return default;
            }

            attackElapsedSeconds -= attacks * config.AttackIntervalSeconds;

            int defeatedMonsters = 0;
            bool stageAdvanced = false;

            for (int index = 0; index < attacks; index++)
            {
                MonsterHealth -= config.HeroDamage;
                if (MonsterHealth > 0)
                {
                    continue;
                }

                defeatedMonsters++;
                TotalKills++;
                KillsInStage++;

                if (KillsInStage >= config.KillsPerStage)
                {
                    Stage++;
                    KillsInStage = 0;
                    stageAdvanced = true;
                }

                MonsterMaxHealth = config.GetMonsterMaxHealth(Stage);
                MonsterHealth = MonsterMaxHealth;
            }

            return new BattleStepResult(attacks, defeatedMonsters, stageAdvanced);
        }
    }
}
