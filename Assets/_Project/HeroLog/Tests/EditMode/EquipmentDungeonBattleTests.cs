using System;
using System.Collections.Generic;
using HeroLog.Acquisition;
using HeroLog.Combat;
using HeroLog.Party;
using HeroLog.Save;
using NUnit.Framework;

namespace HeroLog.Tests.EditMode
{
    public sealed class EquipmentDungeonBattleTests
    {
        [Test]
        public void Config_LoadsThreeWavesAndTenEnemies()
        {
            EquipmentDungeonBattleConfig config =
                EquipmentDungeonBattleConfig.Load();

            Assert.That(config.waves, Has.Length.EqualTo(3));
            Assert.That(
                config.waves[0].count +
                config.waves[1].count +
                config.waves[2].count,
                Is.EqualTo(10));
            Assert.That(config.durationSeconds, Is.EqualTo(60f));
        }

        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(10, 1)]
        [TestCase(11, 2)]
        [TestCase(39, 4)]
        [TestCase(70, 7)]
        [TestCase(999, 10)]
        public void Tier_UsesHighestClearedStage(
            int highestClearedStage,
            int expectedTier)
        {
            Assert.That(
                EquipmentDungeonBattleConfig.Load().CalculateTier(
                    highestClearedStage),
                Is.EqualTo(expectedTier));
        }

        [Test]
        public void TierOne_WaveStatsUseStageTenBaseValues()
        {
            EquipmentDungeonBattleConfig config =
                EquipmentDungeonBattleConfig.Load();

            Assert.That(config.GetReferenceStage(1), Is.EqualTo(10));
            Assert.That(config.GetMonsterHealth(1, 0), Is.EqualTo(114));
            Assert.That(config.GetMonsterHealth(1, 1), Is.EqualTo(143));
            Assert.That(config.GetMonsterHealth(1, 2), Is.EqualTo(684));
            Assert.That(config.GetMonsterAttackDamage(1, 0), Is.EqualTo(33));
            Assert.That(config.GetMonsterAttackDamage(1, 1), Is.EqualTo(44));
            Assert.That(config.GetMonsterAttackDamage(1, 2), Is.EqualTo(55));
        }

        [Test]
        public void RewardTables_SelectExpectedBoundaries()
        {
            EquipmentDungeonBattleConfig config =
                EquipmentDungeonBattleConfig.Load();

            Assert.That(
                EquipmentAcquisitionService.SelectDungeonRewardRarity(
                    config.GetRewardTable(1),
                    0.7799f),
                Is.EqualTo(EquipmentRarity.Rare));
            Assert.That(
                EquipmentAcquisitionService.SelectDungeonRewardRarity(
                    config.GetRewardTable(1),
                    0.78f),
                Is.EqualTo(EquipmentRarity.Epic));
            Assert.That(
                EquipmentAcquisitionService.SelectDungeonRewardRarity(
                    config.GetRewardTable(4),
                    0.92f),
                Is.EqualTo(EquipmentRarity.Legendary));
            Assert.That(
                EquipmentAcquisitionService.SelectDungeonRewardRarity(
                    config.GetRewardTable(7),
                    0.99f),
                Is.EqualTo(EquipmentRarity.Mythic));
        }

        [Test]
        public void Entry_LockedBeforeStageTen()
        {
            EquipmentDungeonRunPolicy policy = CreatePolicy();
            DungeonSaveData state = CreateDungeonState();

            EquipmentDungeonEntryResult result = policy.TryBegin(
                state,
                highestClearedStage: 9,
                EquipmentSlot.Weapon,
                Utc("2026-07-28T02:00:00Z"),
                "dungeon:locked");

            Assert.That(result.Status, Is.EqualTo(
                EquipmentDungeonEntryStatus.Locked));
            Assert.That(state.entryTickets, Is.EqualTo(3));
            Assert.That(state.hasPendingRun, Is.False);
        }

        [Test]
        public void Entry_ConsumesOneTicketAndPersistsSelection()
        {
            EquipmentDungeonRunPolicy policy = CreatePolicy();
            DungeonSaveData state = CreateDungeonState();

            EquipmentDungeonEntryResult result = policy.TryBegin(
                state,
                highestClearedStage: 11,
                EquipmentSlot.Ring,
                Utc("2026-07-28T02:00:00Z"),
                "dungeon:run:1");

            Assert.That(result.Started, Is.True);
            Assert.That(result.Tier, Is.EqualTo(2));
            Assert.That(state.entryTickets, Is.EqualTo(2));
            Assert.That(state.dailyUseCount, Is.EqualTo(1));
            Assert.That(state.selectedSlot, Is.EqualTo((int)EquipmentSlot.Ring));
            Assert.That(state.hasPendingRun, Is.True);
            Assert.That(state.entryConsumed, Is.True);
            Assert.That(state.resultCommitted, Is.False);
        }

        [Test]
        public void Entry_WithNoTicketsDoesNotMutateRun()
        {
            EquipmentDungeonRunPolicy policy = CreatePolicy();
            DungeonSaveData state = CreateDungeonState();
            state.entryTickets = 0;

            EquipmentDungeonEntryResult result = policy.TryBegin(
                state,
                highestClearedStage: 10,
                EquipmentSlot.Weapon,
                Utc("2026-07-28T02:00:00Z"),
                "dungeon:empty");

            Assert.That(result.Status, Is.EqualTo(
                EquipmentDungeonEntryStatus.NoTickets));
            Assert.That(state.dailyUseCount, Is.Zero);
            Assert.That(state.hasPendingRun, Is.False);
        }

        [Test]
        public void DailyReset_RefillsOnceAndNeverExceedsThree()
        {
            EquipmentDungeonRunPolicy policy = CreatePolicy();
            DungeonSaveData state = CreateDungeonState();
            state.entryTickets = 1;
            state.dailyUseCount = 2;
            state.dailyResetDateUtc = "2026-07-27";

            bool first = policy.RefreshDailyTickets(
                state,
                Utc("2026-07-28T00:00:01Z"));
            bool second = policy.RefreshDailyTickets(
                state,
                Utc("2026-07-28T23:59:59Z"));

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(state.entryTickets, Is.EqualTo(3));
            Assert.That(state.dailyUseCount, Is.Zero);
        }

        [Test]
        public void DailyReset_IsDeferredWhileRunIsPending()
        {
            EquipmentDungeonRunPolicy policy = CreatePolicy();
            DungeonSaveData state = CreateDungeonState();
            state.dailyResetDateUtc = "2026-07-27";
            state.entryTickets = 1;
            state.hasPendingRun = true;
            state.entryConsumed = true;

            bool reset = policy.RefreshDailyTickets(
                state,
                Utc("2026-07-28T00:00:01Z"));

            Assert.That(reset, Is.False);
            Assert.That(state.entryTickets, Is.EqualTo(1));
            Assert.That(state.dailyResetDateUtc, Is.EqualTo("2026-07-27"));
        }

        [Test]
        public void InterruptedRun_IsResolvedExactlyOnce()
        {
            EquipmentDungeonRunPolicy policy = CreatePolicy();
            DungeonSaveData state = CreateDungeonState();
            policy.TryBegin(
                state,
                10,
                EquipmentSlot.Weapon,
                Utc("2026-07-28T02:00:00Z"),
                "dungeon:interrupted");

            bool first = policy.ResolveInterrupted(state, out string runId);
            bool second = policy.ResolveInterrupted(state, out _);

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(runId, Is.EqualTo("dungeon:interrupted"));
            Assert.That(state.lastResultCode, Is.EqualTo(
                EquipmentDungeonRunPolicy.InterruptedResult));
            Assert.That(state.entryTickets, Is.EqualTo(2));
        }

        [Test]
        public void Battle_ClearsThreeWavesAndTenEnemies()
        {
            EquipmentDungeonBattleSimulation battle =
                new EquipmentDungeonBattleSimulation(
                    EquipmentDungeonBattleConfig.Load());
            battle.Start(1);

            int guard = 0;
            while (battle.IsRunning && guard++ < 100)
            {
                battle.Advance(0.8f, 10000);
            }

            Assert.That(battle.Outcome, Is.EqualTo(
                EquipmentDungeonBattleOutcome.Cleared));
            Assert.That(battle.TotalEnemiesDefeated, Is.EqualTo(10));
            Assert.That(battle.WaveNumber, Is.EqualTo(3));
        }

        [Test]
        public void Battle_TimesOutWithoutDamage()
        {
            EquipmentDungeonBattleSimulation battle =
                new EquipmentDungeonBattleSimulation(
                    EquipmentDungeonBattleConfig.Load());
            battle.Start(1);

            EquipmentDungeonBattleStepResult result =
                battle.Advance(60f, 0);

            Assert.That(result.TimedOut, Is.True);
            Assert.That(battle.Outcome, Is.EqualTo(
                EquipmentDungeonBattleOutcome.TimedOut));
        }

        [Test]
        public void Battle_LastEnemyAndTimerSameStepPrioritizesClear()
        {
            EquipmentDungeonBattleSimulation battle =
                new EquipmentDungeonBattleSimulation(
                    CreateSingleHitConfig());
            battle.Start(1);

            battle.Advance(0.55f, 100);
            battle.Advance(0.8f, 0);
            battle.Advance(0.55f, 100);
            battle.Advance(0.8f, 0);
            EquipmentDungeonBattleStepResult result =
                battle.Advance(57.3f, 100);

            Assert.That(result.Cleared, Is.True);
            Assert.That(result.TimedOut, Is.False);
            Assert.That(battle.Outcome, Is.EqualTo(
                EquipmentDungeonBattleOutcome.Cleared));
        }

        [Test]
        public void Battle_PartyDefeatStopsRun()
        {
            EquipmentDungeonBattleSimulation battle =
                new EquipmentDungeonBattleSimulation(
                    EquipmentDungeonBattleConfig.Load());
            battle.Start(1);

            Assert.That(battle.ReportPartyDefeated(), Is.True);
            Assert.That(battle.IsRunning, Is.False);
            Assert.That(battle.Outcome, Is.EqualTo(
                EquipmentDungeonBattleOutcome.PartyDefeated));
        }

        [Test]
        public void Reward_UsesSelectedSlotAndTierRarity()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentAcquisitionService service =
                new EquipmentAcquisitionService(
                    party,
                    EquipmentFlowConfig.Load(),
                    new FixedEquipmentRandom(
                        new[] { 0f, 0.99f },
                        new[] { 0 }));
            service.AutoDismantleMaximum = null;

            bool claimed = service.TryClaimEquipmentDungeonReward(
                EquipmentSlot.Necklace,
                tier: 10,
                "dungeon:reward:1",
                out EquipmentAcquisitionResult result);

            Assert.That(claimed, Is.True);
            Assert.That(result.Item.Slot, Is.EqualTo(EquipmentSlot.Necklace));
            Assert.That(result.Item.Rarity, Is.EqualTo(EquipmentRarity.Mythic));
        }

        [Test]
        public void Reward_DuplicateTransactionDoesNotGrantAgain()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentAcquisitionService service =
                new EquipmentAcquisitionService(
                    party,
                    EquipmentFlowConfig.Load(),
                    new FixedEquipmentRandom(
                        new[] { 0f, 0f },
                        new[] { 0 }));
            service.AutoDismantleMaximum = null;

            bool first = service.TryClaimEquipmentDungeonReward(
                EquipmentSlot.Weapon,
                1,
                "dungeon:same",
                out _);
            int inventoryCount =
                party.GetOwnedEquipment(AdventurerClass.Archer).Length;
            bool second = service.TryClaimEquipmentDungeonReward(
                EquipmentSlot.Weapon,
                1,
                "dungeon:same",
                out _);

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(
                party.GetOwnedEquipment(AdventurerClass.Archer).Length,
                Is.EqualTo(inventoryCount));
        }

        [Test]
        public void SchemaTwo_MigratesDungeonFieldsToVersionThree()
        {
            HeroLogSaveData data = HeroLogInitialSaveFactory.Create(
                "0.1.0",
                Utc("2026-07-28T02:00:00Z"));
            data.schemaVersion = 2;
            data.progress.dungeon.pendingTier = 99;
            data.progress.dungeon.pendingStartedAtUtc = null;
            data.progress.dungeon.lastResultCode = null;

            bool migrated = new HeroLogSaveMigrator().TryMigrate(
                data,
                out HeroLogSaveData result,
                out string error);

            Assert.That(migrated, Is.True, error);
            Assert.That(
                result.schemaVersion,
                Is.EqualTo(HeroLogSaveMigrator.CurrentSchemaVersion));
            Assert.That(result.progress.dungeon.pendingTier, Is.EqualTo(10));
            Assert.That(result.progress.dungeon.pendingStartedAtUtc, Is.Empty);
            Assert.That(result.progress.dungeon.lastResultCode, Is.Empty);
        }

        private static EquipmentDungeonRunPolicy CreatePolicy()
        {
            return new EquipmentDungeonRunPolicy(
                EquipmentDungeonBattleConfig.Load());
        }

        private static DungeonSaveData CreateDungeonState()
        {
            return new DungeonSaveData
            {
                selectedSlot = (int)EquipmentSlot.Weapon,
                entryTickets = 3,
                dailyResetDateUtc = "2026-07-28"
            };
        }

        private static DateTimeOffset Utc(string value)
        {
            return DateTimeOffset.Parse(value);
        }

        private static EquipmentDungeonBattleConfig CreateSingleHitConfig()
        {
            return new EquipmentDungeonBattleConfig
            {
                durationSeconds = 60f,
                waveTransitionSeconds = 0.8f,
                partyAttackIntervalSeconds = 0.55f,
                baseMonsterHealth = 1,
                monsterHealthPerStage = 0,
                baseMonsterAttackDamage = 1,
                monsterAttackDamagePerStage = 0,
                waves = new[]
                {
                    Wave("one"),
                    Wave("two"),
                    Wave("three")
                },
                rewardTables = new[]
                {
                    Reward(1, 3),
                    Reward(4, 6),
                    Reward(7, 10)
                }
            };
        }

        private static EquipmentDungeonWaveConfig Wave(string id)
        {
            return new EquipmentDungeonWaveConfig
            {
                monsterId = id,
                monsterName = id,
                count = 1,
                healthMultiplier = 1f,
                attackMultiplier = 1f,
                attackIntervalSeconds = 100f
            };
        }

        private static EquipmentDungeonRewardTable Reward(
            int minimum,
            int maximum)
        {
            return new EquipmentDungeonRewardTable
            {
                minimumTier = minimum,
                maximumTier = maximum,
                rare = 1f
            };
        }

        private sealed class FixedEquipmentRandom : IEquipmentRandom
        {
            private readonly Queue<float> floats;
            private readonly Queue<int> indices;

            public FixedEquipmentRandom(
                IEnumerable<float> floats,
                IEnumerable<int> indices)
            {
                this.floats = new Queue<float>(floats);
                this.indices = new Queue<int>(indices);
            }

            public float Next01()
            {
                return floats.Count > 0 ? floats.Dequeue() : 0f;
            }

            public int NextIndex(int exclusiveMaximum)
            {
                return indices.Count > 0
                    ? Math.Abs(indices.Dequeue()) % exclusiveMaximum
                    : 0;
            }
        }
    }
}
