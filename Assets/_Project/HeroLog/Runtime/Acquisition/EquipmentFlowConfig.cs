using System;
using UnityEngine;

namespace HeroLog.Acquisition
{
    [Serializable]
    public sealed class EquipmentFlowConfig
    {
        public string version = "v001";
        public float activePartyWeight = 0.8f;
        public float otherOwnedWeight = 0.2f;
        public int bossFirstClearCount = 1;
        public int tutorialWeaponCount = 2;
        public int offlineCapHours = 12;
        public float bossRepeatDropMultiplier = 1.5f;
        public int offlineKillsPerHour = 120;
        public string dungeonMinimumRarity = "Rare";
        public int inventoryCapacityPerClass = 60;

        public static EquipmentFlowConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(
                "Data/EquipmentFlow_v001");
            if (asset == null)
            {
                throw new MissingReferenceException(
                    "Equipment flow resource not found: " +
                    "Data/EquipmentFlow_v001");
            }

            EquipmentFlowConfig config =
                JsonUtility.FromJson<EquipmentFlowConfig>(asset.text);
            if (config == null ||
                config.activePartyWeight < 0f ||
                config.otherOwnedWeight < 0f ||
                config.offlineCapHours <= 0)
            {
                throw new InvalidOperationException(
                    "Equipment Flow v001 resource is invalid.");
            }

            return config;
        }
    }
}
