using System;
using UnityEngine;

namespace HeroLog.Party
{
    internal static class EquipmentBalanceCatalog
    {
        private const string ResourcePath = "Data/EquipmentBalance_v002";
        private const int ExpectedBaseItemCount = 18;

        public static EquipmentBalanceRecord[] Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                throw new MissingReferenceException(
                    $"Equipment balance resource not found: {ResourcePath}");
            }

            EquipmentBalanceDocument document =
                JsonUtility.FromJson<EquipmentBalanceDocument>(asset.text);
            if (document == null ||
                document.items == null ||
                document.items.Length != ExpectedBaseItemCount)
            {
                throw new InvalidOperationException(
                    $"Equipment balance {ResourcePath} must contain " +
                    $"{ExpectedBaseItemCount} items.");
            }

            EquipmentBalanceRecord[] mageRecords =
                MageAdventurerConfig.Load().GetEquipmentRecords();
            EquipmentBalanceRecord[] rogueRecords =
                RogueAdventurerConfig.Load().GetEquipmentRecords();
            EquipmentBalanceRecord[] combined =
                new EquipmentBalanceRecord[
                    document.items.Length +
                    mageRecords.Length +
                    rogueRecords.Length];
            Array.Copy(
                document.items,
                combined,
                document.items.Length);
            Array.Copy(
                mageRecords,
                0,
                combined,
                document.items.Length,
                mageRecords.Length);
            Array.Copy(
                rogueRecords,
                0,
                combined,
                document.items.Length + mageRecords.Length,
                rogueRecords.Length);
            return combined;
        }
    }

    [Serializable]
    internal sealed class EquipmentBalanceDocument
    {
        public string version;
        public string source;
        public string combatPowerFormula;
        public EquipmentBalanceRecord[] items;
    }

    [Serializable]
    internal sealed class EquipmentBalanceRecord
    {
        public string id;
        public string displayName;
        public string requiredClass;
        public string slot;
        public string rarity;
        public int attackDamage;
        public int maxHealth;
        public float criticalChance;
        public int combatPower;
        public string dropStage;
        public float dropChance;
        public int dismantleReward;
        public int enhancementCost;
        public float promotionChance;
        public float failurePity;
    }
}
