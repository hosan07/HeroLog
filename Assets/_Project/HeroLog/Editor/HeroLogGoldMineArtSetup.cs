using System;
using System.Collections.Generic;
using System.Linq;
using HeroLog.UI;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace HeroLog.EditorTools
{
    public static class HeroLogGoldMineArtSetup
    {
        private const string BackgroundFolder =
            "Assets/_Project/HeroLog/Art/Backgrounds/GoldMine/v011";
        private const string UiFolder =
            "Assets/_Project/HeroLog/Art/UI/Dungeon/GoldMine/v011";
        private const string GoldSlimeFolder =
            "Assets/_Project/HeroLog/Art/Monsters/GoldMine/GoldSlime/v011";
        private const string GolemFolder =
            "Assets/_Project/HeroLog/Art/Monsters/GoldMine/GildedGolem/v011";
        private const string VfxFolder =
            "Assets/_Project/HeroLog/Art/VFX/GoldMine/v011";
        private const string CatalogFolder =
            "Assets/_Project/HeroLog/Resources/UI";
        private const string CatalogPath =
            CatalogFolder + "/GoldMineArtCatalog_v011.asset";

        [MenuItem("HERO LOG/Setup/Gold Mine Art v011")]
        public static void ConfigureAndBuildCatalog()
        {
            string path = ConfigureAndBuildCatalogForAutomation();
            Debug.Log($"HERO LOG Gold Mine Art v011 ready: {path}");
        }

        public static string ConfigureAndBuildCatalogForAutomation()
        {
            EnsureFolder(CatalogFolder);
            GoldMineArtCatalog catalog =
                AssetDatabase.LoadAssetAtPath<GoldMineArtCatalog>(
                    CatalogPath);
            if (catalog == null)
            {
                catalog =
                    ScriptableObject.CreateInstance<GoldMineArtCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            catalog.BattleBackground = ConfigureSingle(
                $"{BackgroundFolder}/gold-mine-bg-v011.png",
                maximumSize: 4096);
            catalog.EntryIcon = ConfigureSingle(
                $"{UiFolder}/gold-mine-icon-v011.png",
                maximumSize: 512);
            catalog.RewardIcon = ConfigureSingle(
                $"{UiFolder}/gold-reward-pile-v011.png",
                maximumSize: 512);
            catalog.GoldSlimeMove = ConfigureHorizontal(
                $"{GoldSlimeFolder}/gold-slime-move-6f-v011.png",
                "GoldSlimeMove",
                GoldMineArtCatalog.GoldSlimeMoveFrameCount,
                256,
                new Vector2(0.5f, 0.08f));
            catalog.GoldSlimeAttack = ConfigureHorizontal(
                $"{GoldSlimeFolder}/gold-slime-attack-6f-v011.png",
                "GoldSlimeAttack",
                GoldMineArtCatalog.GoldSlimeAttackFrameCount,
                256,
                new Vector2(0.5f, 0.08f));
            catalog.GoldSlimeHit = ConfigureHorizontal(
                $"{GoldSlimeFolder}/gold-slime-hit-4f-v011.png",
                "GoldSlimeHit",
                GoldMineArtCatalog.GoldSlimeHitFrameCount,
                256,
                new Vector2(0.5f, 0.08f));
            catalog.GoldSlimeDeath = ConfigureHorizontal(
                $"{GoldSlimeFolder}/gold-slime-death-6f-v011.png",
                "GoldSlimeDeath",
                GoldMineArtCatalog.GoldSlimeDeathFrameCount,
                256,
                new Vector2(0.5f, 0.08f));
            catalog.GildedGolemIdle = ConfigureHorizontal(
                $"{GolemFolder}/gilded-golem-idle-6f-v011.png",
                "GildedGolemIdle",
                GoldMineArtCatalog.GildedGolemIdleFrameCount,
                264,
                new Vector2(0.5f, 0.08f));
            catalog.GildedGolemMove = ConfigureHorizontal(
                $"{GolemFolder}/gilded-golem-move-6f-v011.png",
                "GildedGolemMove",
                GoldMineArtCatalog.GildedGolemMoveFrameCount,
                264,
                new Vector2(0.5f, 0.08f));
            catalog.GildedGolemAttack = ConfigureHorizontal(
                $"{GolemFolder}/gilded-golem-attack-6f-v011.png",
                "GildedGolemAttack",
                GoldMineArtCatalog.GildedGolemAttackFrameCount,
                264,
                new Vector2(0.5f, 0.08f));
            catalog.GildedGolemHit = ConfigureHorizontal(
                $"{GolemFolder}/gilded-golem-hit-6f-v011.png",
                "GildedGolemHit",
                GoldMineArtCatalog.GildedGolemHitFrameCount,
                264,
                new Vector2(0.5f, 0.08f));
            catalog.GildedGolemDeath = ConfigureHorizontal(
                $"{GolemFolder}/gilded-golem-death-8f-v011.png",
                "GildedGolemDeath",
                GoldMineArtCatalog.GildedGolemDeathFrameCount,
                198,
                new Vector2(0.5f, 0.08f));
            catalog.CheckpointFrames = ConfigureHorizontal(
                $"{VfxFolder}/gold-checkpoint-4f-v011.png",
                "GoldCheckpoint",
                GoldMineArtCatalog.CheckpointFrameCount,
                256,
                new Vector2(0.5f, 0.5f));
            catalog.ClearFrames = ConfigureHorizontal(
                $"{VfxFolder}/gold-mine-clear-6f-v011.png",
                "GoldMineClear",
                GoldMineArtCatalog.ClearFrameCount,
                256,
                new Vector2(0.5f, 0.5f));

            catalog.ValidateOrThrow();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return CatalogPath;
        }

        private static Sprite ConfigureSingle(
            string path,
            int maximumSize)
        {
            TextureImporter importer = Importer(path);
            ConfigureCommon(importer, maximumSize);
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePivot = new Vector2(0.5f, 0.5f);
            TextureImporterSettings settings =
                new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spritePivot = new Vector2(0.5f, 0.5f);
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                throw new InvalidOperationException(
                    $"골드 광산 Single Sprite 임포트 실패: {path}");
            }

            return sprite;
        }

        private static Sprite[] ConfigureHorizontal(
            string path,
            string prefix,
            int frameCount,
            int expectedCellWidth,
            Vector2 pivot)
        {
            TextureImporter importer = Importer(path);
            ConfigureCommon(importer, 2048);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.SaveAndReimport();

            Texture2D texture =
                AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            int cellWidth = texture.width / frameCount;
            if (cellWidth != expectedCellWidth ||
                texture.height <= 0 ||
                texture.width % frameCount != 0)
            {
                throw new InvalidOperationException(
                    $"골드 광산 시트 셀 규격 오류: {path} " +
                    $"({texture.width}x{texture.height}, " +
                    $"예상 폭 {expectedCellWidth})");
            }

            SpriteDataProviderFactories factories =
                new SpriteDataProviderFactories();
            factories.Init();
            ISpriteEditorDataProvider provider =
                factories.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            Dictionary<string, GUID> existingIds = provider
                .GetSpriteRects()
                .ToDictionary(rect => rect.name, rect => rect.spriteID);
            SpriteRect[] rects = new SpriteRect[frameCount];
            for (int index = 0; index < frameCount; index++)
            {
                string name = $"{prefix}_{index:00}";
                rects[index] = new SpriteRect
                {
                    name = name,
                    rect = new Rect(
                        index * cellWidth,
                        0f,
                        cellWidth,
                        texture.height),
                    alignment = SpriteAlignment.Custom,
                    pivot = pivot,
                    spriteID = existingIds.TryGetValue(
                        name,
                        out GUID existing)
                            ? existing
                            : GUID.Generate()
                };
            }

            provider.SetSpriteRects(rects);
            provider.Apply();
            importer.SaveAndReimport();
            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .OrderBy(sprite => sprite.name)
                .ToArray();
            if (sprites.Length != frameCount)
            {
                throw new InvalidOperationException(
                    $"골드 광산 Multiple Sprite 임포트 실패: {path}");
            }

            return sprites;
        }

        private static TextureImporter Importer(string path)
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new InvalidOperationException(
                    $"골드 광산 리소스를 찾을 수 없습니다: {path}");
            }

            return importer;
        }

        private static void ConfigureCommon(
            TextureImporter importer,
            int maximumSize)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression =
                TextureImporterCompression.Uncompressed;
            importer.spritePixelsPerUnit = 100f;
            importer.maxTextureSize = maximumSize;
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int index = 1; index < parts.Length; index++)
            {
                string next = $"{current}/{parts[index]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[index]);
                }

                current = next;
            }
        }
    }
}
