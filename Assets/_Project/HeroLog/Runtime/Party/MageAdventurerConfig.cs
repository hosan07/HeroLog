using System;
using System.Collections.Generic;
using HeroLog.Skills;
using UnityEngine;

namespace HeroLog.Party
{
    [Serializable]
    public sealed class MageUnlockConfig
    {
        public int requiredHighestStage;
        public string requiredOwnedClass = string.Empty;
        public int goldCost;
        public bool autoDeploy;
        public string formationPosition = string.Empty;
        public int partySlot;
        public string defaultSkillId = string.Empty;
    }

    [Serializable]
    public sealed class MageGrowthConfig
    {
        public int maximumLevel;
        public int baseCombatPower;
        public int combatPowerPerLevel;
        public int baseAttackDamage;
        public int attackDamagePerLevel;
        public int baseMaxHealth;
        public int maxHealthPerLevel;
        public float baseCriticalChance;
        public float criticalChancePerLevel;
        public int baseLevelUpGoldCost;
        public string levelUpGoldCostFormula = string.Empty;
    }

    [Serializable]
    public sealed class MageBattleConfig
    {
        public string basicAttackType = string.Empty;
        public float basicAttackDamageMultiplier;
        public float partyAttackIntervalSeconds;
        public int targetPriorityAfterWarrior;
        public bool mainBattle;
        public bool bossBattle;
        public bool equipmentDungeon;
    }

    [Serializable]
    internal sealed class MageEquipmentRecord
    {
        public string id = string.Empty;
        public string koreanName = string.Empty;
        public string displayName = string.Empty;
        public string requiredClass = string.Empty;
        public string slot = string.Empty;
        public string rarity = string.Empty;
        public int attackDamage;
        public int maxHealth;
        public float criticalChance;
        public int combatPower;
        public string dropStage = string.Empty;
        public float dropChance;
        public int dismantleReward;
        public int enhancementCost;
        public float promotionChance;
        public float failurePity;

        public EquipmentBalanceRecord ToEquipmentRecord()
        {
            return new EquipmentBalanceRecord
            {
                id = id,
                displayName = koreanName,
                requiredClass = requiredClass,
                slot = slot,
                rarity = rarity,
                attackDamage = attackDamage,
                maxHealth = maxHealth,
                criticalChance = criticalChance,
                combatPower = combatPower,
                dropStage = dropStage,
                dropChance = dropChance,
                dismantleReward = dismantleReward,
                enhancementCost = enhancementCost,
                promotionChance = promotionChance,
                failurePity = failurePity
            };
        }
    }

    [Serializable]
    public sealed class MageAdventurerConfig
    {
        private const string ResourcePath =
            "Data/MageAdventurer_v001";
        private const int ExpectedSkillCount = 3;
        private const int ExpectedEquipmentCount = 9;

        public string version = string.Empty;
        public int saveSchema;
        public MageUnlockConfig unlock = new MageUnlockConfig();
        public MageGrowthConfig growth = new MageGrowthConfig();
        public MageBattleConfig battle = new MageBattleConfig();
        public AdventurerSkillDefinition[] skills =
            Array.Empty<AdventurerSkillDefinition>();
        [SerializeField]
        private MageEquipmentRecord[] equipment =
            Array.Empty<MageEquipmentRecord>();

        public static MageAdventurerConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                throw new MissingReferenceException(
                    $"마법사 설정을 찾을 수 없습니다: {ResourcePath}");
            }

            MageAdventurerConfig config =
                JsonUtility.FromJson<MageAdventurerConfig>(asset.text);
            config?.Validate();
            return config;
        }

        internal EquipmentBalanceRecord[] GetEquipmentRecords()
        {
            EquipmentBalanceRecord[] records =
                new EquipmentBalanceRecord[equipment.Length];
            for (int index = 0; index < equipment.Length; index++)
            {
                records[index] = equipment[index].ToEquipmentRecord();
            }

            return records;
        }

        public int GetLevelUpGoldCost(int currentLevel)
        {
            if (currentLevel < 1 ||
                currentLevel >= growth.maximumLevel)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(currentLevel));
            }

            return checked(
                growth.baseLevelUpGoldCost +
                45 * (currentLevel - 1));
        }

        public void Validate()
        {
            if (!string.Equals(
                    version,
                    "v001",
                    StringComparison.Ordinal) ||
                saveSchema != 6 ||
                unlock == null ||
                growth == null ||
                battle == null ||
                skills == null ||
                skills.Length != ExpectedSkillCount ||
                equipment == null ||
                equipment.Length != ExpectedEquipmentCount)
            {
                throw new InvalidOperationException(
                    "마법사 v001 기본 구성이 올바르지 않습니다.");
            }

            if (unlock.requiredHighestStage != 20 ||
                !string.Equals(
                    unlock.requiredOwnedClass,
                    AdventurerClass.Warrior.ToString(),
                    StringComparison.Ordinal) ||
                unlock.goldCost != 10000 ||
                !unlock.autoDeploy ||
                unlock.partySlot != 3 ||
                !string.Equals(
                    unlock.formationPosition,
                    PartyFormationPosition.Back.ToString(),
                    StringComparison.Ordinal) ||
                !string.Equals(
                    unlock.defaultSkillId,
                    "mage_starlight_burst",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "마법사 합류 정책이 v001과 일치하지 않습니다.");
            }

            if (growth.maximumLevel != AdventurerParty.MaximumLevel ||
                growth.baseCombatPower != 2200 ||
                growth.combatPowerPerLevel != 300 ||
                growth.baseAttackDamage != 14 ||
                growth.attackDamagePerLevel != 3 ||
                growth.baseMaxHealth != 80 ||
                growth.maxHealthPerLevel != 10 ||
                !Approximately(growth.baseCriticalChance, 0.05f) ||
                !Approximately(growth.criticalChancePerLevel, 0.004f) ||
                growth.baseLevelUpGoldCost != 90 ||
                GetLevelUpGoldCost(2) != 135)
            {
                throw new InvalidOperationException(
                    "마법사 성장 정책이 v001과 일치하지 않습니다.");
            }

            if (!string.Equals(
                    battle.basicAttackType,
                    "RangedMagicProjectile",
                    StringComparison.Ordinal) ||
                !Approximately(
                    battle.basicAttackDamageMultiplier,
                    1f) ||
                !Approximately(
                    battle.partyAttackIntervalSeconds,
                    0.55f) ||
                battle.targetPriorityAfterWarrior != 2 ||
                !battle.mainBattle ||
                !battle.bossBattle ||
                !battle.equipmentDungeon)
            {
                throw new InvalidOperationException(
                    "마법사 전투 정책이 v001과 일치하지 않습니다.");
            }

            ValidateSkills();
            ValidateEquipment();
        }

        private void ValidateSkills()
        {
            HashSet<string> ids =
                new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0; index < skills.Length; index++)
            {
                AdventurerSkillDefinition skill = skills[index];
                if (skill == null ||
                    skill.HeroClass != AdventurerClass.Mage ||
                    string.IsNullOrWhiteSpace(skill.skillId) ||
                    string.IsNullOrWhiteSpace(skill.iconResourceId) ||
                    !ids.Add(skill.skillId))
                {
                    throw new InvalidOperationException(
                        "마법사 스킬 구성이 올바르지 않습니다.");
                }
            }

            if (!ids.Contains("mage_starlight_burst") ||
                !ids.Contains("mage_comet_focus") ||
                !ids.Contains("mage_frost_veil"))
            {
                throw new InvalidOperationException(
                    "마법사 필수 스킬이 누락되었습니다.");
            }
        }

        private void ValidateEquipment()
        {
            HashSet<string> ids =
                new HashSet<string>(StringComparer.Ordinal);
            HashSet<string> slots =
                new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0; index < equipment.Length; index++)
            {
                MageEquipmentRecord item = equipment[index];
                if (item == null ||
                    string.IsNullOrWhiteSpace(item.id) ||
                    string.IsNullOrWhiteSpace(item.koreanName) ||
                    !string.Equals(
                        item.requiredClass,
                        AdventurerClass.Mage.ToString(),
                        StringComparison.Ordinal) ||
                    !Enum.TryParse(
                        item.slot,
                        ignoreCase: false,
                        out EquipmentSlot _) ||
                    !Enum.TryParse(
                        item.rarity,
                        ignoreCase: false,
                        out EquipmentRarity _) ||
                    !ids.Add(item.id) ||
                    !slots.Add(item.slot) ||
                    item.dropChance <= 0f ||
                    item.enhancementCost <= 0)
                {
                    throw new InvalidOperationException(
                        "마법사 장비 구성이 올바르지 않습니다.");
                }
            }

            if (slots.Count != AdventurerEquipment.Slots.Count)
            {
                throw new InvalidOperationException(
                    "마법사 장비 9슬롯이 완전하지 않습니다.");
            }
        }

        private static bool Approximately(float left, float right)
        {
            return Math.Abs(left - right) < 0.0001f;
        }
    }
}
