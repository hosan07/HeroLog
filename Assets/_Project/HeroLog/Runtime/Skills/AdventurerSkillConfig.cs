using System;
using System.Collections.Generic;
using HeroLog.Party;
using UnityEngine;

namespace HeroLog.Skills
{
    public enum AdventurerSkillEffectType
    {
        AreaDamage,
        SelfDamageReduction,
        PartyProtection,
        SingleTargetBuff,
        EnemySlow
    }

    public enum SkillBattleContext
    {
        MainWave,
        Boss,
        EquipmentDungeon
    }

    [Serializable]
    public sealed class AdventurerSkillDefinition
    {
        public string skillId = string.Empty;
        public string heroClass = string.Empty;
        public string koreanName = string.Empty;
        public int level = 1;
        public string role = string.Empty;
        public string effectDescription = string.Empty;
        public string targetDescription = string.Empty;
        public float cooldownSeconds;
        public int unlockHeroLevel = 1;
        public string effectType =
            AdventurerSkillEffectType.AreaDamage.ToString();
        public float damageMultiplier = 1f;
        public int maximumTargets = 1;
        public float effectDurationSeconds;
        public float damageReduction;
        public float attackSpeedReduction;
        public float singleTargetDamageBonus;
        public float criticalChanceBonus;
        public string iconResourceId = string.Empty;

        public AdventurerClass HeroClass =>
            ParseHeroClass(heroClass);

        public AdventurerSkillEffectType EffectType =>
            ParseEffectType(effectType);

        private static AdventurerClass ParseHeroClass(string value)
        {
            if (!Enum.TryParse(
                value,
                ignoreCase: false,
                out AdventurerClass parsed) ||
                !Enum.IsDefined(typeof(AdventurerClass), parsed))
            {
                throw new InvalidOperationException(
                    $"잘못된 스킬 모험가입니다: {value}");
            }

            return parsed;
        }

        private static AdventurerSkillEffectType ParseEffectType(
            string value)
        {
            if (!Enum.TryParse(
                value,
                ignoreCase: false,
                out AdventurerSkillEffectType parsed) ||
                !Enum.IsDefined(
                    typeof(AdventurerSkillEffectType),
                    parsed))
            {
                throw new InvalidOperationException(
                    $"잘못된 스킬 효과입니다: {value}");
            }

            return parsed;
        }
    }

    [Serializable]
    public sealed class AdventurerSkillConfig
    {
        private const string ResourcePath =
            "Data/AdventurerSkillLoadout_v001";

        public string version = "v001";
        public AdventurerSkillDefinition[] skills =
            Array.Empty<AdventurerSkillDefinition>();

        public static AdventurerSkillConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                throw new MissingReferenceException(
                    $"스킬 설정을 찾을 수 없습니다: {ResourcePath}");
            }

            AdventurerSkillConfig config =
                JsonUtility.FromJson<AdventurerSkillConfig>(
                    asset.text);
            if (config != null)
            {
                AdventurerSkillDefinition[] mageSkills =
                    MageAdventurerConfig.Load().skills;
                AdventurerSkillDefinition[] rogueSkills =
                    RogueAdventurerConfig.Load().skills;
                AdventurerSkillDefinition[] combined =
                    new AdventurerSkillDefinition[
                        config.skills.Length +
                        mageSkills.Length +
                        rogueSkills.Length];
                Array.Copy(
                    config.skills,
                    combined,
                    config.skills.Length);
                Array.Copy(
                    mageSkills,
                    0,
                    combined,
                    config.skills.Length,
                    mageSkills.Length);
                Array.Copy(
                    rogueSkills,
                    0,
                    combined,
                    config.skills.Length + mageSkills.Length,
                    rogueSkills.Length);
                config.skills = combined;
            }
            config?.Validate();
            return config;
        }

        public AdventurerSkillDefinition GetSkill(string skillId)
        {
            if (TryGetSkill(skillId, out AdventurerSkillDefinition skill))
            {
                return skill;
            }

            throw new ArgumentOutOfRangeException(
                nameof(skillId),
                $"알 수 없는 스킬 ID입니다: {skillId}");
        }

        public bool TryGetSkill(
            string skillId,
            out AdventurerSkillDefinition skill)
        {
            for (int index = 0; index < skills.Length; index++)
            {
                if (string.Equals(
                    skills[index].skillId,
                    skillId,
                    StringComparison.Ordinal))
                {
                    skill = skills[index];
                    return true;
                }
            }

            skill = null;
            return false;
        }

        public AdventurerSkillDefinition[] GetSkills(
            AdventurerClass adventurerClass)
        {
            List<AdventurerSkillDefinition> result =
                new List<AdventurerSkillDefinition>();
            for (int index = 0; index < skills.Length; index++)
            {
                if (skills[index].HeroClass == adventurerClass)
                {
                    result.Add(skills[index]);
                }
            }

            return result.ToArray();
        }

        public AdventurerSkillDefinition GetDefaultSkill(
            AdventurerClass adventurerClass)
        {
            AdventurerSkillDefinition[] candidates =
                GetSkills(adventurerClass);
            AdventurerSkillDefinition selected = null;
            for (int index = 0; index < candidates.Length; index++)
            {
                if (candidates[index].unlockHeroLevel == 1 &&
                    (selected == null ||
                     string.CompareOrdinal(
                         candidates[index].skillId,
                         selected.skillId) < 0))
                {
                    selected = candidates[index];
                }
            }

            return selected;
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(version) ||
                skills == null ||
                skills.Length != 12)
            {
                throw new InvalidOperationException(
                    "대표 전투 스킬 설정이 올바르지 않습니다.");
            }

            HashSet<string> ids =
                new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0; index < skills.Length; index++)
            {
                AdventurerSkillDefinition skill = skills[index];
                if (skill == null ||
                    string.IsNullOrWhiteSpace(skill.skillId) ||
                    string.IsNullOrWhiteSpace(skill.koreanName) ||
                    string.IsNullOrWhiteSpace(skill.role) ||
                    string.IsNullOrWhiteSpace(
                        skill.effectDescription) ||
                    string.IsNullOrWhiteSpace(
                        skill.targetDescription) ||
                    string.IsNullOrWhiteSpace(
                        skill.iconResourceId) ||
                    !ids.Add(skill.skillId) ||
                    skill.level < 1 ||
                    skill.cooldownSeconds <= 0f ||
                    skill.unlockHeroLevel < 1 ||
                    skill.damageMultiplier < 0f ||
                    skill.maximumTargets < 1 ||
                    skill.effectDurationSeconds < 0f ||
                    skill.damageReduction < 0f ||
                    skill.damageReduction > 1f ||
                    skill.attackSpeedReduction < 0f ||
                    skill.attackSpeedReduction > 1f)
                {
                    throw new InvalidOperationException(
                        "대표 전투 스킬 항목이 올바르지 않습니다.");
                }

                _ = skill.HeroClass;
                _ = skill.EffectType;
            }

            if (GetSkills(AdventurerClass.Warrior).Length != 3 ||
                GetSkills(AdventurerClass.Archer).Length != 3 ||
                GetSkills(AdventurerClass.Mage).Length != 3 ||
                GetSkills(AdventurerClass.Rogue).Length != 3 ||
                GetDefaultSkill(AdventurerClass.Warrior) == null ||
                GetDefaultSkill(AdventurerClass.Archer) == null ||
                GetDefaultSkill(AdventurerClass.Mage) == null ||
                GetDefaultSkill(AdventurerClass.Rogue) == null)
            {
                throw new InvalidOperationException(
                    "전사·궁수·마법사·도적 기본 스킬 구성이 올바르지 않습니다.");
            }
        }
    }
}
