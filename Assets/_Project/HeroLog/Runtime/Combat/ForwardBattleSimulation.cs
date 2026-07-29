using System;

namespace HeroLog.Combat
{
    public sealed class ForwardBattleSimulation
    {
        private const int MaxAttacksPerStep = 10000;
        private const float SpawnDistance = 1f;
        private const float FrontSpawnDistance = 0.84f;
        private const float StopDistance = 0.24f;
        private const float ApproachSpeedPerSecond = 0.18f;
        private const float DefeatDurationSeconds = 0.3f;
        private const float RespawnWaitSeconds = 0.35f;

        private readonly BattleConfig config;
        private readonly MonsterState firstMonster;
        private readonly MonsterState secondMonster;
        private double attackElapsedSeconds;
        private int heroDamage;

        public ForwardBattleSimulation(BattleConfig config)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            heroDamage = config.HeroDamage;
            Stage = 1;

            int maxHealth = config.GetMonsterMaxHealth(Stage);
            firstMonster = new MonsterState(
                1,
                FrontSpawnDistance,
                maxHealth);
            secondMonster = new MonsterState(
                2,
                SpawnDistance,
                maxHealth);
        }

        public int Stage { get; private set; }

        public int KillsInStage { get; private set; }

        public int TotalKills { get; private set; }

        public int KillsRequiredForStage => config.KillsPerStage;

        public int HeroDamage => heroDamage;

        public BattleMonsterSnapshot FirstMonster => firstMonster.ToSnapshot();

        public BattleMonsterSnapshot SecondMonster => secondMonster.ToSnapshot();

        public bool HasCurrentTarget => TryGetNearestMonster(out _);

        public bool HasMonsterInAttackRange =>
            IsInAttackRange(firstMonster) ||
            IsInAttackRange(secondMonster);

        public BattleMonsterSnapshot CurrentTarget =>
            TryGetNearestMonster(out MonsterState target)
                ? target.ToSnapshot()
                : default;

        public void SetHeroDamage(int damage)
        {
            if (damage <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage));
            }

            heroDamage = damage;
        }

        public void RestoreStage(int stage)
        {
            if (stage < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(stage));
            }

            Stage = stage;
            KillsInStage = 0;
            attackElapsedSeconds = 0d;
            int maxHealth = config.GetMonsterMaxHealth(Stage);
            firstMonster.Respawn(maxHealth, FrontSpawnDistance);
            secondMonster.Respawn(maxHealth, SpawnDistance);
        }

        public ForwardBattleStepResult Advance(float deltaTimeSeconds)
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
            float firstMovementTime = UpdateLifecycle(
                firstMonster,
                deltaTimeSeconds,
                ref lastRespawnedMonsterId,
                ref respawnedMonsterMask);
            float secondMovementTime = UpdateLifecycle(
                secondMonster,
                deltaTimeSeconds,
                ref lastRespawnedMonsterId,
                ref respawnedMonsterMask);
            MoveMonster(firstMonster, firstMovementTime);
            MoveMonster(secondMonster, secondMovementTime);

            attackElapsedSeconds += deltaTimeSeconds;
            int scheduledAttacks = (int)Math.Min(
                MaxAttacksPerStep,
                Math.Floor(attackElapsedSeconds / config.AttackIntervalSeconds));
            if (scheduledAttacks == 0)
            {
                return new ForwardBattleStepResult(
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
                target.Health = Math.Max(0, target.Health - heroDamage);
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

            return new ForwardBattleStepResult(
                performedAttacks,
                defeatedMonsters,
                stageAdvanced,
                lastTargetId,
                lastHitMonsterId,
                lastDefeatedMonsterId,
                lastRespawnedMonsterId,
                respawnedMonsterMask);
        }

        public ForwardBattleStepResult ApplySkillDamage(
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

            int attacks = 0;
            int defeated = 0;
            int lastTargetId = 0;
            int lastHitId = 0;
            int lastDefeatedId = 0;
            bool stageAdvanced = false;
            for (int index = 0;
                 index < maximumTargets &&
                 TryGetNearestMonster(out MonsterState target);
                 index++)
            {
                attacks++;
                lastTargetId = target.Id;
                lastHitId = target.Id;
                target.Health = Math.Max(0, target.Health - damage);
                if (target.Health > 0)
                {
                    break;
                }

                target.BeginDefeat();
                lastDefeatedId = target.Id;
                defeated++;
                TotalKills++;
                KillsInStage++;
                if (KillsInStage >= config.KillsPerStage)
                {
                    Stage++;
                    KillsInStage = 0;
                    stageAdvanced = true;
                }
            }

            return new ForwardBattleStepResult(
                attacks,
                defeated,
                stageAdvanced,
                lastTargetId,
                lastHitId,
                lastDefeatedId,
                0,
                0);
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

        private static bool IsInAttackRange(MonsterState monster)
        {
            return monster.IsTargetable &&
                monster.Distance <= StopDistance + 0.0001f;
        }

        private float UpdateLifecycle(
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

            return monster.IsTargetable ? remainingDelta : 0f;
        }

        private bool TryGetNearestMonster(out MonsterState nearest)
        {
            bool firstTargetable = firstMonster.IsTargetable;
            bool secondTargetable = secondMonster.IsTargetable;

            if (!firstTargetable && !secondTargetable)
            {
                nearest = null;
                return false;
            }

            if (!firstTargetable)
            {
                nearest = secondMonster;
                return true;
            }

            if (!secondTargetable)
            {
                nearest = firstMonster;
                return true;
            }

            if (firstMonster.Distance < secondMonster.Distance)
            {
                nearest = firstMonster;
                return true;
            }

            if (secondMonster.Distance < firstMonster.Distance)
            {
                nearest = secondMonster;
                return true;
            }

            nearest = firstMonster.Id < secondMonster.Id
                ? firstMonster
                : secondMonster;
            return true;
        }

        private void Respawn(MonsterState monster)
        {
            int maxHealth = config.GetMonsterMaxHealth(Stage);
            float spawnDistance = monster.Id == 1
                ? FrontSpawnDistance
                : SpawnDistance;
            monster.Respawn(maxHealth, spawnDistance);
        }

        private sealed class MonsterState
        {
            public MonsterState(
                int id,
                float distance,
                int maxHealth)
            {
                Id = id;
                Distance = distance;
                Health = maxHealth;
                MaxHealth = maxHealth;
                LifecycleState = MonsterLifecycleState.Alive;
            }

            public int Id { get; }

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
                    MonsterSide.Right,
                    Distance,
                    Health,
                    MaxHealth,
                    LifecycleState,
                    transitionProgress);
            }
        }
    }
}
