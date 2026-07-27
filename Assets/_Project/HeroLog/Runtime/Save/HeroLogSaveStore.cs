using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HeroLog.Save
{
    public enum SaveLoadStatus
    {
        LoadedPrimary,
        RecoveredBackup,
        NoSave,
        AllFilesCorrupt,
        UpdateRequired
    }

    public enum SaveWriteStatus
    {
        Success,
        ValidationFailed,
        UpdateRequired,
        IoFailure
    }

    public enum SaveFaultPoint
    {
        None,
        AfterTemporaryValidation,
        AfterBackupRotation
    }

    public readonly struct SaveLoadResult
    {
        public SaveLoadResult(
            SaveLoadStatus status,
            HeroLogSaveData data,
            string message,
            string sourcePath)
        {
            Status = status;
            Data = data;
            Message = message;
            SourcePath = sourcePath;
        }

        public SaveLoadStatus Status { get; }

        public HeroLogSaveData Data { get; }

        public string Message { get; }

        public string SourcePath { get; }

        public bool HasData =>
            Status == SaveLoadStatus.LoadedPrimary ||
            Status == SaveLoadStatus.RecoveredBackup;
    }

    public readonly struct SaveWriteResult
    {
        public SaveWriteResult(SaveWriteStatus status, string message)
        {
            Status = status;
            Message = message;
        }

        public SaveWriteStatus Status { get; }

        public string Message { get; }

        public bool Succeeded => Status == SaveWriteStatus.Success;
    }

    public sealed class HeroLogSaveStore
    {
        public const string PrimaryFileName = "hero-log-save-v001.json";
        public const string BackupOneFileName =
            "hero-log-save-v001.backup-1.json";
        public const string BackupTwoFileName =
            "hero-log-save-v001.backup-2.json";
        public const string TemporaryFileName =
            "hero-log-save-v001.pending.json";

        private readonly string directoryPath;
        private readonly HeroLogSaveMigrator migrator;

        public HeroLogSaveStore(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                throw new ArgumentException(
                    "Save directory is required.",
                    nameof(directoryPath));
            }

            this.directoryPath = directoryPath;
            migrator = new HeroLogSaveMigrator();
        }

        public string PrimaryPath =>
            Path.Combine(directoryPath, PrimaryFileName);

        public string BackupOnePath =>
            Path.Combine(directoryPath, BackupOneFileName);

        public string BackupTwoPath =>
            Path.Combine(directoryPath, BackupTwoFileName);

        public string TemporaryPath =>
            Path.Combine(directoryPath, TemporaryFileName);

        public SaveLoadResult Load()
        {
            string[] paths =
            {
                PrimaryPath,
                BackupOnePath,
                BackupTwoPath
            };
            bool hasAnyFile = false;
            List<LoadedCandidate> validBackups =
                new List<LoadedCandidate>();

            for (int index = 0; index < paths.Length; index++)
            {
                string path = paths[index];
                if (!File.Exists(path))
                {
                    continue;
                }

                hasAnyFile = true;
                CandidateStatus status =
                    TryReadCandidate(path, out HeroLogSaveData data);
                if (status == CandidateStatus.UpdateRequired)
                {
                    return new SaveLoadResult(
                        SaveLoadStatus.UpdateRequired,
                        data,
                        "앱보다 새로운 저장 데이터입니다.",
                        path);
                }

                if (status != CandidateStatus.Valid)
                {
                    continue;
                }

                if (index == 0)
                {
                    return new SaveLoadResult(
                        SaveLoadStatus.LoadedPrimary,
                        data,
                        string.Empty,
                        path);
                }

                validBackups.Add(new LoadedCandidate(path, data));
            }

            if (validBackups.Count > 0)
            {
                validBackups.Sort(
                    (left, right) =>
                        right.Data.revision.CompareTo(
                            left.Data.revision));
                LoadedCandidate selected = validBackups[0];
                RestorePrimaryFromBackup(selected.Path);
                return new SaveLoadResult(
                    SaveLoadStatus.RecoveredBackup,
                    selected.Data,
                    "저장 데이터를 백업에서 복구했습니다.",
                    selected.Path);
            }

            if (!hasAnyFile)
            {
                return new SaveLoadResult(
                    SaveLoadStatus.NoSave,
                    null,
                    string.Empty,
                    string.Empty);
            }

            QuarantineCorruptFiles(paths);
            return new SaveLoadResult(
                SaveLoadStatus.AllFilesCorrupt,
                null,
                "저장 데이터를 불러올 수 없습니다.",
                string.Empty);
        }

        public SaveWriteResult Save(
            HeroLogSaveData current,
            string appVersion,
            DateTimeOffset now,
            SaveFaultPoint faultPoint = SaveFaultPoint.None)
        {
            if (current == null)
            {
                return new SaveWriteResult(
                    SaveWriteStatus.ValidationFailed,
                    "저장할 데이터가 없습니다.");
            }

            if (current.schemaVersion >
                HeroLogSaveMigrator.CurrentSchemaVersion)
            {
                return new SaveWriteResult(
                    SaveWriteStatus.UpdateRequired,
                    "상위 버전 저장은 덮어쓸 수 없습니다.");
            }

            HeroLogSaveData staged = Clone(current);
            staged.schemaVersion =
                HeroLogSaveMigrator.CurrentSchemaVersion;
            staged.revision = current.revision + 1;
            staged.appVersion = appVersion ?? string.Empty;
            string utc = now.UtcDateTime.ToString("O");
            if (string.IsNullOrWhiteSpace(staged.createdAtUtc))
            {
                staged.createdAtUtc = utc;
            }

            staged.savedAtUtc = utc;
            staged.lastActiveAtUtc = utc;
            if (!HeroLogSaveValidator.TryValidate(
                    staged,
                    out string validationError))
            {
                return new SaveWriteResult(
                    SaveWriteStatus.ValidationFailed,
                    validationError);
            }

            staged.checksum = HeroLogSaveIntegrity.ComputeChecksum(staged);
            try
            {
                Directory.CreateDirectory(directoryPath);
                File.WriteAllText(
                    TemporaryPath,
                    JsonUtility.ToJson(staged, prettyPrint: true));
                if (TryReadCandidate(
                        TemporaryPath,
                        out HeroLogSaveData reread) !=
                    CandidateStatus.Valid ||
                    reread.revision != staged.revision)
                {
                    return new SaveWriteResult(
                        SaveWriteStatus.ValidationFailed,
                        "임시 저장 재검증에 실패했습니다.");
                }

                if (faultPoint ==
                    SaveFaultPoint.AfterTemporaryValidation)
                {
                    throw new IOException(
                        "Simulated process interruption.");
                }

                RotateBackups();
                if (faultPoint == SaveFaultPoint.AfterBackupRotation)
                {
                    throw new IOException(
                        "Simulated process interruption.");
                }

                ReplacePrimaryWithTemporary();
                CopyMetadata(staged, current);
                return new SaveWriteResult(
                    SaveWriteStatus.Success,
                    string.Empty);
            }
            catch (Exception exception) when (
                exception is IOException ||
                exception is UnauthorizedAccessException)
            {
                return new SaveWriteResult(
                    SaveWriteStatus.IoFailure,
                    exception.Message);
            }
        }

        public void ResetProgressFiles()
        {
            DeleteIfExists(TemporaryPath);
            DeleteIfExists(PrimaryPath);
            DeleteIfExists(BackupOnePath);
            DeleteIfExists(BackupTwoPath);
        }

        private CandidateStatus TryReadCandidate(
            string path,
            out HeroLogSaveData data)
        {
            data = null;
            try
            {
                string json = File.ReadAllText(path);
                data = JsonUtility.FromJson<HeroLogSaveData>(json);
                if (data == null)
                {
                    return CandidateStatus.Invalid;
                }

                if (data.schemaVersion >
                    HeroLogSaveMigrator.CurrentSchemaVersion)
                {
                    return CandidateStatus.UpdateRequired;
                }

                if (!HeroLogSaveIntegrity.HasValidChecksum(data))
                {
                    return CandidateStatus.Invalid;
                }

                if (!migrator.TryMigrate(
                        data,
                        out HeroLogSaveData migrated,
                        out _))
                {
                    return CandidateStatus.Invalid;
                }

                data = migrated;
                if (!HeroLogSaveValidator.TryValidate(data, out _))
                {
                    return CandidateStatus.Invalid;
                }

                return CandidateStatus.Valid;
            }
            catch (Exception exception) when (
                exception is IOException ||
                exception is UnauthorizedAccessException ||
                exception is ArgumentException)
            {
                data = null;
                return CandidateStatus.Invalid;
            }
        }

        private void RotateBackups()
        {
            if (File.Exists(BackupOnePath))
            {
                File.Copy(
                    BackupOnePath,
                    BackupTwoPath,
                    overwrite: true);
            }

            if (File.Exists(PrimaryPath))
            {
                File.Copy(
                    PrimaryPath,
                    BackupOnePath,
                    overwrite: true);
            }
        }

        private void ReplacePrimaryWithTemporary()
        {
            if (File.Exists(PrimaryPath))
            {
                File.Replace(
                    TemporaryPath,
                    PrimaryPath,
                    destinationBackupFileName: null);
            }
            else
            {
                File.Move(TemporaryPath, PrimaryPath);
            }
        }

        private void RestorePrimaryFromBackup(string backupPath)
        {
            Directory.CreateDirectory(directoryPath);
            File.Copy(
                backupPath,
                TemporaryPath,
                overwrite: true);
            if (File.Exists(PrimaryPath))
            {
                File.Replace(
                    TemporaryPath,
                    PrimaryPath,
                    destinationBackupFileName: null);
            }
            else
            {
                File.Move(TemporaryPath, PrimaryPath);
            }
        }

        private void QuarantineCorruptFiles(string[] paths)
        {
            string suffix =
                DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
            for (int index = 0; index < paths.Length; index++)
            {
                string path = paths[index];
                if (!File.Exists(path))
                {
                    continue;
                }

                string quarantinePath =
                    $"{path}.corrupt.{suffix}.{index}";
                File.Move(path, quarantinePath);
            }
        }

        private static HeroLogSaveData Clone(HeroLogSaveData source)
        {
            return JsonUtility.FromJson<HeroLogSaveData>(
                JsonUtility.ToJson(source));
        }

        private static void CopyMetadata(
            HeroLogSaveData source,
            HeroLogSaveData destination)
        {
            destination.schemaVersion = source.schemaVersion;
            destination.revision = source.revision;
            destination.appVersion = source.appVersion;
            destination.createdAtUtc = source.createdAtUtc;
            destination.savedAtUtc = source.savedAtUtc;
            destination.lastActiveAtUtc = source.lastActiveAtUtc;
            destination.checksum = source.checksum;
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        private enum CandidateStatus
        {
            Valid,
            Invalid,
            UpdateRequired
        }

        private readonly struct LoadedCandidate
        {
            public LoadedCandidate(string path, HeroLogSaveData data)
            {
                Path = path;
                Data = data;
            }

            public string Path { get; }

            public HeroLogSaveData Data { get; }
        }
    }
}
