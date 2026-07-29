using System;
using System.IO;
using HeroLog.Combat;
using HeroLog.Party;
using HeroLog.Save;
using NUnit.Framework;

namespace HeroLog.Tests.EditMode
{
    public sealed class GoldMineBattleTests
    {
        [Test]
        public void Config_LoadsAndValidatesJsonCatalog()
        {
            GoldMineBattleConfig config =
                GoldMineBattleConfig.Load();

            Assert.That(config.version, Is.EqualTo("v001"));
            Assert.That(config.waves.Length, Is.EqualTo(3));
            Assert.That(config.rewardGoldByTier.Length, Is.EqualTo(10));
            Assert.That(config.recentTransactionMaximum, Is.EqualTo(64));
        }

        [TestCase(15, 1)]
        [TestCase(24, 1)]
        [TestCase(25, 2)]
        [TestCase(34, 2)]
        [TestCase(35, 3)]
        [TestCase(104, 9)]
        [TestCase(105, 10)]
        [TestCase(999, 10)]
        public void Tier_UsesHighestStageBoundary(
            int highestStage,
            int expected)
        {
            Assert.That(
                GoldMineBattleConfig.Load()
                    .CalculateTier(highestStage),
                Is.EqualTo(expected));
        }

        [Test]
        public void Checkpoints_UseTwentyFiveThirtyFortyFiveAndCorrectRemainder()
        {
            GoldMineBattleConfig config =
                GoldMineBattleConfig.Load();

            Assert.That(config.GetCheckpointGold(3, 0), Is.Zero);
            Assert.That(config.GetCheckpointGold(3, 1), Is.EqualTo(3000));
            Assert.That(config.GetCheckpointGold(3, 2), Is.EqualTo(6600));
            Assert.That(config.GetCheckpointGold(3, 3), Is.EqualTo(12000));
            Assert.That(config.GetCheckpointIncrement(3, 3), Is.EqualTo(5400));
        }

        [Test]
        public void Checkpoints_FinalWaveCorrectsIntegerRounding()
        {
            GoldMineBattleConfig config =
                CreateConfig(totalGold: 5003);

            int first = config.GetCheckpointIncrement(1, 1);
            int second = config.GetCheckpointIncrement(1, 2);
            int third = config.GetCheckpointIncrement(1, 3);

            Assert.That(first, Is.EqualTo(1250));
            Assert.That(second, Is.EqualTo(1500));
            Assert.That(first + second + third, Is.EqualTo(5003));
        }

        [Test]
        public void MonsterStats_UseTierAndWaveMultipliers()
        {
            GoldMineBattleConfig config =
                GoldMineBattleConfig.Load();

            Assert.That(config.GetMonsterHealth(1, 0), Is.EqualTo(45));
            Assert.That(config.GetMonsterHealth(2, 1), Is.EqualTo(112));
            Assert.That(config.GetMonsterAttackDamage(2, 2), Is.EqualTo(23));
        }

        [Test]
        public void DailyRefresh_ResetsAtNewUtcDayAndBlocksClockRollback()
        {
            GoldMineRunPolicy policy = CreatePolicy();
            GoldMineSaveData state = State(
                day: "2026-07-29",
                entries: 0);

            bool rollback = policy.RefreshDailyEntries(
                state,
                Utc("2026-07-28T23:59:00Z"));
            bool reset = policy.RefreshDailyEntries(
                state,
                Utc("2026-07-30T00:00:00Z"));
            bool duplicate = policy.RefreshDailyEntries(
                state,
                Utc("2026-07-30T12:00:00Z"));

            Assert.That(rollback, Is.False);
            Assert.That(reset, Is.True);
            Assert.That(duplicate, Is.False);
            Assert.That(state.remainingEntries, Is.EqualTo(2));
        }

        [Test]
        public void Entry_RequiresStageFifteenAndConsumesExactlyOne()
        {
            GoldMineRunPolicy policy = CreatePolicy();
            GoldMineSaveData state = State();

            GoldMineEntryResult locked =
                policy.TryBeginAtomic(
                    state,
                    14,
                    Utc("2026-07-29T01:00:00Z"),
                    "mine:locked",
                    () => true);
            GoldMineEntryResult started =
                policy.TryBeginAtomic(
                    state,
                    15,
                    Utc("2026-07-29T01:01:00Z"),
                    "mine:started",
                    () => true);

            Assert.That(locked.Status, Is.EqualTo(
                GoldMineEntryStatus.Locked));
            Assert.That(started.Started, Is.True);
            Assert.That(started.Tier, Is.EqualTo(1));
            Assert.That(state.remainingEntries, Is.EqualTo(1));
            Assert.That(state.pendingRunId, Is.EqualTo("mine:started"));
        }

        [Test]
        public void Entry_SaveFailureRollsBackTicketAndPending()
        {
            GoldMineSaveData state = State();

            GoldMineEntryResult result =
                CreatePolicy().TryBeginAtomic(
                    state,
                    15,
                    Utc("2026-07-29T01:00:00Z"),
                    "mine:failed",
                    () => false);

            Assert.That(result.Status, Is.EqualTo(
                GoldMineEntryStatus.PersistFailed));
            Assert.That(state.remainingEntries, Is.EqualTo(2));
            Assert.That(state.HasPendingRun, Is.False);
        }

        [Test]
        public void Entry_DoesNotConsumeForPendingOrNoEntries()
        {
            GoldMineRunPolicy policy = CreatePolicy();
            GoldMineSaveData pending = State();
            policy.TryBeginAtomic(
                pending,
                15,
                Utc("2026-07-29T01:00:00Z"),
                "mine:first",
                () => true);

            GoldMineEntryResult duplicate =
                policy.TryBeginAtomic(
                    pending,
                    15,
                    Utc("2026-07-29T01:01:00Z"),
                    "mine:first",
                    () => true);
            GoldMineSaveData empty = State(entries: 0);
            GoldMineEntryResult noEntries =
                policy.TryBeginAtomic(
                    empty,
                    15,
                    Utc("2026-07-29T01:00:00Z"),
                    "mine:empty",
                    () => true);

            Assert.That(duplicate.Status, Is.EqualTo(
                GoldMineEntryStatus.PendingRun));
            Assert.That(pending.remainingEntries, Is.EqualTo(1));
            Assert.That(noEntries.Status, Is.EqualTo(
                GoldMineEntryStatus.NoEntries));
        }

        [Test]
        public void Battle_ClearsThreeWavesAndTenEnemies()
        {
            GoldMineBattleSimulation battle =
                new GoldMineBattleSimulation(
                    GoldMineBattleConfig.Load());
            battle.Start(1);
            int checkpoints = 0;
            int guard = 0;
            while (battle.IsRunning && guard++ < 100)
            {
                GoldMineBattleStepResult step =
                    battle.Advance(0.8f, 100000);
                if (step.HasCheckpoint)
                {
                    checkpoints++;
                }
            }

            Assert.That(battle.Outcome, Is.EqualTo(
                GoldMineBattleOutcome.Cleared));
            Assert.That(battle.TotalEnemiesDefeated, Is.EqualTo(10));
            Assert.That(checkpoints, Is.EqualTo(3));
        }

        [Test]
        public void Battle_LastEnemyAndTimerSameStepPrioritizesClear()
        {
            GoldMineBattleSimulation battle =
                new GoldMineBattleSimulation(
                    CreateConfig(totalGold: 5000, singleEnemy: true));
            battle.Start(1);

            battle.Advance(0.55f, 100);
            battle.Advance(0.8f, 0);
            battle.Advance(0.55f, 100);
            battle.Advance(0.8f, 0);
            GoldMineBattleStepResult result =
                battle.Advance(57.3f, 100);

            Assert.That(result.BattleStep.Cleared, Is.True);
            Assert.That(result.BattleStep.TimedOut, Is.False);
            Assert.That(battle.Outcome, Is.EqualTo(
                GoldMineBattleOutcome.Cleared));
        }

        [Test]
        public void Checkpoint_SaveFailureRollsBackWaveAndGold()
        {
            GoldMineSaveData state = BegunState();

            bool recorded =
                CreatePolicy().TryRecordCheckpointAtomic(
                    state,
                    1,
                    () => false);

            Assert.That(recorded, Is.False);
            Assert.That(state.pendingClearedWave, Is.Zero);
            Assert.That(state.pendingCheckpointGold, Is.Zero);
            Assert.That(state.recentTransactionIds, Is.Empty);
        }

        [Test]
        public void PartialFailure_GrantsOnlyLastSavedCheckpoint()
        {
            GoldMineRunPolicy policy = CreatePolicy();
            GoldMineSaveData state = BegunState();
            policy.TryRecordCheckpointAtomic(
                state,
                1,
                () => true);
            int wallet = 100;

            GoldMineSettlementResult result =
                policy.TrySettleAtomic(
                    state,
                    "mine:run",
                    GoldMineRunPolicy.TimeoutResult,
                    ref wallet,
                    () => true);

            Assert.That(result.Committed, Is.True);
            Assert.That(result.ClearedWave, Is.EqualTo(1));
            Assert.That(result.AwardedGold, Is.EqualTo(1250));
            Assert.That(wallet, Is.EqualTo(1350));
            Assert.That(state.HasPendingRun, Is.False);
        }

        [Test]
        public void FirstWaveFailure_GrantsZeroAndDoesNotRefundEntry()
        {
            GoldMineRunPolicy policy = CreatePolicy();
            GoldMineSaveData state = BegunState();
            int wallet = 0;

            GoldMineSettlementResult result =
                policy.TrySettleAtomic(
                    state,
                    "mine:run",
                    GoldMineRunPolicy.PartyDefeatedResult,
                    ref wallet,
                    () => true);

            Assert.That(result.AwardedGold, Is.Zero);
            Assert.That(wallet, Is.Zero);
            Assert.That(state.remainingEntries, Is.EqualTo(1));
        }

        [Test]
        public void Clear_RequiresThirdCheckpointAndGrantsFullGold()
        {
            GoldMineRunPolicy policy = CreatePolicy();
            GoldMineSaveData state = BegunState();
            int wallet = 0;

            GoldMineSettlementResult rejected =
                policy.TrySettleAtomic(
                    state,
                    "mine:run",
                    GoldMineRunPolicy.ClearResult,
                    ref wallet,
                    () => true);
            policy.TryRecordCheckpointAtomic(state, 3, () => true);
            GoldMineSettlementResult clear =
                policy.TrySettleAtomic(
                    state,
                    "mine:run",
                    GoldMineRunPolicy.ClearResult,
                    ref wallet,
                    () => true);

            Assert.That(rejected.Status, Is.EqualTo(
                GoldMineSettlementStatus.InvalidPending));
            Assert.That(clear.AwardedGold, Is.EqualTo(5000));
            Assert.That(wallet, Is.EqualTo(5000));
        }

        [Test]
        public void Result_IsIdempotentAndDoesNotDoubleGrant()
        {
            GoldMineRunPolicy policy = CreatePolicy();
            GoldMineSaveData state = BegunState();
            policy.TryRecordCheckpointAtomic(state, 1, () => true);
            int wallet = 0;
            policy.TrySettleAtomic(
                state,
                "mine:run",
                GoldMineRunPolicy.TimeoutResult,
                ref wallet,
                () => true);

            GoldMineSettlementResult duplicate =
                policy.TrySettleAtomic(
                    state,
                    "mine:run",
                    GoldMineRunPolicy.TimeoutResult,
                    ref wallet,
                    () => true);

            Assert.That(duplicate.Status, Is.EqualTo(
                GoldMineSettlementStatus.Duplicate));
            Assert.That(wallet, Is.EqualTo(1250));
        }

        [Test]
        public void Result_SaveFailureRollsBackWalletAndPending()
        {
            GoldMineRunPolicy policy = CreatePolicy();
            GoldMineSaveData state = BegunState();
            policy.TryRecordCheckpointAtomic(state, 2, () => true);
            int wallet = 500;

            GoldMineSettlementResult result =
                policy.TrySettleAtomic(
                    state,
                    "mine:run",
                    GoldMineRunPolicy.TimeoutResult,
                    ref wallet,
                    () => false);

            Assert.That(result.Status, Is.EqualTo(
                GoldMineSettlementStatus.PersistFailed));
            Assert.That(wallet, Is.EqualTo(500));
            Assert.That(state.HasPendingRun, Is.True);
            Assert.That(state.pendingCheckpointGold, Is.EqualTo(2750));
        }

        [Test]
        public void PendingRecovery_GrantsSavedCheckpointOnce()
        {
            GoldMineRunPolicy policy = CreatePolicy();
            GoldMineSaveData state = BegunState();
            policy.TryRecordCheckpointAtomic(state, 2, () => true);
            int wallet = 0;

            GoldMineSettlementResult first =
                policy.RecoverPendingAtomic(
                    state,
                    ref wallet,
                    () => true);
            GoldMineSettlementResult second =
                policy.RecoverPendingAtomic(
                    state,
                    ref wallet,
                    () => true);

            Assert.That(first.AwardedGold, Is.EqualTo(2750));
            Assert.That(second.Status, Is.EqualTo(
                GoldMineSettlementStatus.NoPendingRun));
            Assert.That(wallet, Is.EqualTo(2750));
            Assert.That(state.lastResultCode, Is.EqualTo(
                GoldMineRunPolicy.InterruptedResult));
        }

        [Test]
        public void CorruptPending_IsClearedWithoutRewardOrRefund()
        {
            GoldMineSaveData state = BegunState();
            state.pendingCheckpointGold = 9999;
            int wallet = 50;

            GoldMineSettlementResult result =
                CreatePolicy().RecoverPendingAtomic(
                    state,
                    ref wallet,
                    () => true);

            Assert.That(result.Status, Is.EqualTo(
                GoldMineSettlementStatus.InvalidPending));
            Assert.That(wallet, Is.EqualTo(50));
            Assert.That(state.remainingEntries, Is.EqualTo(1));
            Assert.That(state.HasPendingRun, Is.False);
        }

        [Test]
        public void SchemaSix_MigratesToSevenWithoutChangingProgress()
        {
            HeroLogSaveData data =
                HeroLogInitialSaveFactory.Create(
                    "0.1.0",
                    Utc("2026-07-29T00:00:00Z"));
            data.schemaVersion = 6;
            data.progress.gold = 12345;
            data.progress.highestClearedStage = 40;
            data.progress.currentStage = 41;
            data.progress.dungeon.goldMine = null;

            bool migrated =
                new HeroLogSaveMigrator().TryMigrate(
                    data,
                    out HeroLogSaveData result,
                    out string error);

            Assert.That(migrated, Is.True, error);
            Assert.That(result.schemaVersion, Is.EqualTo(7));
            Assert.That(result.progress.gold, Is.EqualTo(12345));
            Assert.That(result.progress.highestClearedStage, Is.EqualTo(40));
            Assert.That(result.progress.dungeon.goldMine, Is.Not.Null);
            Assert.That(
                result.progress.dungeon.goldMine.remainingEntries,
                Is.EqualTo(2));
        }

        [Test]
        public void Validator_RejectsInvalidGoldMineState()
        {
            HeroLogSaveData data =
                HeroLogInitialSaveFactory.Create(
                    "0.1.0",
                    Utc("2026-07-29T00:00:00Z"));
            data.progress.party =
                new AdventurerParty().CapturePartyState();
            data.progress.dungeon.goldMine.remainingEntries = 3;

            Assert.That(
                HeroLogSaveValidator.TryValidate(data, out _),
                Is.False);
        }

        [Test]
        public void IntegratedSave_RoundTripsPendingCheckpoint()
        {
            string directory = Path.Combine(
                Path.GetTempPath(),
                "HeroLogGoldMineSaveTests",
                Guid.NewGuid().ToString("N"));
            try
            {
                HeroLogSaveData data =
                    HeroLogInitialSaveFactory.Create(
                        "0.1.0",
                        Utc("2026-07-29T00:00:00Z"));
                data.progress.party =
                    new AdventurerParty().CapturePartyState();
                GoldMineSaveData mine =
                    data.progress.dungeon.goldMine;
                GoldMineRunPolicy policy = CreatePolicy();
                policy.TryBeginAtomic(
                    mine,
                    35,
                    Utc("2026-07-29T01:00:00Z"),
                    "mine:roundtrip",
                    () => true);
                policy.TryRecordCheckpointAtomic(
                    mine,
                    2,
                    () => true);
                HeroLogSaveStore store =
                    new HeroLogSaveStore(directory);

                SaveWriteResult write = store.Save(
                    data,
                    "0.1.0",
                    Utc("2026-07-29T01:02:00Z"));
                SaveLoadResult load = store.Load();

                Assert.That(write.Succeeded, Is.True, write.Message);
                Assert.That(load.HasData, Is.True);
                Assert.That(
                    load.Data.progress.dungeon.goldMine.pendingRunId,
                    Is.EqualTo("mine:roundtrip"));
                Assert.That(
                    load.Data.progress.dungeon.goldMine
                        .pendingCheckpointGold,
                    Is.EqualTo(6600));
            }
            finally
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, recursive: true);
                }
            }
        }

        private static GoldMineRunPolicy CreatePolicy()
        {
            return new GoldMineRunPolicy(
                GoldMineBattleConfig.Load());
        }

        private static GoldMineSaveData State(
            string day = "2026-07-29",
            int entries = 2)
        {
            return new GoldMineSaveData
            {
                lastResetUtcDay = day,
                remainingEntries = entries
            };
        }

        private static GoldMineSaveData BegunState()
        {
            GoldMineSaveData state = State();
            GoldMineEntryResult result =
                CreatePolicy().TryBeginAtomic(
                    state,
                    15,
                    Utc("2026-07-29T01:00:00Z"),
                    "mine:run",
                    () => true);
            Assert.That(result.Started, Is.True);
            return state;
        }

        private static DateTimeOffset Utc(string value)
        {
            return DateTimeOffset.Parse(value);
        }

        private static GoldMineBattleConfig CreateConfig(
            int totalGold,
            bool singleEnemy = false)
        {
            EquipmentDungeonWaveConfig Wave(string id)
            {
                return new EquipmentDungeonWaveConfig
                {
                    monsterId = id,
                    monsterName = id,
                    count = singleEnemy ? 1 : 2,
                    healthMultiplier = 1f,
                    attackMultiplier = 1f,
                    attackIntervalSeconds = 100f
                };
            }

            return new GoldMineBattleConfig
            {
                durationSeconds = 60f,
                waveTransitionSeconds = 0.8f,
                partyAttackIntervalSeconds = 0.55f,
                maximumTier = 1,
                baseMonsterHealth = 1,
                monsterHealthPerTier = 0,
                baseMonsterAttackDamage = 1,
                monsterAttackDamagePerTier = 0,
                checkpointShares = new[] { 0.25f, 0.30f, 0.45f },
                rewardGoldByTier = new[] { totalGold },
                recommendedPartyPowerByTier = new[] { 1 },
                waves = new[] { Wave("one"), Wave("two"), Wave("three") },
                resultCodes = new[]
                {
                    "clear",
                    "timeout",
                    "party_defeated",
                    "interrupted"
                }
            };
        }
    }
}
