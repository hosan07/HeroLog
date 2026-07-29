using System;
using System.Collections.Generic;
using System.Linq;
using HeroLog.Party;

namespace HeroLog.Combat
{
    public static class PartySafeReturnPolicy
    {
        public static int GetReturnStage(int failedStage)
        {
            if (failedStage < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(failedStage));
            }

            return Math.Max(1, failedStage - 1);
        }
    }

    public sealed class PartySurvivalConfig
    {
        public PartySurvivalConfig(
            float monsterAttackIntervalSeconds,
            int baseMonsterAttackDamage,
            int monsterAttackDamagePerStage,
            float safeReturnDelaySeconds)
        {
            if (monsterAttackIntervalSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(monsterAttackIntervalSeconds));
            }

            if (baseMonsterAttackDamage <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(baseMonsterAttackDamage));
            }

            if (monsterAttackDamagePerStage < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(monsterAttackDamagePerStage));
            }

            if (safeReturnDelaySeconds < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(safeReturnDelaySeconds));
            }

            MonsterAttackIntervalSeconds = monsterAttackIntervalSeconds;
            BaseMonsterAttackDamage = baseMonsterAttackDamage;
            MonsterAttackDamagePerStage = monsterAttackDamagePerStage;
            SafeReturnDelaySeconds = safeReturnDelaySeconds;
        }

        public float MonsterAttackIntervalSeconds { get; }

        public int BaseMonsterAttackDamage { get; }

        public int MonsterAttackDamagePerStage { get; }

        public float SafeReturnDelaySeconds { get; }

        public int GetMonsterAttackDamage(int stage)
        {
            if (stage < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(stage));
            }

            long damage = BaseMonsterAttackDamage +
                ((long)stage - 1L) * MonsterAttackDamagePerStage;
            return damage >= int.MaxValue ? int.MaxValue : (int)damage;
        }
    }

    public readonly struct AdventurerBattleSnapshot
    {
        public AdventurerBattleSnapshot(
            AdventurerClass adventurerClass,
            PartyFormationPosition formationPosition,
            int currentHealth,
            int maxHealth)
        {
            Class = adventurerClass;
            FormationPosition = formationPosition;
            CurrentHealth = currentHealth;
            MaxHealth = maxHealth;
        }

        public AdventurerClass Class { get; }

        public PartyFormationPosition FormationPosition { get; }

        public int CurrentHealth { get; }

        public int MaxHealth { get; }

        public bool IsAlive => CurrentHealth > 0;

        public float HealthRatio =>
            MaxHealth <= 0 ? 0f : (float)CurrentHealth / MaxHealth;
    }

    public readonly struct PartySurvivalStepResult
    {
        public PartySurvivalStepResult(
            int attackCount,
            AdventurerClass lastTargetClass,
            int lastDamage,
            bool hasTarget,
            AdventurerClass lastDefeatedClass,
            bool adventurerDefeated,
            bool partyDefeated)
        {
            AttackCount = attackCount;
            LastTargetClass = lastTargetClass;
            LastDamage = lastDamage;
            HasTarget = hasTarget;
            LastDefeatedClass = lastDefeatedClass;
            AdventurerDefeated = adventurerDefeated;
            PartyDefeated = partyDefeated;
        }

        public int AttackCount { get; }

        public AdventurerClass LastTargetClass { get; }

        public int LastDamage { get; }

        public bool HasTarget { get; }

        public AdventurerClass LastDefeatedClass { get; }

        public bool AdventurerDefeated { get; }

        public bool PartyDefeated { get; }
    }

    public sealed class PartySurvivalSimulation
    {
        private const int MaxAttacksPerStep = 1000;

        private readonly PartySurvivalConfig config;
        private readonly Dictionary<AdventurerClass, MemberState> members =
            new Dictionary<AdventurerClass, MemberState>();
        private double attackElapsedSeconds;
        private bool partyDefeatReported;

        public PartySurvivalSimulation(
            PartySurvivalConfig config,
            IEnumerable<AdventurerSnapshot> deployedAdventurers)
        {
            this.config = config ??
                throw new ArgumentNullException(nameof(config));
            SynchronizeParty(deployedAdventurers);
        }

        public bool IsPartyDefeated =>
            members.Count > 0 && members.Values.All(member => !member.IsAlive);

        public int AliveCount =>
            members.Values.Count(member => member.IsAlive);

        public float SafeReturnDelaySeconds => config.SafeReturnDelaySeconds;

        public void SynchronizeParty(
            IEnumerable<AdventurerSnapshot> deployedAdventurers)
        {
            if (deployedAdventurers == null)
            {
                throw new ArgumentNullException(
                    nameof(deployedAdventurers));
            }

            AdventurerSnapshot[] deployed = deployedAdventurers
                .Where(adventurer => adventurer.IsDeployed)
                .ToArray();
            HashSet<AdventurerClass> deployedClasses =
                new HashSet<AdventurerClass>(
                    deployed.Select(adventurer => adventurer.Class));
            AdventurerClass[] removed = members.Keys
                .Where(adventurerClass =>
                    !deployedClasses.Contains(adventurerClass))
                .ToArray();
            for (int index = 0; index < removed.Length; index++)
            {
                members.Remove(removed[index]);
            }

            for (int index = 0; index < deployed.Length; index++)
            {
                AdventurerSnapshot adventurer = deployed[index];
                if (!members.TryGetValue(
                        adventurer.Class,
                        out MemberState member))
                {
                    members.Add(
                        adventurer.Class,
                        new MemberState(adventurer));
                    continue;
                }

                member.Synchronize(adventurer);
            }

            if (!IsPartyDefeated)
            {
                partyDefeatReported = false;
            }
        }

        public AdventurerBattleSnapshot GetSnapshot(
            AdventurerClass adventurerClass)
        {
            if (!members.TryGetValue(
                    adventurerClass,
                    out MemberState member))
            {
                throw new InvalidOperationException(
                    $"{adventurerClass} 모험가는 현재 출전 중이 아닙니다.");
            }

            return member.ToSnapshot();
        }

        public bool IsAlive(AdventurerClass adventurerClass)
        {
            return members.TryGetValue(
                    adventurerClass,
                    out MemberState member) &&
                member.IsAlive;
        }

        public PartySurvivalStepResult Advance(
            float deltaTimeSeconds,
            int stage,
            bool canMonsterAttack)
        {
            return Advance(
                deltaTimeSeconds,
                stage,
                canMonsterAttack,
                null,
                null);
        }

        public PartySurvivalStepResult Advance(
            float deltaTimeSeconds,
            int stage,
            bool canMonsterAttack,
            AdventurerClass? forcedTarget,
            Func<AdventurerClass, float> damageMultiplier)
        {
            if (deltaTimeSeconds < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(deltaTimeSeconds));
            }

            if (stage < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(stage));
            }

            int attackDamage = config.GetMonsterAttackDamage(stage);
            return AdvanceWithDamage(
                deltaTimeSeconds,
                attackDamage,
                canMonsterAttack,
                forcedTarget,
                damageMultiplier);
        }

        public PartySurvivalStepResult AdvanceWithDamage(
            float deltaTimeSeconds,
            int attackDamage,
            bool canMonsterAttack)
        {
            return AdvanceWithDamage(
                deltaTimeSeconds,
                attackDamage,
                canMonsterAttack,
                null,
                null);
        }

        public PartySurvivalStepResult AdvanceWithDamage(
            float deltaTimeSeconds,
            int attackDamage,
            bool canMonsterAttack,
            AdventurerClass? forcedTarget,
            Func<AdventurerClass, float> damageMultiplier)
        {
            if (deltaTimeSeconds < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(deltaTimeSeconds));
            }

            if (attackDamage <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(attackDamage));
            }

            if (deltaTimeSeconds == 0f ||
                !canMonsterAttack ||
                IsPartyDefeated)
            {
                return default;
            }

            attackElapsedSeconds += deltaTimeSeconds;
            int scheduledAttacks = (int)Math.Min(
                MaxAttacksPerStep,
                Math.Floor(
                    attackElapsedSeconds /
                    config.MonsterAttackIntervalSeconds));
            if (scheduledAttacks == 0)
            {
                return default;
            }

            attackElapsedSeconds -=
                scheduledAttacks *
                config.MonsterAttackIntervalSeconds;
            return ApplyAttacks(
                scheduledAttacks,
                attackDamage,
                forcedTarget,
                damageMultiplier);
        }

        public PartySurvivalStepResult ApplyAttacks(
            int attackCount,
            int attackDamage)
        {
            return ApplyAttacks(
                attackCount,
                attackDamage,
                null,
                null);
        }

        public PartySurvivalStepResult ApplyAttacks(
            int attackCount,
            int attackDamage,
            AdventurerClass? forcedTarget,
            Func<AdventurerClass, float> damageMultiplier)
        {
            if (attackCount < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(attackCount));
            }

            if (attackDamage <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(attackDamage));
            }

            if (attackCount == 0 || IsPartyDefeated)
            {
                return default;
            }

            int performedAttacks = 0;
            int lastDamage = 0;
            AdventurerClass lastTarget = default;
            AdventurerClass lastDefeated = default;
            bool hasTarget = false;
            bool adventurerDefeated = false;

            for (int index = 0; index < attackCount; index++)
            {
                MemberState target = SelectTarget(forcedTarget);
                if (target == null)
                {
                    break;
                }

                performedAttacks++;
                hasTarget = true;
                lastTarget = target.Class;
                float multiplier = damageMultiplier?.Invoke(
                    target.Class) ?? 1f;
                int modifiedDamage = Math.Max(
                    1,
                    (int)Math.Round(
                        attackDamage * Math.Max(0f, multiplier),
                        MidpointRounding.AwayFromZero));
                lastDamage = target.TakeDamage(modifiedDamage);
                if (!target.IsAlive)
                {
                    adventurerDefeated = true;
                    lastDefeated = target.Class;
                }
            }

            bool partyDefeated = IsPartyDefeated && !partyDefeatReported;
            if (partyDefeated)
            {
                partyDefeatReported = true;
            }

            return new PartySurvivalStepResult(
                performedAttacks,
                lastTarget,
                lastDamage,
                hasTarget,
                lastDefeated,
                adventurerDefeated,
                partyDefeated);
        }

        public void RestoreFullHealth()
        {
            foreach (MemberState member in members.Values)
            {
                member.RestoreFullHealth();
            }

            attackElapsedSeconds = 0d;
            partyDefeatReported = false;
        }

        private MemberState SelectTarget(
            AdventurerClass? forcedTarget)
        {
            if (forcedTarget.HasValue &&
                members.TryGetValue(
                    forcedTarget.Value,
                    out MemberState forced) &&
                forced.IsAlive)
            {
                return forced;
            }

            return members.Values
                .Where(member => member.IsAlive)
                .OrderBy(member =>
                    member.FormationPosition ==
                    PartyFormationPosition.Front ? 0 : 1)
                .ThenBy(member => TargetPriority(member.Class))
                .FirstOrDefault();
        }

        private static int TargetPriority(
            AdventurerClass adventurerClass)
        {
            return adventurerClass switch
            {
                AdventurerClass.Warrior => 0,
                AdventurerClass.Archer => 1,
                AdventurerClass.Mage => 2,
                AdventurerClass.Rogue => 3,
                _ => 4
            };
        }

        private sealed class MemberState
        {
            public MemberState(AdventurerSnapshot adventurer)
            {
                Class = adventurer.Class;
                FormationPosition = adventurer.FormationPosition;
                MaxHealth = adventurer.MaxHealth;
                CurrentHealth = MaxHealth;
            }

            public AdventurerClass Class { get; }

            public PartyFormationPosition FormationPosition
            {
                get;
                private set;
            }

            public int CurrentHealth { get; private set; }

            public int MaxHealth { get; private set; }

            public bool IsAlive => CurrentHealth > 0;

            public int TakeDamage(int damage)
            {
                int applied = Math.Min(CurrentHealth, damage);
                CurrentHealth -= applied;
                return applied;
            }

            public void Synchronize(AdventurerSnapshot adventurer)
            {
                FormationPosition = adventurer.FormationPosition;
                if (adventurer.MaxHealth == MaxHealth)
                {
                    return;
                }

                if (CurrentHealth > 0)
                {
                    double healthRatio =
                        MaxHealth <= 0
                            ? 1d
                            : (double)CurrentHealth / MaxHealth;
                    CurrentHealth = Math.Max(
                        1,
                        Math.Min(
                            adventurer.MaxHealth,
                            (int)Math.Round(
                                adventurer.MaxHealth * healthRatio)));
                }

                MaxHealth = adventurer.MaxHealth;
            }

            public void RestoreFullHealth()
            {
                CurrentHealth = MaxHealth;
            }

            public AdventurerBattleSnapshot ToSnapshot()
            {
                return new AdventurerBattleSnapshot(
                    Class,
                    FormationPosition,
                    CurrentHealth,
                    MaxHealth);
            }
        }
    }
}
