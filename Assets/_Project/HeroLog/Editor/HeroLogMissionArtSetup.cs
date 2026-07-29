using System;
using System.Collections.Generic;
using System.Linq;
using HeroLog.UI;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace HeroLog.EditorTools
{
    public static class HeroLogMissionArtSetup
    {
        private const string ArtRoot =
            "Assets/_Project/HeroLog/Art/UI/Missions";
        private const string CatalogFolder =
            "Assets/_Project/HeroLog/Resources/UI";
        private const string CatalogPath =
            CatalogFolder + "/MissionArtCatalog_v008.asset";
        private const string EffectPath =
            ArtRoot + "/Effects/v008/FX_UI_MissionClaim_3x2_6F_v008.png";

        private static readonly string[] IconFileNames =
        {
            "ICO_Mission_MonsterKill_v008.png",
            "ICO_Mission_StageClear_v008.png",
            "ICO_Mission_Boss_v008.png",
            "ICO_Mission_EquipmentDungeon_v008.png",
            "ICO_Mission_Enhance_v008.png",
            "ICO_Mission_Growth_v008.png",
            "ICO_Mission_Offline_v008.png",
            "ICO_Mission_PetSummon_v008.png"
        };

        private static readonly string[] ActivityFileNames =
        {
            "UI_Mission_ActivityChest_20_v008.png",
            "UI_Mission_ActivityChest_50_v008.png",
            "UI_Mission_ActivityChest_80_v008.png",
            "UI_Mission_ActivityChest_100_v008.png"
        };

        private static readonly string[] MedalFileNames =
        {
            "UI_Achievement_Medal_01_v008.png",
            "UI_Achievement_Medal_02_v008.png",
            "UI_Achievement_Medal_03_v008.png"
        };

        [MenuItem("HERO LOG/Setup/Mission Art v008")]
        public static void ConfigureAndBuildCatalog()
        {
            ConfigureAndBuildCatalogForAutomation();
            Debug.Log($"HERO LOG Mission Art v008 ready: {CatalogPath}");
        }

        public static string ConfigureAndBuildCatalogForAutomation()
        {
            for (int index = 0; index < IconFileNames.Length; index++)
            {
                ConfigureSingleSprite(IconPath(index));
            }

            for (int index = 0; index < ActivityFileNames.Length; index++)
            {
                ConfigureSingleSprite(ActivityPath(index));
            }

            for (int index = 0; index < MedalFileNames.Length; index++)
            {
                ConfigureSingleSprite(MedalPath(index));
            }

            Sprite[] claimFrames = ConfigureClaimEffect();
            MissionArtCatalog catalog =
                AssetDatabase.LoadAssetAtPath<MissionArtCatalog>(
                    CatalogPath);
            if (catalog == null)
            {
                catalog =
                    ScriptableObject.CreateInstance<MissionArtCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            MissionIconArtEntry[] icons =
                new MissionIconArtEntry[IconFileNames.Length];
            for (int index = 0; index < icons.Length; index++)
            {
                icons[index] = new MissionIconArtEntry
                {
                    missionId = MissionArtCatalog.ExpectedMissionIds[index],
                    sprite = LoadSprite(IconPath(index))
                };
            }

            MissionActivityArtEntry[] chests =
                new MissionActivityArtEntry[ActivityFileNames.Length];
            for (int index = 0; index < chests.Length; index++)
            {
                chests[index] = new MissionActivityArtEntry
                {
                    requiredPoints =
                        MissionArtCatalog.ExpectedActivityPoints[index],
                    sprite = LoadSprite(ActivityPath(index))
                };
            }

            catalog.MissionIcons = icons;
            catalog.ActivityChests = chests;
            catalog.AchievementMedals =
                MedalFileNames
                    .Select((_, index) => LoadSprite(MedalPath(index)))
                    .ToArray();
            catalog.ClaimFrames = claimFrames;
            catalog.ValidateOrThrow();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return CatalogPath;
        }

        private static string IconPath(int index)
        {
            return $"{ArtRoot}/Icons/v008/{IconFileNames[index]}";
        }

        private static string ActivityPath(int index)
        {
            return $"{ArtRoot}/Activity/v008/{ActivityFileNames[index]}";
        }

        private static string MedalPath(int index)
        {
            return $"{ArtRoot}/Achievements/v008/{MedalFileNames[index]}";
        }

        private static Sprite LoadSprite(string path)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                throw new InvalidOperationException(
                    $"임무 Sprite 임포트 실패: {path}");
            }

            return sprite;
        }

        private static void ConfigureSingleSprite(string path)
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new InvalidOperationException(
                    $"임무 PNG를 찾을 수 없습니다: {path}");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.spritePivot = new Vector2(0.5f, 0.5f);
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 256;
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

        private static Sprite[] ConfigureClaimEffect()
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(EffectPath) as TextureImporter;
            if (importer == null)
            {
                throw new InvalidOperationException(
                    $"임무 수령 VFX를 찾을 수 없습니다: {EffectPath}");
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
                new SpriteRect[MissionArtCatalog.ClaimFrameCount];
            for (int index = 0; index < rects.Length; index++)
            {
                int column = index % 3;
                int topRow = index / 3;
                string name = $"MissionClaim_{index:00}";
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
                .LoadAllAssetsAtPath(EffectPath)
                .OfType<Sprite>()
                .ToDictionary(sprite => sprite.name, sprite => sprite);
            return rects.Select(rect => sprites[rect.name]).ToArray();
        }
    }
}
