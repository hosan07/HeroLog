using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeroLog.UI
{
    public enum RogueAnimationState
    {
        Idle,
        Run,
        Attack,
        Hit,
        Death
    }

    [Serializable]
    public sealed class RogueSkillArtEntry
    {
        public string iconResourceId = string.Empty;
        public Sprite icon;
    }

    [CreateAssetMenu(
        fileName = "RogueArtCatalog_v010",
        menuName = "HERO LOG/Rogue Art Catalog")]
    public sealed class RogueArtCatalog : ScriptableObject
    {
        public const string ResourcePath = "UI/RogueArtCatalog_v010";
        public const int IdleFrameCount = 6;
        public const int RunFrameCount = 6;
        public const int AttackFrameCount = 8;
        public const int HitFrameCount = 6;
        public const int DeathFrameCount = 8;
        public const int TwinDaggerTrailFrameCount = 4;
        public const int ShadowAssaultFrameCount = 8;
        public const int SmokeStepFrameCount = 6;
        public const int EquipmentSlotCount = 9;
        public const int FirstAttackImpactFrameIndex = 2;
        public const int SecondAttackImpactFrameIndex = 5;
        public const float IdleFramesPerSecond = 8f;
        public const float RunFramesPerSecond = 12f;
        public const float AttackFramesPerSecond = 16f;
        public const float HitFramesPerSecond = 12f;
        public const float DeathFramesPerSecond = 10f;
        public const float TwinDaggerTrailFramesPerSecond = 16f;
        public const float ShadowAssaultFramesPerSecond = 16f;
        public const float SmokeStepFramesPerSecond = 12f;

        public static readonly string[] ExpectedSkillIconIds =
        {
            "skill_rogue_shadow_assault",
            "skill_rogue_smoke_step",
            "skill_rogue_weakness_mark"
        };

        [SerializeField] private Sprite joinCutout;
        [SerializeField] private Sprite portrait;
        [SerializeField] private Sprite stage05Background;
        [SerializeField] private Sprite[] idleFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] runFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] attackFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] hitFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] deathFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] twinDaggerTrailFrames =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] shadowAssaultFrames =
            Array.Empty<Sprite>();
        [SerializeField] private Sprite[] smokeStepFrames =
            Array.Empty<Sprite>();
        [SerializeField] private RogueSkillArtEntry[] skillIcons =
            Array.Empty<RogueSkillArtEntry>();
        [SerializeField] private Sprite[] equipmentSlots =
            Array.Empty<Sprite>();

        private Dictionary<string, Sprite> skillLookup;

        public Sprite JoinCutout
        {
            get => joinCutout;
            set => joinCutout = value;
        }

        public Sprite Portrait
        {
            get => portrait;
            set => portrait = value;
        }

        public Sprite Stage05Background
        {
            get => stage05Background;
            set => stage05Background = value;
        }

        public Sprite[] IdleFrames
        {
            get => idleFrames;
            set => idleFrames = value ?? Array.Empty<Sprite>();
        }

        public Sprite[] RunFrames
        {
            get => runFrames;
            set => runFrames = value ?? Array.Empty<Sprite>();
        }

        public Sprite[] AttackFrames
        {
            get => attackFrames;
            set => attackFrames = value ?? Array.Empty<Sprite>();
        }

        public Sprite[] HitFrames
        {
            get => hitFrames;
            set => hitFrames = value ?? Array.Empty<Sprite>();
        }

        public Sprite[] DeathFrames
        {
            get => deathFrames;
            set => deathFrames = value ?? Array.Empty<Sprite>();
        }

        public Sprite[] TwinDaggerTrailFrames
        {
            get => twinDaggerTrailFrames;
            set => twinDaggerTrailFrames =
                value ?? Array.Empty<Sprite>();
        }

        public Sprite[] ShadowAssaultFrames
        {
            get => shadowAssaultFrames;
            set => shadowAssaultFrames =
                value ?? Array.Empty<Sprite>();
        }

        public Sprite[] SmokeStepFrames
        {
            get => smokeStepFrames;
            set => smokeStepFrames = value ?? Array.Empty<Sprite>();
        }

        public RogueSkillArtEntry[] SkillIcons
        {
            get => skillIcons;
            set
            {
                skillIcons = value ?? Array.Empty<RogueSkillArtEntry>();
                skillLookup = null;
            }
        }

        public Sprite[] EquipmentSlots
        {
            get => equipmentSlots;
            set => equipmentSlots = value ?? Array.Empty<Sprite>();
        }

        public static RogueArtCatalog Load()
        {
            RogueArtCatalog catalog =
                Resources.Load<RogueArtCatalog>(ResourcePath);
            if (catalog == null)
            {
                throw new InvalidOperationException(
                    $"도적 Art Catalog를 찾을 수 없습니다: {ResourcePath}");
            }

            catalog.ValidateOrThrow();
            return catalog;
        }

        public bool TryGetSkillIcon(
            string iconResourceId,
            out Sprite sprite)
        {
            EnsureSkillLookup();
            return skillLookup.TryGetValue(
                iconResourceId ?? string.Empty,
                out sprite);
        }

        public Sprite GetEquipmentSlot(int index)
        {
            if (index < 0 || index >= equipmentSlots.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            return equipmentSlots[index];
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

            int frameIndex = GetFrameIndex(
                frames.Length,
                elapsed,
                framesPerSecond,
                loop);
            return frames[frameIndex];
        }

        public int GetAttackFrameIndex(float elapsed)
        {
            return GetFrameIndex(
                AttackFrameCount,
                elapsed,
                AttackFramesPerSecond,
                loop: false);
        }

        public static bool IsAttackImpactFrame(int frameIndex)
        {
            return frameIndex == FirstAttackImpactFrameIndex ||
                frameIndex == SecondAttackImpactFrameIndex;
        }

        public static RogueAnimationState SelectAnimationState(
            bool isAlive,
            bool hasHitReaction,
            bool isAttacking,
            bool isSafeReturnIdle,
            bool hasTarget)
        {
            if (!isAlive)
            {
                return RogueAnimationState.Death;
            }

            if (hasHitReaction)
            {
                return RogueAnimationState.Hit;
            }

            if (isAttacking)
            {
                return RogueAnimationState.Attack;
            }

            return isSafeReturnIdle || !hasTarget
                ? RogueAnimationState.Idle
                : RogueAnimationState.Run;
        }

        public void ValidateOrThrow()
        {
            if (joinCutout == null ||
                portrait == null ||
                stage05Background == null)
            {
                throw new InvalidOperationException(
                    "도적 합류 컷아웃·초상화·5장 배경 중 하나가 누락됐습니다.");
            }

            ValidateFrames(idleFrames, IdleFrameCount, "Idle");
            ValidateFrames(runFrames, RunFrameCount, "Run");
            ValidateFrames(attackFrames, AttackFrameCount, "Attack");
            ValidateFrames(hitFrames, HitFrameCount, "Hit");
            ValidateFrames(deathFrames, DeathFrameCount, "Death");
            ValidateFrames(
                twinDaggerTrailFrames,
                TwinDaggerTrailFrameCount,
                "Twin Dagger Trail");
            ValidateFrames(
                shadowAssaultFrames,
                ShadowAssaultFrameCount,
                "Shadow Assault");
            ValidateFrames(
                smokeStepFrames,
                SmokeStepFrameCount,
                "Smoke Step");
            ValidateFrames(
                equipmentSlots,
                EquipmentSlotCount,
                "Equipment");

            if (skillIcons == null ||
                skillIcons.Length != ExpectedSkillIconIds.Length)
            {
                throw new InvalidOperationException(
                    "도적 스킬 아이콘은 정확히 3개여야 합니다.");
            }

            HashSet<string> expected = new HashSet<string>(
                ExpectedSkillIconIds,
                StringComparer.Ordinal);
            HashSet<string> found = new HashSet<string>(
                StringComparer.Ordinal);
            HashSet<Sprite> sprites = new HashSet<Sprite>();
            for (int index = 0; index < skillIcons.Length; index++)
            {
                RogueSkillArtEntry entry = skillIcons[index];
                if (entry == null ||
                    !expected.Contains(entry.iconResourceId) ||
                    !found.Add(entry.iconResourceId) ||
                    entry.icon == null ||
                    !sprites.Add(entry.icon))
                {
                    throw new InvalidOperationException(
                        $"도적 스킬 아이콘 매핑 {index}가 올바르지 않습니다.");
                }
            }
        }

        private static int GetFrameIndex(
            int frameCount,
            float elapsed,
            float framesPerSecond,
            bool loop)
        {
            int frameIndex = Mathf.FloorToInt(
                Mathf.Max(0f, elapsed) * framesPerSecond);
            return loop
                ? frameIndex % frameCount
                : Mathf.Min(frameIndex, frameCount - 1);
        }

        private static void ValidateFrames(
            Sprite[] frames,
            int expectedCount,
            string label)
        {
            if (frames == null || frames.Length != expectedCount)
            {
                throw new InvalidOperationException(
                    $"{label} Sprite는 {expectedCount}개여야 합니다.");
            }

            HashSet<Sprite> unique = new HashSet<Sprite>();
            for (int index = 0; index < frames.Length; index++)
            {
                if (frames[index] == null || !unique.Add(frames[index]))
                {
                    throw new InvalidOperationException(
                        $"{label} Sprite {index}가 누락되거나 중복됐습니다.");
                }
            }
        }

        private void EnsureSkillLookup()
        {
            if (skillLookup != null)
            {
                return;
            }

            ValidateOrThrow();
            skillLookup = new Dictionary<string, Sprite>(
                StringComparer.Ordinal);
            for (int index = 0; index < skillIcons.Length; index++)
            {
                skillLookup.Add(
                    skillIcons[index].iconResourceId,
                    skillIcons[index].icon);
            }
        }
    }
}
