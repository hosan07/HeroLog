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

        public bool IsEquipped { get; }

        public int CombatPower =>
            AttackDamage * 100 +
            MaxHealth * 5 +
            (int)Math.Round(CriticalChance * 10000f) * 2;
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
            states = new Dictionary<AdventurerClass, EquipmentState>
            {
                {
                    AdventurerClass.Archer,
                    new EquipmentState(new[]
                    {
                        "archer_sprout_bow",
                        "archer_dawn_bow",
                        "archer_breeze_quiver",
                        "archer_traveler_hat",
                        "archer_forest_ring"
                    })
                },
                {
                    AdventurerClass.Warrior,
                    new EquipmentState(new[]
                    {
                        "warrior_iron_sword",
                        "warrior_apprentice_shield",
                        "warrior_vanguard_armor",
                        "warrior_guard_gloves"
                    })
                },
                { AdventurerClass.Mage, new EquipmentState(Array.Empty<string>()) },
                { AdventurerClass.Rogue, new EquipmentState(Array.Empty<string>()) }
            };

            AddItem(
                "archer_sprout_bow",
                "SPROUT BOW",
                AdventurerClass.Archer,
                EquipmentSlot.Weapon,
                EquipmentRarity.Common,
                attackDamage: 2);
            AddItem(
                "archer_dawn_bow",
                "DAWNWOOD BOW",
                AdventurerClass.Archer,
                EquipmentSlot.Weapon,
                EquipmentRarity.Rare,
                attackDamage: 5,
                criticalChance: 0.01f);
            AddItem(
                "archer_breeze_quiver",
                "BREEZE QUIVER",
                AdventurerClass.Archer,
                EquipmentSlot.Offhand,
                EquipmentRarity.Uncommon,
                attackDamage: 1,
                criticalChance: 0.005f);
            AddItem(
                "archer_traveler_hat",
                "TRAVELER HAT",
                AdventurerClass.Archer,
                EquipmentSlot.Head,
                EquipmentRarity.Common,
                maxHealth: 20);
            AddItem(
                "archer_forest_ring",
                "FOREST RING",
                AdventurerClass.Archer,
                EquipmentSlot.Ring,
                EquipmentRarity.Uncommon,
                criticalChance: 0.01f);

            AddItem(
                "warrior_iron_sword",
                "IRON SWORD",
                AdventurerClass.Warrior,
                EquipmentSlot.Weapon,
                EquipmentRarity.Common,
                attackDamage: 2);
            AddItem(
                "warrior_apprentice_shield",
                "APPRENTICE SHIELD",
                AdventurerClass.Warrior,
                EquipmentSlot.Offhand,
                EquipmentRarity.Uncommon,
                maxHealth: 35);
            AddItem(
                "warrior_vanguard_armor",
                "VANGUARD ARMOR",
                AdventurerClass.Warrior,
                EquipmentSlot.Chest,
                EquipmentRarity.Rare,
                attackDamage: 1,
                maxHealth: 60);
            AddItem(
                "warrior_guard_gloves",
                "GUARD GLOVES",
                AdventurerClass.Warrior,
                EquipmentSlot.Gloves,
                EquipmentRarity.Common,
                criticalChance: 0.005f);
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

            int reward = GetDismantleReward(item.Rarity);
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

                gainedForgeDust +=
                    GetDismantleReward(item.Rarity);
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

        public static int GetDismantleReward(
            EquipmentRarity rarity)
        {
            return rarity switch
            {
                EquipmentRarity.Common => 5,
                EquipmentRarity.Uncommon => 12,
                EquipmentRarity.Rare => 30,
                EquipmentRarity.Epic => 75,
                EquipmentRarity.Legendary => 180,
                EquipmentRarity.Mythic => 450,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(rarity))
            };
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

        private void AddItem(
            string id,
            string displayName,
            AdventurerClass requiredClass,
            EquipmentSlot slot,
            EquipmentRarity rarity,
            int attackDamage = 0,
            int maxHealth = 0,
            float criticalChance = 0f)
        {
            items.Add(
                id,
                new EquipmentItemDefinition(
                    id,
                    displayName,
                    requiredClass,
                    slot,
                    rarity,
                    attackDamage,
                    maxHealth,
                    criticalChance));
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
                float criticalChance)
            {
                Id = id;
                DisplayName = displayName;
                RequiredClass = requiredClass;
                Slot = slot;
                Rarity = rarity;
                AttackDamage = attackDamage;
                MaxHealth = maxHealth;
                CriticalChance = criticalChance;
            }

            public string Id { get; }

            public string DisplayName { get; }

            public AdventurerClass RequiredClass { get; }

            public EquipmentSlot Slot { get; }

            public EquipmentRarity Rarity { get; }

            public int AttackDamage { get; }

            public int MaxHealth { get; }

            public float CriticalChance { get; }

            public int CombatPower =>
                AttackDamage * 100 +
                MaxHealth * 5 +
                (int)Math.Round(CriticalChance * 10000f) * 2;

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
                    isEquipped);
            }
        }
    }
}
