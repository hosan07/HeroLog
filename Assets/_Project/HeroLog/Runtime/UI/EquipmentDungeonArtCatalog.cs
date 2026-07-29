using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeroLog.UI
{
    [CreateAssetMenu(
        fileName = "EquipmentDungeonArtCatalog_v006",
        menuName = "HERO LOG/Equipment Dungeon Art Catalog")]
    public sealed class EquipmentDungeonArtCatalog : ScriptableObject
    {
        public const string ResourcePath =
            "UI/EquipmentDungeonArtCatalog_v006";
        public const int ClearFrameCount = 6;

        [SerializeField]
        private Sprite battleBackground;

        [SerializeField]
        private Sprite ticketIcon;

        [SerializeField]
        private Sprite[] clearFrames = Array.Empty<Sprite>();

        public Sprite BattleBackground
        {
            get => battleBackground;
            set => battleBackground = value;
        }

        public Sprite TicketIcon
        {
            get => ticketIcon;
            set => ticketIcon = value;
        }

        public Sprite[] ClearFrames
        {
            get => clearFrames;
            set => clearFrames = value ?? Array.Empty<Sprite>();
        }

        public static EquipmentDungeonArtCatalog Load()
        {
            EquipmentDungeonArtCatalog catalog =
                Resources.Load<EquipmentDungeonArtCatalog>(ResourcePath);
            if (catalog == null)
            {
                throw new InvalidOperationException(
                    $"장비 던전 Art Catalog를 찾을 수 없습니다: {ResourcePath}");
            }

            catalog.ValidateOrThrow();
            return catalog;
        }

        public void ValidateOrThrow()
        {
            if (battleBackground == null || ticketIcon == null)
            {
                throw new InvalidOperationException(
                    "장비 던전 배경과 입장권 Sprite가 모두 필요합니다.");
            }

            if (clearFrames == null ||
                clearFrames.Length != ClearFrameCount)
            {
                throw new InvalidOperationException(
                    $"장비 던전 정복 VFX는 {ClearFrameCount}프레임이어야 합니다.");
            }

            HashSet<Sprite> uniqueFrames = new HashSet<Sprite>();
            for (int index = 0; index < clearFrames.Length; index++)
            {
                if (clearFrames[index] == null ||
                    !uniqueFrames.Add(clearFrames[index]))
                {
                    throw new InvalidOperationException(
                        $"장비 던전 정복 VFX 프레임 {index}가 올바르지 않습니다.");
                }
            }
        }
    }
}
