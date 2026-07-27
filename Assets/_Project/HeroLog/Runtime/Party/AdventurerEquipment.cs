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
        TutorialItemProtected,
        NoEligibleItems,
        UnknownClass
    }

    public enum EquipmentGrantStatus
    {
        AddedToInventory,
        UpgradedExisting,
        AutoDismantled,
        DuplicateConvertedToDust,
        ItemNotFound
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
            bool isEquipped,
            bool isDismantleProtected)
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
            IsDismantleProtected = isDismantleProtected;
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

        public bool IsDismantleProtected { get; }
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

    public readonly struct EquipmentGrantResult
    {
        public EquipmentGrantResult(
            EquipmentGrantStatus status,
            EquipmentItemSnapshot item,
            int gainedForgeDust,
            int totalForgeDust)
        {
            Status = status;
            Item = item;
            GainedForgeDust = gainedForgeDust;
            TotalForgeDust = totalForgeDust;
        }

        public EquipmentGrantStatus Status { get; }

        public EquipmentItemSnapshot Item { get; }

        public int GainedForgeDust { get; }

        public int TotalForgeDust { get; }

        public bool AddedToInventory =>
            Status == EquipmentGrantStatus.AddedToInventory ||
            Status == EquipmentGrantStatus.UpgradedExisting;

        public bool WasDismantled =>
            Status == EquipmentGrantStatus.AutoDismantled ||
            Status == EquipmentGrantStatus.DuplicateConvertedToDust;
    }

    [Serializable]
    public sealed class EquipmentInventorySaveData
    {
        public int forgeDust;
        public EquipmentOwnedSaveRecord[] ownedItems =
            Array.Empty<EquipmentOwnedSaveRecord>();
    }

    [Serializable]
    public sealed class EquipmentOwnedSaveRecord
    {
        public string itemId;
        public string requiredClass;
        public string rarity;
        public int enhancementLevel;
        public bool isLocked;
        public bool isFavorite;
        public string acquiredAtUtc;
        public bool isEquipped;
        public string equippedSlot;
        public bool isDismantleProtected;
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
            }

            states = new Dictionary<AdventurerClass, EquipmentState>
            {
                { AdventurerClass.Archer, new EquipmentState() },
                { AdventurerClass.Warrior, new EquipmentState() },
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
                    state.IsEquipped(itemId),
                    state.GetRarity(itemId, item.Rarity),
                    state.IsDismantleProtected(itemId));
            }

            return snapshots;
        }

        public EquipmentItemSnapshot[] GetCatalogItems()
        {
            EquipmentItemSnapshot[] snapshots =
                new EquipmentItemSnapshot[items.Count];
            int index = 0;
            foreach (EquipmentItemDefinition item in items.Values)
            {
                snapshots[index] = item.ToSnapshot(
                    isEquipped: false,
                    item.Rarity,
                    isDismantleProtected: false);
                index++;
            }

            Array.Sort(
                snapshots,
                (left, right) => string.CompareOrdinal(left.Id, right.Id));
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

            EquipmentItemDefinition item = items[itemId];
            return item.ToSnapshot(
                isEquipped: true,
                state.GetRarity(itemId, item.Rarity),
                state.IsDismantleProtected(itemId));
        }

        public EquipmentGrantResult TryGrant(
            string itemId,
            EquipmentRarity rarity,
            EquipmentRarity? autoDismantleMaximum,
            bool protectFromDismantle)
        {
            if (!items.TryGetValue(
                itemId,
                out EquipmentItemDefinition item) ||
                !states.TryGetValue(
                    item.RequiredClass,
                    out EquipmentState state))
            {
                return new EquipmentGrantResult(
                    EquipmentGrantStatus.ItemNotFound,
                    default,
                    0,
                    ForgeDust);
            }

            EquipmentRarity effectiveRarity =
                rarity < item.Rarity ? item.Rarity : rarity;
            bool isAutoDismantled =
                autoDismantleMaximum.HasValue &&
                effectiveRarity <= autoDismantleMaximum.Value &&
                !protectFromDismantle;
            EquipmentItemSnapshot snapshot = item.ToSnapshot(
                isEquipped: false,
                effectiveRarity,
                protectFromDismantle);
            if (isAutoDismantled)
            {
                ForgeDust += item.DismantleReward;
                return new EquipmentGrantResult(
                    EquipmentGrantStatus.AutoDismantled,
                    snapshot,
                    item.DismantleReward,
                    ForgeDust);
            }

            if (state.OwnedItemIds.Contains(itemId))
            {
                EquipmentRarity currentRarity =
                    state.GetRarity(itemId, item.Rarity);
                if (effectiveRarity > currentRarity)
                {
                    state.SetRarity(itemId, effectiveRarity);
                    state.SetDismantleProtection(
                        itemId,
                        protectFromDismantle);
                    return new EquipmentGrantResult(
                        EquipmentGrantStatus.UpgradedExisting,
                        item.ToSnapshot(
                            state.IsEquipped(itemId),
                            effectiveRarity,
                            protectFromDismantle),
                        0,
                        ForgeDust);
                }

                ForgeDust += item.DismantleReward;
                return new EquipmentGrantResult(
                    EquipmentGrantStatus.DuplicateConvertedToDust,
                    snapshot,
                    item.DismantleReward,
                    ForgeDust);
            }

            state.Add(
                itemId,
                effectiveRarity,
                protectFromDismantle);
            return new EquipmentGrantResult(
                EquipmentGrantStatus.AddedToInventory,
                item.ToSnapshot(
                    isEquipped: false,
                    effectiveRarity,
                    protectFromDismantle),
                0,
                ForgeDust);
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

            if (state.IsDismantleProtected(itemId))
            {
                return DismantleFailure(
                    EquipmentDismantleStatus.TutorialItemProtected);
            }

            int reward = item.DismantleReward;
            state.Remove(itemId);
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
                    state.GetRarity(itemId, item.Rarity) <=
                    EquipmentRarity.Uncommon;
                if (!isLowRarity ||
                    state.IsEquipped(itemId) ||
                    state.IsDismantleProtected(itemId))
                {
                    continue;
                }

                gainedForgeDust += item.DismantleReward;
                dismantledCount++;
                state.Remove(itemId);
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

        public EquipmentInventorySaveData CaptureState()
        {
            List<EquipmentOwnedSaveRecord> records =
                new List<EquipmentOwnedSaveRecord>();
            foreach (KeyValuePair<AdventurerClass, EquipmentState> pair
                     in states)
            {
                EquipmentState state = pair.Value;
                for (int index = 0;
                     index < state.OwnedItemIds.Count;
                     index++)
                {
                    string itemId = state.OwnedItemIds[index];
                    EquipmentItemDefinition item = items[itemId];
                    records.Add(new EquipmentOwnedSaveRecord
                    {
                        itemId = itemId,
                        requiredClass = pair.Key.ToString(),
                        rarity = state.GetRarity(
                            itemId,
                            item.Rarity).ToString(),
                        enhancementLevel =
                            state.GetEnhancementLevel(itemId),
                        isLocked = state.IsLocked(itemId),
                        isFavorite = state.IsFavorite(itemId),
                        acquiredAtUtc = state.GetAcquiredAtUtc(itemId),
                        isEquipped = state.IsEquipped(itemId),
                        equippedSlot = state.IsEquipped(itemId)
                            ? item.Slot.ToString()
                            : string.Empty,
                        isDismantleProtected =
                            state.IsDismantleProtected(itemId)
                    });
                }
            }

            return new EquipmentInventorySaveData
            {
                forgeDust = ForgeDust,
                ownedItems = records.ToArray()
            };
        }

        public void RestoreState(EquipmentInventorySaveData saveData)
        {
            foreach (EquipmentState state in states.Values)
            {
                state.Clear();
            }

            ForgeDust = saveData == null
                ? 0
                : Math.Max(0, saveData.forgeDust);
            if (saveData?.ownedItems == null)
            {
                return;
            }

            for (int index = 0;
                 index < saveData.ownedItems.Length;
                 index++)
            {
                EquipmentOwnedSaveRecord record =
                    saveData.ownedItems[index];
                if (record == null ||
                    !items.TryGetValue(
                        record.itemId,
                        out EquipmentItemDefinition item) ||
                    !states.TryGetValue(
                        item.RequiredClass,
                        out EquipmentState state))
                {
                    continue;
                }

                EquipmentRarity rarity = item.Rarity;
                if (Enum.TryParse(
                    record.rarity,
                    ignoreCase: false,
                    out EquipmentRarity parsedRarity))
                {
                    rarity = parsedRarity < item.Rarity
                        ? item.Rarity
                        : parsedRarity;
                }

                state.Add(
                    item.Id,
                    rarity,
                    record.isDismantleProtected);
                state.SetPersistentDetails(
                    item.Id,
                    Math.Max(0, record.enhancementLevel),
                    record.isLocked,
                    record.isFavorite,
                    record.acquiredAtUtc);
                if (record.isEquipped)
                {
                    state.Equip(item.Slot, item.Id);
                }
            }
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

            private readonly Dictionary<string, EquipmentRarity>
                rarityOverrides =
                    new Dictionary<string, EquipmentRarity>();
            private readonly HashSet<string> dismantleProtectedItems =
                new HashSet<string>();
            private readonly Dictionary<string, int> enhancementLevels =
                new Dictionary<string, int>();
            private readonly HashSet<string> lockedItems =
                new HashSet<string>();
            private readonly HashSet<string> favoriteItems =
                new HashSet<string>();
            private readonly Dictionary<string, string> acquiredAtUtc =
                new Dictionary<string, string>();

            public EquipmentState()
                : this(Array.Empty<string>())
            {
            }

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

            public void Add(
                string itemId,
                EquipmentRarity rarity,
                bool isDismantleProtected)
            {
                if (!OwnedItemIds.Contains(itemId))
                {
                    OwnedItemIds.Add(itemId);
                }

                rarityOverrides[itemId] = rarity;
                if (!acquiredAtUtc.ContainsKey(itemId))
                {
                    acquiredAtUtc[itemId] =
                        DateTime.UtcNow.ToString("O");
                }
                SetDismantleProtection(
                    itemId,
                    isDismantleProtected);
            }

            public void Remove(string itemId)
            {
                OwnedItemIds.Remove(itemId);
                rarityOverrides.Remove(itemId);
                dismantleProtectedItems.Remove(itemId);
                enhancementLevels.Remove(itemId);
                lockedItems.Remove(itemId);
                favoriteItems.Remove(itemId);
                acquiredAtUtc.Remove(itemId);
            }

            public EquipmentRarity GetRarity(
                string itemId,
                EquipmentRarity fallback)
            {
                return rarityOverrides.TryGetValue(
                    itemId,
                    out EquipmentRarity rarity)
                        ? rarity
                        : fallback;
            }

            public void SetRarity(
                string itemId,
                EquipmentRarity rarity)
            {
                rarityOverrides[itemId] = rarity;
            }

            public bool IsDismantleProtected(string itemId)
            {
                return dismantleProtectedItems.Contains(itemId);
            }

            public void SetDismantleProtection(
                string itemId,
                bool isProtected)
            {
                if (isProtected)
                {
                    dismantleProtectedItems.Add(itemId);
                }
                else
                {
                    dismantleProtectedItems.Remove(itemId);
                }
            }

            public int GetEnhancementLevel(string itemId)
            {
                return enhancementLevels.TryGetValue(
                    itemId,
                    out int level)
                        ? level
                        : 0;
            }

            public bool IsLocked(string itemId)
            {
                return lockedItems.Contains(itemId);
            }

            public bool IsFavorite(string itemId)
            {
                return favoriteItems.Contains(itemId);
            }

            public string GetAcquiredAtUtc(string itemId)
            {
                return acquiredAtUtc.TryGetValue(
                    itemId,
                    out string value)
                        ? value
                        : string.Empty;
            }

            public void SetPersistentDetails(
                string itemId,
                int enhancementLevel,
                bool isLocked,
                bool isFavorite,
                string acquiredUtc)
            {
                enhancementLevels[itemId] = enhancementLevel;
                SetMembership(lockedItems, itemId, isLocked);
                SetMembership(favoriteItems, itemId, isFavorite);
                acquiredAtUtc[itemId] =
                    string.IsNullOrWhiteSpace(acquiredUtc)
                        ? DateTime.UtcNow.ToString("O")
                        : acquiredUtc;
            }

            private static void SetMembership(
                HashSet<string> values,
                string itemId,
                bool included)
            {
                if (included)
                {
                    values.Add(itemId);
                }
                else
                {
                    values.Remove(itemId);
                }
            }

            public void Clear()
            {
                equippedItems.Clear();
                rarityOverrides.Clear();
                dismantleProtectedItems.Clear();
                enhancementLevels.Clear();
                lockedItems.Clear();
                favoriteItems.Clear();
                acquiredAtUtc.Clear();
                OwnedItemIds.Clear();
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

            public EquipmentItemSnapshot ToSnapshot(
                bool isEquipped,
                EquipmentRarity rarity,
                bool isDismantleProtected)
            {
                return new EquipmentItemSnapshot(
                    Id,
                    DisplayName,
                    RequiredClass,
                    Slot,
                    rarity,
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
                    isEquipped,
                    isDismantleProtected);
            }
        }
    }
}
