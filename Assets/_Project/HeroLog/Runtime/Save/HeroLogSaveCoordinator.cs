using System;

namespace HeroLog.Save
{
    public sealed class HeroLogSaveCoordinator
    {
        public const float PeriodicSaveSeconds = 30f;

        private readonly HeroLogSaveStore store;
        private readonly string appVersion;
        private float dirtyElapsedSeconds;

        public HeroLogSaveCoordinator(
            HeroLogSaveStore store,
            string appVersion,
            HeroLogSaveData currentData)
        {
            this.store = store ??
                throw new ArgumentNullException(nameof(store));
            this.appVersion = appVersion ?? string.Empty;
            CurrentData = currentData ??
                throw new ArgumentNullException(nameof(currentData));
        }

        public HeroLogSaveData CurrentData { get; }

        public bool IsDirty { get; private set; }

        public bool IsReadOnly { get; set; }

        public string LastError { get; private set; } = string.Empty;

        public void MarkDirty()
        {
            if (!IsReadOnly)
            {
                IsDirty = true;
            }
        }

        public SaveWriteResult Tick(
            float deltaTimeSeconds,
            HeroLogProgressData progress,
            DateTimeOffset now)
        {
            if (!IsDirty || IsReadOnly)
            {
                return default;
            }

            dirtyElapsedSeconds += Math.Max(0f, deltaTimeSeconds);
            if (dirtyElapsedSeconds < PeriodicSaveSeconds)
            {
                return default;
            }

            return SaveImmediate(progress, now);
        }

        public SaveWriteResult SaveImmediate(
            HeroLogProgressData progress,
            DateTimeOffset now)
        {
            if (IsReadOnly)
            {
                return new SaveWriteResult(
                    SaveWriteStatus.UpdateRequired,
                    "읽기 전용 저장 상태입니다.");
            }

            CurrentData.progress = progress ??
                throw new ArgumentNullException(nameof(progress));
            SaveWriteResult result =
                store.Save(CurrentData, appVersion, now);
            if (result.Succeeded)
            {
                IsDirty = false;
                dirtyElapsedSeconds = 0f;
                LastError = string.Empty;
            }
            else
            {
                IsDirty = true;
                LastError = result.Message;
            }

            return result;
        }
    }
}
