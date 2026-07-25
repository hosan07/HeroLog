using System;

namespace HeroLog.Combat
{
    public sealed class DualLaneBattleSimulation
    {
        private const int MaxAttacksPerStep = 10000;
        private const float SpawnDistance = 1f;
        private const float StopDistance = 0.24f;
        private const float ApproachSpeedPerSecond = 0.18f;

        private readonly BattleConfig config;
        private readonly MonsterState leftMonster;
        private readonly MonsterState rightMonster;
        private double attackElapsedSeconds;

        public DualLaneBattleSimulation(BattleConfig config)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            Stage = 1;

            int maxHealth = config.GetMonsterMaxHealth(Stage);
            leftMonster = new MonsterState(1, MonsterSide.Left, 0.72f, maxHealth);
            rightMonster = new MonsterState(2, MonsterSide.Right, SpawnDistance, maxHealth);
        }

        public int Stage { get; private set; }

        public int KillsInStage { get; private set; }

        public int TotalKills { get; private set; }

        public int KillsRequiredForStage => config.KillsPerStage;

        public BattleMonsterSnapshot LeftMonster => leftMonster.ToSnapshot();

        public BattleMonsterSnapshot RightMonster => rightMonster.ToSnapshot();

        public BattleMonsterSnapshot CurrentTarget => GetNearestMonster().ToSnapshot();

        public DualLaneBattleStepResult Advance(float deltaTimeSeconds)
        {
            if (deltaTimeSeconds < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTimeSeconds));
            }

            if (deltaTimeSeconds == 0f)
            {
                return default;
            }

            MoveMonster(leftMonster, deltaTimeSeconds);
            MoveMonster(rightMonster, deltaTimeSeconds);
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
            int lastTargetId = 0;

            for (int index = 0; index < attacks; index++)
            {
                MonsterState target = GetNearestMonster();
                lastTargetId = target.Id;
                target.Health -= config.HeroDamage;
                if (target.Health > 0)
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

                Respawn(target);
            }

            return new DualLaneBattleStepResult(
                attacks,
                defeatedMonsters,
                stageAdvanced,
                lastTargetId);
        }

        private static void MoveMonster(MonsterState monster, float deltaTimeSeconds)
        {
            monster.Distance = Math.Max(
                StopDistance,
                monster.Distance - ApproachSpeedPerSecond * deltaTimeSeconds);
        }

        private MonsterState GetNearestMonster()
        {
            if (leftMonster.Distance < rightMonster.Distance)
            {
                return leftMonster;
            }

            if (rightMonster.Distance < leftMonster.Distance)
            {
                return rightMonster;
            }

            return leftMonster.Id < rightMonster.Id ? leftMonster : rightMonster;
        }

        private void Respawn(MonsterState monster)
        {
            int maxHealth = config.GetMonsterMaxHealth(Stage);
            monster.Health = maxHealth;
            monster.MaxHealth = maxHealth;
            monster.Distance = SpawnDistance;
        }

        private sealed class MonsterState
        {
            public MonsterState(
                int id,
                MonsterSide side,
                float distance,
                int maxHealth)
            {
                Id = id;
                Side = side;
                Distance = distance;
                Health = maxHealth;
                MaxHealth = maxHealth;
            }

            public int Id { get; }

            public MonsterSide Side { get; }

            public float Distance { get; set; }

            public int Health { get; set; }

            public int MaxHealth { get; set; }

            public BattleMonsterSnapshot ToSnapshot()
            {
                return new BattleMonsterSnapshot(
                    Id,
                    Side,
                    Distance,
                    Health,
                    MaxHealth);
            }
        }
    }
}
