using System;
using System.Collections.Generic;
using System.Linq;

namespace HeroLog.Missions
{
    [Serializable]
    public sealed class MissionProgressSaveRecord
    {
        public string missionId = string.Empty;
        public long value;
    }

    [Serializable]
    public sealed class AchievementProgressSaveRecord
    {
        public string counterId = string.Empty;
        public long value;
    }

    [Serializable]
    public sealed class MissionSaveData
    {
        public string dailyDayKeyUtc = string.Empty;
        public string lastSeenAtUtc = string.Empty;
        public MissionProgressSaveRecord[] dailyProgress =
            Array.Empty<MissionProgressSaveRecord>();
        public string[] claimedDailyMissionIds = Array.Empty<string>();
        public string[] claimedDailyMilestoneIds = Array.Empty<string>();
        public AchievementProgressSaveRecord[] achievementProgress =
            Array.Empty<AchievementProgressSaveRecord>();
        public string[] claimedAchievementTierIds = Array.Empty<string>();
        public string[] recentEventIds = Array.Empty<string>();
        public string[] recentClaimTransactionIds = Array.Empty<string>();
    }

    public enum MissionClaimStatus
    {
        Success,
        Locked,
        NotComplete,
        AlreadyClaimed,
        UnknownId
    }

    public readonly struct MissionRewardBundle
    {
        public MissionRewardBundle(
            int gold,
            int diamonds,
            int enhancementDust,
            int companionEssence)
        {
            Gold = gold;
            Diamonds = diamonds;
            EnhancementDust = enhancementDust;
            CompanionEssence = companionEssence;
        }

        public int Gold { get; }

        public int Diamonds { get; }

        public int EnhancementDust { get; }

        public int CompanionEssence { get; }

        public bool IsEmpty =>
            Gold == 0 &&
            Diamonds == 0 &&
            EnhancementDust == 0 &&
            CompanionEssence == 0;

        public MissionRewardBundle Add(MissionRewardBundle other)
        {
            return new MissionRewardBundle(
                Gold + other.Gold,
                Diamonds + other.Diamonds,
                EnhancementDust + other.EnhancementDust,
                CompanionEssence + other.CompanionEssence);
        }
    }

    public readonly struct MissionClaimResult
    {
        public MissionClaimResult(
            MissionClaimStatus status,
            MissionRewardBundle rewards,
            string[] transactionIds)
        {
            Status = status;
            Rewards = rewards;
            TransactionIds = transactionIds ?? Array.Empty<string>();
        }

        public MissionClaimStatus Status { get; }

        public MissionRewardBundle Rewards { get; }

        public string[] TransactionIds { get; }

        public bool Succeeded => Status == MissionClaimStatus.Success;
    }

    public readonly struct MissionEventResult
    {
        public MissionEventResult(
            bool applied,
            bool dailyReset,
            bool clockRollbackDetected,
            bool dailyCompleted,
            bool achievementReached)
        {
            Applied = applied;
            DailyReset = dailyReset;
            ClockRollbackDetected = clockRollbackDetected;
            DailyCompleted = dailyCompleted;
            AchievementReached = achievementReached;
        }

        public bool Applied { get; }

        public bool DailyReset { get; }

        public bool ClockRollbackDetected { get; }

        public bool DailyCompleted { get; }

        public bool AchievementReached { get; }
    }

    public readonly struct DailyRefreshResult
    {
        public DailyRefreshResult(
            bool reset,
            bool clockRollbackDetected)
        {
            Reset = reset;
            ClockRollbackDetected = clockRollbackDetected;
        }

        public bool Reset { get; }

        public bool ClockRollbackDetected { get; }
    }

    public sealed class DailyMissionAchievementService
    {
        private readonly DailyMissionAchievementConfig config;
        private MissionSaveData state;

        public DailyMissionAchievementService(
            DailyMissionAchievementConfig config)
        {
            this.config = config ??
                throw new ArgumentNullException(nameof(config));
            config.ValidateOrThrow();
            state = new MissionSaveData();
        }

        public MissionSaveData State => state;

        public DailyMissionAchievementConfig Config => config;

        public MissionSaveData Capture()
        {
            return new MissionSaveData
            {
                dailyDayKeyUtc = state.dailyDayKeyUtc,
                lastSeenAtUtc = state.lastSeenAtUtc,
                dailyProgress = state.dailyProgress
                    .Where(record => record != null)
                    .Select(record => new MissionProgressSaveRecord
                    {
                        missionId = record.missionId,
                        value = record.value
                    })
                    .ToArray(),
                claimedDailyMissionIds =
                    (string[])state.claimedDailyMissionIds.Clone(),
                claimedDailyMilestoneIds =
                    (string[])state.claimedDailyMilestoneIds.Clone(),
                achievementProgress = state.achievementProgress
                    .Where(record => record != null)
                    .Select(record => new AchievementProgressSaveRecord
                    {
                        counterId = record.counterId,
                        value = record.value
                    })
                    .ToArray(),
                claimedAchievementTierIds =
                    (string[])state.claimedAchievementTierIds.Clone(),
                recentEventIds =
                    (string[])state.recentEventIds.Clone(),
                recentClaimTransactionIds =
                    (string[])state.recentClaimTransactionIds.Clone()
            };
        }

        public int ActivityPoints
        {
            get
            {
                int total = 0;
                HashSet<string> claimed = new HashSet<string>(
                    state.claimedDailyMissionIds,
                    StringComparer.Ordinal);
                for (int index = 0;
                     index < config.dailyMissions.Length;
                     index++)
                {
                    DailyMissionDefinition mission =
                        config.dailyMissions[index];
                    if (claimed.Contains(mission.missionId))
                    {
                        total += mission.activityPoints;
                    }
                }

                return total;
            }
        }

        public void Restore(
            MissionSaveData saved,
            DateTimeOffset nowUtc)
        {
            state = saved ?? new MissionSaveData();
            SanitizeState();
            if (string.IsNullOrWhiteSpace(state.lastSeenAtUtc))
            {
                state.lastSeenAtUtc = nowUtc.UtcDateTime.ToString("O");
            }
        }

        public bool IsDailyUnlocked(int highestClearedStage)
        {
            return highestClearedStage >= config.unlockStage;
        }

        public DailyRefreshResult RefreshDaily(
            DateTimeOffset nowUtc,
            bool dailyUnlocked)
        {
            DateTimeOffset normalized = nowUtc.ToUniversalTime();
            if (TryParseUtc(state.lastSeenAtUtc, out DateTimeOffset lastSeen) &&
                normalized < lastSeen)
            {
                return new DailyRefreshResult(
                    reset: false,
                    clockRollbackDetected: true);
            }

            bool reset = false;
            string today = DayKey(normalized);
            if (dailyUnlocked &&
                !string.Equals(
                    state.dailyDayKeyUtc,
                    today,
                    StringComparison.Ordinal))
            {
                state.dailyDayKeyUtc = today;
                state.dailyProgress =
                    Array.Empty<MissionProgressSaveRecord>();
                state.claimedDailyMissionIds = Array.Empty<string>();
                state.claimedDailyMilestoneIds = Array.Empty<string>();
                reset = true;
            }

            state.lastSeenAtUtc = normalized.UtcDateTime.ToString("O");
            return new DailyRefreshResult(reset, false);
        }

        public MissionEventResult RecordEvent(
            string eventType,
            long amount,
            string eventId,
            DateTimeOffset nowUtc,
            bool dailyUnlocked,
            bool useMaximum = false)
        {
            DailyRefreshResult refresh =
                RefreshDaily(nowUtc, dailyUnlocked);
            if (string.IsNullOrWhiteSpace(eventType) ||
                string.IsNullOrWhiteSpace(eventId) ||
                amount <= 0 ||
                Contains(state.recentEventIds, eventId))
            {
                return new MissionEventResult(
                    applied: false,
                    refresh.Reset,
                    refresh.ClockRollbackDetected,
                    dailyCompleted: false,
                    achievementReached: false);
            }

            bool knownEvent = false;
            bool dailyCompleted = false;
            if (dailyUnlocked)
            {
                for (int index = 0;
                     index < config.dailyMissions.Length;
                     index++)
                {
                    DailyMissionDefinition mission =
                        config.dailyMissions[index];
                    if (!string.Equals(
                            mission.eventType,
                            eventType,
                            StringComparison.Ordinal))
                    {
                        continue;
                    }

                    knownEvent = true;
                    long previous =
                        GetDailyProgress(mission.missionId);
                    long next = Math.Min(
                        mission.target,
                        useMaximum
                            ? Math.Max(previous, amount)
                            : previous + amount);
                    SetDailyProgress(mission.missionId, next);
                    dailyCompleted |=
                        previous < mission.target &&
                        next >= mission.target;
                }
            }

            bool achievementReached = false;
            for (int index = 0;
                 index < config.achievementSeries.Length;
                 index++)
            {
                AchievementSeriesDefinition series =
                    config.achievementSeries[index];
                if (!string.Equals(
                        series.counterId,
                        eventType,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                knownEvent = true;
                long previous =
                    GetAchievementProgress(series.counterId);
                long next = useMaximum
                    ? Math.Max(previous, amount)
                    : checked(previous + amount);
                SetAchievementProgress(series.counterId, next);
                for (int tierIndex = 0;
                     tierIndex < series.tiers.Length;
                     tierIndex++)
                {
                    AchievementTierDefinition tier =
                        series.tiers[tierIndex];
                    achievementReached |=
                        previous < tier.target &&
                        next >= tier.target;
                }
            }

            if (!knownEvent)
            {
                return new MissionEventResult(
                    applied: false,
                    refresh.Reset,
                    refresh.ClockRollbackDetected,
                    dailyCompleted: false,
                    achievementReached: false);
            }

            state.recentEventIds = AppendBounded(
                state.recentEventIds,
                eventId,
                config.maximumRecentEventIds);
            return new MissionEventResult(
                applied: true,
                refresh.Reset,
                refresh.ClockRollbackDetected,
                dailyCompleted,
                achievementReached);
        }

        public MissionClaimResult ClaimDailyMission(
            string missionId,
            int highestClearedStage,
            DateTimeOffset nowUtc)
        {
            if (!IsDailyUnlocked(highestClearedStage))
            {
                return Failure(MissionClaimStatus.Locked);
            }

            RefreshDaily(nowUtc, dailyUnlocked: true);
            DailyMissionDefinition mission;
            try
            {
                mission = config.GetDailyMission(missionId);
            }
            catch (ArgumentOutOfRangeException)
            {
                return Failure(MissionClaimStatus.UnknownId);
            }

            string transactionId =
                $"daily:{state.dailyDayKeyUtc}:{mission.missionId}";
            if (Contains(state.claimedDailyMissionIds, mission.missionId) ||
                Contains(
                    state.recentClaimTransactionIds,
                    transactionId))
            {
                return Failure(MissionClaimStatus.AlreadyClaimed);
            }

            if (GetDailyProgress(mission.missionId) < mission.target)
            {
                return Failure(MissionClaimStatus.NotComplete);
            }

            state.claimedDailyMissionIds = AppendUnique(
                state.claimedDailyMissionIds,
                mission.missionId);
            AddClaimTransaction(transactionId);
            return Success(
                ConvertRewards(mission.rewards),
                transactionId);
        }

        public MissionClaimResult ClaimActivityMilestone(
            string milestoneId,
            int highestClearedStage,
            DateTimeOffset nowUtc)
        {
            if (!IsDailyUnlocked(highestClearedStage))
            {
                return Failure(MissionClaimStatus.Locked);
            }

            RefreshDaily(nowUtc, dailyUnlocked: true);
            DailyActivityMilestoneDefinition milestone;
            try
            {
                milestone = config.GetMilestone(milestoneId);
            }
            catch (ArgumentOutOfRangeException)
            {
                return Failure(MissionClaimStatus.UnknownId);
            }

            string transactionId =
                $"daily:{state.dailyDayKeyUtc}:{milestone.milestoneId}";
            if (Contains(
                    state.claimedDailyMilestoneIds,
                    milestone.milestoneId) ||
                Contains(
                    state.recentClaimTransactionIds,
                    transactionId))
            {
                return Failure(MissionClaimStatus.AlreadyClaimed);
            }

            if (ActivityPoints < milestone.requiredPoints)
            {
                return Failure(MissionClaimStatus.NotComplete);
            }

            state.claimedDailyMilestoneIds = AppendUnique(
                state.claimedDailyMilestoneIds,
                milestone.milestoneId);
            AddClaimTransaction(transactionId);
            return Success(
                ConvertRewards(milestone.rewards),
                transactionId);
        }

        public MissionClaimResult ClaimAchievement(
            string tierId)
        {
            if (!config.TryGetAchievementTier(
                    tierId,
                    out AchievementSeriesDefinition series,
                    out AchievementTierDefinition tier))
            {
                return Failure(MissionClaimStatus.UnknownId);
            }

            string transactionId = $"achievement:{tierId}";
            if (Contains(state.claimedAchievementTierIds, tierId) ||
                Contains(
                    state.recentClaimTransactionIds,
                    transactionId))
            {
                return Failure(MissionClaimStatus.AlreadyClaimed);
            }

            if (GetAchievementProgress(series.counterId) < tier.target)
            {
                return Failure(MissionClaimStatus.NotComplete);
            }

            state.claimedAchievementTierIds = AppendUnique(
                state.claimedAchievementTierIds,
                tierId);
            AddClaimTransaction(transactionId);
            return Success(
                new MissionRewardBundle(
                    gold: 0,
                    diamonds: tier.diamonds,
                    enhancementDust: 0,
                    companionEssence: 0),
                transactionId);
        }

        public MissionClaimResult ClaimAllDaily(
            int highestClearedStage,
            DateTimeOffset nowUtc)
        {
            if (!IsDailyUnlocked(highestClearedStage))
            {
                return Failure(MissionClaimStatus.Locked);
            }

            RefreshDaily(nowUtc, dailyUnlocked: true);
            MissionRewardBundle total = default;
            List<string> transactions = new List<string>();
            for (int index = 0;
                 index < config.dailyMissions.Length;
                 index++)
            {
                MissionClaimResult result = ClaimDailyMission(
                    config.dailyMissions[index].missionId,
                    highestClearedStage,
                    nowUtc);
                if (result.Succeeded)
                {
                    total = total.Add(result.Rewards);
                    transactions.AddRange(result.TransactionIds);
                }
            }

            DailyActivityMilestoneDefinition[] ordered =
                config.activityMilestones
                    .OrderBy(milestone => milestone.requiredPoints)
                    .ToArray();
            for (int index = 0; index < ordered.Length; index++)
            {
                MissionClaimResult result = ClaimActivityMilestone(
                    ordered[index].milestoneId,
                    highestClearedStage,
                    nowUtc);
                if (result.Succeeded)
                {
                    total = total.Add(result.Rewards);
                    transactions.AddRange(result.TransactionIds);
                }
            }

            return transactions.Count == 0
                ? Failure(MissionClaimStatus.NotComplete)
                : new MissionClaimResult(
                    MissionClaimStatus.Success,
                    total,
                    transactions.ToArray());
        }

        public long GetDailyProgress(string missionId)
        {
            for (int index = 0;
                 index < state.dailyProgress.Length;
                 index++)
            {
                MissionProgressSaveRecord record =
                    state.dailyProgress[index];
                if (record != null &&
                    string.Equals(
                        record.missionId,
                        missionId,
                        StringComparison.Ordinal))
                {
                    return Math.Max(0, record.value);
                }
            }

            return 0;
        }

        public long GetAchievementProgress(string counterId)
        {
            for (int index = 0;
                 index < state.achievementProgress.Length;
                 index++)
            {
                AchievementProgressSaveRecord record =
                    state.achievementProgress[index];
                if (record != null &&
                    string.Equals(
                        record.counterId,
                        counterId,
                        StringComparison.Ordinal))
                {
                    return Math.Max(0, record.value);
                }
            }

            return 0;
        }

        public bool IsDailyMissionClaimed(string missionId)
        {
            return Contains(state.claimedDailyMissionIds, missionId);
        }

        public bool IsMilestoneClaimed(string milestoneId)
        {
            return Contains(state.claimedDailyMilestoneIds, milestoneId);
        }

        public bool IsAchievementClaimed(string tierId)
        {
            return Contains(state.claimedAchievementTierIds, tierId);
        }

        public int GetClaimableCount(int highestClearedStage)
        {
            int count = 0;
            if (IsDailyUnlocked(highestClearedStage))
            {
                for (int index = 0;
                     index < config.dailyMissions.Length;
                     index++)
                {
                    DailyMissionDefinition mission =
                        config.dailyMissions[index];
                    if (!IsDailyMissionClaimed(mission.missionId) &&
                        GetDailyProgress(mission.missionId) >=
                        mission.target)
                    {
                        count++;
                    }
                }

                for (int index = 0;
                     index < config.activityMilestones.Length;
                     index++)
                {
                    DailyActivityMilestoneDefinition milestone =
                        config.activityMilestones[index];
                    if (!IsMilestoneClaimed(milestone.milestoneId) &&
                        ActivityPoints >= milestone.requiredPoints)
                    {
                        count++;
                    }
                }
            }

            for (int seriesIndex = 0;
                 seriesIndex < config.achievementSeries.Length;
                 seriesIndex++)
            {
                AchievementSeriesDefinition series =
                    config.achievementSeries[seriesIndex];
                long progress =
                    GetAchievementProgress(series.counterId);
                for (int tierIndex = 0;
                     tierIndex < series.tiers.Length;
                     tierIndex++)
                {
                    AchievementTierDefinition tier =
                        series.tiers[tierIndex];
                    string tierId = series.GetTierId(tier.tier);
                    if (!IsAchievementClaimed(tierId) &&
                        progress >= tier.target)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private void SetDailyProgress(string missionId, long value)
        {
            List<MissionProgressSaveRecord> records =
                state.dailyProgress.ToList();
            MissionProgressSaveRecord record = records.FirstOrDefault(
                item => item != null &&
                    string.Equals(
                        item.missionId,
                        missionId,
                        StringComparison.Ordinal));
            if (record == null)
            {
                records.Add(new MissionProgressSaveRecord
                {
                    missionId = missionId,
                    value = Math.Max(0, value)
                });
            }
            else
            {
                record.value = Math.Max(0, value);
            }

            state.dailyProgress = records.ToArray();
        }

        private void SetAchievementProgress(
            string counterId,
            long value)
        {
            List<AchievementProgressSaveRecord> records =
                state.achievementProgress.ToList();
            AchievementProgressSaveRecord record =
                records.FirstOrDefault(
                    item => item != null &&
                        string.Equals(
                            item.counterId,
                            counterId,
                            StringComparison.Ordinal));
            if (record == null)
            {
                records.Add(new AchievementProgressSaveRecord
                {
                    counterId = counterId,
                    value = Math.Max(0, value)
                });
            }
            else
            {
                record.value = Math.Max(0, value);
            }

            state.achievementProgress = records.ToArray();
        }

        private void SanitizeState()
        {
            state.dailyDayKeyUtc ??= string.Empty;
            state.lastSeenAtUtc ??= string.Empty;
            state.dailyProgress = (state.dailyProgress ??
                Array.Empty<MissionProgressSaveRecord>())
                .Where(record =>
                    record != null &&
                    config.dailyMissions.Any(mission =>
                        mission.missionId == record.missionId))
                .GroupBy(record => record.missionId)
                .Select(group => new MissionProgressSaveRecord
                {
                    missionId = group.Key,
                    value = Math.Max(
                        0,
                        group.Max(record => record.value))
                })
                .ToArray();
            state.claimedDailyMissionIds = FilterKnownUnique(
                state.claimedDailyMissionIds,
                config.dailyMissions.Select(
                    mission => mission.missionId));
            state.claimedDailyMilestoneIds = FilterKnownUnique(
                state.claimedDailyMilestoneIds,
                config.activityMilestones.Select(
                    milestone => milestone.milestoneId));
            HashSet<string> counterIds = new HashSet<string>(
                config.achievementSeries.Select(
                    series => series.counterId),
                StringComparer.Ordinal);
            state.achievementProgress = (state.achievementProgress ??
                Array.Empty<AchievementProgressSaveRecord>())
                .Where(record =>
                    record != null &&
                    counterIds.Contains(record.counterId))
                .GroupBy(record => record.counterId)
                .Select(group => new AchievementProgressSaveRecord
                {
                    counterId = group.Key,
                    value = Math.Max(
                        0,
                        group.Max(record => record.value))
                })
                .ToArray();
            List<string> tierIds = new List<string>();
            for (int seriesIndex = 0;
                 seriesIndex < config.achievementSeries.Length;
                 seriesIndex++)
            {
                AchievementSeriesDefinition series =
                    config.achievementSeries[seriesIndex];
                for (int tierIndex = 0;
                     tierIndex < series.tiers.Length;
                     tierIndex++)
                {
                    tierIds.Add(
                        series.GetTierId(
                            series.tiers[tierIndex].tier));
                }
            }

            state.claimedAchievementTierIds = FilterKnownUnique(
                state.claimedAchievementTierIds,
                tierIds);
            state.recentEventIds = FilterNonEmptyUniqueBounded(
                state.recentEventIds,
                config.maximumRecentEventIds);
            state.recentClaimTransactionIds =
                FilterNonEmptyUniqueBounded(
                    state.recentClaimTransactionIds,
                    config.maximumRecentClaimTransactionIds);
        }

        private static string[] FilterKnownUnique(
            string[] values,
            IEnumerable<string> knownValues)
        {
            HashSet<string> known = new HashSet<string>(
                knownValues,
                StringComparer.Ordinal);
            return (values ?? Array.Empty<string>())
                .Where(value =>
                    !string.IsNullOrWhiteSpace(value) &&
                    known.Contains(value))
                .Distinct(StringComparer.Ordinal)
                .ToArray();
        }

        private static string[] FilterNonEmptyUniqueBounded(
            string[] values,
            int maximum)
        {
            string[] unique = (values ?? Array.Empty<string>())
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Distinct(StringComparer.Ordinal)
                .ToArray();
            return unique.Length <= maximum
                ? unique
                : unique
                    .Skip(unique.Length - maximum)
                    .ToArray();
        }

        private void AddClaimTransaction(string transactionId)
        {
            state.recentClaimTransactionIds = AppendBounded(
                state.recentClaimTransactionIds,
                transactionId,
                config.maximumRecentClaimTransactionIds);
        }

        private static MissionRewardBundle ConvertRewards(
            MissionRewardDefinition[] rewards)
        {
            int gold = 0;
            int diamonds = 0;
            int enhancementDust = 0;
            int companionEssence = 0;
            for (int index = 0; index < rewards.Length; index++)
            {
                MissionRewardDefinition reward = rewards[index];
                switch (reward.currency)
                {
                    case "gold":
                        gold += reward.amount;
                        break;
                    case "diamonds":
                        diamonds += reward.amount;
                        break;
                    case "enhancement_dust":
                        enhancementDust += reward.amount;
                        break;
                    case "companion_essence":
                        companionEssence += reward.amount;
                        break;
                }
            }

            return new MissionRewardBundle(
                gold,
                diamonds,
                enhancementDust,
                companionEssence);
        }

        private static MissionClaimResult Success(
            MissionRewardBundle rewards,
            string transactionId)
        {
            return new MissionClaimResult(
                MissionClaimStatus.Success,
                rewards,
                new[] { transactionId });
        }

        private static MissionClaimResult Failure(
            MissionClaimStatus status)
        {
            return new MissionClaimResult(
                status,
                default,
                Array.Empty<string>());
        }

        private static string DayKey(DateTimeOffset utc)
        {
            return utc.UtcDateTime.ToString("yyyy-MM-dd");
        }

        private static bool TryParseUtc(
            string value,
            out DateTimeOffset parsed)
        {
            return DateTimeOffset.TryParse(
                value,
                null,
                System.Globalization.DateTimeStyles.AssumeUniversal |
                System.Globalization.DateTimeStyles.AdjustToUniversal,
                out parsed);
        }

        private static bool Contains(string[] values, string value)
        {
            return Array.IndexOf(values ?? Array.Empty<string>(), value) >= 0;
        }

        private static string[] AppendUnique(
            string[] values,
            string value)
        {
            if (Contains(values, value))
            {
                return values;
            }

            string[] source = values ?? Array.Empty<string>();
            string[] result = new string[source.Length + 1];
            Array.Copy(source, result, source.Length);
            result[result.Length - 1] = value;
            return result;
        }

        private static string[] AppendBounded(
            string[] values,
            string value,
            int maximum)
        {
            string[] unique = AppendUnique(values, value);
            if (unique.Length <= maximum)
            {
                return unique;
            }

            string[] result = new string[maximum];
            Array.Copy(
                unique,
                unique.Length - maximum,
                result,
                0,
                maximum);
            return result;
        }
    }
}
