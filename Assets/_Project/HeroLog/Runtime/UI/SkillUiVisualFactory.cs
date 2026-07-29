using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeroLog.UI
{
    public static class SkillUiTokens
    {
        public static readonly Color Card =
            new Color32(255, 253, 246, 255);
        public static readonly Color CardMuted =
            new Color32(233, 231, 224, 255);
        public static readonly Color Ready =
            new Color32(69, 185, 132, 255);
        public static readonly Color Cooldown =
            new Color32(31, 48, 58, 218);
        public static readonly Color Locked =
            new Color32(151, 155, 153, 255);
        public static readonly Color Role =
            new Color32(218, 244, 229, 255);
        public static readonly Color Outline =
            new Color32(37, 52, 67, 255);
        public static readonly Color Shadow =
            new Color32(22, 37, 48, 38);
        public static readonly Color IconTile =
            new Color32(255, 207, 82, 255);

        public const float CardRadius = 14f;
        public const float BorderWidth = 2f;
        public const float CardGap = 6f;
        public const float ContentPadding = 10f;
    }

    public static class SkillUiVisualFactory
    {
        private const int TextureSize = 128;
        private static readonly Dictionary<string, Sprite> IconCache =
            new Dictionary<string, Sprite>(StringComparer.Ordinal);
        private static Sprite roundedRectangle;
        private static Sprite circle;

        public static Sprite RoundedRectangle
        {
            get
            {
                if (roundedRectangle == null)
                {
                    roundedRectangle = CreateRoundedRectangle();
                }

                return roundedRectangle;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (circle == null)
                {
                    circle = CreateCircle();
                }

                return circle;
            }
        }

        public static Sprite LoadSkillIcon(string resourceId)
        {
            if (string.IsNullOrWhiteSpace(resourceId))
            {
                return GetFallbackIcon("locked");
            }

            Sprite resource = Resources.Load<Sprite>(resourceId);
            if (resource == null)
            {
                resource = Resources.Load<Sprite>(
                    $"SkillIcons/{resourceId}");
            }

            return resource != null
                ? resource
                : GetFallbackIcon(resourceId);
        }

        public static Sprite GetFallbackIcon(string resourceId)
        {
            string key = resourceId ?? "locked";
            if (IconCache.TryGetValue(key, out Sprite cached) &&
                cached != null)
            {
                return cached;
            }

            IconCache.Remove(key);
            Texture2D texture = NewTexture(
                $"TempSkillIcon_{key}");
            Color32 ink = new Color32(31, 45, 58, 255);
            if (key.Contains("guard"))
            {
                DrawShield(texture, ink);
            }
            else if (key.Contains("nav_growth"))
            {
                DrawNavigationGrowth(texture, ink);
            }
            else if (key.Contains("nav_equipment"))
            {
                DrawNavigationEquipment(texture, ink);
            }
            else if (key.Contains("nav_adventure"))
            {
                DrawNavigationAdventure(texture, ink);
            }
            else if (key.Contains("nav_dungeon"))
            {
                DrawNavigationDungeon(texture, ink);
            }
            else if (key.Contains("nav_shop"))
            {
                DrawNavigationShop(texture, ink);
            }
            else if (key.Contains("taunt"))
            {
                DrawTaunt(texture, ink);
            }
            else if (key.Contains("piercing"))
            {
                DrawArrow(texture, ink);
            }
            else if (key.Contains("hawkeye"))
            {
                DrawEye(texture, ink);
            }
            else if (key.Contains("trap"))
            {
                DrawTrap(texture, ink);
            }
            else if (key.Contains("whirlwind"))
            {
                DrawWhirlwind(texture, ink);
            }
            else
            {
                DrawLock(texture, ink);
            }

            texture.Apply();
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, TextureSize, TextureSize),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = $"TMP_{key}";
            IconCache[key] = sprite;
            return sprite;
        }

        private static Sprite CreateRoundedRectangle()
        {
            const int size = 64;
            const float radius = 15f;
            Texture2D texture = NewTexture("SkillUiRoundedCard", size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(
                        0f,
                        Mathf.Abs(x - (size - 1) * 0.5f) -
                        (size * 0.5f - radius));
                    float dy = Mathf.Max(
                        0f,
                        Mathf.Abs(y - (size - 1) * 0.5f) -
                        (size * 0.5f - radius));
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    byte alpha = (byte)Mathf.RoundToInt(
                        Mathf.Clamp01(radius - distance) * 255f);
                    texture.SetPixel(
                        x,
                        y,
                        new Color32(255, 255, 255, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(16f, 16f, 16f, 16f));
        }

        private static Sprite CreateCircle()
        {
            Texture2D texture = NewTexture("SkillUiCircle", 64);
            FillCircle(texture, 31, 31, 30, Color.white);
            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, 64f, 64f),
                new Vector2(0.5f, 0.5f),
                100f);
        }

        private static Texture2D NewTexture(
            string name,
            int size = TextureSize)
        {
            Texture2D texture = new Texture2D(
                size,
                size,
                TextureFormat.RGBA32,
                false)
            {
                name = name,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            Color32[] clear = new Color32[size * size];
            texture.SetPixels32(clear);
            return texture;
        }

        private static void DrawWhirlwind(
            Texture2D texture,
            Color32 ink)
        {
            DrawLine(texture, 34, 91, 91, 34, 8, ink);
            DrawLine(texture, 70, 92, 94, 68, 8, ink);
            DrawLine(texture, 29, 87, 42, 100, 7, ink);
            for (int angle = 20; angle < 310; angle += 4)
            {
                float radians = angle * Mathf.Deg2Rad;
                int x = Mathf.RoundToInt(
                    64f + Mathf.Cos(radians) * 48f);
                int y = Mathf.RoundToInt(
                    61f + Mathf.Sin(radians) * 35f);
                FillCircle(texture, x, y, 3, ink);
            }
        }

        private static void DrawNavigationGrowth(
            Texture2D texture,
            Color32 ink)
        {
            DrawLine(texture, 64, 24, 64, 98, 8, ink);
            DrawLine(texture, 64, 101, 36, 72, 8, ink);
            DrawLine(texture, 64, 101, 92, 72, 8, ink);
            DrawLine(texture, 45, 50, 83, 50, 6, ink);
        }

        private static void DrawNavigationEquipment(
            Texture2D texture,
            Color32 ink)
        {
            DrawLine(texture, 64, 108, 105, 64, 8, ink);
            DrawLine(texture, 105, 64, 64, 20, 8, ink);
            DrawLine(texture, 64, 20, 23, 64, 8, ink);
            DrawLine(texture, 23, 64, 64, 108, 8, ink);
        }

        private static void DrawNavigationAdventure(
            Texture2D texture,
            Color32 ink)
        {
            for (int x = 22; x <= 106; x++)
            {
                float phase = (x - 22f) / 84f *
                    Mathf.PI * 2f;
                int y = Mathf.RoundToInt(
                    64f + Mathf.Sin(phase) * 18f);
                FillCircle(texture, x, y, 4, ink);
            }
        }

        private static void DrawNavigationDungeon(
            Texture2D texture,
            Color32 ink)
        {
            FillPolygon(
                texture,
                new[]
                {
                    new Vector2(28f, 94f),
                    new Vector2(28f, 108f),
                    new Vector2(45f, 108f),
                    new Vector2(45f, 94f),
                    new Vector2(55f, 94f),
                    new Vector2(55f, 108f),
                    new Vector2(73f, 108f),
                    new Vector2(73f, 94f),
                    new Vector2(83f, 94f),
                    new Vector2(83f, 108f),
                    new Vector2(100f, 108f),
                    new Vector2(100f, 55f),
                    new Vector2(91f, 43f),
                    new Vector2(91f, 25f),
                    new Vector2(37f, 25f),
                    new Vector2(37f, 43f),
                    new Vector2(28f, 55f)
                },
                ink);
            FillPolygon(
                texture,
                new[]
                {
                    new Vector2(55f, 25f),
                    new Vector2(55f, 55f),
                    new Vector2(73f, 55f),
                    new Vector2(73f, 25f)
                },
                new Color32(0, 0, 0, 0));
        }

        private static void DrawNavigationShop(
            Texture2D texture,
            Color32 ink)
        {
            DrawLine(texture, 27, 101, 101, 101, 8, ink);
            DrawLine(texture, 101, 101, 101, 27, 8, ink);
            DrawLine(texture, 101, 27, 27, 27, 8, ink);
            DrawLine(texture, 27, 27, 27, 101, 8, ink);
            DrawLine(texture, 64, 30, 64, 98, 6, ink);
            DrawLine(texture, 30, 64, 98, 64, 6, ink);
        }

        private static void DrawShield(
            Texture2D texture,
            Color32 ink)
        {
            Vector2[] outer =
            {
                new Vector2(64, 108),
                new Vector2(101, 94),
                new Vector2(96, 50),
                new Vector2(64, 18),
                new Vector2(32, 50),
                new Vector2(27, 94)
            };
            FillPolygon(texture, outer, ink);
            Vector2[] inner =
            {
                new Vector2(64, 95),
                new Vector2(87, 86),
                new Vector2(83, 56),
                new Vector2(64, 36),
                new Vector2(64, 95)
            };
            FillPolygon(
                texture,
                inner,
                new Color32(255, 255, 255, 210));
        }

        private static void DrawTaunt(
            Texture2D texture,
            Color32 ink)
        {
            DrawLine(texture, 64, 91, 64, 52, 11, ink);
            FillCircle(texture, 64, 34, 7, ink);
            DrawArc(texture, 64, 62, 30, -55, 55, 5, ink);
            DrawArc(texture, 64, 62, 47, -55, 55, 5, ink);
        }

        private static void DrawArrow(
            Texture2D texture,
            Color32 ink)
        {
            DrawLine(texture, 25, 33, 95, 92, 8, ink);
            FillPolygon(
                texture,
                new[]
                {
                    new Vector2(103, 100),
                    new Vector2(74, 94),
                    new Vector2(96, 72)
                },
                ink);
            DrawLine(texture, 33, 25, 45, 43, 7, ink);
            DrawLine(texture, 25, 34, 44, 31, 7, ink);
        }

        private static void DrawEye(
            Texture2D texture,
            Color32 ink)
        {
            for (int x = 20; x <= 108; x++)
            {
                float normalized = (x - 64f) / 44f;
                int height = Mathf.RoundToInt(
                    Mathf.Sqrt(Mathf.Max(0f, 1f - normalized * normalized)) *
                    30f);
                SetPixelSafe(texture, x, 64 + height, ink);
                SetPixelSafe(texture, x, 64 - height, ink);
                FillCircle(texture, x, 64 + height, 2, ink);
                FillCircle(texture, x, 64 - height, 2, ink);
            }

            FillCircle(texture, 64, 64, 18, ink);
            FillCircle(texture, 64, 64, 7, Color.white);
        }

        private static void DrawTrap(
            Texture2D texture,
            Color32 ink)
        {
            FillCircle(texture, 64, 59, 18, ink);
            FillCircle(texture, 64, 59, 8, Color.white);
            for (int angle = 0; angle < 360; angle += 45)
            {
                float radians = angle * Mathf.Deg2Rad;
                DrawLine(
                    texture,
                    Mathf.RoundToInt(64 + Mathf.Cos(radians) * 20),
                    Mathf.RoundToInt(59 + Mathf.Sin(radians) * 20),
                    Mathf.RoundToInt(64 + Mathf.Cos(radians) * 45),
                    Mathf.RoundToInt(59 + Mathf.Sin(radians) * 45),
                    6,
                    ink);
            }

            DrawArc(texture, 64, 79, 42, 25, 155, 4, ink);
        }

        private static void DrawLock(
            Texture2D texture,
            Color32 ink)
        {
            for (int angle = 15; angle <= 165; angle += 3)
            {
                float radians = angle * Mathf.Deg2Rad;
                FillCircle(
                    texture,
                    Mathf.RoundToInt(64 + Mathf.Cos(radians) * 25),
                    Mathf.RoundToInt(67 + Mathf.Sin(radians) * 28),
                    5,
                    ink);
            }

            FillRect(texture, 32, 28, 96, 71, ink);
            FillCircle(texture, 64, 50, 7, Color.white);
        }

        private static void DrawArc(
            Texture2D texture,
            int centerX,
            int centerY,
            int radius,
            int startAngle,
            int endAngle,
            int thickness,
            Color32 color)
        {
            for (int angle = startAngle;
                 angle <= endAngle;
                 angle += 2)
            {
                float radians = angle * Mathf.Deg2Rad;
                FillCircle(
                    texture,
                    Mathf.RoundToInt(
                        centerX + Mathf.Cos(radians) * radius),
                    Mathf.RoundToInt(
                        centerY + Mathf.Sin(radians) * radius),
                    thickness,
                    color);
            }
        }

        private static void DrawLine(
            Texture2D texture,
            int x0,
            int y0,
            int x1,
            int y1,
            int thickness,
            Color32 color)
        {
            int steps = Math.Max(
                Math.Abs(x1 - x0),
                Math.Abs(y1 - y0));
            for (int index = 0; index <= steps; index++)
            {
                float progress = steps == 0
                    ? 0f
                    : index / (float)steps;
                FillCircle(
                    texture,
                    Mathf.RoundToInt(Mathf.Lerp(x0, x1, progress)),
                    Mathf.RoundToInt(Mathf.Lerp(y0, y1, progress)),
                    thickness,
                    color);
            }
        }

        private static void FillCircle(
            Texture2D texture,
            int centerX,
            int centerY,
            int radius,
            Color color)
        {
            int squared = radius * radius;
            for (int y = -radius; y <= radius; y++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    if (x * x + y * y <= squared)
                    {
                        SetPixelSafe(
                            texture,
                            centerX + x,
                            centerY + y,
                            color);
                    }
                }
            }
        }

        private static void FillRect(
            Texture2D texture,
            int minX,
            int minY,
            int maxX,
            int maxY,
            Color32 color)
        {
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    SetPixelSafe(texture, x, y, color);
                }
            }
        }

        private static void FillPolygon(
            Texture2D texture,
            Vector2[] points,
            Color32 color)
        {
            float minX = points[0].x;
            float maxX = points[0].x;
            float minY = points[0].y;
            float maxY = points[0].y;
            for (int index = 1; index < points.Length; index++)
            {
                minX = Mathf.Min(minX, points[index].x);
                maxX = Mathf.Max(maxX, points[index].x);
                minY = Mathf.Min(minY, points[index].y);
                maxY = Mathf.Max(maxY, points[index].y);
            }

            for (int y = Mathf.FloorToInt(minY);
                 y <= Mathf.CeilToInt(maxY);
                 y++)
            {
                for (int x = Mathf.FloorToInt(minX);
                     x <= Mathf.CeilToInt(maxX);
                     x++)
                {
                    bool inside = false;
                    for (int current = 0, previous = points.Length - 1;
                         current < points.Length;
                         previous = current++)
                    {
                        Vector2 a = points[current];
                        Vector2 b = points[previous];
                        bool crosses =
                            (a.y > y) != (b.y > y) &&
                            x < (b.x - a.x) * (y - a.y) /
                            (b.y - a.y + 0.0001f) + a.x;
                        if (crosses)
                        {
                            inside = !inside;
                        }
                    }

                    if (inside)
                    {
                        SetPixelSafe(texture, x, y, color);
                    }
                }
            }
        }

        private static void SetPixelSafe(
            Texture2D texture,
            int x,
            int y,
            Color color)
        {
            if (x >= 0 && x < texture.width &&
                y >= 0 && y < texture.height)
            {
                texture.SetPixel(x, y, color);
            }
        }
    }
}
