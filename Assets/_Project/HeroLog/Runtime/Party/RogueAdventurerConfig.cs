using System;
using System.Collections.Generic;
using HeroLog.Skills;
using UnityEngine;

namespace HeroLog.Party
{
    [Serializable]
    public sealed class RogueUnlockConfig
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
    public sealed class RogueGrowthConfig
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
    public sealed class RogueBattleConfig
    {
        public string basicAttackType = string.Empty;
        public int basicAttackHitCount;
        public float basicAttackDamageMultiplierPerHit;
        public float partyAttackIntervalSeconds;
        public int targetPriorityAfterWarrior;
        public bool mainBattle;
        public bool bossBattle;
        public bool equipmentDungeon;
    }

    [Serializable]
    internal sealed class RogueEquipmentRecord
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
    public sealed class RogueAdventurerConfig
    {
        private const string ResourcePath =
            "Data/RogueAdventurer_v001";
        private const int ExpectedSkillCount = 3;
        private const int ExpectedEquipmentCount = 9;

        public string version = string.Empty;
        public int saveSchema;
        public RogueUnlockConfig unlock = new RogueUnlockConfig();
        public RogueGrowthConfig growth = new RogueGrowthConfig();
        public RogueBattleConfig battle = new RogueBattleConfig();
        public AdventurerSkillDefinition[] skills =
            Array.Empty<AdventurerSkillDefinition>();
        [SerializeField]
        private RogueEquipmentRecord[] equipment =
            Array.Empty<RogueEquipmentRecord>();

        public static RogueAdventurerConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                throw new MissingReferenceException(
                    $"도적 설정을 찾을 수 없습니다: {ResourcePath}");
            }

            RogueAdventurerConfig config =
                JsonUtility.FromJson<RogueAdventurerConfig>(asset.text);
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
                60 * (currentLevel - 1));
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
                    "도적 v001 기본 구성이 올바르지 않습니다.");
            }

            if (unlock.requiredHighestStage != 40 ||
                !string.Equals(
                    unlock.requiredOwnedClass,
                    AdventurerClass.Mage.ToString(),
                    StringComparison.Ordinal) ||
                unlock.goldCost != 30000 ||
                !unlock.autoDeploy ||
                unlock.partySlot != 4 ||
                !string.Equals(
                    unlock.formationPosition,
                    PartyFormationPosition.Front.ToString(),
                    StringComparison.Ordinal) ||
                !string.Equals(
                    unlock.defaultSkillId,
                    "rogue_shadow_assault",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "도적 합류 정책이 v001과 일치하지 않습니다.");
            }

            if (growth.maximumLevel != AdventurerParty.MaximumLevel ||
                growth.baseCombatPower != 3200 ||
                growth.combatPowerPerLevel != 400 ||
                growth.baseAttackDamage != 18 ||
                growth.attackDamagePerLevel != 4 ||
                growth.baseMaxHealth != 85 ||
                growth.maxHealthPerLevel != 11 ||
                !Approximately(growth.baseCriticalChance, 0.12f) ||
                !Approximately(growth.criticalChancePerLevel, 0.006f) ||
                growth.baseLevelUpGoldCost != 120 ||
                GetLevelUpGoldCost(2) != 180)
            {
                throw new InvalidOperationException(
                    "도적 성장 정책이 v001과 일치하지 않습니다.");
            }

            if (!string.Equals(
                    battle.basicAttackType,
                    "TwinDaggersTwoHit",
                    StringComparison.Ordinal) ||
                battle.basicAttackHitCount != 2 ||
                !Approximately(
                    battle.basicAttackDamageMultiplierPerHit,
                    0.5f) ||
                !Approximately(
                    battle.partyAttackIntervalSeconds,
                    0.55f) ||
                battle.targetPriorityAfterWarrior != 1 ||
                !battle.mainBattle ||
                !battle.bossBattle ||
                !battle.equipmentDungeon)
            {
                throw new InvalidOperationException(
                    "도적 전투 정책이 v001과 일치하지 않습니다.");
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
                    skill.HeroClass != AdventurerClass.Rogue ||
                    string.IsNullOrWhiteSpace(skill.skillId) ||
                    string.IsNullOrWhiteSpace(skill.iconResourceId) ||
                    !ids.Add(skill.skillId))
                {
                    throw new InvalidOperationException(
                        "도적 스킬 구성이 올바르지 않습니다.");
                }
            }

            if (!ids.Contains("rogue_shadow_assault") ||
                !ids.Contains("rogue_smoke_step") ||
                !ids.Contains("rogue_weakness_mark"))
            {
                throw new InvalidOperationException(
                    "도적 필수 스킬이 누락되었습니다.");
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
                RogueEquipmentRecord item = equipment[index];
                if (item == null ||
                    string.IsNullOrWhiteSpace(item.id) ||
                    string.IsNullOrWhiteSpace(item.koreanName) ||
                    !string.Equals(
                        item.requiredClass,
                        AdventurerClass.Rogue.ToString(),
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
                        "도적 장비 구성이 올바르지 않습니다.");
                }
            }

            if (slots.Count != AdventurerEquipment.Slots.Count)
            {
                throw new InvalidOperationException(
                    "도적 장비 9슬롯이 완전하지 않습니다.");
            }
        }

        private static bool Approximately(float left, float right)
        {
            return Math.Abs(left - right) < 0.0001f;
        }
    }
}
