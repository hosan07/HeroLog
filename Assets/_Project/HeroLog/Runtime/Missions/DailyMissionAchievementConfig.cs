using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeroLog.Missions
{
    [Serializable]
    public sealed class MissionRewardDefinition
    {
        public string currency = string.Empty;
        public int amount;
    }

    [Serializable]
    public sealed class DailyMissionDefinition
    {
        public string missionId = string.Empty;
        public string koreanName = string.Empty;
        public string eventType = string.Empty;
        public long target;
        public int activityPoints;
        public MissionRewardDefinition[] rewards =
            Array.Empty<MissionRewardDefinition>();
    }

    [Serializable]
    public sealed class DailyActivityMilestoneDefinition
    {
        public string milestoneId = string.Empty;
        public int requiredPoints;
        public MissionRewardDefinition[] rewards =
            Array.Empty<MissionRewardDefinition>();
    }

    [Serializable]
    public sealed class AchievementTierDefinition
    {
        public int tier;
        public long target;
        public int diamonds;
    }

    [Serializable]
    public sealed class AchievementSeriesDefinition
    {
        public string seriesId = string.Empty;
        public string koreanName = string.Empty;
        public string counterId = string.Empty;
        public string category = string.Empty;
        public AchievementTierDefinition[] tiers =
            Array.Empty<AchievementTierDefinition>();

        public string GetTierId(int tier)
        {
            return $"{seriesId}_tier_{tier}";
        }
    }

    [Serializable]
    public sealed class DailyMissionAchievementConfig
    {
        public const string ResourcePath =
            "Data/DailyMissionAchievement_v001";

        public string version = string.Empty;
        public int unlockStage;
        public string resetTimeZone = string.Empty;
        public int resetHour;
        public int maximumRecentEventIds;
        public int maximumRecentClaimTransactionIds;
        public float progressSaveIntervalSeconds;
        public DailyMissionDefinition[] dailyMissions =
            Array.Empty<DailyMissionDefinition>();
        public DailyActivityMilestoneDefinition[] activityMilestones =
            Array.Empty<DailyActivityMilestoneDefinition>();
        public AchievementSeriesDefinition[] achievementSeries =
            Array.Empty<AchievementSeriesDefinition>();

        public static DailyMissionAchievementConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                throw new InvalidOperationException(
                    $"일일 임무 데이터를 찾을 수 없습니다: {ResourcePath}");
            }

            DailyMissionAchievementConfig config =
                JsonUtility.FromJson<DailyMissionAchievementConfig>(
                    asset.text);
            config.ValidateOrThrow();
            return config;
        }

        public DailyMissionDefinition GetDailyMission(string missionId)
        {
            for (int index = 0; index < dailyMissions.Length; index++)
            {
                if (string.Equals(
                        dailyMissions[index].missionId,
                        missionId,
                        StringComparison.Ordinal))
                {
                    return dailyMissions[index];
                }
            }

            throw new ArgumentOutOfRangeException(
                nameof(missionId),
                $"등록되지 않은 일일 임무입니다: {missionId}");
        }

        public DailyActivityMilestoneDefinition GetMilestone(
            string milestoneId)
        {
            for (int index = 0;
                 index < activityMilestones.Length;
                 index++)
            {
                if (string.Equals(
                        activityMilestones[index].milestoneId,
                        milestoneId,
                        StringComparison.Ordinal))
                {
                    return activityMilestones[index];
                }
            }

            throw new ArgumentOutOfRangeException(
                nameof(milestoneId),
                $"등록되지 않은 활동 보상입니다: {milestoneId}");
        }

        public bool TryGetAchievementTier(
            string tierId,
            out AchievementSeriesDefinition series,
            out AchievementTierDefinition tier)
        {
            for (int seriesIndex = 0;
                 seriesIndex < achievementSeries.Length;
                 seriesIndex++)
            {
                AchievementSeriesDefinition candidate =
                    achievementSeries[seriesIndex];
                for (int tierIndex = 0;
                     tierIndex < candidate.tiers.Length;
                     tierIndex++)
                {
                    AchievementTierDefinition candidateTier =
                        candidate.tiers[tierIndex];
                    if (string.Equals(
                            candidate.GetTierId(candidateTier.tier),
                            tierId,
                            StringComparison.Ordinal))
                    {
                        series = candidate;
                        tier = candidateTier;
                        return true;
                    }
                }
            }

            series = null;
            tier = null;
            return false;
        }

        public void ValidateOrThrow()
        {
            if (version != "v001" ||
                unlockStage != 3 ||
                resetTimeZone != "UTC" ||
                resetHour != 0 ||
                maximumRecentEventIds != 128 ||
                maximumRecentClaimTransactionIds != 64 ||
                progressSaveIntervalSeconds != 10f ||
                dailyMissions == null ||
                dailyMissions.Length != 8 ||
                activityMilestones == null ||
                activityMilestones.Length != 4 ||
                achievementSeries == null ||
                achievementSeries.Length != 8)
            {
                throw new InvalidOperationException(
                    "일일 임무 v001 상위 설정이 올바르지 않습니다.");
            }

            HashSet<string> ids =
                new HashSet<string>(StringComparer.Ordinal);
            int points = 0;
            for (int index = 0; index < dailyMissions.Length; index++)
            {
                DailyMissionDefinition mission = dailyMissions[index];
                if (mission == null ||
                    string.IsNullOrWhiteSpace(mission.missionId) ||
                    !ids.Add(mission.missionId) ||
                    string.IsNullOrWhiteSpace(mission.koreanName) ||
                    string.IsNullOrWhiteSpace(mission.eventType) ||
                    mission.target <= 0 ||
                    mission.activityPoints <= 0)
                {
                    throw new InvalidOperationException(
                        $"일일 임무 {index}가 올바르지 않습니다.");
                }

                ValidateRewards(mission.rewards);
                points += mission.activityPoints;
            }

            if (points != 120)
            {
                throw new InvalidOperationException(
                    "일일 임무 활동 점수 합은 120이어야 합니다.");
            }

            int previousMilestone = 0;
            for (int index = 0;
                 index < activityMilestones.Length;
                 index++)
            {
                DailyActivityMilestoneDefinition milestone =
                    activityMilestones[index];
                if (milestone == null ||
                    string.IsNullOrWhiteSpace(milestone.milestoneId) ||
                    !ids.Add(milestone.milestoneId) ||
                    milestone.requiredPoints <= previousMilestone)
                {
                    throw new InvalidOperationException(
                        $"활동 보상 {index}가 올바르지 않습니다.");
                }

                previousMilestone = milestone.requiredPoints;
                ValidateRewards(milestone.rewards);
            }

            HashSet<string> counters =
                new HashSet<string>(StringComparer.Ordinal);
            for (int index = 0;
                 index < achievementSeries.Length;
                 index++)
            {
                AchievementSeriesDefinition series =
                    achievementSeries[index];
                if (series == null ||
                    string.IsNullOrWhiteSpace(series.seriesId) ||
                    !ids.Add(series.seriesId) ||
                    string.IsNullOrWhiteSpace(series.counterId) ||
                    !counters.Add(series.counterId) ||
                    series.tiers == null ||
                    series.tiers.Length != 3)
                {
                    throw new InvalidOperationException(
                        $"업적 계열 {index}가 올바르지 않습니다.");
                }

                long previousTarget = 0;
                for (int tierIndex = 0;
                     tierIndex < series.tiers.Length;
                     tierIndex++)
                {
                    AchievementTierDefinition tier =
                        series.tiers[tierIndex];
                    if (tier == null ||
                        tier.tier != tierIndex + 1 ||
                        tier.target <= previousTarget ||
                        tier.diamonds <= 0 ||
                        !ids.Add(series.GetTierId(tier.tier)))
                    {
                        throw new InvalidOperationException(
                            $"{series.seriesId} 업적 단계가 올바르지 않습니다.");
                    }

                    previousTarget = tier.target;
                }
            }
        }

        private static void ValidateRewards(
            MissionRewardDefinition[] rewards)
        {
            if (rewards == null || rewards.Length == 0)
            {
                throw new InvalidOperationException(
                    "보상은 한 개 이상이어야 합니다.");
            }

            for (int index = 0; index < rewards.Length; index++)
            {
                MissionRewardDefinition reward = rewards[index];
                if (reward == null ||
                    (reward.currency != "gold" &&
                     reward.currency != "diamonds" &&
                     reward.currency != "enhancement_dust" &&
                     reward.currency != "companion_essence") ||
                    reward.amount <= 0)
                {
                    throw new InvalidOperationException(
                        $"보상 {index}가 올바르지 않습니다.");
                }
            }
        }
    }
}
