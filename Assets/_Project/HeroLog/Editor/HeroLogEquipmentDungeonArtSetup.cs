using System;
using System.Collections.Generic;
using System.Linq;
using HeroLog.UI;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace HeroLog.EditorTools
{
    public static class HeroLogEquipmentDungeonArtSetup
    {
        private const string BackgroundPath =
            "Assets/_Project/HeroLog/Art/Backgrounds/EquipmentRuins/v006/" +
            "equipment-ruins-battle-bg-v006.png";
        private const string TicketPath =
            "Assets/_Project/HeroLog/Art/UI/Dungeon/v006/" +
            "equipment-dungeon-ticket-v006.png";
        private const string ClearVfxPath =
            "Assets/_Project/HeroLog/Art/VFX/Dungeon/v006/" +
            "equipment-dungeon-clear-vfx-6f-v006.png";
        private const string CatalogFolder =
            "Assets/_Project/HeroLog/Resources/UI";
        private const string CatalogPath =
            CatalogFolder + "/EquipmentDungeonArtCatalog_v006.asset";

        private static readonly string[] ClearFrameNames =
        {
            "ClosedChest",
            "OpeningChest",
            "RewardLight",
            "MagicCircle",
            "EquipmentPeak",
            "RareAfterglow"
        };

        [MenuItem("HERO LOG/Setup/Equipment Dungeon Art v006")]
        public static void ConfigureAndBuildCatalog()
        {
            ConfigureAndBuildCatalogForAutomation();
            Debug.Log(
                $"HERO LOG Equipment Dungeon Art v006 ready: {CatalogPath}");
        }

        public static string ConfigureAndBuildCatalogForAutomation()
        {
            ConfigureSingleSprite(
                BackgroundPath,
                alphaIsTransparency: false,
                maximumSize: 2048);
            ConfigureSingleSprite(
                TicketPath,
                alphaIsTransparency: true,
                maximumSize: 2048);
            Sprite[] clearFrames = ConfigureClearVfxSheet();

            EquipmentDungeonArtCatalog catalog =
                AssetDatabase.LoadAssetAtPath<EquipmentDungeonArtCatalog>(
                    CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<
                    EquipmentDungeonArtCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            catalog.BattleBackground =
                AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundPath);
            catalog.TicketIcon =
                AssetDatabase.LoadAssetAtPath<Sprite>(TicketPath);
            catalog.ClearFrames = clearFrames;
            catalog.ValidateOrThrow();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return CatalogPath;
        }

        private static void ConfigureSingleSprite(
            string path,
            bool alphaIsTransparency,
            int maximumSize)
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new InvalidOperationException(
                    $"장비 던전 PNG를 찾을 수 없습니다: {path}");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.spritePivot = new Vector2(0.5f, 0.5f);
            importer.alphaIsTransparency = alphaIsTransparency;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = maximumSize;
            importer.textureCompression =
                TextureImporterCompression.CompressedHQ;
            importer.wrapMode = TextureWrapMode.Clamp;
            TextureImporterSettings settings =
                new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        private static Sprite[] ConfigureClearVfxSheet()
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(ClearVfxPath) as TextureImporter;
            if (importer == null)
            {
                throw new InvalidOperationException(
                    $"장비 던전 정복 VFX를 찾을 수 없습니다: {ClearVfxPath}");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 2048;
            importer.textureCompression =
                TextureImporterCompression.CompressedHQ;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();

            SpriteDataProviderFactories factories =
                new SpriteDataProviderFactories();
            factories.Init();
            ISpriteEditorDataProvider provider =
                factories.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            Dictionary<string, GUID> existingIds = provider
                .GetSpriteRects()
                .ToDictionary(rect => rect.name, rect => rect.spriteID);
            SpriteRect[] rects =
                new SpriteRect[EquipmentDungeonArtCatalog.ClearFrameCount];
            for (int index = 0; index < rects.Length; index++)
            {
                int column = index % 3;
                int topRow = index / 3;
                string name =
                    $"DungeonClear_{index:00}_{ClearFrameNames[index]}";
                rects[index] = new SpriteRect
                {
                    name = name,
                    rect = new Rect(
                        column * 512f,
                        1024f - (topRow + 1) * 512f,
                        512f,
                        512f),
                    alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                    spriteID = existingIds.TryGetValue(
                        name,
                        out GUID id)
                            ? id
                            : GUID.Generate()
                };
            }

            provider.SetSpriteRects(rects);
            ISpriteNameFileIdDataProvider names =
                provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            names.SetNameFileIdPairs(
                rects
                    .Select(rect => new SpriteNameFileIdPair(
                        rect.name,
                        rect.spriteID))
                    .ToList());
            provider.Apply();
            importer.SaveAndReimport();

            Dictionary<string, Sprite> sprites = AssetDatabase
                .LoadAllAssetsAtPath(ClearVfxPath)
                .OfType<Sprite>()
                .ToDictionary(sprite => sprite.name, sprite => sprite);
            return rects.Select(rect => sprites[rect.name]).ToArray();
        }
    }
}
