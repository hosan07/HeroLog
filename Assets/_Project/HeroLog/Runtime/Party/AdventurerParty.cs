using System;
using System.Collections.Generic;

namespace HeroLog.Party
{
    public enum AdventurerClass
    {
        Archer,
        Warrior,
        Mage,
        Rogue
    }

    public enum AdventurerPurchaseStatus
    {
        Success,
        AlreadyOwned,
        InsufficientGold,
        StageRequirementNotMet,
        PreviousClassRequired,
        UnknownClass
    }

    public enum AdventurerGrowthStatus
    {
        Success,
        Locked,
        InsufficientGold,
        MaximumLevel,
        UnknownClass
    }

    public enum PartyFormationPosition
    {
        Front,
        Back
    }

    [Serializable]
    public sealed class AdventurerPartySaveData
    {
        public AdventurerProgressSaveRecord[] adventurers =
            Array.Empty<AdventurerProgressSaveRecord>();
    }

    [Serializable]
    public sealed class AdventurerProgressSaveRecord
    {
        public string adventurerClass;
        public int level = 1;
        public int experience;
        public int permanentGrowthCount;
        public int permanentAttack;
        public int permanentMaxHealth;
        public bool isUnlocked;
        public bool isDeployed;
        public string formationPosition =
            PartyFormationPosition.Back.ToString();
    }

    public readonly struct AdventurerSnapshot
    {
        public AdventurerSnapshot(
            AdventurerClass adventurerClass,
            int purchaseCost,
            int combatPower,
            int attackDamage,
            int level,
            int maxHealth,
            float criticalChance,
            int levelUpCost,
            int equipmentCombatPower,
            int equipmentAttackDamage,
            int equipmentMaxHealth,
            float equipmentCriticalChance,
            int equippedItemCount,
            bool isUnlocked,
            bool isDeployed,
            PartyFormationPosition formationPosition)
        {
            Class = adventurerClass;
            PurchaseCost = purchaseCost;
            CombatPower = combatPower;
            AttackDamage = attackDamage;
            Level = level;
            MaxHealth = maxHealth;
            CriticalChance = criticalChance;
            LevelUpCost = levelUpCost;
            EquipmentCombatPower = equipmentCombatPower;
            EquipmentAttackDamage = equipmentAttackDamage;
            EquipmentMaxHealth = equipmentMaxHealth;
            EquipmentCriticalChance = equipmentCriticalChance;
            EquippedItemCount = equippedItemCount;
            IsUnlocked = isUnlocked;
            IsDeployed = isDeployed;
            FormationPosition = formationPosition;
        }

        public AdventurerClass Class { get; }

        public int PurchaseCost { get; }

        public int CombatPower { get; }

        public int AttackDamage { get; }

        public int Level { get; }

        public int MaxHealth { get; }

        public float CriticalChance { get; }

        public int LevelUpCost { get; }

        public int EquipmentCombatPower { get; }

        public int EquipmentAttackDamage { get; }

        public int EquipmentMaxHealth { get; }

        public float EquipmentCriticalChance { get; }

        public int EquippedItemCount { get; }

        public bool IsUnlocked { get; }

        public bool IsDeployed { get; }

        public PartyFormationPosition FormationPosition { get; }
    }

    public readonly struct AdventurerPurchaseResult
    {
        public AdventurerPurchaseResult(
            AdventurerPurchaseStatus status,
            int spentGold,
            int remainingGold)
        {
            Status = status;
            SpentGold = spentGold;
            RemainingGold = remainingGold;
        }

        public AdventurerPurchaseStatus Status { get; }

        public int SpentGold { get; }

        public int RemainingGold { get; }

        public bool Succeeded => Status == AdventurerPurchaseStatus.Success;
    }

    public readonly struct AdventurerGrowthResult
    {
        public AdventurerGrowthResult(
            AdventurerGrowthStatus status,
            int spentGold,
            int remainingGold)
        {
            Status = status;
            SpentGold = spentGold;
            RemainingGold = remainingGold;
        }

        public AdventurerGrowthStatus Status { get; }

        public int SpentGold { get; }

        public int RemainingGold { get; }

        public bool Succeeded => Status == AdventurerGrowthStatus.Success;
    }

    public sealed class AdventurerParty
    {
        public const int MaximumPartySize = 4;
        public const int MaximumLevel = 99;

        private static readonly AdventurerClass[] UnlockOrder =
        {
            AdventurerClass.Archer,
            AdventurerClass.Warrior,
            AdventurerClass.Mage,
            AdventurerClass.Rogue
        };

        private readonly Dictionary<AdventurerClass, AdventurerState> states;
        private readonly AdventurerEquipment equipment;
        private int equippedPetCombatPower;
        private int equippedPetAttack;
        private int equippedPetMaxHealth;
        private float equippedPetCriticalChance;

        public AdventurerParty()
        {
            MageAdventurerConfig mageConfig =
                MageAdventurerConfig.Load();
            RogueAdventurerConfig rogueConfig =
                RogueAdventurerConfig.Load();
            equipment = new AdventurerEquipment();
            states = new Dictionary<AdventurerClass, AdventurerState>
            {
                {
                    AdventurerClass.Archer,
                    new AdventurerState(
                        AdventurerClass.Archer,
                        purchaseCost: 0,
                        baseCombatPower: 1100,
                        combatPowerPerLevel: 180,
                        baseAttackDamage: 11,
                        attackDamagePerLevel: 2,
                        baseMaxHealth: 90,
                        maxHealthPerLevel: 12,
                        baseCriticalChance: 0.08f,
                        criticalChancePerLevel: 0.005f,
                        baseLevelUpCost: 40,
                        levelUpCostPerLevel: 20,
                        isUnlocked: true)
                },
                {
                    AdventurerClass.Warrior,
                    new AdventurerState(
                        AdventurerClass.Warrior,
                        purchaseCost: 120,
                        baseCombatPower: 1500,
                        combatPowerPerLevel: 220,
                        baseAttackDamage: 9,
                        attackDamagePerLevel: 2,
                        baseMaxHealth: 150,
                        maxHealthPerLevel: 22,
                        baseCriticalChance: 0.03f,
                        criticalChancePerLevel: 0.0025f,
                        baseLevelUpCost: 60,
                        levelUpCostPerLevel: 30)
                },
                {
                    AdventurerClass.Mage,
                    new AdventurerState(
                        AdventurerClass.Mage,
                        purchaseCost: mageConfig.unlock.goldCost,
                        baseCombatPower:
                            mageConfig.growth.baseCombatPower,
                        combatPowerPerLevel:
                            mageConfig.growth.combatPowerPerLevel,
                        baseAttackDamage:
                            mageConfig.growth.baseAttackDamage,
                        attackDamagePerLevel:
                            mageConfig.growth.attackDamagePerLevel,
                        baseMaxHealth:
                            mageConfig.growth.baseMaxHealth,
                        maxHealthPerLevel:
                            mageConfig.growth.maxHealthPerLevel,
                        baseCriticalChance:
                            mageConfig.growth.baseCriticalChance,
                        criticalChancePerLevel:
                            mageConfig.growth.criticalChancePerLevel,
                        baseLevelUpCost:
                            mageConfig.growth.baseLevelUpGoldCost,
                        levelUpCostPerLevel: 45)
                },
                {
                    AdventurerClass.Rogue,
                    new AdventurerState(
                        AdventurerClass.Rogue,
                        purchaseCost: rogueConfig.unlock.goldCost,
                        baseCombatPower:
                            rogueConfig.growth.baseCombatPower,
                        combatPowerPerLevel:
                            rogueConfig.growth.combatPowerPerLevel,
                        baseAttackDamage:
                            rogueConfig.growth.baseAttackDamage,
                        attackDamagePerLevel:
                            rogueConfig.growth.attackDamagePerLevel,
                        baseMaxHealth:
                            rogueConfig.growth.baseMaxHealth,
                        maxHealthPerLevel:
                            rogueConfig.growth.maxHealthPerLevel,
                        baseCriticalChance:
                            rogueConfig.growth.baseCriticalChance,
                        criticalChancePerLevel:
                            rogueConfig.growth.criticalChancePerLevel,
                        baseLevelUpCost:
                            rogueConfig.growth.baseLevelUpGoldCost,
                        levelUpCostPerLevel: 60)
                }
            };
        }

        public int UnlockedCount
        {
            get
            {
                int count = 0;
                foreach (AdventurerState state in states.Values)
                {
                    if (state.IsUnlocked)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public int TotalCombatPower
        {
            get
            {
                int total = 0;
                foreach (AdventurerState state in states.Values)
                {
                    if (state.IsDeployed)
                    {
                        EquipmentBonuses bonuses =
                            equipment.GetBonuses(state.Class);
                        total += state.CombatPower + bonuses.CombatPower;
                    }
                }

                return total +
                    (GetDeployedCount() > 0
                        ? equippedPetCombatPower
                        : 0);
            }
        }

        public int TotalAttackDamage
        {
            get
            {
                int total = 0;
                foreach (AdventurerState state in states.Values)
                {
                    if (state.IsDeployed)
                    {
                        EquipmentBonuses bonuses =
                            equipment.GetBonuses(state.Class);
                        total += state.AttackDamage + bonuses.AttackDamage;
                    }
                }

                return total +
                    (GetDeployedCount() > 0
                        ? equippedPetAttack
                        : 0);
            }
        }

        public void SetEquippedPetBonuses(
            int combatPower,
            int attack,
            int maxHealth,
            float criticalChance)
        {
            equippedPetCombatPower = Math.Max(0, combatPower);
            equippedPetAttack = Math.Max(0, attack);
            equippedPetMaxHealth = Math.Max(0, maxHealth);
            equippedPetCriticalChance =
                Math.Max(0f, criticalChance);
        }

        public bool IsUnlocked(AdventurerClass adventurerClass)
        {
            return states.TryGetValue(
                adventurerClass,
                out AdventurerState state) &&
                state.IsUnlocked;
        }

        public int ForgeDust => equipment.ForgeDust;

        public void GrantForgeDust(int amount)
        {
            equipment.GrantForgeDust(amount);
        }

        public AdventurerClass[] GetUnlockedClasses()
        {
            List<AdventurerClass> result =
                new List<AdventurerClass>();
            foreach (AdventurerClass adventurerClass in UnlockOrder)
            {
                if (IsUnlocked(adventurerClass))
                {
                    result.Add(adventurerClass);
                }
            }

            return result.ToArray();
        }

        public AdventurerClass[] GetDeployedClasses()
        {
            List<AdventurerClass> result =
                new List<AdventurerClass>();
            foreach (AdventurerClass adventurerClass in UnlockOrder)
            {
                if (states[adventurerClass].IsDeployed)
                {
                    result.Add(adventurerClass);
                }
            }

            return result.ToArray();
        }

        public AdventurerSnapshot GetSnapshot(
            AdventurerClass adventurerClass)
        {
            if (!states.TryGetValue(
                adventurerClass,
                out AdventurerState state))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(adventurerClass));
            }

            int deployedCount = GetDeployedCount();
            int healthBonus = 0;
            float criticalBonus = 0f;
            if (state.IsDeployed && deployedCount > 0)
            {
                int priorityIndex =
                    GetPetDistributionPriority(adventurerClass);
                healthBonus =
                    equippedPetMaxHealth / deployedCount;
                if (priorityIndex <
                    equippedPetMaxHealth % deployedCount)
                {
                    healthBonus++;
                }

                criticalBonus =
                    equippedPetCriticalChance / deployedCount;
            }

            return state.ToSnapshot(
                equipment.GetBonuses(adventurerClass),
                healthBonus,
                criticalBonus);
        }

        public EquipmentItemSnapshot[] GetOwnedEquipment(
            AdventurerClass adventurerClass)
        {
            return equipment.GetOwnedItems(adventurerClass);
        }

        public EquipmentItemSnapshot[] GetEquipmentCatalog()
        {
            return equipment.GetCatalogItems();
        }

        public EquipmentGrantResult GrantEquipment(
            string itemId,
            EquipmentRarity rarity,
            EquipmentRarity? autoDismantleMaximum = null,
            bool protectFromDismantle = false)
        {
            return equipment.TryGrant(
                itemId,
                rarity,
                autoDismantleMaximum,
                protectFromDismantle);
        }

        public EquipmentInventorySaveData CaptureEquipmentState()
        {
            return equipment.CaptureState();
        }

        public AdventurerPartySaveData CapturePartyState()
        {
            List<AdventurerProgressSaveRecord> records =
                new List<AdventurerProgressSaveRecord>();
            foreach (AdventurerClass adventurerClass in UnlockOrder)
            {
                AdventurerState state = states[adventurerClass];
                records.Add(new AdventurerProgressSaveRecord
                {
                    adventurerClass = adventurerClass.ToString(),
                    level = state.Level,
                    experience = state.Experience,
                    permanentGrowthCount = state.PermanentGrowthCount,
                    permanentAttack = state.PermanentAttack,
                    permanentMaxHealth = state.PermanentMaxHealth,
                    isUnlocked = state.IsUnlocked,
                    isDeployed = state.IsDeployed,
                    formationPosition = state.FormationPosition.ToString()
                });
            }

            return new AdventurerPartySaveData
            {
                adventurers = records.ToArray()
            };
        }

        public void RestorePartyState(AdventurerPartySaveData saveData)
        {
            if (saveData?.adventurers == null)
            {
                return;
            }

            for (int index = 0;
                 index < saveData.adventurers.Length;
                 index++)
            {
                AdventurerProgressSaveRecord record =
                    saveData.adventurers[index];
                if (record == null ||
                    !Enum.TryParse(
                        record.adventurerClass,
                        ignoreCase: false,
                        out AdventurerClass adventurerClass) ||
                    !states.TryGetValue(
                        adventurerClass,
                        out AdventurerState state))
                {
                    continue;
                }

                PartyFormationPosition formation =
                    DefaultFormation(adventurerClass);
                if (Enum.TryParse(
                    record.formationPosition,
                    ignoreCase: false,
                    out PartyFormationPosition parsedFormation))
                {
                    formation = parsedFormation;
                }
                state.Restore(
                    Math.Max(1, Math.Min(MaximumLevel, record.level)),
                    Math.Max(0, record.experience),
                    Math.Max(0, record.permanentGrowthCount),
                    Math.Max(0, record.permanentAttack),
                    Math.Max(0, record.permanentMaxHealth),
                    record.isUnlocked,
                    record.isUnlocked && record.isDeployed,
                    formation);
            }
        }

        public void RestoreEquipmentState(
            EquipmentInventorySaveData saveData)
        {
            equipment.RestoreState(saveData);
        }

        public EquipmentItemSnapshot? GetEquippedItem(
            AdventurerClass adventurerClass,
            EquipmentSlot slot)
        {
            return equipment.GetEquippedItem(adventurerClass, slot);
        }

        public EquipmentEquipResult TryEquip(
            AdventurerClass adventurerClass,
            string itemId)
        {
            return equipment.TryEquip(
                adventurerClass,
                itemId,
                IsUnlocked(adventurerClass));
        }

        public EquipmentDismantleResult TryDismantleEquipment(
            AdventurerClass adventurerClass,
            string itemId)
        {
            return equipment.TryDismantle(
                adventurerClass,
                itemId,
                IsUnlocked(adventurerClass));
        }

        public EquipmentDismantleResult TryDismantleLowRarityEquipment(
            AdventurerClass adventurerClass)
        {
            return equipment.TryDismantleLowRarity(
                adventurerClass,
                IsUnlocked(adventurerClass));
        }

        public EquipmentForgeResult TryEnhanceEquipment(
            AdventurerClass adventurerClass,
            string itemId,
            int availableGold)
        {
            return equipment.TryEnhance(
                adventurerClass,
                itemId,
                IsUnlocked(adventurerClass),
                availableGold);
        }

        public EquipmentForgeResult TryPromoteEquipment(
            AdventurerClass adventurerClass,
            string itemId,
            int availableGold,
            float promotionRoll)
        {
            return equipment.TryPromote(
                adventurerClass,
                itemId,
                IsUnlocked(adventurerClass),
                availableGold,
                promotionRoll);
        }

        public AdventurerPurchaseResult TryPurchase(
            AdventurerClass adventurerClass,
            int availableGold)
        {
            if (availableGold < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(availableGold));
            }

            if (!states.TryGetValue(
                adventurerClass,
                out AdventurerState state))
            {
                return new AdventurerPurchaseResult(
                    AdventurerPurchaseStatus.UnknownClass,
                    0,
                    availableGold);
            }

            if (state.IsUnlocked)
            {
                return new AdventurerPurchaseResult(
                    AdventurerPurchaseStatus.AlreadyOwned,
                    0,
                    availableGold);
            }

            int unlockIndex = Array.IndexOf(UnlockOrder, adventurerClass);
            AdventurerClass previousClass = UnlockOrder[unlockIndex - 1];
            if (!IsUnlocked(previousClass))
            {
                return new AdventurerPurchaseResult(
                    AdventurerPurchaseStatus.PreviousClassRequired,
                    0,
                    availableGold);
            }

            if (availableGold < state.PurchaseCost)
            {
                return new AdventurerPurchaseResult(
                    AdventurerPurchaseStatus.InsufficientGold,
                    0,
                    availableGold);
            }

            state.UnlockAndDeploy();
            return new AdventurerPurchaseResult(
                AdventurerPurchaseStatus.Success,
                state.PurchaseCost,
                availableGold - state.PurchaseCost);
        }

        public AdventurerPurchaseResult TryRecruitMage(
            int highestClearedStage,
            int availableGold)
        {
            if (availableGold < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(availableGold));
            }

            AdventurerState mage = states[AdventurerClass.Mage];
            if (mage.IsUnlocked)
            {
                return new AdventurerPurchaseResult(
                    AdventurerPurchaseStatus.AlreadyOwned,
                    0,
                    availableGold);
            }

            MageAdventurerConfig config =
                MageAdventurerConfig.Load();
            if (highestClearedStage <
                config.unlock.requiredHighestStage)
            {
                return new AdventurerPurchaseResult(
                    AdventurerPurchaseStatus.StageRequirementNotMet,
                    0,
                    availableGold);
            }

            if (!IsUnlocked(AdventurerClass.Warrior))
            {
                return new AdventurerPurchaseResult(
                    AdventurerPurchaseStatus.PreviousClassRequired,
                    0,
                    availableGold);
            }

            return TryPurchase(
                AdventurerClass.Mage,
                availableGold);
        }

        public AdventurerPurchaseResult TryRecruitRogue(
            int highestClearedStage,
            int availableGold)
        {
            if (availableGold < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(availableGold));
            }

            AdventurerState rogue = states[AdventurerClass.Rogue];
            if (rogue.IsUnlocked)
            {
                return new AdventurerPurchaseResult(
                    AdventurerPurchaseStatus.AlreadyOwned,
                    0,
                    availableGold);
            }

            RogueAdventurerConfig config =
                RogueAdventurerConfig.Load();
            if (highestClearedStage <
                config.unlock.requiredHighestStage)
            {
                return new AdventurerPurchaseResult(
                    AdventurerPurchaseStatus.StageRequirementNotMet,
                    0,
                    availableGold);
            }

            if (!IsUnlocked(AdventurerClass.Mage))
            {
                return new AdventurerPurchaseResult(
                    AdventurerPurchaseStatus.PreviousClassRequired,
                    0,
                    availableGold);
            }

            return TryPurchase(
                AdventurerClass.Rogue,
                availableGold);
        }

        public AdventurerGrowthResult TryLevelUp(
            AdventurerClass adventurerClass,
            int availableGold)
        {
            if (availableGold < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(availableGold));
            }

            if (!states.TryGetValue(
                adventurerClass,
                out AdventurerState state))
            {
                return new AdventurerGrowthResult(
                    AdventurerGrowthStatus.UnknownClass,
                    0,
                    availableGold);
            }

            if (!state.IsUnlocked)
            {
                return new AdventurerGrowthResult(
                    AdventurerGrowthStatus.Locked,
                    0,
                    availableGold);
            }

            if (state.Level >= MaximumLevel)
            {
                return new AdventurerGrowthResult(
                    AdventurerGrowthStatus.MaximumLevel,
                    0,
                    availableGold);
            }

            int levelUpCost = state.LevelUpCost;
            if (availableGold < levelUpCost)
            {
                return new AdventurerGrowthResult(
                    AdventurerGrowthStatus.InsufficientGold,
                    0,
                    availableGold);
            }

            state.LevelUp();
            return new AdventurerGrowthResult(
                AdventurerGrowthStatus.Success,
                levelUpCost,
                availableGold - levelUpCost);
        }

        private sealed class AdventurerState
        {
            public AdventurerState(
                AdventurerClass adventurerClass,
                int purchaseCost,
                int baseCombatPower,
                int combatPowerPerLevel,
                int baseAttackDamage,
                int attackDamagePerLevel,
                int baseMaxHealth,
                int maxHealthPerLevel,
                float baseCriticalChance,
                float criticalChancePerLevel,
                int baseLevelUpCost,
                int levelUpCostPerLevel,
                bool isUnlocked = false)
            {
                Class = adventurerClass;
                PurchaseCost = purchaseCost;
                BaseCombatPower = baseCombatPower;
                CombatPowerPerLevel = combatPowerPerLevel;
                BaseAttackDamage = baseAttackDamage;
                AttackDamagePerLevel = attackDamagePerLevel;
                BaseMaxHealth = baseMaxHealth;
                MaxHealthPerLevel = maxHealthPerLevel;
                BaseCriticalChance = baseCriticalChance;
                CriticalChancePerLevel = criticalChancePerLevel;
                BaseLevelUpCost = baseLevelUpCost;
                LevelUpCostPerLevel = levelUpCostPerLevel;
                Level = 1;
                Experience = 0;
                IsUnlocked = isUnlocked;
                IsDeployed = isUnlocked;
                FormationPosition = DefaultFormation(adventurerClass);
            }

            public AdventurerClass Class { get; }

            public int PurchaseCost { get; }

            public int BaseCombatPower { get; }

            public int CombatPowerPerLevel { get; }

            public int BaseAttackDamage { get; }

            public int AttackDamagePerLevel { get; }

            public int BaseMaxHealth { get; }

            public int MaxHealthPerLevel { get; }

            public float BaseCriticalChance { get; }

            public float CriticalChancePerLevel { get; }

            public int BaseLevelUpCost { get; }

            public int LevelUpCostPerLevel { get; }

            public int Level { get; private set; }

            public int Experience { get; private set; }

            public int PermanentGrowthCount { get; private set; }

            public int PermanentAttack { get; private set; }

            public int PermanentMaxHealth { get; private set; }

            public int CombatPower =>
                BaseCombatPower + (Level - 1) * CombatPowerPerLevel;

            public int AttackDamage =>
                BaseAttackDamage +
                (Level - 1) * AttackDamagePerLevel +
                PermanentAttack;

            public int MaxHealth =>
                BaseMaxHealth +
                (Level - 1) * MaxHealthPerLevel +
                PermanentMaxHealth;

            public float CriticalChance =>
                BaseCriticalChance + (Level - 1) * CriticalChancePerLevel;

            public int LevelUpCost =>
                BaseLevelUpCost +
                (Level - 1) * LevelUpCostPerLevel;

            public bool IsUnlocked { get; private set; }

            public bool IsDeployed { get; private set; }

            public PartyFormationPosition FormationPosition
            {
                get;
                private set;
            }

            public void UnlockAndDeploy()
            {
                IsUnlocked = true;
                IsDeployed = true;
            }

            public void LevelUp()
            {
                Level++;
                PermanentGrowthCount++;
            }

            public void Restore(
                int level,
                int experience,
                int permanentGrowthCount,
                int permanentAttack,
                int permanentMaxHealth,
                bool isUnlocked,
                bool isDeployed,
                PartyFormationPosition formationPosition)
            {
                Level = level;
                Experience = experience;
                PermanentGrowthCount = permanentGrowthCount;
                PermanentAttack = permanentAttack;
                PermanentMaxHealth = permanentMaxHealth;
                IsUnlocked = isUnlocked;
                IsDeployed = isDeployed;
                FormationPosition = formationPosition;
            }

            public AdventurerSnapshot ToSnapshot(
                EquipmentBonuses equipmentBonuses,
                int petMaxHealth,
                float petCriticalChance)
            {
                return new AdventurerSnapshot(
                    Class,
                    PurchaseCost,
                    CombatPower + equipmentBonuses.CombatPower,
                    AttackDamage + equipmentBonuses.AttackDamage,
                    Level,
                    MaxHealth +
                        equipmentBonuses.MaxHealth +
                        petMaxHealth,
                    CriticalChance +
                        equipmentBonuses.CriticalChance +
                        petCriticalChance,
                    LevelUpCost,
                    equipmentBonuses.CombatPower,
                    equipmentBonuses.AttackDamage,
                    equipmentBonuses.MaxHealth,
                    equipmentBonuses.CriticalChance,
                    equipmentBonuses.EquippedCount,
                    IsUnlocked,
                    IsDeployed,
                    FormationPosition);
            }
        }

        private int GetDeployedCount()
        {
            int count = 0;
            foreach (AdventurerState state in states.Values)
            {
                if (state.IsDeployed)
                {
                    count++;
                }
            }

            return count;
        }

        private int GetPetDistributionPriority(
            AdventurerClass target)
        {
            AdventurerClass[] priority =
            {
                AdventurerClass.Warrior,
                AdventurerClass.Rogue,
                AdventurerClass.Archer,
                AdventurerClass.Mage
            };
            int deployedIndex = 0;
            for (int index = 0; index < priority.Length; index++)
            {
                AdventurerClass adventurerClass = priority[index];
                if (!states[adventurerClass].IsDeployed)
                {
                    continue;
                }

                if (adventurerClass == target)
                {
                    return deployedIndex;
                }

                deployedIndex++;
            }

            return int.MaxValue;
        }

        private static PartyFormationPosition DefaultFormation(
            AdventurerClass adventurerClass)
        {
            return adventurerClass == AdventurerClass.Warrior ||
                adventurerClass == AdventurerClass.Rogue
                    ? PartyFormationPosition.Front
                    : PartyFormationPosition.Back;
        }
    }
}
