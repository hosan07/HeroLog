using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeroLog.Pets
{
    public enum PetRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary,
        Mythic
    }

    public enum PetSummonType
    {
        Single,
        Ten,
        TutorialTen
    }

    [Serializable]
    public sealed class PetCatalogEntry
    {
        public string petId = string.Empty;
        public string koreanName = string.Empty;
        public string rarity = PetRarity.Common.ToString();
        public int baseAttack;
        public int baseHealth;
        public float baseCriticalChance;
    }

    [Serializable]
    public sealed class PetRarityRule
    {
        public string rarity = PetRarity.Common.ToString();
        public float probability;
        public int duplicateEssence;
        public float growthMultiplier = 1f;
    }

    [Serializable]
    public sealed class PetGachaGrowthConfig
    {
        public string version = "v001";
        public int unlockStage = 5;
        public int singleCost = 100;
        public int tenCost = 900;
        public int maximumLevel = 60;
        public int epicPity = 50;
        public int legendaryPity = 200;
        public int maximumRecentTransactions = 64;
        public string tutorialFirstPetId = "pet_moss_slime";
        public PetCatalogEntry[] pets = Array.Empty<PetCatalogEntry>();
        public PetRarityRule[] rarityRules = Array.Empty<PetRarityRule>();

        private const string ResourcePath = "Data/PetGachaGrowth_v001";

        public static PetGachaGrowthConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                throw new InvalidOperationException(
                    $"펫 설정을 찾을 수 없습니다: {ResourcePath}");
            }

            PetGachaGrowthConfig config =
                JsonUtility.FromJson<PetGachaGrowthConfig>(asset.text);
            config.Validate();
            return config;
        }

        public PetCatalogEntry GetPet(string petId)
        {
            for (int index = 0; index < pets.Length; index++)
            {
                if (string.Equals(
                    pets[index].petId,
                    petId,
                    StringComparison.Ordinal))
                {
                    return pets[index];
                }
            }

            throw new ArgumentOutOfRangeException(
                nameof(petId),
                $"알 수 없는 펫 ID입니다: {petId}");
        }

        public bool TryGetPet(string petId, out PetCatalogEntry entry)
        {
            for (int index = 0; index < pets.Length; index++)
            {
                if (string.Equals(
                    pets[index].petId,
                    petId,
                    StringComparison.Ordinal))
                {
                    entry = pets[index];
                    return true;
                }
            }

            entry = null;
            return false;
        }

        public PetRarityRule GetRule(PetRarity rarity)
        {
            for (int index = 0; index < rarityRules.Length; index++)
            {
                if (Enum.TryParse(
                    rarityRules[index].rarity,
                    ignoreCase: false,
                    out PetRarity parsed) &&
                    parsed == rarity)
                {
                    return rarityRules[index];
                }
            }

            throw new InvalidOperationException(
                $"펫 등급 규칙이 없습니다: {rarity}");
        }

        public PetCatalogEntry[] GetPets(PetRarity rarity)
        {
            List<PetCatalogEntry> result = new List<PetCatalogEntry>();
            for (int index = 0; index < pets.Length; index++)
            {
                if (ParseRarity(pets[index].rarity) == rarity)
                {
                    result.Add(pets[index]);
                }
            }

            return result.ToArray();
        }

        public static PetRarity ParseRarity(string value)
        {
            if (!Enum.TryParse(
                value,
                ignoreCase: false,
                out PetRarity rarity) ||
                !Enum.IsDefined(typeof(PetRarity), rarity))
            {
                throw new InvalidOperationException(
                    $"잘못된 펫 등급입니다: {value}");
            }

            return rarity;
        }

        public void Validate()
        {
            if (unlockStage < 1 ||
                singleCost < 0 ||
                tenCost < 0 ||
                maximumLevel < 2 ||
                epicPity < 1 ||
                legendaryPity < 1 ||
                maximumRecentTransactions < 1 ||
                pets == null ||
                pets.Length == 0 ||
                rarityRules == null ||
                rarityRules.Length != 6)
            {
                throw new InvalidOperationException(
                    "펫 뽑기 설정의 기본 수치가 올바르지 않습니다.");
            }

            HashSet<string> ids = new HashSet<string>();
            for (int index = 0; index < pets.Length; index++)
            {
                PetCatalogEntry pet = pets[index];
                if (pet == null ||
                    string.IsNullOrWhiteSpace(pet.petId) ||
                    string.IsNullOrWhiteSpace(pet.koreanName) ||
                    !ids.Add(pet.petId) ||
                    pet.baseAttack < 0 ||
                    pet.baseHealth < 0 ||
                    pet.baseCriticalChance < 0f)
                {
                    throw new InvalidOperationException(
                        "펫 카탈로그가 올바르지 않습니다.");
                }

                ParseRarity(pet.rarity);
            }

            float probability = 0f;
            for (int index = 0; index < rarityRules.Length; index++)
            {
                PetRarityRule rule = rarityRules[index];
                ParseRarity(rule.rarity);
                if (rule.probability < 0f ||
                    rule.duplicateEssence < 0 ||
                    rule.growthMultiplier <= 0f)
                {
                    throw new InvalidOperationException(
                        "펫 등급 설정이 올바르지 않습니다.");
                }

                probability += rule.probability;
            }

            if (Math.Abs(probability - 1f) > 0.0001f ||
                !ids.Contains(tutorialFirstPetId))
            {
                throw new InvalidOperationException(
                    "펫 확률 합계 또는 튜토리얼 펫이 올바르지 않습니다.");
            }
        }
    }
}
