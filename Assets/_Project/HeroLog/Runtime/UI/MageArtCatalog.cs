using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeroLog.UI
{
    [Serializable]
    public sealed class MageSkillArtEntry
    {
        public string iconResourceId = string.Empty;
        public Sprite icon;
    }

    [CreateAssetMenu(
        fileName = "MageArtCatalog_v009",
        menuName = "HERO LOG/Mage Art Catalog")]
    public sealed class MageArtCatalog : ScriptableObject
    {
        public const string ResourcePath = "UI/MageArtCatalog_v009";
        public const int IdleFrameCount = 6;
        public const int RunFrameCount = 6;
        public const int AttackFrameCount = 6;
        public const int HitFrameCount = 6;
        public const int DeathFrameCount = 8;
        public const int MagicBoltFrameCount = 4;
        public const int StarlightBurstFrameCount = 6;
        public const int EquipmentSlotCount = 9;
        public const float IdleFramesPerSecond = 8f;
        public const float RunFramesPerSecond = 12f;
        public const float AttackFramesPerSecond = 12f;
        public const float HitFramesPerSecond = 12f;
        public const float DeathFramesPerSecond = 10f;
        public const float VfxFramesPerSecond = 16f;

        public static readonly string[] ExpectedSkillIconIds =
        {
            "skill_mage_starlight_burst",
            "skill_mage_comet_focus",
            "skill_mage_frost_veil"
        };

        [SerializeField] private Sprite joinCutout;
        [SerializeField] private Sprite portrait;
        [SerializeField] private Sprite[] idleFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] runFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] attackFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] hitFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] deathFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] magicBoltFrames = Array.Empty<Sprite>();
        [SerializeField] private Sprite[] starlightBurstFrames = Array.Empty<Sprite>();
        [SerializeField] private MageSkillArtEntry[] skillIcons =
            Array.Empty<MageSkillArtEntry>();
        [SerializeField] private Sprite[] equipmentSlots = Array.Empty<Sprite>();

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

        public Sprite[] MagicBoltFrames
        {
            get => magicBoltFrames;
            set => magicBoltFrames = value ?? Array.Empty<Sprite>();
        }

        public Sprite[] StarlightBurstFrames
        {
            get => starlightBurstFrames;
            set => starlightBurstFrames = value ?? Array.Empty<Sprite>();
        }

        public MageSkillArtEntry[] SkillIcons
        {
            get => skillIcons;
            set
            {
                skillIcons = value ?? Array.Empty<MageSkillArtEntry>();
                skillLookup = null;
            }
        }

        public Sprite[] EquipmentSlots
        {
            get => equipmentSlots;
            set => equipmentSlots = value ?? Array.Empty<Sprite>();
        }

        public static MageArtCatalog Load()
        {
            MageArtCatalog catalog =
                Resources.Load<MageArtCatalog>(ResourcePath);
            if (catalog == null)
            {
                throw new InvalidOperationException(
                    $"마법사 Art Catalog를 찾을 수 없습니다: {ResourcePath}");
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

            int frameIndex = Mathf.FloorToInt(
                Mathf.Max(0f, elapsed) * framesPerSecond);
            frameIndex = loop
                ? frameIndex % frames.Length
                : Mathf.Min(frameIndex, frames.Length - 1);
            return frames[frameIndex];
        }

        public void ValidateOrThrow()
        {
            if (joinCutout == null || portrait == null)
            {
                throw new InvalidOperationException(
                    "마법사 합류 컷아웃 또는 관리 초상화가 누락됐습니다.");
            }

            ValidateFrames(idleFrames, IdleFrameCount, "Idle");
            ValidateFrames(runFrames, RunFrameCount, "Run");
            ValidateFrames(attackFrames, AttackFrameCount, "Attack");
            ValidateFrames(hitFrames, HitFrameCount, "Hit");
            ValidateFrames(deathFrames, DeathFrameCount, "Death");
            ValidateFrames(
                magicBoltFrames,
                MagicBoltFrameCount,
                "Magic Bolt");
            ValidateFrames(
                starlightBurstFrames,
                StarlightBurstFrameCount,
                "Starlight Burst");
            ValidateFrames(
                equipmentSlots,
                EquipmentSlotCount,
                "Equipment");

            if (skillIcons == null ||
                skillIcons.Length != ExpectedSkillIconIds.Length)
            {
                throw new InvalidOperationException(
                    "마법사 스킬 아이콘은 정확히 3개여야 합니다.");
            }

            HashSet<string> expected = new HashSet<string>(
                ExpectedSkillIconIds,
                StringComparer.Ordinal);
            HashSet<string> found = new HashSet<string>(
                StringComparer.Ordinal);
            HashSet<Sprite> sprites = new HashSet<Sprite>();
            for (int index = 0; index < skillIcons.Length; index++)
            {
                MageSkillArtEntry entry = skillIcons[index];
                if (entry == null ||
                    !expected.Contains(entry.iconResourceId) ||
                    !found.Add(entry.iconResourceId) ||
                    entry.icon == null ||
                    !sprites.Add(entry.icon))
                {
                    throw new InvalidOperationException(
                        $"마법사 스킬 아이콘 매핑 {index}가 올바르지 않습니다.");
                }
            }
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
