using System;

namespace HeroLog.Combat
{
    public sealed class DualLaneBattleSimulation
    {
        private const int MaxAttacksPerStep = 10000;
        private const float SpawnDistance = 1f;
        private const float StopDistance = 0.24f;
        private const float ApproachSpeedPerSecond = 0.18f;
        private const float DefeatDurationSeconds = 0.3f;
        private const float RespawnWaitSeconds = 0.35f;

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

        public bool HasCurrentTarget => TryGetNearestMonster(out _);

        public BattleMonsterSnapshot CurrentTarget =>
            TryGetNearestMonster(out MonsterState target)
                ? target.ToSnapshot()
                : default;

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

            int lastRespawnedMonsterId = 0;
            int respawnedMonsterMask = 0;
            UpdateLifecycle(
                leftMonster,
                deltaTimeSeconds,
                ref lastRespawnedMonsterId,
                ref respawnedMonsterMask);
            UpdateLifecycle(
                rightMonster,
                deltaTimeSeconds,
                ref lastRespawnedMonsterId,
                ref respawnedMonsterMask);
            MoveMonster(leftMonster, deltaTimeSeconds);
            MoveMonster(rightMonster, deltaTimeSeconds);

            attackElapsedSeconds += deltaTimeSeconds;
            int scheduledAttacks = (int)Math.Min(
                MaxAttacksPerStep,
                Math.Floor(attackElapsedSeconds / config.AttackIntervalSeconds));
            if (scheduledAttacks == 0)
            {
                return new DualLaneBattleStepResult(
                    0,
                    0,
                    false,
                    0,
                    0,
                    0,
                    lastRespawnedMonsterId,
                    respawnedMonsterMask);
            }

            attackElapsedSeconds -=
                scheduledAttacks * config.AttackIntervalSeconds;

            int performedAttacks = 0;
            int defeatedMonsters = 0;
            bool stageAdvanced = false;
            int lastTargetId = 0;
            int lastHitMonsterId = 0;
            int lastDefeatedMonsterId = 0;

            for (int index = 0; index < scheduledAttacks; index++)
            {
                if (!TryGetNearestMonster(out MonsterState target))
                {
                    break;
                }

                performedAttacks++;
                lastTargetId = target.Id;
                lastHitMonsterId = target.Id;
                target.Health = Math.Max(0, target.Health - config.HeroDamage);
                if (target.Health > 0)
                {
                    continue;
                }

                target.BeginDefeat();
                lastDefeatedMonsterId = target.Id;
                defeatedMonsters++;
                TotalKills++;
                KillsInStage++;

                if (KillsInStage >= config.KillsPerStage)
                {
                    Stage++;
                    KillsInStage = 0;
                    stageAdvanced = true;
                }
            }

            return new DualLaneBattleStepResult(
                performedAttacks,
                defeatedMonsters,
                stageAdvanced,
                lastTargetId,
                lastHitMonsterId,
                lastDefeatedMonsterId,
                lastRespawnedMonsterId,
                respawnedMonsterMask);
        }

        private static void MoveMonster(
            MonsterState monster,
            float deltaTimeSeconds)
        {
            if (!monster.IsTargetable)
            {
                return;
            }

            monster.Distance = Math.Max(
                StopDistance,
                monster.Distance - ApproachSpeedPerSecond * deltaTimeSeconds);
        }

        private void UpdateLifecycle(
            MonsterState monster,
            float deltaTimeSeconds,
            ref int lastRespawnedMonsterId,
            ref int respawnedMonsterMask)
        {
            float remainingDelta = deltaTimeSeconds;
            while (remainingDelta > 0f && !monster.IsTargetable)
            {
                float consumed = Math.Min(
                    remainingDelta,
                    monster.StateTimeRemaining);
                monster.StateTimeRemaining -= consumed;
                remainingDelta -= consumed;
                if (monster.StateTimeRemaining > 0f)
                {
                    break;
                }

                if (monster.LifecycleState == MonsterLifecycleState.Defeated)
                {
                    monster.BeginRespawnWait();
                    continue;
                }

                Respawn(monster);
                lastRespawnedMonsterId = monster.Id;
                respawnedMonsterMask |= 1 << (monster.Id - 1);
            }
        }

        private bool TryGetNearestMonster(out MonsterState nearest)
        {
            bool leftTargetable = leftMonster.IsTargetable;
            bool rightTargetable = rightMonster.IsTargetable;

            if (!leftTargetable && !rightTargetable)
            {
                nearest = null;
                return false;
            }

            if (!leftTargetable)
            {
                nearest = rightMonster;
                return true;
            }

            if (!rightTargetable)
            {
                nearest = leftMonster;
                return true;
            }

            if (leftMonster.Distance < rightMonster.Distance)
            {
                nearest = leftMonster;
                return true;
            }

            if (rightMonster.Distance < leftMonster.Distance)
            {
                nearest = rightMonster;
                return true;
            }

            nearest = leftMonster.Id < rightMonster.Id
                ? leftMonster
                : rightMonster;
            return true;
        }

        private void Respawn(MonsterState monster)
        {
            int maxHealth = config.GetMonsterMaxHealth(Stage);
            monster.Respawn(maxHealth, SpawnDistance);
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
                LifecycleState = MonsterLifecycleState.Alive;
            }

            public int Id { get; }

            public MonsterSide Side { get; }

            public float Distance { get; set; }

            public int Health { get; set; }

            public int MaxHealth { get; set; }

            public MonsterLifecycleState LifecycleState { get; private set; }

            public float StateTimeRemaining { get; set; }

            public bool IsTargetable =>
                LifecycleState == MonsterLifecycleState.Alive;

            public void BeginDefeat()
            {
                LifecycleState = MonsterLifecycleState.Defeated;
                StateTimeRemaining = DefeatDurationSeconds;
            }

            public void BeginRespawnWait()
            {
                LifecycleState = MonsterLifecycleState.Respawning;
                StateTimeRemaining = RespawnWaitSeconds;
            }

            public void Respawn(int maxHealth, float distance)
            {
                MaxHealth = maxHealth;
                Health = maxHealth;
                Distance = distance;
                LifecycleState = MonsterLifecycleState.Alive;
                StateTimeRemaining = 0f;
            }

            public BattleMonsterSnapshot ToSnapshot()
            {
                float transitionDuration = LifecycleState ==
                    MonsterLifecycleState.Defeated
                        ? DefeatDurationSeconds
                        : RespawnWaitSeconds;
                float transitionProgress = IsTargetable
                    ? 1f
                    : 1f - StateTimeRemaining / transitionDuration;

                return new BattleMonsterSnapshot(
                    Id,
                    Side,
                    Distance,
                    Health,
                    MaxHealth,
                    LifecycleState,
                    transitionProgress);
            }
        }
    }
}
