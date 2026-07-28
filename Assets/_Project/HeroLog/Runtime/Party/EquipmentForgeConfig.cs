using System;
using UnityEngine;

namespace HeroLog.Party
{
    [Serializable]
    public sealed class EquipmentForgeConfig
    {
        private const string ResourcePath = "Data/EquipmentForge_v001";

        public string version;
        public string source;
        public float enhancementStatPerLevel;
        public EquipmentForgeRarityRule[] rarityRules =
            Array.Empty<EquipmentForgeRarityRule>();

        public static EquipmentForgeConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                throw new MissingReferenceException(
                    $"Equipment forge resource not found: {ResourcePath}");
            }

            EquipmentForgeConfig config =
                JsonUtility.FromJson<EquipmentForgeConfig>(asset.text);
            if (config == null ||
                config.enhancementStatPerLevel <= 0f ||
                config.rarityRules == null ||
                config.rarityRules.Length !=
                Enum.GetValues(typeof(EquipmentRarity)).Length)
            {
                throw new InvalidOperationException(
                    $"Equipment forge {ResourcePath} is invalid.");
            }

            for (int index = 0;
                 index < config.rarityRules.Length;
                 index++)
            {
                EquipmentForgeRarityRule rule =
                    config.rarityRules[index];
                if (rule == null ||
                    !Enum.TryParse(
                        rule.rarity,
                        ignoreCase: false,
                        out EquipmentRarity parsed) ||
                    parsed != (EquipmentRarity)index ||
                    rule.enhancementCap <= 0 ||
                    rule.dustBase <= 0 ||
                    rule.rarityMultiplier <= 0f ||
                    rule.promotionChance < 0f ||
                    rule.promotionChance > 1f ||
                    rule.failurePity < 0f ||
                    rule.failurePity > 1f)
                {
                    throw new InvalidOperationException(
                        $"Equipment forge rarity rule {index} is invalid.");
                }
            }

            return config;
        }

        public EquipmentForgeRarityRule GetRule(
            EquipmentRarity rarity)
        {
            int index = (int)rarity;
            if (index < 0 || index >= rarityRules.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(rarity));
            }

            return rarityRules[index];
        }

        public int CalculateEnhancementGoldCost(
            int baseCost,
            int currentLevel)
        {
            if (baseCost < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseCost));
            }

            if (currentLevel < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(currentLevel));
            }

            double raw =
                baseCost * (1d + 0.15d * currentLevel);
            return (int)(Math.Ceiling(raw / 10d) * 10d);
        }

        public int CalculateEnhancementDustCost(
            EquipmentRarity rarity,
            int currentLevel)
        {
            if (currentLevel < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(currentLevel));
            }

            return GetRule(rarity).dustBase *
                (1 + currentLevel / 5);
        }

        public int CalculatePromotionGoldCost(
            int baseCost,
            EquipmentRarity rarity)
        {
            if (baseCost < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseCost));
            }

            double raw =
                baseCost *
                GetRule(rarity).promotionGoldMultiplier;
            return (int)(Math.Ceiling(raw / 10d) * 10d);
        }

        public int CalculatePromotionDustCost(
            EquipmentRarity rarity)
        {
            return GetRule(rarity).dustBase * 5;
        }

        public float CalculatePromotionChance(
            EquipmentRarity rarity,
            int failureCount)
        {
            if (failureCount < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(failureCount));
            }

            EquipmentForgeRarityRule rule = GetRule(rarity);
            return Mathf.Min(
                1f,
                rule.promotionChance +
                failureCount * rule.failurePity);
        }

        public int GetGuaranteedFailureCount(
            EquipmentRarity rarity)
        {
            EquipmentForgeRarityRule rule = GetRule(rarity);
            if (rule.promotionChance >= 1f ||
                rule.failurePity <= 0f)
            {
                return 0;
            }

            return (int)Math.Ceiling(
                (1d - rule.promotionChance) /
                rule.failurePity);
        }
    }

    [Serializable]
    public sealed class EquipmentForgeRarityRule
    {
        public string rarity;
        public int enhancementCap;
        public int dustBase;
        public float rarityMultiplier;
        public float promotionGoldMultiplier;
        public float promotionChance;
        public float failurePity;
    }
}
