using UnityEngine;

namespace HeroLog.UI
{
    public static class HeroLogUiTheme
    {
        public static readonly Color Canvas =
            new Color32(245, 241, 230, 255);
        public static readonly Color Surface =
            new Color32(255, 253, 247, 255);
        public static readonly Color SurfaceSubtle =
            new Color32(246, 240, 223, 255);
        public static readonly Color Primary =
            new Color32(35, 49, 73, 255);
        public static readonly Color Secondary =
            new Color32(102, 114, 135, 255);
        public static readonly Color Border =
            new Color32(216, 217, 209, 255);
        public static readonly Color Action =
            new Color32(255, 199, 72, 255);
        public static readonly Color Success =
            new Color32(98, 201, 151, 255);
        public static readonly Color Danger =
            new Color32(255, 118, 104, 255);
        public static readonly Color Info =
            new Color32(99, 191, 232, 255);
        public static readonly Color Epic =
            new Color32(141, 123, 240, 255);
        public static readonly Color Disabled =
            new Color32(102, 114, 135, 115);

        public const int DisplaySize = 28;
        public const int TitleSize = 22;
        public const int SubtitleSize = 14;
        public const int BodySize = 12;
        public const int LabelSize = 11;
        public const int CaptionSize = 10;
        public const int MicroSize = 9;
        public const float MinimumTouchSize = 44f;
        public const float EquipmentSlotSize = 58f;
    }
}
