using System;
using System.IO;
using HeroLog.Acquisition;
using HeroLog.Party;
using HeroLog.Save;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests.EditMode
{
    public sealed class HeroLogSaveDataTests
    {
        private string directoryPath;
        private HeroLogSaveStore store;

        [SetUp]
        public void SetUp()
        {
            directoryPath = Path.Combine(
                Path.GetTempPath(),
                "HeroLogSaveDataTests",
                Guid.NewGuid().ToString("N"));
            store = new HeroLogSaveStore(directoryPath);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(directoryPath))
            {
                Directory.Delete(directoryPath, recursive: true);
            }
        }

        [Test]
        public void IntegratedSave_RoundTripsMetadataAndProgress()
        {
            HeroLogSaveData data = CreateValidData();
            data.progress.gold = 321;
            data.progress.diamonds = 7;

            SaveWriteResult write = store.Save(
                data,
                "0.1.0",
                DateTimeOffset.Parse("2026-07-27T01:00:00Z"));
            SaveLoadResult load = store.Load();

            Assert.That(write.Succeeded, Is.True, write.Message);
            Assert.That(load.Status, Is.EqualTo(SaveLoadStatus.LoadedPrimary));
            Assert.That(load.Data.progress.gold, Is.EqualTo(321));
            Assert.That(load.Data.progress.diamonds, Is.EqualTo(7));
            Assert.That(load.Data.revision, Is.EqualTo(1));
            Assert.That(
                load.Data.schemaVersion,
                Is.EqualTo(HeroLogSaveMigrator.CurrentSchemaVersion));
            Assert.That(load.Data.appVersion, Is.EqualTo("0.1.0"));
            Assert.That(
                HeroLogSaveIntegrity.HasValidChecksum(load.Data),
                Is.True);
        }

        [Test]
        public void Save_RotatesTwoBackups()
        {
            HeroLogSaveData data = CreateValidData();
            Assert.That(SaveWithGold(data, 10).Succeeded, Is.True);
            Assert.That(SaveWithGold(data, 20).Succeeded, Is.True);
            Assert.That(SaveWithGold(data, 30).Succeeded, Is.True);

            Assert.That(File.Exists(store.PrimaryPath), Is.True);
            Assert.That(File.Exists(store.BackupOnePath), Is.True);
            Assert.That(File.Exists(store.BackupTwoPath), Is.True);
            Assert.That(Read(store.PrimaryPath).progress.gold, Is.EqualTo(30));
            Assert.That(Read(store.BackupOnePath).progress.gold, Is.EqualTo(20));
            Assert.That(Read(store.BackupTwoPath).progress.gold, Is.EqualTo(10));
        }

        [Test]
        public void CorruptPrimary_RecoversHighestRevisionBackup()
        {
            HeroLogSaveData data = CreateValidData();
            SaveWithGold(data, 10);
            SaveWithGold(data, 20);
            SaveWithGold(data, 30);
            File.WriteAllText(store.PrimaryPath, "{broken");

            SaveLoadResult load = store.Load();

            Assert.That(
                load.Status,
                Is.EqualTo(SaveLoadStatus.RecoveredBackup));
            Assert.That(load.Data.progress.gold, Is.EqualTo(20));
            Assert.That(Read(store.PrimaryPath).progress.gold, Is.EqualTo(20));
        }

        [Test]
        public void InterruptedBeforeReplace_KeepsLastValidPrimary()
        {
            HeroLogSaveData data = CreateValidData();
            SaveWithGold(data, 10);
            data.progress.gold = 999;

            SaveWriteResult interrupted = store.Save(
                data,
                "0.1.0",
                DateTimeOffset.UtcNow,
                SaveFaultPoint.AfterTemporaryValidation);
            SaveLoadResult load = new HeroLogSaveStore(directoryPath).Load();

            Assert.That(
                interrupted.Status,
                Is.EqualTo(SaveWriteStatus.IoFailure));
            Assert.That(load.HasData, Is.True);
            Assert.That(load.Data.progress.gold, Is.EqualTo(10));
        }

        [Test]
        public void SchemaZero_MigratesSequentiallyToCurrent()
        {
            Directory.CreateDirectory(directoryPath);
            HeroLogSaveData legacy = CreateValidData();
            legacy.schemaVersion = 0;
            legacy.checksum = HeroLogSaveIntegrity.ComputeChecksum(legacy);
            File.WriteAllText(
                store.PrimaryPath,
                JsonUtility.ToJson(legacy));

            SaveLoadResult load = store.Load();

            Assert.That(load.HasData, Is.True);
            Assert.That(
                load.Data.schemaVersion,
                Is.EqualTo(HeroLogSaveMigrator.CurrentSchemaVersion));
        }

        [Test]
        public void HigherSchema_IsRejectedWithoutOverwrite()
        {
            Directory.CreateDirectory(directoryPath);
            HeroLogSaveData future = CreateValidData();
            future.schemaVersion =
                HeroLogSaveMigrator.CurrentSchemaVersion + 1;
            File.WriteAllText(
                store.PrimaryPath,
                JsonUtility.ToJson(future));

            SaveLoadResult load = store.Load();
            SaveWriteResult write = store.Save(
                future,
                "0.1.0",
                DateTimeOffset.UtcNow);

            Assert.That(
                load.Status,
                Is.EqualTo(SaveLoadStatus.UpdateRequired));
            Assert.That(
                write.Status,
                Is.EqualTo(SaveWriteStatus.UpdateRequired));
            Assert.That(File.Exists(store.PrimaryPath), Is.True);
        }

        [Test]
        public void AllFilesCorrupt_DoesNotCreateNewGame()
        {
            Directory.CreateDirectory(directoryPath);
            File.WriteAllText(store.PrimaryPath, "bad-primary");
            File.WriteAllText(store.BackupOnePath, "bad-backup-one");
            File.WriteAllText(store.BackupTwoPath, "bad-backup-two");

            SaveLoadResult load = store.Load();

            Assert.That(
                load.Status,
                Is.EqualTo(SaveLoadStatus.AllFilesCorrupt));
            Assert.That(load.Data, Is.Null);
            Assert.That(File.Exists(store.PrimaryPath), Is.False);
            Assert.That(
                Directory.GetFiles(directoryPath, "*.corrupt.*").Length,
                Is.EqualTo(3));
        }

        [Test]
        public void Validator_RejectsNegativeCurrencyAndDuplicateRewards()
        {
            HeroLogSaveData data = CreateValidData();
            data.progress.gold = -1;
            Assert.That(
                HeroLogSaveValidator.TryValidate(data, out _),
                Is.False);

            data.progress.gold = 0;
            data.progress.recentRewardTransactionIds =
                new[] { "reward:1", "reward:1" };
            Assert.That(
                HeroLogSaveValidator.TryValidate(data, out _),
                Is.False);
        }

        [Test]
        public void Coordinator_SavesDirtyProgressAtThirtySeconds()
        {
            HeroLogSaveData data = CreateValidData();
            HeroLogSaveCoordinator coordinator =
                new HeroLogSaveCoordinator(store, "0.1.0", data);
            coordinator.MarkDirty();

            coordinator.Tick(
                29.9f,
                data.progress,
                DateTimeOffset.UtcNow);
            Assert.That(File.Exists(store.PrimaryPath), Is.False);

            SaveWriteResult result = coordinator.Tick(
                0.1f,
                data.progress,
                DateTimeOffset.UtcNow);
            Assert.That(result.Succeeded, Is.True, result.Message);
            Assert.That(File.Exists(store.PrimaryPath), Is.True);
        }

        [Test]
        public void RewardTransactions_BlockTutorialBossAndOfflineDuplicates()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentAcquisitionService service =
                new EquipmentAcquisitionService(
                    party,
                    EquipmentFlowConfig.Load(),
                    new SeededEquipmentRandom(12));

            Assert.That(service.GrantTutorialEquipment().Length, Is.EqualTo(2));
            Assert.That(service.GrantTutorialEquipment(), Is.Empty);
            service.ClaimBossFirstClear("2-1");
            Assert.That(
                service.ClaimBossFirstClear("2-1").Status,
                Is.EqualTo(
                    EquipmentAcquisitionStatus.FirstClearAlreadyClaimed));

            bool first = service.TryClaimOfflineReward(
                "2-1",
                TimeSpan.FromMinutes(5),
                "offline:100:200",
                out _);
            bool duplicate = service.TryClaimOfflineReward(
                "2-1",
                TimeSpan.FromMinutes(5),
                "offline:100:200",
                out _);
            Assert.That(first, Is.True);
            Assert.That(duplicate, Is.False);
        }

        [Test]
        public void SettingsFile_SurvivesProgressReset()
        {
            HeroLogSettingsStore settingsStore =
                new HeroLogSettingsStore(directoryPath);
            HeroLogSettingsData settings =
                new HeroLogSettingsData
                {
                    language = "ko",
                    masterVolume = 0.35f,
                    reduceMotion = true
                };
            Assert.That(settingsStore.Save(settings), Is.True);
            SaveWithGold(CreateValidData(), 10);

            store.ResetProgressFiles();
            HeroLogSettingsData restored = settingsStore.Load();

            Assert.That(restored.language, Is.EqualTo("ko"));
            Assert.That(restored.masterVolume, Is.EqualTo(0.35f));
            Assert.That(restored.reduceMotion, Is.True);
            Assert.That(File.Exists(store.PrimaryPath), Is.False);
        }

        private SaveWriteResult SaveWithGold(
            HeroLogSaveData data,
            int gold)
        {
            data.progress.gold = gold;
            return store.Save(
                data,
                "0.1.0",
                DateTimeOffset.UtcNow);
        }

        private static HeroLogSaveData CreateValidData()
        {
            HeroLogSaveData data = HeroLogInitialSaveFactory.Create(
                "0.1.0",
                DateTimeOffset.Parse("2026-07-27T00:00:00Z"));
            data.progress.party =
                new AdventurerParty().CapturePartyState();
            return data;
        }

        private static HeroLogSaveData Read(string path)
        {
            return JsonUtility.FromJson<HeroLogSaveData>(
                File.ReadAllText(path));
        }
    }
}
