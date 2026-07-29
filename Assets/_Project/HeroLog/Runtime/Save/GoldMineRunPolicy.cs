using System;
using System.Collections.Generic;
using HeroLog.Combat;

namespace HeroLog.Save
{
    public enum GoldMineEntryStatus
    {
        Started,
        Locked,
        NoEntries,
        PendingRun,
        InvalidRunId,
        PersistFailed
    }

    public readonly struct GoldMineEntryResult
    {
        public GoldMineEntryResult(
            GoldMineEntryStatus status,
            int tier,
            int remainingEntries,
            string runId)
        {
            Status = status;
            Tier = tier;
            RemainingEntries = remainingEntries;
            RunId = runId ?? string.Empty;
        }

        public GoldMineEntryStatus Status { get; }

        public int Tier { get; }

        public int RemainingEntries { get; }

        public string RunId { get; }

        public bool Started => Status == GoldMineEntryStatus.Started;
    }

    public enum GoldMineSettlementStatus
    {
        Committed,
        Duplicate,
        NoPendingRun,
        InvalidResult,
        InvalidPending,
        PersistFailed
    }

    public readonly struct GoldMineSettlementResult
    {
        public GoldMineSettlementResult(
            GoldMineSettlementStatus status,
            string runId,
            string resultCode,
            int clearedWave,
            int awardedGold,
            int walletGold)
        {
            Status = status;
            RunId = runId ?? string.Empty;
            ResultCode = resultCode ?? string.Empty;
            ClearedWave = clearedWave;
            AwardedGold = awardedGold;
            WalletGold = walletGold;
        }

        public GoldMineSettlementStatus Status { get; }

        public string RunId { get; }

        public string ResultCode { get; }

        public int ClearedWave { get; }

        public int AwardedGold { get; }

        public int WalletGold { get; }

        public bool Committed =>
            Status == GoldMineSettlementStatus.Committed;
    }

    public sealed class GoldMineRunPolicy
    {
        public const string ClearResult = "clear";
        public const string TimeoutResult = "timeout";
        public const string PartyDefeatedResult = "party_defeated";
        public const string InterruptedResult = "interrupted";

        private readonly GoldMineBattleConfig config;

        public GoldMineRunPolicy(GoldMineBattleConfig config)
        {
            this.config = config ??
                throw new ArgumentNullException(nameof(config));
        }

        public bool IsUnlocked(int highestClearedStage)
        {
            return highestClearedStage >=
                config.unlockHighestClearedStage;
        }

        public bool RefreshDailyEntries(
            GoldMineSaveData state,
            DateTimeOffset now)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            string today = DayKey(now);
            if (string.Equals(
                    state.lastResetUtcDay,
                    today,
                    StringComparison.Ordinal) ||
                state.HasPendingRun ||
                string.CompareOrdinal(
                    state.lastResetUtcDay,
                    today) > 0)
            {
                return false;
            }

            state.lastResetUtcDay = today;
            state.remainingEntries = config.dailyEntryMaximum;
            return true;
        }

        public GoldMineEntryResult TryBeginAtomic(
            GoldMineSaveData state,
            int highestClearedStage,
            DateTimeOffset now,
            string runId,
            Func<bool> persist)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (persist == null)
            {
                throw new ArgumentNullException(nameof(persist));
            }

            GoldMineSaveData before = Clone(state);
            RefreshDailyEntries(state, now);
            if (!IsUnlocked(highestClearedStage))
            {
                Copy(before, state);
                return EntryFailure(
                    GoldMineEntryStatus.Locked,
                    state);
            }

            if (string.IsNullOrWhiteSpace(runId))
            {
                Copy(before, state);
                return EntryFailure(
                    GoldMineEntryStatus.InvalidRunId,
                    state);
            }

            if (state.HasPendingRun)
            {
                Copy(before, state);
                return EntryFailure(
                    GoldMineEntryStatus.PendingRun,
                    state);
            }

            if (state.remainingEntries <= 0)
            {
                Copy(before, state);
                return EntryFailure(
                    GoldMineEntryStatus.NoEntries,
                    state);
            }

            int tier = config.CalculateTier(
                highestClearedStage);
            state.remainingEntries--;
            state.pendingRunId = runId;
            state.pendingTier = tier;
            state.pendingStartedAtUtc =
                now.UtcDateTime.ToString("O");
            state.pendingClearedWave = 0;
            state.pendingCheckpointGold = 0;
            state.lastResultCode = string.Empty;
            if (!persist())
            {
                Copy(before, state);
                return EntryFailure(
                    GoldMineEntryStatus.PersistFailed,
                    state);
            }

            return new GoldMineEntryResult(
                GoldMineEntryStatus.Started,
                tier,
                state.remainingEntries,
                runId);
        }

        public bool TryRecordCheckpointAtomic(
            GoldMineSaveData state,
            int completedWave,
            Func<bool> persist)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (persist == null)
            {
                throw new ArgumentNullException(nameof(persist));
            }

            if (!IsValidPending(state) ||
                completedWave <= state.pendingClearedWave ||
                completedWave > 3)
            {
                return false;
            }

            GoldMineSaveData before = Clone(state);
            state.pendingClearedWave = completedWave;
            state.pendingCheckpointGold =
                config.GetCheckpointGold(
                    state.pendingTier,
                    completedWave);
            AddRecentTransaction(
                state,
                CheckpointTransactionId(
                    state.pendingRunId,
                    completedWave));
            if (persist())
            {
                return true;
            }

            Copy(before, state);
            return false;
        }

        public GoldMineSettlementResult TrySettleAtomic(
            GoldMineSaveData state,
            string runId,
            string resultCode,
            ref int walletGold,
            Func<bool> persist)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (persist == null)
            {
                throw new ArgumentNullException(nameof(persist));
            }

            string resultTransactionId =
                ResultTransactionId(runId);
            if (ContainsTransaction(
                    state,
                    resultTransactionId))
            {
                return Settlement(
                    GoldMineSettlementStatus.Duplicate,
                    runId,
                    resultCode,
                    0,
                    0,
                    walletGold);
            }

            if (!IsValidResultCode(resultCode))
            {
                return Settlement(
                    GoldMineSettlementStatus.InvalidResult,
                    runId,
                    resultCode,
                    0,
                    0,
                    walletGold);
            }

            if (!state.HasPendingRun ||
                !string.Equals(
                    state.pendingRunId,
                    runId,
                    StringComparison.Ordinal))
            {
                return Settlement(
                    GoldMineSettlementStatus.NoPendingRun,
                    runId,
                    resultCode,
                    0,
                    0,
                    walletGold);
            }

            if (!IsValidPending(state))
            {
                return Settlement(
                    GoldMineSettlementStatus.InvalidPending,
                    runId,
                    resultCode,
                    0,
                    0,
                    walletGold);
            }

            if (resultCode == ClearResult &&
                state.pendingClearedWave != 3)
            {
                return Settlement(
                    GoldMineSettlementStatus.InvalidPending,
                    runId,
                    resultCode,
                    state.pendingClearedWave,
                    0,
                    walletGold);
            }

            GoldMineSaveData before = Clone(state);
            int previousGold = walletGold;
            int awardedGold = state.pendingCheckpointGold;
            int clearedWave = state.pendingClearedWave;
            walletGold = SaturatingAdd(
                walletGold,
                awardedGold);
            state.lastResultCode = resultCode;
            AddRecentTransaction(
                state,
                resultTransactionId);
            ClearPending(state);
            if (!persist())
            {
                walletGold = previousGold;
                Copy(before, state);
                return Settlement(
                    GoldMineSettlementStatus.PersistFailed,
                    runId,
                    resultCode,
                    clearedWave,
                    0,
                    walletGold);
            }

            return Settlement(
                GoldMineSettlementStatus.Committed,
                runId,
                resultCode,
                clearedWave,
                awardedGold,
                walletGold);
        }

        public GoldMineSettlementResult RecoverPendingAtomic(
            GoldMineSaveData state,
            ref int walletGold,
            Func<bool> persist)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (!state.HasPendingRun)
            {
                return Settlement(
                    GoldMineSettlementStatus.NoPendingRun,
                    string.Empty,
                    InterruptedResult,
                    0,
                    0,
                    walletGold);
            }

            string runId = state.pendingRunId;
            if (IsValidPending(state))
            {
                return TrySettleAtomic(
                    state,
                    runId,
                    InterruptedResult,
                    ref walletGold,
                    persist);
            }

            GoldMineSaveData before = Clone(state);
            state.lastResultCode = InterruptedResult;
            AddRecentTransaction(
                state,
                ResultTransactionId(runId));
            ClearPending(state);
            if (!persist())
            {
                Copy(before, state);
                return Settlement(
                    GoldMineSettlementStatus.PersistFailed,
                    runId,
                    InterruptedResult,
                    0,
                    0,
                    walletGold);
            }

            return Settlement(
                GoldMineSettlementStatus.InvalidPending,
                runId,
                InterruptedResult,
                0,
                0,
                walletGold);
        }

        public bool IsValidPending(GoldMineSaveData state)
        {
            return state != null &&
                state.HasPendingRun &&
                state.pendingTier >= 1 &&
                state.pendingTier <= config.maximumTier &&
                DateTimeOffset.TryParse(
                    state.pendingStartedAtUtc,
                    out _) &&
                state.pendingClearedWave >= 0 &&
                state.pendingClearedWave <= 3 &&
                state.pendingCheckpointGold ==
                config.GetCheckpointGold(
                    state.pendingTier,
                    state.pendingClearedWave);
        }

        public static bool IsValidResultCode(string resultCode)
        {
            return resultCode == ClearResult ||
                resultCode == TimeoutResult ||
                resultCode == PartyDefeatedResult ||
                resultCode == InterruptedResult;
        }

        private static GoldMineEntryResult EntryFailure(
            GoldMineEntryStatus status,
            GoldMineSaveData state)
        {
            return new GoldMineEntryResult(
                status,
                state.pendingTier,
                state.remainingEntries,
                state.pendingRunId);
        }

        private static GoldMineSettlementResult Settlement(
            GoldMineSettlementStatus status,
            string runId,
            string resultCode,
            int clearedWave,
            int awardedGold,
            int walletGold)
        {
            return new GoldMineSettlementResult(
                status,
                runId,
                resultCode,
                clearedWave,
                awardedGold,
                walletGold);
        }

        private static void ClearPending(GoldMineSaveData state)
        {
            state.pendingRunId = string.Empty;
            state.pendingTier = 0;
            state.pendingStartedAtUtc = string.Empty;
            state.pendingClearedWave = 0;
            state.pendingCheckpointGold = 0;
        }

        private static string CheckpointTransactionId(
            string runId,
            int wave)
        {
            return $"{runId}:checkpoint:{wave}";
        }

        private static string ResultTransactionId(string runId)
        {
            return $"{runId}:result";
        }

        private static bool ContainsTransaction(
            GoldMineSaveData state,
            string transactionId)
        {
            string[] ids =
                state.recentTransactionIds ??
                Array.Empty<string>();
            for (int index = 0; index < ids.Length; index++)
            {
                if (string.Equals(
                        ids[index],
                        transactionId,
                        StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private void AddRecentTransaction(
            GoldMineSaveData state,
            string transactionId)
        {
            if (string.IsNullOrWhiteSpace(transactionId) ||
                ContainsTransaction(state, transactionId))
            {
                return;
            }

            List<string> ids = new List<string>(
                state.recentTransactionIds ??
                Array.Empty<string>());
            ids.Add(transactionId);
            int remove = ids.Count -
                config.recentTransactionMaximum;
            if (remove > 0)
            {
                ids.RemoveRange(0, remove);
            }

            state.recentTransactionIds = ids.ToArray();
        }

        private static GoldMineSaveData Clone(
            GoldMineSaveData source)
        {
            return new GoldMineSaveData
            {
                lastResetUtcDay =
                    source.lastResetUtcDay ?? string.Empty,
                remainingEntries = source.remainingEntries,
                pendingRunId =
                    source.pendingRunId ?? string.Empty,
                pendingTier = source.pendingTier,
                pendingStartedAtUtc =
                    source.pendingStartedAtUtc ?? string.Empty,
                pendingClearedWave =
                    source.pendingClearedWave,
                pendingCheckpointGold =
                    source.pendingCheckpointGold,
                lastResultCode =
                    source.lastResultCode ?? string.Empty,
                recentTransactionIds =
                    (string[])(source.recentTransactionIds ??
                    Array.Empty<string>()).Clone()
            };
        }

        private static void Copy(
            GoldMineSaveData source,
            GoldMineSaveData destination)
        {
            destination.lastResetUtcDay =
                source.lastResetUtcDay;
            destination.remainingEntries =
                source.remainingEntries;
            destination.pendingRunId =
                source.pendingRunId;
            destination.pendingTier =
                source.pendingTier;
            destination.pendingStartedAtUtc =
                source.pendingStartedAtUtc;
            destination.pendingClearedWave =
                source.pendingClearedWave;
            destination.pendingCheckpointGold =
                source.pendingCheckpointGold;
            destination.lastResultCode =
                source.lastResultCode;
            destination.recentTransactionIds =
                (string[])source.recentTransactionIds.Clone();
        }

        private static string DayKey(DateTimeOffset value)
        {
            return value.UtcDateTime.ToString("yyyy-MM-dd");
        }

        private static int SaturatingAdd(int left, int right)
        {
            long value = (long)Math.Max(0, left) +
                Math.Max(0, right);
            return value >= int.MaxValue
                ? int.MaxValue
                : (int)value;
        }
    }
}
