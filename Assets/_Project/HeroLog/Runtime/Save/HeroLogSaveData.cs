using System;
using HeroLog.Acquisition;
using HeroLog.Missions;
using HeroLog.Party;
using HeroLog.Pets;
using HeroLog.Skills;

namespace HeroLog.Save
{
    [Serializable]
    public sealed class HeroLogSaveData
    {
        public int schemaVersion = HeroLogSaveMigrator.CurrentSchemaVersion;
        public long revision;
        public string appVersion = string.Empty;
        public string createdAtUtc = string.Empty;
        public string savedAtUtc = string.Empty;
        public string lastActiveAtUtc = string.Empty;
        public string checksum = string.Empty;
        public HeroLogProgressData progress = new HeroLogProgressData();
    }

    [Serializable]
    public sealed class HeroLogProgressData
    {
        public string localPlayerId = string.Empty;
        public int gold;
        public int diamonds;
        public int currentStage = 1;
        public int highestClearedStage;
        public int safeStage = 1;
        public string[] clearedStageIds = Array.Empty<string>();
        public string[] bossRewardStageIds = Array.Empty<string>();
        public AdventurerPartySaveData party = new AdventurerPartySaveData();
        public EquipmentFlowSaveData equipmentFlow =
            new EquipmentFlowSaveData();
        public DungeonSaveData dungeon = new DungeonSaveData();
        public PetSaveData pets = new PetSaveData();
        public AdventurerSkillLoadoutSaveData skills =
            new AdventurerSkillLoadoutSaveData();
        public MissionSaveData missions = new MissionSaveData();
        public string selectedGrowthClass = AdventurerClass.Archer.ToString();
        public string selectedEquipmentClass =
            AdventurerClass.Archer.ToString();
        public string[] recentRewardTransactionIds = Array.Empty<string>();
        public string lastLoginAtUtc = string.Empty;
        public string lastOfflineSettlementAtUtc = string.Empty;
    }

    [Serializable]
    public sealed class DungeonSaveData
    {
        public int selectedSlot;
        public int entryTickets = 3;
        public int dailyUseCount;
        public string dailyResetDateUtc = string.Empty;
        public bool hasPendingRun;
        public bool entryConsumed;
        public bool resultCommitted;
        public string pendingTransactionId = string.Empty;
        public int pendingTier;
        public string pendingStartedAtUtc = string.Empty;
        public string lastResultCode = string.Empty;
        public GoldMineSaveData goldMine = new GoldMineSaveData();
    }

    [Serializable]
    public sealed class GoldMineSaveData
    {
        public string lastResetUtcDay = string.Empty;
        public int remainingEntries = 2;
        public string pendingRunId = string.Empty;
        public int pendingTier;
        public string pendingStartedAtUtc = string.Empty;
        public int pendingClearedWave;
        public int pendingCheckpointGold;
        public string lastResultCode = string.Empty;
        public string[] recentTransactionIds = Array.Empty<string>();

        public bool HasPendingRun =>
            !string.IsNullOrWhiteSpace(pendingRunId);
    }

    [Serializable]
    public sealed class HeroLogSettingsData
    {
        public string language = "ko";
        public float masterVolume = 1f;
        public float musicVolume = 0.8f;
        public float effectVolume = 1f;
        public bool vibration = true;
        public bool notifications = true;
        public bool reduceMotion;
    }

    public static class HeroLogInitialSaveFactory
    {
        public static HeroLogSaveData Create(
            string appVersion,
            DateTimeOffset now)
        {
            string utc = now.UtcDateTime.ToString("O");
            return new HeroLogSaveData
            {
                schemaVersion = HeroLogSaveMigrator.CurrentSchemaVersion,
                revision = 0,
                appVersion = appVersion ?? string.Empty,
                createdAtUtc = utc,
                savedAtUtc = utc,
                lastActiveAtUtc = utc,
                progress = new HeroLogProgressData
                {
                    localPlayerId = Guid.NewGuid().ToString("N"),
                    currentStage = 1,
                    highestClearedStage = 0,
                    safeStage = 1,
                    lastLoginAtUtc = utc,
                    lastOfflineSettlementAtUtc = utc,
                    dungeon = new DungeonSaveData
                    {
                        selectedSlot = (int)EquipmentSlot.Weapon,
                        entryTickets = 3,
                        dailyResetDateUtc =
                            now.UtcDateTime.ToString("yyyy-MM-dd"),
                        goldMine = new GoldMineSaveData
                        {
                            lastResetUtcDay =
                                now.UtcDateTime.ToString("yyyy-MM-dd"),
                            remainingEntries = 2
                        }
                    }
                }
            };
        }
    }
}
