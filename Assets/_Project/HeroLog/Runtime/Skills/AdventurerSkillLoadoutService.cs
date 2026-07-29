using System;
using System.Collections.Generic;
using HeroLog.Party;
using UnityEngine;

namespace HeroLog.Skills
{
    [Serializable]
    public sealed class SkillLevelSaveRecord
    {
        public string skillId = string.Empty;
        public int level = 1;
    }

    [Serializable]
    public sealed class AdventurerSkillLoadoutSaveRecord
    {
        public string heroId = string.Empty;
        public string equippedSkillId = string.Empty;
        public string[] unlockedSkillIds = Array.Empty<string>();
        public SkillLevelSaveRecord[] skillLevels =
            Array.Empty<SkillLevelSaveRecord>();
    }

    [Serializable]
    public sealed class AdventurerSkillLoadoutSaveData
    {
        public AdventurerSkillLoadoutSaveRecord[] adventurerSkillLoadouts =
            Array.Empty<AdventurerSkillLoadoutSaveRecord>();
    }

    public enum SkillEquipStatus
    {
        Success,
        ContextBlocked,
        UnknownHero,
        HeroLocked,
        UnknownSkill,
        WrongHero,
        SkillLocked,
        AlreadyEquipped
    }

    public enum SkillSlotVisualState
    {
        Ready,
        Cooldown,
        Incapacitated,
        Locked
    }

    public readonly struct SkillEquipResult
    {
        public SkillEquipResult(
            SkillEquipStatus status,
            string previousSkillId,
            string equippedSkillId)
        {
            Status = status;
            PreviousSkillId = previousSkillId;
            EquippedSkillId = equippedSkillId;
        }

        public SkillEquipStatus Status { get; }
        public string PreviousSkillId { get; }
        public string EquippedSkillId { get; }
        public bool Succeeded => Status == SkillEquipStatus.Success;
    }

    public readonly struct AdventurerSkillSnapshot
    {
        public AdventurerSkillSnapshot(
            AdventurerSkillDefinition definition,
            int level,
            bool isUnlocked,
            bool isEquipped)
        {
            Definition = definition;
            Level = level;
            IsUnlocked = isUnlocked;
            IsEquipped = isEquipped;
        }

        public AdventurerSkillDefinition Definition { get; }
        public int Level { get; }
        public bool IsUnlocked { get; }
        public bool IsEquipped { get; }
    }

    public readonly struct SkillRuntimeSnapshot
    {
        public SkillRuntimeSnapshot(
            float cooldownRemaining,
            float activeDurationRemaining)
        {
            CooldownRemaining = cooldownRemaining;
            ActiveDurationRemaining = activeDurationRemaining;
        }

        public float CooldownRemaining { get; }
        public float ActiveDurationRemaining { get; }
        public bool IsReady => CooldownRemaining <= 0f;
        public bool IsActive => ActiveDurationRemaining > 0f;
    }

    public readonly struct SkillBarSlotSnapshot
    {
        public SkillBarSlotSnapshot(
            int partySlot,
            AdventurerClass adventurerClass,
            bool isJoined,
            AdventurerSkillDefinition skill,
            int skillLevel,
            SkillSlotVisualState state,
            float cooldownRemaining)
        {
            PartySlot = partySlot;
            AdventurerClass = adventurerClass;
            IsJoined = isJoined;
            Skill = skill;
            SkillLevel = skillLevel;
            State = state;
            CooldownRemaining = cooldownRemaining;
        }

        public int PartySlot { get; }
        public AdventurerClass AdventurerClass { get; }
        public bool IsJoined { get; }
        public AdventurerSkillDefinition Skill { get; }
        public int SkillLevel { get; }
        public SkillSlotVisualState State { get; }
        public float CooldownRemaining { get; }
    }

    public readonly struct SkillActivation
    {
        public SkillActivation(
            AdventurerClass adventurerClass,
            AdventurerSkillDefinition skill)
        {
            AdventurerClass = adventurerClass;
            Skill = skill;
        }

        public AdventurerClass AdventurerClass { get; }
        public AdventurerSkillDefinition Skill { get; }
    }

    public sealed class AdventurerSkillLoadoutService
    {
        private static readonly AdventurerClass[] SkillBarPriority =
        {
            AdventurerClass.Warrior,
            AdventurerClass.Archer,
            AdventurerClass.Mage,
            AdventurerClass.Rogue
        };

        private readonly AdventurerSkillConfig config;
        private readonly Dictionary<
            AdventurerClass,
            HeroSkillState> heroStates =
            new Dictionary<AdventurerClass, HeroSkillState>();
        private readonly Dictionary<string, RuntimeState>
            runtimeStates =
                new Dictionary<string, RuntimeState>(
                    StringComparer.Ordinal);

        public AdventurerSkillLoadoutService(
            AdventurerSkillConfig config)
        {
            this.config = config ??
                throw new ArgumentNullException(nameof(config));
            for (int index = 0; index < SkillBarPriority.Length; index++)
            {
                AdventurerClass adventurerClass =
                    SkillBarPriority[index];
                heroStates[adventurerClass] =
                    new HeroSkillState(adventurerClass);
            }

            for (int index = 0; index < config.skills.Length; index++)
            {
                runtimeStates[config.skills[index].skillId] =
                    new RuntimeState();
            }
        }

        public AdventurerSkillConfig Config => config;

        public void Restore(
            AdventurerSkillLoadoutSaveData saveData,
            AdventurerParty party)
        {
            foreach (HeroSkillState state in heroStates.Values)
            {
                state.Clear();
            }

            AdventurerSkillLoadoutSaveRecord[] records =
                saveData?.adventurerSkillLoadouts;
            if (records != null)
            {
                for (int index = 0; index < records.Length; index++)
                {
                    RestoreRecord(records[index]);
                }
            }

            SynchronizeUnlocks(party);
            ResetRuntime();
        }

        public AdventurerSkillLoadoutSaveData Capture()
        {
            AdventurerSkillLoadoutSaveRecord[] records =
                new AdventurerSkillLoadoutSaveRecord[
                    SkillBarPriority.Length];
            for (int index = 0; index < SkillBarPriority.Length; index++)
            {
                HeroSkillState state =
                    heroStates[SkillBarPriority[index]];
                string[] unlocked =
                    new List<string>(state.Unlocked).ToArray();
                Array.Sort(unlocked, StringComparer.Ordinal);
                AdventurerSkillDefinition[] definitions =
                    config.GetSkills(state.AdventurerClass);
                SkillLevelSaveRecord[] levels =
                    new SkillLevelSaveRecord[definitions.Length];
                for (int skillIndex = 0;
                     skillIndex < definitions.Length;
                     skillIndex++)
                {
                    AdventurerSkillDefinition definition =
                        definitions[skillIndex];
                    levels[skillIndex] = new SkillLevelSaveRecord
                    {
                        skillId = definition.skillId,
                        level = definition.level
                    };
                }

                records[index] =
                    new AdventurerSkillLoadoutSaveRecord
                    {
                        heroId = state.AdventurerClass.ToString(),
                        equippedSkillId =
                            state.EquippedSkillId,
                        unlockedSkillIds = unlocked,
                        skillLevels = levels
                    };
            }

            return new AdventurerSkillLoadoutSaveData
            {
                adventurerSkillLoadouts = records
            };
        }

        public void SynchronizeUnlocks(AdventurerParty party)
        {
            if (party == null)
            {
                throw new ArgumentNullException(nameof(party));
            }

            for (int classIndex = 0;
                 classIndex < SkillBarPriority.Length;
                 classIndex++)
            {
                AdventurerClass adventurerClass =
                    SkillBarPriority[classIndex];
                HeroSkillState state = heroStates[adventurerClass];
                AdventurerSnapshot hero =
                    party.GetSnapshot(adventurerClass);
                AdventurerSkillDefinition[] skills =
                    config.GetSkills(adventurerClass);
                if (!hero.IsUnlocked || skills.Length == 0)
                {
                    state.EquippedSkillId = string.Empty;
                    continue;
                }

                for (int index = 0; index < skills.Length; index++)
                {
                    AdventurerSkillDefinition skill = skills[index];
                    if (hero.Level >= skill.unlockHeroLevel)
                    {
                        state.Unlocked.Add(skill.skillId);
                    }
                }

                AdventurerSkillDefinition defaultSkill =
                    config.GetDefaultSkill(adventurerClass);
                if (defaultSkill != null)
                {
                    state.Unlocked.Add(defaultSkill.skillId);
                }

                if (!IsValidEquippedSkill(state))
                {
                    state.EquippedSkillId =
                        defaultSkill?.skillId ?? string.Empty;
                }
            }
        }

        public AdventurerSkillSnapshot[] GetSkills(
            AdventurerClass adventurerClass,
            AdventurerParty party)
        {
            SynchronizeUnlocks(party);
            AdventurerSkillDefinition[] definitions =
                config.GetSkills(adventurerClass);
            HeroSkillState state = heroStates[adventurerClass];
            AdventurerSkillSnapshot[] result =
                new AdventurerSkillSnapshot[definitions.Length];
            for (int index = 0; index < definitions.Length; index++)
            {
                AdventurerSkillDefinition definition =
                    definitions[index];
                result[index] = new AdventurerSkillSnapshot(
                    definition,
                    definition.level,
                    state.Unlocked.Contains(definition.skillId),
                    string.Equals(
                        state.EquippedSkillId,
                        definition.skillId,
                        StringComparison.Ordinal));
            }

            return result;
        }

        public AdventurerSkillDefinition GetEquippedSkill(
            AdventurerClass adventurerClass)
        {
            if (!heroStates.TryGetValue(
                adventurerClass,
                out HeroSkillState state) ||
                string.IsNullOrEmpty(state.EquippedSkillId) ||
                !config.TryGetSkill(
                    state.EquippedSkillId,
                    out AdventurerSkillDefinition skill))
            {
                return null;
            }

            return skill;
        }

        public SkillEquipResult TryEquip(
            AdventurerClass adventurerClass,
            string skillId,
            SkillBattleContext context,
            AdventurerParty party)
        {
            if (context != SkillBattleContext.MainWave)
            {
                return EquipFailure(
                    SkillEquipStatus.ContextBlocked);
            }

            if (!heroStates.TryGetValue(
                adventurerClass,
                out HeroSkillState state))
            {
                return EquipFailure(
                    SkillEquipStatus.UnknownHero);
            }

            SynchronizeUnlocks(party);
            if (!party.IsUnlocked(adventurerClass))
            {
                return EquipFailure(
                    SkillEquipStatus.HeroLocked);
            }

            if (!config.TryGetSkill(
                skillId,
                out AdventurerSkillDefinition skill))
            {
                return EquipFailure(
                    SkillEquipStatus.UnknownSkill);
            }

            if (skill.HeroClass != adventurerClass)
            {
                return EquipFailure(
                    SkillEquipStatus.WrongHero);
            }

            if (!state.Unlocked.Contains(skillId))
            {
                return EquipFailure(
                    SkillEquipStatus.SkillLocked);
            }

            if (string.Equals(
                state.EquippedSkillId,
                skillId,
                StringComparison.Ordinal))
            {
                return new SkillEquipResult(
                    SkillEquipStatus.AlreadyEquipped,
                    state.EquippedSkillId,
                    state.EquippedSkillId);
            }

            string previous = state.EquippedSkillId;
            state.EquippedSkillId = skillId;
            RuntimeState runtime = runtimeStates[skillId];
            runtime.CooldownRemaining = skill.cooldownSeconds;
            runtime.ActiveDurationRemaining = 0f;
            return new SkillEquipResult(
                SkillEquipStatus.Success,
                previous,
                skillId);
        }

        public SkillBarSlotSnapshot[] GetSkillBar(
            AdventurerParty party,
            Func<AdventurerClass, bool> isAlive)
        {
            SynchronizeUnlocks(party);
            AdventurerClass[] order = GetSkillBarOrder(party);
            SkillBarSlotSnapshot[] result =
                new SkillBarSlotSnapshot[order.Length];
            for (int index = 0; index < order.Length; index++)
            {
                AdventurerClass adventurerClass = order[index];
                bool joined = party.GetSnapshot(
                    adventurerClass).IsDeployed;
                AdventurerSkillDefinition skill = joined
                    ? GetEquippedSkill(adventurerClass)
                    : null;
                RuntimeState runtime = skill == null
                    ? null
                    : runtimeStates[skill.skillId];
                SkillSlotVisualState visualState =
                    !joined || skill == null
                        ? SkillSlotVisualState.Locked
                        : isAlive != null &&
                          !isAlive(adventurerClass)
                            ? SkillSlotVisualState.Incapacitated
                            : runtime.CooldownRemaining > 0f
                                ? SkillSlotVisualState.Cooldown
                                : SkillSlotVisualState.Ready;
                result[index] = new SkillBarSlotSnapshot(
                    index + 1,
                    adventurerClass,
                    joined,
                    skill,
                    skill?.level ?? 0,
                    visualState,
                    runtime?.CooldownRemaining ?? 0f);
            }

            return result;
        }

        public AdventurerClass[] GetSkillBarOrder(
            AdventurerParty party)
        {
            List<AdventurerClass> result =
                new List<AdventurerClass>(
                    SkillBarPriority.Length);
            for (int index = 0; index < SkillBarPriority.Length; index++)
            {
                AdventurerClass adventurerClass =
                    SkillBarPriority[index];
                if (party.GetSnapshot(adventurerClass).IsDeployed)
                {
                    result.Add(adventurerClass);
                }
            }

            for (int index = 0; index < SkillBarPriority.Length; index++)
            {
                if (!result.Contains(SkillBarPriority[index]))
                {
                    result.Add(SkillBarPriority[index]);
                }
            }

            return result.ToArray();
        }

        public SkillActivation[] Advance(
            float deltaTimeSeconds,
            SkillBattleContext context,
            AdventurerParty party,
            Func<AdventurerClass, bool> isAlive,
            Func<AdventurerClass, float> healthRatio,
            bool hasTarget)
        {
            if (deltaTimeSeconds < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(deltaTimeSeconds));
            }

            SynchronizeUnlocks(party);
            foreach (RuntimeState runtime in runtimeStates.Values)
            {
                runtime.CooldownRemaining = Mathf.Max(
                    0f,
                    runtime.CooldownRemaining - deltaTimeSeconds);
                runtime.ActiveDurationRemaining = Mathf.Max(
                    0f,
                    runtime.ActiveDurationRemaining -
                    deltaTimeSeconds);
            }

            if (!hasTarget)
            {
                return Array.Empty<SkillActivation>();
            }

            List<SkillActivation> activations =
                new List<SkillActivation>();
            AdventurerClass[] deployed =
                party.GetDeployedClasses();
            for (int index = 0; index < deployed.Length; index++)
            {
                AdventurerClass adventurerClass = deployed[index];
                if (isAlive != null && !isAlive(adventurerClass))
                {
                    continue;
                }

                AdventurerSkillDefinition skill =
                    GetEquippedSkill(adventurerClass);
                if (skill == null)
                {
                    continue;
                }

                RuntimeState runtime = runtimeStates[skill.skillId];
                if (runtime.CooldownRemaining > 0f ||
                    !CanActivate(
                        skill,
                        context,
                        adventurerClass,
                        healthRatio))
                {
                    continue;
                }

                runtime.CooldownRemaining = skill.cooldownSeconds;
                runtime.ActiveDurationRemaining =
                    skill.effectDurationSeconds;
                activations.Add(
                    new SkillActivation(
                        adventurerClass,
                        skill));
            }

            return activations.ToArray();
        }

        public SkillRuntimeSnapshot GetRuntime(string skillId)
        {
            if (!runtimeStates.TryGetValue(
                skillId,
                out RuntimeState state))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(skillId));
            }

            return new SkillRuntimeSnapshot(
                state.CooldownRemaining,
                state.ActiveDurationRemaining);
        }

        public float GetIncomingDamageMultiplier(
            AdventurerClass target)
        {
            float multiplier = 1f;
            AdventurerSkillDefinition guard =
                GetActiveSkill(
                    AdventurerClass.Warrior,
                    AdventurerSkillEffectType.SelfDamageReduction);
            if (target == AdventurerClass.Warrior && guard != null)
            {
                multiplier *= 1f - guard.damageReduction;
            }

            AdventurerSkillDefinition protection =
                GetActiveSkill(
                    AdventurerClass.Warrior,
                    AdventurerSkillEffectType.PartyProtection);
            if (protection != null)
            {
                multiplier *= 1f - protection.damageReduction;
            }

            return Mathf.Clamp01(multiplier);
        }

        public AdventurerClass? GetForcedTarget()
        {
            return GetActiveSkill(
                AdventurerClass.Warrior,
                AdventurerSkillEffectType.PartyProtection) != null
                    ? AdventurerClass.Warrior
                    : null;
        }

        public float GetEnemyAttackTimeMultiplier()
        {
            AdventurerSkillDefinition slow =
                GetActiveSkill(
                    AdventurerClass.Archer,
                    AdventurerSkillEffectType.EnemySlow);
            return slow == null
                ? 1f
                : 1f - slow.attackSpeedReduction;
        }

        public float GetOutgoingDamageMultiplier(
            AdventurerClass adventurerClass,
            SkillBattleContext context)
        {
            if (context != SkillBattleContext.Boss)
            {
                return 1f;
            }

            AdventurerSkillDefinition buff =
                GetActiveSkill(
                    adventurerClass,
                    AdventurerSkillEffectType.SingleTargetBuff);
            return buff == null
                ? 1f
                : 1f + buff.singleTargetDamageBonus;
        }

        public void ResetRuntime()
        {
            foreach (RuntimeState state in runtimeStates.Values)
            {
                state.CooldownRemaining = 0f;
                state.ActiveDurationRemaining = 0f;
            }
        }

        private void RestoreRecord(
            AdventurerSkillLoadoutSaveRecord record)
        {
            if (record == null ||
                !Enum.TryParse(
                    record.heroId,
                    ignoreCase: false,
                    out AdventurerClass adventurerClass) ||
                !heroStates.TryGetValue(
                    adventurerClass,
                    out HeroSkillState state))
            {
                return;
            }

            state.EquippedSkillId =
                record.equippedSkillId ?? string.Empty;
            if (record.unlockedSkillIds != null)
            {
                for (int index = 0;
                     index < record.unlockedSkillIds.Length;
                     index++)
                {
                    string skillId =
                        record.unlockedSkillIds[index];
                    if (config.TryGetSkill(
                        skillId,
                        out AdventurerSkillDefinition skill) &&
                        skill.HeroClass == adventurerClass)
                    {
                        state.Unlocked.Add(skillId);
                    }
                }
            }
        }

        private bool IsValidEquippedSkill(HeroSkillState state)
        {
            return !string.IsNullOrEmpty(
                    state.EquippedSkillId) &&
                state.Unlocked.Contains(
                    state.EquippedSkillId) &&
                config.TryGetSkill(
                    state.EquippedSkillId,
                    out AdventurerSkillDefinition skill) &&
                skill.HeroClass == state.AdventurerClass;
        }

        private bool CanActivate(
            AdventurerSkillDefinition skill,
            SkillBattleContext context,
            AdventurerClass adventurerClass,
            Func<AdventurerClass, float> healthRatio)
        {
            if (skill.EffectType ==
                AdventurerSkillEffectType.SingleTargetBuff &&
                context != SkillBattleContext.Boss)
            {
                return false;
            }

            if (skill.EffectType ==
                AdventurerSkillEffectType.SelfDamageReduction)
            {
                return healthRatio != null &&
                    healthRatio(adventurerClass) <= 0.60f;
            }

            return true;
        }

        private AdventurerSkillDefinition GetActiveSkill(
            AdventurerClass adventurerClass,
            AdventurerSkillEffectType effectType)
        {
            AdventurerSkillDefinition skill =
                GetEquippedSkill(adventurerClass);
            if (skill == null ||
                skill.EffectType != effectType ||
                !runtimeStates[skill.skillId].IsActive)
            {
                return null;
            }

            return skill;
        }

        private static SkillEquipResult EquipFailure(
            SkillEquipStatus status)
        {
            return new SkillEquipResult(
                status,
                string.Empty,
                string.Empty);
        }

        private sealed class HeroSkillState
        {
            public HeroSkillState(
                AdventurerClass adventurerClass)
            {
                AdventurerClass = adventurerClass;
            }

            public AdventurerClass AdventurerClass { get; }
            public string EquippedSkillId { get; set; } =
                string.Empty;
            public HashSet<string> Unlocked { get; } =
                new HashSet<string>(StringComparer.Ordinal);

            public void Clear()
            {
                EquippedSkillId = string.Empty;
                Unlocked.Clear();
            }
        }

        private sealed class RuntimeState
        {
            public float CooldownRemaining { get; set; }
            public float ActiveDurationRemaining { get; set; }
            public bool IsActive => ActiveDurationRemaining > 0f;
        }
    }
}
