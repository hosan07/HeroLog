using System;
using HeroLog.Combat;
using HeroLog.Party;

namespace HeroLog.Save
{
    public enum EquipmentDungeonEntryStatus
    {
        Started,
        Locked,
        NoTickets,
        PendingRun,
        InvalidSlot,
        InvalidTransactionId
    }

    public readonly struct EquipmentDungeonEntryResult
    {
        public EquipmentDungeonEntryResult(
            EquipmentDungeonEntryStatus status,
            int tier,
            int remainingTickets,
            string transactionId)
        {
            Status = status;
            Tier = tier;
            RemainingTickets = remainingTickets;
            TransactionId = transactionId ?? string.Empty;
        }

        public EquipmentDungeonEntryStatus Status { get; }

        public int Tier { get; }

        public int RemainingTickets { get; }

        public string TransactionId { get; }

        public bool Started =>
            Status == EquipmentDungeonEntryStatus.Started;
    }

    public sealed class EquipmentDungeonRunPolicy
    {
        public const string ClearResult = "clear";
        public const string PartyDefeatedResult = "party_defeated";
        public const string TimeoutResult = "timeout";
        public const string InterruptedResult = "interrupted";

        private readonly EquipmentDungeonBattleConfig config;

        public EquipmentDungeonRunPolicy(
            EquipmentDungeonBattleConfig config)
        {
            this.config = config ??
                throw new ArgumentNullException(nameof(config));
        }

        public bool IsUnlocked(int highestClearedStage)
        {
            return highestClearedStage >=
                config.unlockHighestClearedStage;
        }

        public bool RefreshDailyTickets(
            DungeonSaveData state,
            DateTimeOffset now)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            string today = now.UtcDateTime.ToString("yyyy-MM-dd");
            if (string.Equals(
                    state.dailyResetDateUtc,
                    today,
                    StringComparison.Ordinal) ||
                state.hasPendingRun)
            {
                return false;
            }

            state.dailyResetDateUtc = today;
            state.dailyUseCount = 0;
            state.entryTickets = config.dailyTicketMaximum;
            state.entryConsumed = false;
            state.resultCommitted = false;
            state.pendingTransactionId = string.Empty;
            state.pendingTier = 0;
            state.pendingStartedAtUtc = string.Empty;
            return true;
        }

        public EquipmentDungeonEntryResult TryBegin(
            DungeonSaveData state,
            int highestClearedStage,
            EquipmentSlot selectedSlot,
            DateTimeOffset now,
            string transactionId)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            RefreshDailyTickets(state, now);
            if (!IsUnlocked(highestClearedStage))
            {
                return Failure(
                    EquipmentDungeonEntryStatus.Locked,
                    state);
            }

            if (!Enum.IsDefined(typeof(EquipmentSlot), selectedSlot))
            {
                return Failure(
                    EquipmentDungeonEntryStatus.InvalidSlot,
                    state);
            }

            if (string.IsNullOrWhiteSpace(transactionId))
            {
                return Failure(
                    EquipmentDungeonEntryStatus.InvalidTransactionId,
                    state);
            }

            if (state.hasPendingRun)
            {
                return Failure(
                    EquipmentDungeonEntryStatus.PendingRun,
                    state);
            }

            if (state.entryTickets <= 0)
            {
                return Failure(
                    EquipmentDungeonEntryStatus.NoTickets,
                    state);
            }

            int tier = config.CalculateTier(highestClearedStage);
            state.selectedSlot = (int)selectedSlot;
            state.entryTickets--;
            state.dailyUseCount++;
            state.hasPendingRun = true;
            state.entryConsumed = true;
            state.resultCommitted = false;
            state.pendingTransactionId = transactionId;
            state.pendingTier = tier;
            state.pendingStartedAtUtc =
                now.UtcDateTime.ToString("O");
            state.lastResultCode = string.Empty;
            return new EquipmentDungeonEntryResult(
                EquipmentDungeonEntryStatus.Started,
                tier,
                state.entryTickets,
                transactionId);
        }

        public bool CommitResult(
            DungeonSaveData state,
            string resultCode)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (!state.hasPendingRun ||
                !state.entryConsumed ||
                state.resultCommitted ||
                !IsValidResultCode(resultCode))
            {
                return false;
            }

            state.hasPendingRun = false;
            state.resultCommitted = true;
            state.lastResultCode = resultCode;
            return true;
        }

        public bool ResolveInterrupted(
            DungeonSaveData state,
            out string transactionId)
        {
            transactionId = string.Empty;
            if (state == null ||
                !state.hasPendingRun ||
                !state.entryConsumed ||
                state.resultCommitted)
            {
                return false;
            }

            transactionId = state.pendingTransactionId;
            return CommitResult(state, InterruptedResult);
        }

        public static bool IsValidResultCode(string resultCode)
        {
            return resultCode == ClearResult ||
                resultCode == PartyDefeatedResult ||
                resultCode == TimeoutResult ||
                resultCode == InterruptedResult;
        }

        private static EquipmentDungeonEntryResult Failure(
            EquipmentDungeonEntryStatus status,
            DungeonSaveData state)
        {
            return new EquipmentDungeonEntryResult(
                status,
                state.pendingTier,
                state.entryTickets,
                state.pendingTransactionId);
        }
    }
}
