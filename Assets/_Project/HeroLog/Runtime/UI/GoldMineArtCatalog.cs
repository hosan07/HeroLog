using System;
using UnityEngine;

namespace HeroLog.UI
{
    public enum GoldMineMonsterKind
    {
        GoldSlime,
        MineRaider,
        GildedGolem
    }

    public enum GoldMineMonsterAnimation
    {
        Idle,
        Move,
        Attack,
        Hit,
        Death
    }

    public enum GoldMineRewardVfx
    {
        None,
        Checkpoint,
        Clear
    }

    [CreateAssetMenu(
        fileName = "GoldMineArtCatalog_v011",
        menuName = "HERO LOG/Gold Mine Art Catalog")]
    public sealed class GoldMineArtCatalog : ScriptableObject
    {
        public const string ResourcePath =
            "UI/GoldMineArtCatalog_v011";
        public const int GoldSlimeMoveFrameCount = 6;
        public const int GoldSlimeAttackFrameCount = 6;
        public const int GoldSlimeHitFrameCount = 4;
        public const int GoldSlimeDeathFrameCount = 6;
        public const int GildedGolemIdleFrameCount = 6;
        public const int GildedGolemMoveFrameCount = 6;
        public const int GildedGolemAttackFrameCount = 6;
        public const int GildedGolemHitFrameCount = 6;
        public const int GildedGolemDeathFrameCount = 8;
        public const int CheckpointFrameCount = 4;
        public const int ClearFrameCount = 6;
        public const float GoldSlimeMoveFps = 10f;
        public const float GoldSlimeAttackFps = 12f;
        public const float GoldSlimeHitFps = 12f;
        public const float GoldSlimeDeathFps = 10f;
        public const float GildedGolemIdleFps = 8f;
        public const float GildedGolemMoveFps = 10f;
        public const float GildedGolemAttackFps = 12f;
        public const float GildedGolemHitFps = 12f;
        public const float GildedGolemDeathFps = 10f;
        public const float RewardVfxFps = 12f;

        [SerializeField] private Sprite battleBackground;
        [SerializeField] private Sprite entryIcon;
        [SerializeField] private Sprite rewardIcon;
        [SerializeField] private Sprite[] goldSlimeMove =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] goldSlimeAttack =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] goldSlimeHit =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] goldSlimeDeath =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] gildedGolemIdle =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] gildedGolemMove =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] gildedGolemAttack =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] gildedGolemHit =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] gildedGolemDeath =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] checkpointFrames =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] clearFrames =
            Array.Empty<Sprite>();

        public Sprite BattleBackground
        {
            get => battleBackground;
            set => battleBackground = value;
        }

        public Sprite EntryIcon
        {
            get => entryIcon;
            set => entryIcon = value;
        }

        public Sprite RewardIcon
        {
            get => rewardIcon;
            set => rewardIcon = value;
        }

        public Sprite[] GoldSlimeMove
        {
            get => goldSlimeMove;
            set => goldSlimeMove = Safe(value);
        }

        public Sprite[] GoldSlimeAttack
        {
            get => goldSlimeAttack;
            set => goldSlimeAttack = Safe(value);
        }

        public Sprite[] GoldSlimeHit
        {
            get => goldSlimeHit;
            set => goldSlimeHit = Safe(value);
        }

        public Sprite[] GoldSlimeDeath
        {
            get => goldSlimeDeath;
            set => goldSlimeDeath = Safe(value);
        }

        public Sprite[] GildedGolemIdle
        {
            get => gildedGolemIdle;
            set => gildedGolemIdle = Safe(value);
        }

        public Sprite[] GildedGolemMove
        {
            get => gildedGolemMove;
            set => gildedGolemMove = Safe(value);
        }

        public Sprite[] GildedGolemAttack
        {
            get => gildedGolemAttack;
            set => gildedGolemAttack = Safe(value);
        }

        public Sprite[] GildedGolemHit
        {
            get => gildedGolemHit;
            set => gildedGolemHit = Safe(value);
        }

        public Sprite[] GildedGolemDeath
        {
            get => gildedGolemDeath;
            set => gildedGolemDeath = Safe(value);
        }

        public Sprite[] CheckpointFrames
        {
            get => checkpointFrames;
            set => checkpointFrames = Safe(value);
        }

        public Sprite[] ClearFrames
        {
            get => clearFrames;
            set => clearFrames = Safe(value);
        }

        public static GoldMineArtCatalog Load()
        {
            GoldMineArtCatalog catalog =
                Resources.Load<GoldMineArtCatalog>(ResourcePath);
            if (catalog == null)
            {
                throw new InvalidOperationException(
                    $"골드 광산 Art Catalog를 찾을 수 없습니다: " +
                    ResourcePath);
            }

            catalog.ValidateOrThrow();
            return catalog;
        }

        public void ValidateOrThrow()
        {
            if (battleBackground == null ||
                entryIcon == null ||
                rewardIcon == null)
            {
                throw new InvalidOperationException(
                    "골드 광산 배경·입장·보상 아이콘이 모두 필요합니다.");
            }

            Validate(goldSlimeMove, GoldSlimeMoveFrameCount,
                "금빛 슬라임 Move");
            Validate(goldSlimeAttack, GoldSlimeAttackFrameCount,
                "금빛 슬라임 Attack");
            Validate(goldSlimeHit, GoldSlimeHitFrameCount,
                "금빛 슬라임 Hit");
            Validate(goldSlimeDeath, GoldSlimeDeathFrameCount,
                "금빛 슬라임 Death");
            Validate(gildedGolemIdle, GildedGolemIdleFrameCount,
                "도금 골렘 Idle");
            Validate(gildedGolemMove, GildedGolemMoveFrameCount,
                "도금 골렘 Move");
            Validate(gildedGolemAttack, GildedGolemAttackFrameCount,
                "도금 골렘 Attack");
            Validate(gildedGolemHit, GildedGolemHitFrameCount,
                "도금 골렘 Hit");
            Validate(gildedGolemDeath, GildedGolemDeathFrameCount,
                "도금 골렘 Death");
            Validate(checkpointFrames, CheckpointFrameCount,
                "체크포인트 VFX");
            Validate(clearFrames, ClearFrameCount, "클리어 VFX");
        }

        public Sprite GetFrame(
            Sprite[] frames,
            float elapsed,
            float framesPerSecond,
            bool loop)
        {
            if (frames == null || frames.Length == 0)
            {
                return null;
            }

            int raw = Mathf.FloorToInt(
                Mathf.Max(0f, elapsed) * framesPerSecond);
            int index = loop
                ? raw % frames.Length
                : Mathf.Min(frames.Length - 1, raw);
            return frames[index];
        }

        public Sprite[] GetMonsterFrames(
            GoldMineMonsterKind kind,
            GoldMineMonsterAnimation animation)
        {
            if (kind == GoldMineMonsterKind.GoldSlime)
            {
                return animation switch
                {
                    GoldMineMonsterAnimation.Attack =>
                        goldSlimeAttack,
                    GoldMineMonsterAnimation.Hit => goldSlimeHit,
                    GoldMineMonsterAnimation.Death =>
                        goldSlimeDeath,
                    _ => goldSlimeMove
                };
            }

            if (kind == GoldMineMonsterKind.GildedGolem)
            {
                return animation switch
                {
                    GoldMineMonsterAnimation.Idle =>
                        gildedGolemIdle,
                    GoldMineMonsterAnimation.Attack =>
                        gildedGolemAttack,
                    GoldMineMonsterAnimation.Hit =>
                        gildedGolemHit,
                    GoldMineMonsterAnimation.Death =>
                        gildedGolemDeath,
                    _ => gildedGolemMove
                };
            }

            return Array.Empty<Sprite>();
        }

        public static float GetFramesPerSecond(
            GoldMineMonsterKind kind,
            GoldMineMonsterAnimation animation)
        {
            if (kind == GoldMineMonsterKind.GoldSlime)
            {
                return animation switch
                {
                    GoldMineMonsterAnimation.Attack =>
                        GoldSlimeAttackFps,
                    GoldMineMonsterAnimation.Hit => GoldSlimeHitFps,
                    GoldMineMonsterAnimation.Death =>
                        GoldSlimeDeathFps,
                    _ => GoldSlimeMoveFps
                };
            }

            return animation switch
            {
                GoldMineMonsterAnimation.Idle => GildedGolemIdleFps,
                GoldMineMonsterAnimation.Attack =>
                    GildedGolemAttackFps,
                GoldMineMonsterAnimation.Hit => GildedGolemHitFps,
                GoldMineMonsterAnimation.Death =>
                    GildedGolemDeathFps,
                _ => GildedGolemMoveFps
            };
        }

        public static GoldMineRewardVfx SelectRewardVfx(
            bool persisted,
            bool duplicate,
            bool hasReward,
            bool cleared)
        {
            if (!persisted || duplicate || !hasReward)
            {
                return GoldMineRewardVfx.None;
            }

            return cleared
                ? GoldMineRewardVfx.Clear
                : GoldMineRewardVfx.Checkpoint;
        }

        private static Sprite[] Safe(Sprite[] sprites)
        {
            return sprites ?? Array.Empty<Sprite>();
        }

        private static void Validate(
            Sprite[] sprites,
            int expected,
            string label)
        {
            if (sprites == null || sprites.Length != expected)
            {
                throw new InvalidOperationException(
                    $"{label} 프레임은 정확히 {expected}개여야 합니다.");
            }

            for (int index = 0; index < sprites.Length; index++)
            {
                if (sprites[index] == null)
                {
                    throw new InvalidOperationException(
                        $"{label} {index + 1}번 프레임이 누락됐습니다.");
                }
            }
        }
    }
}
