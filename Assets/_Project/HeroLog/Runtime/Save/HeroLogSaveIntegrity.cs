using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using HeroLog.Acquisition;
using HeroLog.Missions;
using HeroLog.Party;
using HeroLog.Pets;
using HeroLog.Skills;
using UnityEngine;

namespace HeroLog.Save
{
    public static class HeroLogSaveIntegrity
    {
        public static string ComputeChecksum(HeroLogSaveData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            string previous = data.checksum;
            data.checksum = string.Empty;
            string canonicalJson = JsonUtility.ToJson(data);
            data.checksum = previous;

            using (SHA256 sha = SHA256.Create())
            {
                byte[] digest = sha.ComputeHash(
                    Encoding.UTF8.GetBytes(canonicalJson));
                StringBuilder builder = new StringBuilder(digest.Length * 2);
                for (int index = 0; index < digest.Length; index++)
                {
                    builder.Append(digest[index].ToString("x2"));
                }

                return builder.ToString();
            }
        }

        public static bool HasValidChecksum(HeroLogSaveData data)
        {
            return data != null &&
                !string.IsNullOrWhiteSpace(data.checksum) &&
                string.Equals(
                    data.checksum,
                    ComputeChecksum(data),
                    StringComparison.Ordinal);
        }
    }

    public static class HeroLogSaveValidator
    {
        public static bool TryValidate(
            HeroLogSaveData data,
            out string error)
        {
            if (data == null || data.progress == null)
            {
                error = "저장 데이터 본문이 없습니다.";
                return false;
            }

            HeroLogProgressData progress = data.progress;
            if (data.revision < 0 ||
                progress.gold < 0 ||
                progress.diamonds < 0)
            {
                error = "재화 또는 revision이 음수입니다.";
                return false;
            }

            if (progress.currentStage < 1 ||
                progress.highestClearedStage < 0 ||
                progress.safeStage < 1 ||
                progress.safeStage > progress.currentStage ||
                progress.currentStage > progress.highestClearedStage + 1)
            {
                error = "스테이지 진행 관계가 올바르지 않습니다.";
                return false;
            }

            if (!HasUniqueNonEmpty(progress.clearedStageIds) ||
                !HasUniqueNonEmpty(progress.bossRewardStageIds) ||
                !HasUniqueNonEmpty(progress.recentRewardTransactionIds))
            {
                error = "클리어 또는 보상 거래 식별자가 중복되었습니다.";
                return false;
            }

            if (!ValidateParty(progress.party, out error) ||
                !ValidateEquipment(progress.equipmentFlow, out error) ||
                !ValidateDungeon(progress.dungeon, out error) ||
                !ValidatePets(progress.pets, out error) ||
                !ValidateSkills(progress.skills, out error) ||
                !ValidateMissions(progress.missions, out error))
            {
                return false;
            }

            error = string.Empty;
            return true;
        }

        private static bool ValidateParty(
            AdventurerPartySaveData party,
            out string error)
        {
            if (party == null || party.adventurers == null)
            {
                error = "모험가 저장 데이터가 없습니다.";
                return false;
            }

            HashSet<string> classes = new HashSet<string>();
            for (int index = 0; index < party.adventurers.Length; index++)
            {
                AdventurerProgressSaveRecord record =
                    party.adventurers[index];
                if (record == null ||
                    string.IsNullOrWhiteSpace(record.adventurerClass) ||
                    !classes.Add(record.adventurerClass) ||
                    record.level < 1 ||
                    record.experience < 0 ||
                    record.permanentGrowthCount < 0 ||
                    record.permanentAttack < 0 ||
                    record.permanentMaxHealth < 0 ||
                    (record.isDeployed && !record.isUnlocked))
                {
                    error = "모험가 레벨·성장·편성 상태가 올바르지 않습니다.";
                    return false;
                }
            }

            error = string.Empty;
            return true;
        }

        private static bool ValidateEquipment(
            EquipmentFlowSaveData flow,
            out string error)
        {
            EquipmentInventorySaveData inventory = flow?.equipment;
            if (inventory == null || inventory.forgeDust < 0 ||
                inventory.ownedItems == null)
            {
                error = "장비 인벤토리 상태가 올바르지 않습니다.";
                return false;
            }

            HashSet<string> itemIds = new HashSet<string>();
            HashSet<string> equippedSlots = new HashSet<string>();
            EquipmentForgeConfig forgeConfig =
                EquipmentForgeConfig.Load();
            for (int index = 0;
                 index < inventory.ownedItems.Length;
                 index++)
            {
                EquipmentOwnedSaveRecord item =
                    inventory.ownedItems[index];
                if (item == null ||
                    string.IsNullOrWhiteSpace(item.itemId) ||
                    !itemIds.Add(item.itemId) ||
                    !Enum.TryParse(
                        item.rarity,
                        ignoreCase: false,
                        out EquipmentRarity rarity) ||
                    !Enum.IsDefined(
                        typeof(EquipmentRarity),
                        rarity))
                {
                    error = "장비 ID 또는 강화 수치가 올바르지 않습니다.";
                    return false;
                }

                EquipmentForgeRarityRule forgeRule =
                    forgeConfig.GetRule(rarity);
                if (item.enhancementLevel < 0 ||
                    item.enhancementLevel >
                    forgeRule.enhancementCap ||
                    item.promotionFailureCount < 0 ||
                    item.promotionFailureCount >
                    forgeConfig.GetGuaranteedFailureCount(rarity))
                {
                    error = "장비 강화·승급 보정 수치가 올바르지 않습니다.";
                    return false;
                }

                if (item.isEquipped)
                {
                    string slotKey =
                        $"{item.requiredClass}:{item.equippedSlot}";
                    if (string.IsNullOrWhiteSpace(item.equippedSlot) ||
                        !equippedSlots.Add(slotKey))
                    {
                        error = "한 슬롯에 장비가 중복 장착되었습니다.";
                        return false;
                    }
                }
            }

            error = string.Empty;
            return true;
        }

        private static bool ValidateDungeon(
            DungeonSaveData dungeon,
            out string error)
        {
            if (dungeon == null ||
                dungeon.entryTickets < 0 ||
                dungeon.dailyUseCount < 0 ||
                dungeon.selectedSlot < 0 ||
                dungeon.selectedSlot >= AdventurerEquipment.Slots.Count ||
                dungeon.entryTickets > 3 ||
                dungeon.pendingTier < 0 ||
                dungeon.pendingTier > 10 ||
                (dungeon.hasPendingRun &&
                 (dungeon.pendingTier < 1 ||
                  string.IsNullOrWhiteSpace(
                      dungeon.pendingTransactionId) ||
                  string.IsNullOrWhiteSpace(
                      dungeon.pendingStartedAtUtc))) ||
                (!string.IsNullOrWhiteSpace(dungeon.lastResultCode) &&
                 !EquipmentDungeonRunPolicy.IsValidResultCode(
                     dungeon.lastResultCode)) ||
                (dungeon.resultCommitted && !dungeon.entryConsumed))
            {
                error = "장비 던전 상태가 올바르지 않습니다.";
                return false;
            }

            if (!ValidateGoldMine(dungeon.goldMine, out error))
            {
                return false;
            }

            error = string.Empty;
            return true;
        }

        private static bool ValidateGoldMine(
            GoldMineSaveData goldMine,
            out string error)
        {
            if (goldMine == null ||
                goldMine.remainingEntries < 0 ||
                goldMine.remainingEntries > 2 ||
                goldMine.pendingTier < 0 ||
                goldMine.pendingTier > 10 ||
                goldMine.pendingClearedWave < 0 ||
                goldMine.pendingClearedWave > 3 ||
                goldMine.pendingCheckpointGold < 0 ||
                goldMine.recentTransactionIds == null ||
                goldMine.recentTransactionIds.Length > 64 ||
                !HasUniqueNonEmpty(goldMine.recentTransactionIds) ||
                (!string.IsNullOrWhiteSpace(
                    goldMine.lastResultCode) &&
                 !GoldMineRunPolicy.IsValidResultCode(
                     goldMine.lastResultCode)))
            {
                error = "골드 광산 저장 상태가 올바르지 않습니다.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(
                    goldMine.lastResetUtcDay) &&
                !DateTime.TryParseExact(
                    goldMine.lastResetUtcDay,
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out _))
            {
                error = "골드 광산 UTC 날짜가 올바르지 않습니다.";
                return false;
            }

            if (goldMine.HasPendingRun &&
                (goldMine.pendingTier < 1 ||
                 string.IsNullOrWhiteSpace(
                     goldMine.pendingStartedAtUtc) ||
                 !DateTimeOffset.TryParse(
                     goldMine.pendingStartedAtUtc,
                     out _)))
            {
                error = "골드 광산 pending 상태가 올바르지 않습니다.";
                return false;
            }

            error = string.Empty;
            return true;
        }

        private static bool ValidatePets(
            PetSaveData pets,
            out string error)
        {
            if (pets == null ||
                pets.ownedPets == null ||
                pets.companionEssence < 0 ||
                pets.pullsSinceEpicOrHigher < 0 ||
                pets.pullsSinceLegendaryOrHigher < 0 ||
                pets.recentGachaTransactionIds == null ||
                pets.recentGachaTransactionIds.Length > 64 ||
                !HasUniqueNonEmpty(
                    pets.recentGachaTransactionIds))
            {
                error = "펫 저장 데이터가 올바르지 않습니다.";
                return false;
            }

            PetGachaGrowthConfig config;
            try
            {
                config = PetGachaGrowthConfig.Load();
            }
            catch (Exception)
            {
                error = "펫 카탈로그를 불러올 수 없습니다.";
                return false;
            }

            HashSet<string> ownedIds =
                new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0; index < pets.ownedPets.Length; index++)
            {
                OwnedPetSaveRecord record = pets.ownedPets[index];
                if (record == null ||
                    !config.TryGetPet(record.petId, out _) ||
                    !ownedIds.Add(record.petId) ||
                    record.level < 1 ||
                    record.level > config.maximumLevel)
                {
                    error = "펫 보유 목록 또는 레벨이 올바르지 않습니다.";
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(pets.equippedPetId) &&
                !ownedIds.Contains(pets.equippedPetId))
            {
                error = "대표 펫이 보유 목록에 없습니다.";
                return false;
            }

            error = string.Empty;
            return true;
        }

        private static bool ValidateMissions(
            MissionSaveData missions,
            out string error)
        {
            if (missions == null ||
                missions.dailyProgress == null ||
                missions.claimedDailyMissionIds == null ||
                missions.claimedDailyMilestoneIds == null ||
                missions.achievementProgress == null ||
                missions.claimedAchievementTierIds == null ||
                missions.recentEventIds == null ||
                missions.recentClaimTransactionIds == null ||
                missions.recentEventIds.Length > 128 ||
                missions.recentClaimTransactionIds.Length > 64 ||
                !HasUniqueNonEmpty(missions.claimedDailyMissionIds) ||
                !HasUniqueNonEmpty(missions.claimedDailyMilestoneIds) ||
                !HasUniqueNonEmpty(
                    missions.claimedAchievementTierIds) ||
                !HasUniqueNonEmpty(missions.recentEventIds) ||
                !HasUniqueNonEmpty(
                    missions.recentClaimTransactionIds))
            {
                error = "일일 임무·업적 저장 목록이 올바르지 않습니다.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(
                    missions.dailyDayKeyUtc) &&
                !DateTime.TryParseExact(
                    missions.dailyDayKeyUtc,
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out _))
            {
                error = "일일 임무 UTC 날짜가 올바르지 않습니다.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(missions.lastSeenAtUtc) &&
                !DateTimeOffset.TryParse(
                    missions.lastSeenAtUtc,
                    out _))
            {
                error = "일일 임무 마지막 시간이 올바르지 않습니다.";
                return false;
            }

            HashSet<string> dailyIds =
                new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0;
                 index < missions.dailyProgress.Length;
                 index++)
            {
                MissionProgressSaveRecord record =
                    missions.dailyProgress[index];
                if (record == null ||
                    string.IsNullOrWhiteSpace(record.missionId) ||
                    !dailyIds.Add(record.missionId) ||
                    record.value < 0)
                {
                    error = "일일 임무 진행도가 올바르지 않습니다.";
                    return false;
                }
            }

            HashSet<string> counterIds =
                new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0;
                 index < missions.achievementProgress.Length;
                 index++)
            {
                AchievementProgressSaveRecord record =
                    missions.achievementProgress[index];
                if (record == null ||
                    string.IsNullOrWhiteSpace(record.counterId) ||
                    !counterIds.Add(record.counterId) ||
                    record.value < 0)
                {
                    error = "업적 누적 진행도가 올바르지 않습니다.";
                    return false;
                }
            }

            error = string.Empty;
            return true;
        }

        private static bool ValidateSkills(
            AdventurerSkillLoadoutSaveData skills,
            out string error)
        {
            if (skills == null ||
                skills.adventurerSkillLoadouts == null)
            {
                error = "대표 전투 스킬 저장 데이터가 없습니다.";
                return false;
            }

            HashSet<string> heroes =
                new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0;
                 index < skills.adventurerSkillLoadouts.Length;
                 index++)
            {
                AdventurerSkillLoadoutSaveRecord record =
                    skills.adventurerSkillLoadouts[index];
                if (record == null ||
                    string.IsNullOrWhiteSpace(record.heroId) ||
                    !heroes.Add(record.heroId) ||
                    record.unlockedSkillIds == null ||
                    record.skillLevels == null ||
                    !Enum.TryParse(
                        record.heroId,
                        ignoreCase: false,
                        out AdventurerClass heroClass) ||
                    !Enum.IsDefined(
                        typeof(AdventurerClass),
                        heroClass))
                {
                    error = "대표 전투 스킬 모험가 상태가 올바르지 않습니다.";
                    return false;
                }

                HashSet<string> unlocked =
                    new HashSet<string>(StringComparer.Ordinal);
                for (int skillIndex = 0;
                     skillIndex < record.unlockedSkillIds.Length;
                     skillIndex++)
                {
                    string skillId =
                        record.unlockedSkillIds[skillIndex];
                    if (string.IsNullOrWhiteSpace(skillId) ||
                        !unlocked.Add(skillId))
                    {
                        error = "대표 전투 스킬 해금 목록이 올바르지 않습니다.";
                        return false;
                    }
                }

                HashSet<string> levels =
                    new HashSet<string>(StringComparer.Ordinal);
                for (int skillIndex = 0;
                     skillIndex < record.skillLevels.Length;
                     skillIndex++)
                {
                    SkillLevelSaveRecord level =
                        record.skillLevels[skillIndex];
                    if (level == null ||
                        string.IsNullOrWhiteSpace(level.skillId) ||
                        !levels.Add(level.skillId) ||
                        level.level < 1)
                    {
                        error = "대표 전투 스킬 레벨이 올바르지 않습니다.";
                        return false;
                    }
                }
            }

            error = string.Empty;
            return true;
        }

        private static bool HasUniqueNonEmpty(string[] values)
        {
            if (values == null)
            {
                return false;
            }

            HashSet<string> unique = new HashSet<string>();
            for (int index = 0; index < values.Length; index++)
            {
                if (string.IsNullOrWhiteSpace(values[index]) ||
                    !unique.Add(values[index]))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
