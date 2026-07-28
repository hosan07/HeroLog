using System;
using UnityEngine;

namespace HeroLog.Combat
{
    [Serializable]
    public sealed class Stage10BossConfig
    {
        public string version = "v001";
        public string source = string.Empty;
        public int stageNumber = 10;
        public string stageId = "2-10";
        public string bossId = "monster.forestWardenGolem";
        public string bossName = "숲지기 골렘";
        public int maxHealth = 900;
        public float battleDurationSeconds = 30f;
        public float partyAttackIntervalSeconds = 0.55f;
        public int bossAttackDamage = 14;

        public static Stage10BossConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(
                "Data/Stage10Boss_v001");
            if (asset == null)
            {
                throw new MissingReferenceException(
                    "Stage 10 boss resource not found: " +
                    "Data/Stage10Boss_v001");
            }

            Stage10BossConfig config =
                JsonUtility.FromJson<Stage10BossConfig>(asset.text);
            if (config == null ||
                config.stageNumber < 1 ||
                string.IsNullOrWhiteSpace(config.stageId) ||
                string.IsNullOrWhiteSpace(config.bossId) ||
                string.IsNullOrWhiteSpace(config.bossName) ||
                config.maxHealth <= 0 ||
                config.battleDurationSeconds <= 0f ||
                config.partyAttackIntervalSeconds <= 0f ||
                config.bossAttackDamage <= 0)
            {
                throw new InvalidOperationException(
                    "Stage 10 Boss v001 resource is invalid.");
            }

            return config;
        }
    }
}
