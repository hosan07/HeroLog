using System;
using UnityEngine;

namespace HeroLog.Combat
{
    [Serializable]
    public sealed class PartySurvivalConfigData
    {
        public string version = "v001";
        public float monsterAttackIntervalSeconds = 1.15f;
        public int baseMonsterAttackDamage = 8;
        public int monsterAttackDamagePerStage = 4;
        public float safeReturnDelaySeconds = 1.5f;

        public static PartySurvivalConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(
                "Data/PartySurvival_v001");
            if (asset == null)
            {
                throw new MissingReferenceException(
                    "Party survival resource not found: " +
                    "Data/PartySurvival_v001");
            }

            PartySurvivalConfigData data =
                JsonUtility.FromJson<PartySurvivalConfigData>(
                    asset.text);
            if (data == null)
            {
                throw new InvalidOperationException(
                    "Party Survival v001 resource is invalid.");
            }

            return new PartySurvivalConfig(
                data.monsterAttackIntervalSeconds,
                data.baseMonsterAttackDamage,
                data.monsterAttackDamagePerStage,
                data.safeReturnDelaySeconds);
        }
    }
}
