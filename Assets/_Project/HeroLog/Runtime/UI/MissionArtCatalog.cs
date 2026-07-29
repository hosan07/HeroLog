using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeroLog.UI
{
    [Serializable]
    public sealed class MissionIconArtEntry
    {
        public string missionId = string.Empty;
        public Sprite sprite;
    }

    [Serializable]
    public sealed class MissionActivityArtEntry
    {
        public int requiredPoints;
        public Sprite sprite;
    }

    [CreateAssetMenu(
        fileName = "MissionArtCatalog_v008",
        menuName = "HERO LOG/Mission Art Catalog")]
    public sealed class MissionArtCatalog : ScriptableObject
    {
        public const string ResourcePath = "UI/MissionArtCatalog_v008";
        public const int ClaimFrameCount = 6;
        public const float ClaimFramesPerSecond = 12f;

        public static readonly string[] ExpectedMissionIds =
        {
            "daily_monster_kill_30",
            "daily_main_stage_clear_5",
            "daily_boss_defeat_1",
            "daily_equipment_dungeon_clear_1",
            "daily_equipment_enhance_3",
            "daily_growth_levelup_1",
            "daily_offline_claim_1",
            "daily_pet_summon_1"
        };

        public static readonly int[] ExpectedActivityPoints =
        {
            20,
            50,
            80,
            100
        };

        [SerializeField]
        private MissionIconArtEntry[] missionIcons =
            Array.Empty<MissionIconArtEntry>();

        [SerializeField]
        private MissionActivityArtEntry[] activityChests =
            Array.Empty<MissionActivityArtEntry>();

        [SerializeField]
        private Sprite[] achievementMedals = Array.Empty<Sprite>();

        [SerializeField]
        private Sprite[] claimFrames = Array.Empty<Sprite>();

        private Dictionary<string, Sprite> missionLookup;
        private Dictionary<int, Sprite> activityLookup;

        public MissionIconArtEntry[] MissionIcons
        {
            get => missionIcons;
            set
            {
                missionIcons = value ?? Array.Empty<MissionIconArtEntry>();
                missionLookup = null;
            }
        }

        public MissionActivityArtEntry[] ActivityChests
        {
            get => activityChests;
            set
            {
                activityChests =
                    value ?? Array.Empty<MissionActivityArtEntry>();
                activityLookup = null;
            }
        }

        public Sprite[] AchievementMedals
        {
            get => achievementMedals;
            set => achievementMedals = value ?? Array.Empty<Sprite>();
        }

        public Sprite[] ClaimFrames
        {
            get => claimFrames;
            set => claimFrames = value ?? Array.Empty<Sprite>();
        }

        public static MissionArtCatalog Load()
        {
            MissionArtCatalog catalog =
                Resources.Load<MissionArtCatalog>(ResourcePath);
            if (catalog == null)
            {
                throw new InvalidOperationException(
                    $"임무 Art Catalog를 찾을 수 없습니다: {ResourcePath}");
            }

            catalog.ValidateOrThrow();
            return catalog;
        }

        public Sprite GetMissionIcon(string missionId)
        {
            EnsureLookups();
            if (!missionLookup.TryGetValue(
                    missionId ?? string.Empty,
                    out Sprite sprite))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(missionId),
                    $"등록되지 않은 임무 아이콘 ID입니다: {missionId}");
            }

            return sprite;
        }

        public Sprite GetActivityChest(int requiredPoints)
        {
            EnsureLookups();
            if (!activityLookup.TryGetValue(
                    requiredPoints,
                    out Sprite sprite))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(requiredPoints),
                    $"등록되지 않은 활동도 상자입니다: {requiredPoints}");
            }

            return sprite;
        }

        public Sprite GetAchievementMedal(int tier)
        {
            if (tier < 1 || tier > achievementMedals.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(tier));
            }

            return achievementMedals[tier - 1];
        }

        public void ValidateOrThrow()
        {
            ValidateMissionIcons();
            ValidateActivityChests();
            ValidateUniqueSprites(
                achievementMedals,
                3,
                "업적 메달");
            ValidateUniqueSprites(
                claimFrames,
                ClaimFrameCount,
                "임무 수령 VFX");
        }

        private void ValidateMissionIcons()
        {
            if (missionIcons == null ||
                missionIcons.Length != ExpectedMissionIds.Length)
            {
                throw new InvalidOperationException(
                    $"임무 아이콘은 {ExpectedMissionIds.Length}개여야 합니다.");
            }

            HashSet<string> expected = new HashSet<string>(
                ExpectedMissionIds,
                StringComparer.Ordinal);
            HashSet<string> found = new HashSet<string>(
                StringComparer.Ordinal);
            HashSet<Sprite> sprites = new HashSet<Sprite>();
            for (int index = 0; index < missionIcons.Length; index++)
            {
                MissionIconArtEntry entry = missionIcons[index];
                if (entry == null ||
                    !expected.Contains(entry.missionId) ||
                    !found.Add(entry.missionId) ||
                    entry.sprite == null ||
                    !sprites.Add(entry.sprite))
                {
                    throw new InvalidOperationException(
                        $"임무 아이콘 항목 {index}가 올바르지 않습니다.");
                }
            }
        }

        private void ValidateActivityChests()
        {
            if (activityChests == null ||
                activityChests.Length != ExpectedActivityPoints.Length)
            {
                throw new InvalidOperationException(
                    $"활동도 상자는 {ExpectedActivityPoints.Length}개여야 합니다.");
            }

            HashSet<int> expected =
                new HashSet<int>(ExpectedActivityPoints);
            HashSet<int> found = new HashSet<int>();
            HashSet<Sprite> sprites = new HashSet<Sprite>();
            for (int index = 0; index < activityChests.Length; index++)
            {
                MissionActivityArtEntry entry = activityChests[index];
                if (entry == null ||
                    !expected.Contains(entry.requiredPoints) ||
                    !found.Add(entry.requiredPoints) ||
                    entry.sprite == null ||
                    !sprites.Add(entry.sprite))
                {
                    throw new InvalidOperationException(
                        $"활동도 상자 항목 {index}가 올바르지 않습니다.");
                }
            }
        }

        private static void ValidateUniqueSprites(
            Sprite[] sprites,
            int expectedCount,
            string label)
        {
            if (sprites == null || sprites.Length != expectedCount)
            {
                throw new InvalidOperationException(
                    $"{label}은 {expectedCount}개여야 합니다.");
            }

            HashSet<Sprite> unique = new HashSet<Sprite>();
            for (int index = 0; index < sprites.Length; index++)
            {
                if (sprites[index] == null ||
                    !unique.Add(sprites[index]))
                {
                    throw new InvalidOperationException(
                        $"{label} {index}가 올바르지 않습니다.");
                }
            }
        }

        private void EnsureLookups()
        {
            if (missionLookup != null && activityLookup != null)
            {
                return;
            }

            ValidateOrThrow();
            missionLookup = new Dictionary<string, Sprite>(
                StringComparer.Ordinal);
            for (int index = 0; index < missionIcons.Length; index++)
            {
                missionLookup.Add(
                    missionIcons[index].missionId,
                    missionIcons[index].sprite);
            }

            activityLookup = new Dictionary<int, Sprite>();
            for (int index = 0; index < activityChests.Length; index++)
            {
                activityLookup.Add(
                    activityChests[index].requiredPoints,
                    activityChests[index].sprite);
            }
        }
    }

    public sealed class MissionClaimVfxState
    {
        private float elapsed;

        public bool IsPlaying { get; private set; }

        public int FrameIndex { get; private set; }

        public int PlayCount { get; private set; }

        public bool TryPlay(bool rewardTransactionSucceeded)
        {
            if (!rewardTransactionSucceeded)
            {
                return false;
            }

            elapsed = 0f;
            FrameIndex = 0;
            IsPlaying = true;
            PlayCount++;
            return true;
        }

        public void Advance(float deltaTime)
        {
            if (!IsPlaying)
            {
                return;
            }

            elapsed += Mathf.Max(0f, deltaTime);
            FrameIndex = Mathf.Min(
                MissionArtCatalog.ClaimFrameCount - 1,
                Mathf.FloorToInt(
                    elapsed * MissionArtCatalog.ClaimFramesPerSecond));
            if (elapsed >=
                MissionArtCatalog.ClaimFrameCount /
                MissionArtCatalog.ClaimFramesPerSecond)
            {
                IsPlaying = false;
            }
        }

        public void Stop()
        {
            elapsed = 0f;
            FrameIndex = 0;
            IsPlaying = false;
        }
    }
}
