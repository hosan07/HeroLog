using UnityEngine;

namespace HeroLog.UI
{
    public static class HeroLogUiTheme
    {
        public static readonly Color Canvas =
            new Color32(245, 241, 230, 255);
        public static readonly Color Surface =
            HeroLogUiTokens.Paper;
        public static readonly Color SurfaceSubtle =
            HeroLogUiTokens.Cream;
        public static readonly Color Primary =
            HeroLogUiTokens.Ink;
        public static readonly Color Secondary =
            HeroLogUiTokens.Secondary;
        public static readonly Color Border =
            HeroLogUiTokens.Line;
        public static readonly Color Action =
            HeroLogUiTokens.Action;
        public static readonly Color Success =
            HeroLogUiTokens.Success;
        public static readonly Color Danger =
            HeroLogUiTokens.Danger;
        public static readonly Color Info =
            HeroLogUiTokens.Sky;
        public static readonly Color Epic =
            HeroLogUiTokens.Violet;
        public static readonly Color Disabled =
            HeroLogUiTokens.Disabled;

        public const int DisplaySize = 28;
        public const int TitleSize = 22;
        public const int SubtitleSize = 14;
        public const int BodySize = 12;
        public const int LabelSize = 11;
        public const int CaptionSize = 10;
        public const int MicroSize = 9;
        public const float MinimumTouchSize =
            HeroLogUiTokens.MinimumTouchSize;
        public const float EquipmentSlotSize = 58f;
    }
}
