using System;
using TMPro;
using UnityEngine;

namespace HeroLog.UI
{
    public static class HeroLogUiTokens
    {
        public const float TopResourceBarHeight = 66f;
        public const float BottomNavigationHeight = 76f;
        public const float ContentHorizontalPadding = 14f;
        public const float ContentTopPadding = 16f;
        public const float ContentBottomPadding = 22f;
        public const float SectionGap = 12f;
        public const float CardGap = 8f;
        public const float MinimumTouchSize = 44f;
        public const float BrandBadgeSize = 37f;
        public const float AdventureIconSize = 43f;
        public const float AdventureIconLift = 8f;
        public const float RadiusSmall = 8f;
        public const float RadiusMedium = 12f;
        public const float RadiusLarge = 20f;
        public const float StrongBorderWidth = 2f;
        public const float StandardBorderWidth = 1f;
        public const float CardShadowX = 3f;
        public const float CardShadowY = -4f;
        public const float KoreanCharacterSpacing = -2.5f;

        public static readonly Color Ink =
            new Color32(35, 49, 73, 255);
        public static readonly Color Secondary =
            new Color32(102, 114, 135, 255);
        public static readonly Color Paper =
            new Color32(255, 253, 247, 255);
        public static readonly Color Cream =
            new Color32(246, 240, 223, 255);
        public static readonly Color Line =
            new Color32(216, 217, 209, 255);
        public static readonly Color Action =
            new Color32(255, 199, 72, 255);
        public static readonly Color Danger =
            new Color32(255, 118, 104, 255);
        public static readonly Color Success =
            new Color32(98, 201, 151, 255);
        public static readonly Color Sky =
            new Color32(142, 216, 232, 255);
        public static readonly Color Violet =
            new Color32(141, 123, 240, 255);
        public static readonly Color Disabled =
            new Color32(102, 114, 135, 89);
        public static readonly Color CardShadow =
            new Color32(35, 49, 73, 255);
        public static readonly Color FloatShadow =
            new Color32(41, 54, 72, 36);
    }

    public readonly struct HeroLogTypographyToken
    {
        public HeroLogTypographyToken(int size, int weight)
        {
            Size = size;
            Weight = weight;
        }

        public int Size { get; }
        public int Weight { get; }
    }

    public static class HeroLogTypography
    {
        public static readonly HeroLogTypographyToken Caption =
            new HeroLogTypographyToken(10, 800);
        public static readonly HeroLogTypographyToken Label =
            new HeroLogTypographyToken(11, 850);
        public static readonly HeroLogTypographyToken Body =
            new HeroLogTypographyToken(12, 700);
        public static readonly HeroLogTypographyToken Subtitle =
            new HeroLogTypographyToken(14, 900);
        public static readonly HeroLogTypographyToken Title =
            new HeroLogTypographyToken(22, 1000);
        public static readonly HeroLogTypographyToken Number =
            new HeroLogTypographyToken(28, 1000);

        public static void Apply(
            TMP_Text text,
            HeroLogTypographyToken token,
            bool korean = true)
        {
            if (text == null)
            {
                return;
            }

            text.fontSize = token.Size;
            text.fontWeight = token.Weight >= 850
                ? FontWeight.Black
                : FontWeight.Bold;
            text.characterSpacing = korean
                ? HeroLogUiTokens.KoreanCharacterSpacing
                : 0f;
        }
    }

    public enum HeroLogNavigationTab
    {
        Growth = 0,
        Equipment = 1,
        Adventure = 2,
        Dungeon = 3,
        Shop = 4
    }

    public readonly struct HeroLogNavigationState
    {
        public HeroLogNavigationState(HeroLogNavigationTab activeTab)
        {
            if (!Enum.IsDefined(
                    typeof(HeroLogNavigationTab),
                    activeTab))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(activeTab));
            }

            ActiveTab = activeTab;
        }

        public HeroLogNavigationTab ActiveTab { get; }

        public bool IsActive(HeroLogNavigationTab tab)
        {
            return ActiveTab == tab;
        }

        public int ActiveCount => 1;
    }

    public readonly struct TopResourceBarSnapshot
    {
        public TopResourceBarSnapshot(
            int partyCount,
            bool hasRepresentativePet,
            int partyPower,
            int gold,
            int diamonds)
        {
            PartyCount = Math.Max(0, partyCount);
            HasRepresentativePet = hasRepresentativePet;
            PartyPower = Math.Max(0, partyPower);
            Gold = Math.Max(0, gold);
            Diamonds = Math.Max(0, diamonds);
        }

        public int PartyCount { get; }
        public bool HasRepresentativePet { get; }
        public int PartyPower { get; }
        public int Gold { get; }
        public int Diamonds { get; }
        public string PartyMeta =>
            $"파티 {PartyCount}명 · 대표 펫 " +
            $"{(HasRepresentativePet ? 1 : 0)}";
        public string PartyPowerText =>
            $"파티 전투력\n{PartyPower:N0}";
        public string GoldText => $"● {Gold:N0}";
        public string DiamondText => $"◆ {Diamonds:N0}";
    }
}
