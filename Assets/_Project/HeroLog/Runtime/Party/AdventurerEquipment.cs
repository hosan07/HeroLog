using System;
using System.Collections.Generic;

namespace HeroLog.Party
{
    public enum EquipmentSlot
    {
        Weapon,
        Offhand,
        Head,
        Chest,
        Legs,
        Gloves,
        Boots,
        Necklace,
        Ring
    }

    public enum EquipmentRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary,
        Mythic
    }

    public enum EquipmentEquipStatus
    {
        Success,
        LockedAdventurer,
        ItemNotFound,
        IncompatibleClass,
        AlreadyEquipped,
        UnknownClass
    }

    public enum EquipmentDismantleStatus
    {
        Success,
        LockedAdventurer,
        ItemNotFound,
        IncompatibleClass,
        EquippedItemProtected,
        NoEligibleItems,
        UnknownClass
    }

    public readonly struct EquipmentBonuses
    {
        public EquipmentBonuses(
            int attackDamage,
            int maxHealth,
            float criticalChance,
            int combatPower,
            int equippedCount)
        {
            AttackDamage = attackDamage;
            MaxHealth = maxHealth;
            CriticalChance = criticalChance;
            CombatPower = combatPower;
            EquippedCount = equippedCount;
        }

        public int AttackDamage { get; }

        public int MaxHealth { get; }

        public float CriticalChance { get; }

        public int CombatPower { get; }

        public int EquippedCount { get; }
    }

    public readonly struct EquipmentItemSnapshot
    {
        public EquipmentItemSnapshot(
            string id,
            string displayName,
            AdventurerClass requiredClass,
            EquipmentSlot slot,
            EquipmentRarity rarity,
            int attackDamage,
            int maxHealth,
            float criticalChance,
            int combatPower,
            string dropStage,
            float dropChance,
            int dismantleReward,
            int enhancementCost,
            float promotionChance,
            float failurePity,
            bool isEquipped)
        {
            Id = id;
            DisplayName = displayName;
            RequiredClass = requiredClass;
            Slot = slot;
            Rarity = rarity;
            AttackDamage = attackDamage;
            MaxHealth = maxHealth;
            CriticalChance = criticalChance;
            CombatPower = combatPower;
            DropStage = dropStage;
            DropChance = dropChance;
            DismantleReward = dismantleReward;
            EnhancementCost = enhancementCost;
            PromotionChance = promotionChance;
            FailurePity = failurePity;
            IsEquipped = isEquipped;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public AdventurerClass RequiredClass { get; }

        public EquipmentSlot Slot { get; }

        public EquipmentRarity Rarity { get; }

        public int AttackDamage { get; }

        public int MaxHealth { get; }

        public float CriticalChance { get; }

        public int CombatPower { get; }

        public string DropStage { get; }

        public float DropChance { get; }

        public int DismantleReward { get; }

        public int EnhancementCost { get; }

        public float PromotionChance { get; }

        public float FailurePity { get; }

        public bool IsEquipped { get; }
    }

    public readonly struct EquipmentEquipResult
    {
        public EquipmentEquipResult(
            EquipmentEquipStatus status,
            string equippedItemId,
            string replacedItemId)
        {
            Status = status;
            EquippedItemId = equippedItemId;
            ReplacedItemId = replacedItemId;
        }

        public EquipmentEquipStatus Status { get; }

        public string EquippedItemId { get; }

        public string ReplacedItemId { get; }

        public bool Succeeded => Status == EquipmentEquipStatus.Success;
    }

    public readonly struct EquipmentDismantleResult
    {
        public EquipmentDismantleResult(
            EquipmentDismantleStatus status,
            int dismantledCount,
            int gainedForgeDust,
            int totalForgeDust)
        {
            Status = status;
            DismantledCount = dismantledCount;
            GainedForgeDust = gainedForgeDust;
            TotalForgeDust = totalForgeDust;
        }

        public EquipmentDismantleStatus Status { get; }

        public int DismantledCount { get; }

        public int GainedForgeDust { get; }

        public int TotalForgeDust { get; }

        public bool Succeeded =>
            Status == EquipmentDismantleStatus.Success;
    }

    public sealed class AdventurerEquipment
    {
        private static readonly EquipmentSlot[] SlotOrder =
        {
            EquipmentSlot.Weapon,
            EquipmentSlot.Offhand,
            EquipmentSlot.Head,
            EquipmentSlot.Chest,
            EquipmentSlot.Legs,
            EquipmentSlot.Gloves,
            EquipmentSlot.Boots,
            EquipmentSlot.Necklace,
            EquipmentSlot.Ring
        };

        private readonly Dictionary<string, EquipmentItemDefinition> items;
        private readonly Dictionary<AdventurerClass, EquipmentState> states;

        public int ForgeDust { get; private set; }

        public AdventurerEquipment()
        {
            items = new Dictionary<string, EquipmentItemDefinition>();
            List<string> archerItemIds = new List<string>();
            List<string> warriorItemIds = new List<string>();
            EquipmentBalanceRecord[] records = EquipmentBalanceCatalog.Load();
            for (int index = 0; index < records.Length; index++)
            {
                EquipmentBalanceRecord record = records[index];
                AdventurerClass requiredClass =
                    ParseEnum<AdventurerClass>(
                        record.requiredClass,
                        record.id);
                EquipmentItemDefinition item =
                    EquipmentItemDefinition.FromRecord(
                        record,
                        requiredClass,
                        ParseEnum<EquipmentSlot>(
                            record.slot,
                            record.id),
                        ParseEnum<EquipmentRarity>(
                            record.rarity,
                            record.id));
                items.Add(item.Id, item);

                if (requiredClass == AdventurerClass.Archer)
                {
                    archerItemIds.Add(item.Id);
                }
                else if (requiredClass == AdventurerClass.Warrior)
                {
                    warriorItemIds.Add(item.Id);
                }
            }

            states = new Dictionary<AdventurerClass, EquipmentState>
            {
                {
                    AdventurerClass.Archer,
                    new EquipmentState(archerItemIds)
                },
                {
                    AdventurerClass.Warrior,
                    new EquipmentState(warriorItemIds)
                },
                { AdventurerClass.Mage, new EquipmentState(Array.Empty<string>()) },
                { AdventurerClass.Rogue, new EquipmentState(Array.Empty<string>()) }
            };
        }

        public static IReadOnlyList<EquipmentSlot> Slots => SlotOrder;

        public EquipmentItemSnapshot[] GetOwnedItems(
            AdventurerClass adventurerClass)
        {
            if (!states.TryGetValue(
                adventurerClass,
                out EquipmentState state))
            {
                return Array.Empty<EquipmentItemSnapshot>();
            }

            EquipmentItemSnapshot[] snapshots =
                new EquipmentItemSnapshot[state.OwnedItemIds.Count];
            for (int index = 0; index < state.OwnedItemIds.Count; index++)
            {
                string itemId = state.OwnedItemIds[index];
                EquipmentItemDefinition item = items[itemId];
                snapshots[index] = item.ToSnapshot(
                    state.IsEquipped(itemId));
            }

            return snapshots;
        }

        public EquipmentItemSnapshot? GetEquippedItem(
            AdventurerClass adventurerClass,
            EquipmentSlot slot)
        {
            if (!states.TryGetValue(
                adventurerClass,
                out EquipmentState state) ||
                !state.TryGetEquippedItemId(slot, out string itemId))
            {
                return null;
            }

            return items[itemId].ToSnapshot(isEquipped: true);
        }

        public EquipmentBonuses GetBonuses(
            AdventurerClass adventurerClass)
        {
            if (!states.TryGetValue(
                adventurerClass,
                out EquipmentState state))
            {
                return default;
            }

            int attackDamage = 0;
            int maxHealth = 0;
            float criticalChance = 0f;
            int combatPower = 0;
            int equippedCount = 0;

            foreach (string itemId in state.EquippedItemIds)
            {
                EquipmentItemDefinition item = items[itemId];
                attackDamage += item.AttackDamage;
                maxHealth += item.MaxHealth;
                criticalChance += item.CriticalChance;
                combatPower += item.CombatPower;
                equippedCount++;
            }

            return new EquipmentBonuses(
                attackDamage,
                maxHealth,
                criticalChance,
                combatPower,
                equippedCount);
        }

        public EquipmentEquipResult TryEquip(
            AdventurerClass adventurerClass,
            string itemId,
            bool isAdventurerUnlocked)
        {
            if (!states.TryGetValue(
                adventurerClass,
                out EquipmentState state))
            {
                return new EquipmentEquipResult(
                    EquipmentEquipStatus.UnknownClass,
                    string.Empty,
                    string.Empty);
            }

            if (!isAdventurerUnlocked)
            {
                return new EquipmentEquipResult(
                    EquipmentEquipStatus.LockedAdventurer,
                    string.Empty,
                    string.Empty);
            }

            if (!items.TryGetValue(
                itemId,
                out EquipmentItemDefinition item))
            {
                return new EquipmentEquipResult(
                    EquipmentEquipStatus.ItemNotFound,
                    string.Empty,
                    string.Empty);
            }

            if (item.RequiredClass != adventurerClass)
            {
                return new EquipmentEquipResult(
                    EquipmentEquipStatus.IncompatibleClass,
                    string.Empty,
                    string.Empty);
            }

            if (!state.OwnedItemIds.Contains(itemId))
            {
                return new EquipmentEquipResult(
                    EquipmentEquipStatus.ItemNotFound,
                    string.Empty,
                    string.Empty);
            }

            if (state.IsEquipped(itemId))
            {
                return new EquipmentEquipResult(
                    EquipmentEquipStatus.AlreadyEquipped,
                    itemId,
                    string.Empty);
            }

            state.TryGetEquippedItemId(
                item.Slot,
                out string replacedItemId);
            state.Equip(item.Slot, itemId);
            return new EquipmentEquipResult(
                EquipmentEquipStatus.Success,
                itemId,
                replacedItemId ?? string.Empty);
        }

        public EquipmentDismantleResult TryDismantle(
            AdventurerClass adventurerClass,
            string itemId,
            bool isAdventurerUnlocked)
        {
            if (!states.TryGetValue(
                adventurerClass,
                out EquipmentState state))
            {
                return DismantleFailure(
                    EquipmentDismantleStatus.UnknownClass);
            }

            if (!isAdventurerUnlocked)
            {
                return DismantleFailure(
                    EquipmentDismantleStatus.LockedAdventurer);
            }

            if (!items.TryGetValue(
                itemId,
                out EquipmentItemDefinition item))
            {
                return DismantleFailure(
                    EquipmentDismantleStatus.ItemNotFound);
            }

            if (item.RequiredClass != adventurerClass)
            {
                return DismantleFailure(
                    EquipmentDismantleStatus.IncompatibleClass);
            }

            if (!state.OwnedItemIds.Contains(itemId))
            {
                return DismantleFailure(
                    EquipmentDismantleStatus.ItemNotFound);
            }

            if (state.IsEquipped(itemId))
            {
                return DismantleFailure(
                    EquipmentDismantleStatus.EquippedItemProtected);
            }

            int reward = item.DismantleReward;
            state.OwnedItemIds.Remove(itemId);
            ForgeDust += reward;
            return new EquipmentDismantleResult(
                EquipmentDismantleStatus.Success,
                1,
                reward,
                ForgeDust);
        }

        public EquipmentDismantleResult TryDismantleLowRarity(
            AdventurerClass adventurerClass,
            bool isAdventurerUnlocked)
        {
            if (!states.TryGetValue(
                adventurerClass,
                out EquipmentState state))
            {
                return DismantleFailure(
                    EquipmentDismantleStatus.UnknownClass);
            }

            if (!isAdventurerUnlocked)
            {
                return DismantleFailure(
                    EquipmentDismantleStatus.LockedAdventurer);
            }

            int dismantledCount = 0;
            int gainedForgeDust = 0;
            for (int index = state.OwnedItemIds.Count - 1;
                 index >= 0;
                 index--)
            {
                string itemId = state.OwnedItemIds[index];
                EquipmentItemDefinition item = items[itemId];
                bool isLowRarity =
                    item.Rarity == EquipmentRarity.Common ||
                    item.Rarity == EquipmentRarity.Uncommon;
                if (!isLowRarity || state.IsEquipped(itemId))
                {
                    continue;
                }

                gainedForgeDust += item.DismantleReward;
                dismantledCount++;
                state.OwnedItemIds.RemoveAt(index);
            }

            if (dismantledCount == 0)
            {
                return DismantleFailure(
                    EquipmentDismantleStatus.NoEligibleItems);
            }

            ForgeDust += gainedForgeDust;
            return new EquipmentDismantleResult(
                EquipmentDismantleStatus.Success,
                dismantledCount,
                gainedForgeDust,
                ForgeDust);
        }

        private EquipmentDismantleResult DismantleFailure(
            EquipmentDismantleStatus status)
        {
            return new EquipmentDismantleResult(
                status,
                0,
                0,
                ForgeDust);
        }

        private static T ParseEnum<T>(
            string value,
            string itemId)
            where T : struct
        {
            if (Enum.TryParse(value, ignoreCase: false, out T parsed))
            {
                return parsed;
            }

            throw new InvalidOperationException(
                $"Invalid {typeof(T).Name} '{value}' for {itemId}.");
        }

        private sealed class EquipmentState
        {
            private readonly Dictionary<EquipmentSlot, string> equippedItems =
                new Dictionary<EquipmentSlot, string>();

            public EquipmentState(IEnumerable<string> ownedItemIds)
            {
                OwnedItemIds = new List<string>(ownedItemIds);
            }

            public List<string> OwnedItemIds { get; }

            public IEnumerable<string> EquippedItemIds =>
                equippedItems.Values;

            public bool IsEquipped(string itemId)
            {
                return equippedItems.ContainsValue(itemId);
            }

            public bool TryGetEquippedItemId(
                EquipmentSlot slot,
                out string itemId)
            {
                return equippedItems.TryGetValue(slot, out itemId);
            }

            public void Equip(EquipmentSlot slot, string itemId)
            {
                equippedItems[slot] = itemId;
            }
        }

        private sealed class EquipmentItemDefinition
        {
            public EquipmentItemDefinition(
                string id,
                string displayName,
                AdventurerClass requiredClass,
                EquipmentSlot slot,
                EquipmentRarity rarity,
                int attackDamage,
                int maxHealth,
                float criticalChance,
                int combatPower,
                string dropStage,
                float dropChance,
                int dismantleReward,
                int enhancementCost,
                float promotionChance,
                float failurePity)
            {
                Id = id;
                DisplayName = displayName;
                RequiredClass = requiredClass;
                Slot = slot;
                Rarity = rarity;
                AttackDamage = attackDamage;
                MaxHealth = maxHealth;
                CriticalChance = criticalChance;
                CombatPower = combatPower;
                DropStage = dropStage;
                DropChance = dropChance;
                DismantleReward = dismantleReward;
                EnhancementCost = enhancementCost;
                PromotionChance = promotionChance;
                FailurePity = failurePity;
            }

            public static EquipmentItemDefinition FromRecord(
                EquipmentBalanceRecord record,
                AdventurerClass requiredClass,
                EquipmentSlot slot,
                EquipmentRarity rarity)
            {
                return new EquipmentItemDefinition(
                    record.id,
                    record.displayName,
                    requiredClass,
                    slot,
                    rarity,
                    record.attackDamage,
                    record.maxHealth,
                    record.criticalChance,
                    record.combatPower,
                    record.dropStage,
                    record.dropChance,
                    record.dismantleReward,
                    record.enhancementCost,
                    record.promotionChance,
                    record.failurePity);
            }

            public string Id { get; }

            public string DisplayName { get; }

            public AdventurerClass RequiredClass { get; }

            public EquipmentSlot Slot { get; }

            public EquipmentRarity Rarity { get; }

            public int AttackDamage { get; }

            public int MaxHealth { get; }

            public float CriticalChance { get; }

            public int CombatPower { get; }

            public string DropStage { get; }

            public float DropChance { get; }

            public int DismantleReward { get; }

            public int EnhancementCost { get; }

            public float PromotionChance { get; }

            public float FailurePity { get; }

            public EquipmentItemSnapshot ToSnapshot(bool isEquipped)
            {
                return new EquipmentItemSnapshot(
                    Id,
                    DisplayName,
                    RequiredClass,
                    Slot,
                    Rarity,
                    AttackDamage,
                    MaxHealth,
                    CriticalChance,
                    CombatPower,
                    DropStage,
                    DropChance,
                    DismantleReward,
                    EnhancementCost,
                    PromotionChance,
                    FailurePity,
                    isEquipped);
            }
        }
    }
}
