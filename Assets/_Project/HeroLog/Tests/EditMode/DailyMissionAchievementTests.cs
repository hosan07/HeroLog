using System;
using HeroLog.Missions;
using HeroLog.Party;
using HeroLog.Pets;
using HeroLog.Save;
using NUnit.Framework;

namespace HeroLog.Tests.EditMode
{
    public sealed class DailyMissionAchievementTests
    {
        private DailyMissionAchievementConfig config;
        private DailyMissionAchievementService service;
        private DateTimeOffset now;

        [SetUp]
        public void SetUp()
        {
            config = DailyMissionAchievementConfig.Load();
            service = new DailyMissionAchievementService(config);
            now = new DateTimeOffset(
                2026,
                7,
                29,
                6,
                0,
                0,
                TimeSpan.Zero);
            service.Restore(new MissionSaveData(), now);
        }

        [Test]
        public void Config_LoadsExactV001Policy()
        {
            Assert.DoesNotThrow(config.ValidateOrThrow);
            Assert.That(config.unlockStage, Is.EqualTo(3));
            Assert.That(config.dailyMissions, Has.Length.EqualTo(8));
            Assert.That(config.activityMilestones, Has.Length.EqualTo(4));
            Assert.That(config.achievementSeries, Has.Length.EqualTo(8));
            Assert.That(
                config.GetDailyMission("daily_pet_summon_1")
                    .activityPoints,
                Is.EqualTo(10));
        }

        [Test]
        public void DailyProgress_IsLockedBeforeStageThree()
        {
            MissionEventResult result = service.RecordEvent(
                "monster_killed",
                10,
                "kill:locked",
                now,
                dailyUnlocked: false);

            Assert.That(result.Applied, Is.True);
            Assert.That(
                service.GetDailyProgress("daily_monster_kill_30"),
                Is.Zero);
            Assert.That(
                service.GetAchievementProgress("monster_killed"),
                Is.EqualTo(10));
        }

        [Test]
        public void SameEventId_IsAppliedOnlyOnce()
        {
            service.RecordEvent(
                "monster_killed",
                5,
                "kill:1",
                now,
                dailyUnlocked: true);
            MissionEventResult duplicate = service.RecordEvent(
                "monster_killed",
                5,
                "kill:1",
                now,
                dailyUnlocked: true);

            Assert.That(duplicate.Applied, Is.False);
            Assert.That(
                service.GetDailyProgress("daily_monster_kill_30"),
                Is.EqualTo(5));
            Assert.That(
                service.GetAchievementProgress("monster_killed"),
                Is.EqualTo(5));
        }

        [Test]
        public void UtcReset_ClearsOnlyDailyProgress()
        {
            service.RecordEvent(
                "monster_killed",
                30,
                "kill:day1",
                now,
                dailyUnlocked: true);

            DailyRefreshResult reset = service.RefreshDaily(
                now.AddDays(1),
                dailyUnlocked: true);

            Assert.That(reset.Reset, Is.True);
            Assert.That(
                service.GetDailyProgress("daily_monster_kill_30"),
                Is.Zero);
            Assert.That(
                service.GetAchievementProgress("monster_killed"),
                Is.EqualTo(30));
        }

        [Test]
        public void ClockRollback_DoesNotReverseDayOrReset()
        {
            service.RecordEvent(
                "monster_killed",
                4,
                "kill:future",
                now.AddHours(2),
                dailyUnlocked: true);
            string day = service.State.dailyDayKeyUtc;

            DailyRefreshResult result = service.RefreshDaily(
                now,
                dailyUnlocked: true);

            Assert.That(result.ClockRollbackDetected, Is.True);
            Assert.That(result.Reset, Is.False);
            Assert.That(service.State.dailyDayKeyUtc, Is.EqualTo(day));
            Assert.That(
                service.GetDailyProgress("daily_monster_kill_30"),
                Is.EqualTo(4));
        }

        [Test]
        public void ClaimDaily_AddsActivityOnlyWhenClaimed()
        {
            service.RecordEvent(
                "monster_killed",
                30,
                "kill:30",
                now,
                dailyUnlocked: true);

            Assert.That(service.ActivityPoints, Is.Zero);
            MissionClaimResult claim = service.ClaimDailyMission(
                "daily_monster_kill_30",
                highestClearedStage: 3,
                now);

            Assert.That(claim.Succeeded, Is.True);
            Assert.That(claim.Rewards.Gold, Is.EqualTo(1000));
            Assert.That(service.ActivityPoints, Is.EqualTo(15));
        }

        [Test]
        public void ClaimDaily_IsIdempotent()
        {
            service.RecordEvent(
                "boss_defeated",
                1,
                "boss:1",
                now,
                dailyUnlocked: true);
            MissionClaimResult first = service.ClaimDailyMission(
                "daily_boss_defeat_1",
                3,
                now);
            MissionClaimResult second = service.ClaimDailyMission(
                "daily_boss_defeat_1",
                3,
                now);

            Assert.That(first.Succeeded, Is.True);
            Assert.That(
                second.Status,
                Is.EqualTo(MissionClaimStatus.AlreadyClaimed));
            Assert.That(
                service.State.recentClaimTransactionIds,
                Has.Exactly(1).EqualTo(
                    "daily:2026-07-29:daily_boss_defeat_1"));
        }

        [Test]
        public void Milestone_DoesNotAutoClaimLowerTier()
        {
            CompleteAndClaim("daily_boss_defeat_1", "boss_defeated", 1);

            MissionClaimResult milestone = service.ClaimActivityMilestone(
                "daily_activity_20",
                3,
                now);

            Assert.That(milestone.Succeeded, Is.True);
            Assert.That(
                service.IsMilestoneClaimed("daily_activity_50"),
                Is.False);
        }

        [Test]
        public void ClaimAll_ReachesOneHundredWithoutPetSummon()
        {
            for (int index = 0; index < config.dailyMissions.Length; index++)
            {
                DailyMissionDefinition mission =
                    config.dailyMissions[index];
                if (mission.missionId == "daily_pet_summon_1")
                {
                    continue;
                }

                service.RecordEvent(
                    mission.eventType,
                    mission.target,
                    $"event:{mission.missionId}",
                    now,
                    dailyUnlocked: true);
            }

            MissionClaimResult result = service.ClaimAllDaily(
                3,
                now);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(service.ActivityPoints, Is.EqualTo(110));
            Assert.That(
                service.IsMilestoneClaimed("daily_activity_100"),
                Is.True);
            Assert.That(result.Rewards.Diamonds, Is.EqualTo(60));
        }

        [Test]
        public void AchievementProgress_NeverResets()
        {
            service.RecordEvent(
                "boss_defeated",
                1,
                "boss:achievement",
                now,
                dailyUnlocked: true);
            service.RefreshDaily(now.AddDays(3), dailyUnlocked: true);

            Assert.That(
                service.GetAchievementProgress("boss_defeated"),
                Is.EqualTo(1));
            MissionClaimResult claim = service.ClaimAchievement(
                "achievement_boss_defeat_tier_1");
            Assert.That(claim.Rewards.Diamonds, Is.EqualTo(30));
        }

        [Test]
        public void UniquePetCounter_UsesMaximumNotAddition()
        {
            service.RecordEvent(
                "unique_pets_owned",
                4,
                "pets:4",
                now,
                dailyUnlocked: true,
                useMaximum: true);
            service.RecordEvent(
                "unique_pets_owned",
                2,
                "pets:2",
                now,
                dailyUnlocked: true,
                useMaximum: true);

            Assert.That(
                service.GetAchievementProgress("unique_pets_owned"),
                Is.EqualTo(4));
        }

        [Test]
        public void RecentEventIds_AreBoundedToOneHundredTwentyEight()
        {
            for (int index = 0; index < 140; index++)
            {
                service.RecordEvent(
                    "monster_killed",
                    1,
                    $"kill:{index}",
                    now,
                    dailyUnlocked: true);
            }

            Assert.That(service.State.recentEventIds, Has.Length.EqualTo(128));
            Assert.That(service.State.recentEventIds[0], Is.EqualTo("kill:12"));
        }

        [Test]
        public void Capture_ReturnsDeepCopy()
        {
            service.RecordEvent(
                "monster_killed",
                7,
                "capture:deep-copy",
                now,
                dailyUnlocked: true);

            MissionSaveData captured = service.Capture();
            captured.dailyProgress[0].value = 999;
            captured.recentEventIds[0] = "changed";

            Assert.That(
                service.GetDailyProgress("daily_monster_kill_30"),
                Is.EqualTo(7));
            Assert.That(
                service.State.recentEventIds[0],
                Is.EqualTo("capture:deep-copy"));
        }

        [Test]
        public void MissionRewardCurrencies_CanBeGrantedToExistingModels()
        {
            AdventurerParty party = new AdventurerParty();
            PetCollectionService pets = new PetCollectionService(
                PetGachaGrowthConfig.Load());

            party.GrantForgeDust(80);
            pets.GrantCompanionEssence(70);

            Assert.That(party.ForgeDust, Is.EqualTo(80));
            Assert.That(pets.CompanionEssence, Is.EqualTo(70));
        }

        [Test]
        public void ClaimableCount_IncludesDailyMilestonesAndAchievements()
        {
            DailyMissionDefinition boss =
                config.GetDailyMission("daily_boss_defeat_1");
            service.RecordEvent(
                boss.eventType,
                boss.target,
                "claimable:boss",
                now,
                dailyUnlocked: true);
            service.ClaimDailyMission(
                boss.missionId,
                highestClearedStage: 3,
                now);

            Assert.That(
                service.GetClaimableCount(highestClearedStage: 3),
                Is.EqualTo(2));
        }

        [Test]
        public void Restore_IgnoresUnknownIdsWithoutResettingValidData()
        {
            service.Restore(
                new MissionSaveData
                {
                    dailyProgress = new[]
                    {
                        new MissionProgressSaveRecord
                        {
                            missionId = "unknown",
                            value = 999
                        },
                        new MissionProgressSaveRecord
                        {
                            missionId = "daily_monster_kill_30",
                            value = 12
                        }
                    },
                    claimedAchievementTierIds = new[]
                    {
                        "unknown_tier",
                        "achievement_boss_defeat_tier_1"
                    }
                },
                now);

            Assert.That(service.State.dailyProgress, Has.Length.EqualTo(1));
            Assert.That(
                service.GetDailyProgress("daily_monster_kill_30"),
                Is.EqualTo(12));
            Assert.That(
                service.State.claimedAchievementTierIds,
                Is.EqualTo(new[]
                {
                    "achievement_boss_defeat_tier_1"
                }));
        }

        [Test]
        public void V5Migration_SeedsSafeAchievementMinimums()
        {
            HeroLogSaveData save = HeroLogInitialSaveFactory.Create(
                "test",
                now);
            save.schemaVersion = 5;
            save.progress.highestClearedStage = 12;
            save.progress.bossRewardStageIds = new[] { "1-10" };
            save.progress.dungeon.lastResultCode =
                EquipmentDungeonRunPolicy.ClearResult;
            save.progress.party.adventurers = new[]
            {
                new AdventurerProgressSaveRecord
                {
                    adventurerClass = AdventurerClass.Archer.ToString(),
                    level = 4,
                    isUnlocked = true,
                    isDeployed = true
                }
            };
            save.progress.missions = null;

            bool migrated = new HeroLogSaveMigrator().TryMigrate(
                save,
                out HeroLogSaveData result,
                out string error);

            Assert.That(migrated, Is.True, error);
            Assert.That(
                result.schemaVersion,
                Is.EqualTo(HeroLogSaveMigrator.CurrentSchemaVersion));
            Assert.That(result.progress.missions, Is.Not.Null);
            Assert.That(
                GetSeed(result, "main_stage_cleared"),
                Is.EqualTo(12));
            Assert.That(GetSeed(result, "boss_defeated"), Is.EqualTo(1));
            Assert.That(
                GetSeed(result, "equipment_dungeon_cleared"),
                Is.EqualTo(1));
            Assert.That(GetSeed(result, "growth_level_up"), Is.EqualTo(3));
        }

        private void CompleteAndClaim(
            string missionId,
            string eventType,
            long amount)
        {
            service.RecordEvent(
                eventType,
                amount,
                $"event:{missionId}",
                now,
                dailyUnlocked: true);
            Assert.That(
                service.ClaimDailyMission(missionId, 3, now).Succeeded,
                Is.True);
        }

        private static long GetSeed(
            HeroLogSaveData save,
            string counterId)
        {
            AchievementProgressSaveRecord[] records =
                save.progress.missions.achievementProgress;
            for (int index = 0; index < records.Length; index++)
            {
                if (records[index].counterId == counterId)
                {
                    return records[index].value;
                }
            }

            return -1;
        }
    }
}
