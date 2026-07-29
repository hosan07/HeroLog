using System;

namespace HeroLog.Save
{
    public sealed class HeroLogSaveMigrator
    {
        public const int CurrentSchemaVersion = 5;

        public bool TryMigrate(
            HeroLogSaveData data,
            out HeroLogSaveData migrated,
            out string error)
        {
            migrated = data;
            if (data == null)
            {
                error = "마이그레이션할 저장 데이터가 없습니다.";
                return false;
            }

            if (data.schemaVersion > CurrentSchemaVersion)
            {
                error = "저장 데이터가 앱보다 새로운 버전입니다.";
                return false;
            }

            while (migrated.schemaVersion < CurrentSchemaVersion)
            {
                switch (migrated.schemaVersion)
                {
                    case 0:
                        MigrateV0ToV1(migrated);
                        break;
                    case 1:
                        MigrateV1ToV2(migrated);
                        break;
                    case 2:
                        MigrateV2ToV3(migrated);
                        break;
                    case 3:
                        MigrateV3ToV4(migrated);
                        break;
                    case 4:
                        MigrateV4ToV5(migrated);
                        break;
                    default:
                        error =
                            $"지원하지 않는 schema {migrated.schemaVersion}입니다.";
                        return false;
                }
            }

            error = string.Empty;
            return true;
        }

        private static void MigrateV0ToV1(HeroLogSaveData data)
        {
            data.progress ??= new HeroLogProgressData();
            data.progress.party ??=
                new HeroLog.Party.AdventurerPartySaveData();
            data.progress.equipmentFlow ??=
                new HeroLog.Acquisition.EquipmentFlowSaveData();
            data.progress.dungeon ??= new DungeonSaveData();
            data.progress.clearedStageIds ??= Array.Empty<string>();
            data.progress.bossRewardStageIds ??= Array.Empty<string>();
            data.progress.recentRewardTransactionIds ??=
                Array.Empty<string>();
            if (data.progress.currentStage < 1)
            {
                data.progress.currentStage = 1;
            }

            if (data.progress.safeStage < 1)
            {
                data.progress.safeStage = 1;
            }

            data.schemaVersion = 1;
        }

        private static void MigrateV1ToV2(HeroLogSaveData data)
        {
            HeroLog.Party.EquipmentInventorySaveData inventory =
                data.progress?.equipmentFlow?.equipment;
            HeroLog.Party.EquipmentOwnedSaveRecord[] records =
                inventory?.ownedItems;
            if (records != null)
            {
                HeroLog.Party.EquipmentForgeConfig config =
                    HeroLog.Party.EquipmentForgeConfig.Load();
                for (int index = 0; index < records.Length; index++)
                {
                    HeroLog.Party.EquipmentOwnedSaveRecord record =
                        records[index];
                    if (record == null ||
                        !Enum.TryParse(
                            record.rarity,
                            ignoreCase: false,
                            out HeroLog.Party.EquipmentRarity rarity) ||
                        !Enum.IsDefined(
                            typeof(HeroLog.Party.EquipmentRarity),
                            rarity))
                    {
                        continue;
                    }

                    int cap =
                        config.GetRule(rarity).enhancementCap;
                    record.enhancementLevel = Math.Min(
                        cap,
                        Math.Max(0, record.enhancementLevel));
                    record.promotionFailureCount = Math.Min(
                        config.GetGuaranteedFailureCount(rarity),
                        Math.Max(0, record.promotionFailureCount));
                }
            }

            data.schemaVersion = 2;
        }

        private static void MigrateV2ToV3(HeroLogSaveData data)
        {
            data.progress ??= new HeroLogProgressData();
            data.progress.dungeon ??= new DungeonSaveData();
            DungeonSaveData dungeon = data.progress.dungeon;
            dungeon.pendingTier = Math.Min(
                10,
                Math.Max(0, dungeon.pendingTier));
            dungeon.pendingStartedAtUtc ??= string.Empty;
            dungeon.lastResultCode ??= string.Empty;
            data.schemaVersion = 3;
        }

        private static void MigrateV3ToV4(HeroLogSaveData data)
        {
            data.progress ??= new HeroLogProgressData();
            data.progress.pets ??=
                new HeroLog.Pets.PetSaveData();
            HeroLog.Pets.PetSaveData pets =
                data.progress.pets;
            pets.ownedPets ??=
                Array.Empty<HeroLog.Pets.OwnedPetSaveRecord>();
            pets.equippedPetId ??= string.Empty;
            pets.pendingTransactionId ??= string.Empty;
            pets.pendingSummonType ??= string.Empty;
            pets.pendingCatalogVersion ??= string.Empty;
            pets.pendingSeed ??= string.Empty;
            pets.pendingResultPetIds ??= Array.Empty<string>();
            pets.pendingResultWasDuplicate ??= Array.Empty<bool>();
            pets.pendingResultEssence ??= Array.Empty<int>();
            pets.pendingCreatedAtUtc ??= string.Empty;
            pets.lastResultCode ??= string.Empty;
            pets.recentGachaTransactionIds ??= Array.Empty<string>();
            data.schemaVersion = 4;
        }

        private static void MigrateV4ToV5(HeroLogSaveData data)
        {
            data.progress ??= new HeroLogProgressData();
            data.progress.skills ??=
                new HeroLog.Skills.AdventurerSkillLoadoutSaveData();
            data.progress.skills.adventurerSkillLoadouts ??=
                Array.Empty<
                    HeroLog.Skills.AdventurerSkillLoadoutSaveRecord>();
            data.schemaVersion = 5;
        }
    }
}
