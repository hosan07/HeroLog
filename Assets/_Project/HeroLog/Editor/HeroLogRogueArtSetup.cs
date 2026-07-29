using System;
using System.Collections.Generic;
using System.Linq;
using HeroLog.UI;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace HeroLog.EditorTools
{
    public static class HeroLogRogueArtSetup
    {
        private const string CharacterFolder =
            "Assets/_Project/HeroLog/Art/Characters/Heroes/Rogue/v010";
        private const string SkillFolder =
            "Assets/_Project/HeroLog/Art/UI/Skills/Rogue/v010";
        private const string EquipmentFolder =
            "Assets/_Project/HeroLog/Art/UI/Equipment/Rogue/v010";
        private const string VfxFolder =
            "Assets/_Project/HeroLog/Art/VFX/Rogue/v010";
        private const string BackgroundFolder =
            "Assets/_Project/HeroLog/Art/Backgrounds/Stage05/v010";
        private const string CatalogFolder =
            "Assets/_Project/HeroLog/Resources/UI";
        private const string CatalogPath =
            CatalogFolder + "/RogueArtCatalog_v010.asset";

        private static readonly string[] SkillFileStems =
        {
            "skill-rogue-shadow-assault-v010",
            "skill-rogue-smoke-step-v010",
            "skill-rogue-weakness-mark-v010"
        };

        [MenuItem("HERO LOG/Setup/Rogue Art v010")]
        public static void ConfigureAndBuildCatalog()
        {
            ConfigureAndBuildCatalogForAutomation();
            Debug.Log($"HERO LOG Rogue Art v010 ready: {CatalogPath}");
        }

        public static string ConfigureAndBuildCatalogForAutomation()
        {
            Sprite joinCutout = ConfigureSingle(
                $"{CharacterFolder}/rogue-join-cutout-v010.png",
                new Vector2(0.5f, 0.5f),
                1024);
            Sprite portrait = ConfigureSingle(
                $"{CharacterFolder}/rogue-portrait-512-v010.png",
                new Vector2(0.5f, 0.5f),
                512);
            Sprite stage05Background = ConfigureSingle(
                $"{BackgroundFolder}/stage05-wind-desert-bg-v010.png",
                new Vector2(0.5f, 0.5f),
                4096);

            Sprite[] idleFrames = ConfigureHorizontalFrames(
                $"{CharacterFolder}/rogue-idle-6f-v010.png",
                "RogueIdle",
                RogueArtCatalog.IdleFrameCount,
                new Vector2(0.5f, 0.08f),
                2048);
            Sprite[] runFrames = ConfigureHorizontalFrames(
                $"{CharacterFolder}/rogue-run-6f-v010.png",
                "RogueRun",
                RogueArtCatalog.RunFrameCount,
                new Vector2(0.5f, 0.08f),
                2048);
            Sprite[] attackFrames = ConfigureHorizontalFrames(
                $"{CharacterFolder}/rogue-attack-8f-v010.png",
                "RogueAttack",
                RogueArtCatalog.AttackFrameCount,
                new Vector2(0.5f, 0.08f),
                2048);
            Sprite[] hitFrames = ConfigureHorizontalFrames(
                $"{CharacterFolder}/rogue-hit-6f-v010.png",
                "RogueHit",
                RogueArtCatalog.HitFrameCount,
                new Vector2(0.5f, 0.08f),
                2048);
            Sprite[] deathFrames = ConfigureHorizontalFrames(
                $"{CharacterFolder}/rogue-death-8f-v010.png",
                "RogueDeath",
                RogueArtCatalog.DeathFrameCount,
                new Vector2(0.5f, 0.08f),
                2048);
            Sprite[] twinDaggerTrailFrames = ConfigureHorizontalFrames(
                $"{VfxFolder}/rogue-twin-dagger-trail-4f-v010.png",
                "RogueTwinDaggerTrail",
                RogueArtCatalog.TwinDaggerTrailFrameCount,
                new Vector2(0.5f, 0.5f),
                1024);
            Sprite[] shadowAssaultFrames = ConfigureHorizontalFrames(
                $"{VfxFolder}/rogue-shadow-assault-8f-v010.png",
                "RogueShadowAssault",
                RogueArtCatalog.ShadowAssaultFrameCount,
                new Vector2(0.5f, 0.5f),
                2048);
            Sprite[] smokeStepFrames = ConfigureHorizontalFrames(
                $"{VfxFolder}/rogue-smoke-step-6f-v010.png",
                "RogueSmokeStep",
                RogueArtCatalog.SmokeStepFrameCount,
                new Vector2(0.5f, 0.5f),
                2048);

            RogueSkillArtEntry[] skillIcons =
                new RogueSkillArtEntry[
                    RogueArtCatalog.ExpectedSkillIconIds.Length];
            for (int index = 0; index < skillIcons.Length; index++)
            {
                skillIcons[index] = new RogueSkillArtEntry
                {
                    iconResourceId =
                        RogueArtCatalog.ExpectedSkillIconIds[index],
                    icon = ConfigureSingle(
                        $"{SkillFolder}/{SkillFileStems[index]}.png",
                        new Vector2(0.5f, 0.5f),
                        1024)
                };
            }

            Sprite[] equipmentSlots = ConfigureGrid(
                $"{EquipmentFolder}/rogue-equipment-atlas-v010.png",
                "RogueEquipment",
                columns: 3,
                rows: 3,
                new Vector2(0.5f, 0.5f),
                2048);

            RogueArtCatalog catalog =
                AssetDatabase.LoadAssetAtPath<RogueArtCatalog>(
                    CatalogPath);
            if (catalog == null)
            {
                catalog =
                    ScriptableObject.CreateInstance<RogueArtCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            catalog.JoinCutout = joinCutout;
            catalog.Portrait = portrait;
            catalog.Stage05Background = stage05Background;
            catalog.IdleFrames = idleFrames;
            catalog.RunFrames = runFrames;
            catalog.AttackFrames = attackFrames;
            catalog.HitFrames = hitFrames;
            catalog.DeathFrames = deathFrames;
            catalog.TwinDaggerTrailFrames = twinDaggerTrailFrames;
            catalog.ShadowAssaultFrames = shadowAssaultFrames;
            catalog.SmokeStepFrames = smokeStepFrames;
            catalog.SkillIcons = skillIcons;
            catalog.EquipmentSlots = equipmentSlots;
            catalog.ValidateOrThrow();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return CatalogPath;
        }

        private static Sprite ConfigureSingle(
            string path,
            Vector2 pivot,
            int maximumSize)
        {
            TextureImporter importer = GetImporter(path);
            ConfigureCommon(importer, maximumSize);
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePivot = pivot;
            TextureImporterSettings settings =
                new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment =
                (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            importer.SetTextureSettings(settings);
            SerializedObject serializedImporter =
                new SerializedObject(importer);
            SerializedProperty alignmentProperty =
                serializedImporter.FindProperty("m_SpriteAlignment");
            SerializedProperty pivotProperty =
                serializedImporter.FindProperty("m_SpritePivot");
            if (alignmentProperty != null)
            {
                alignmentProperty.intValue =
                    (int)SpriteAlignment.Custom;
            }
            if (pivotProperty != null)
            {
                pivotProperty.vector2Value = pivot;
            }
            serializedImporter.ApplyModifiedPropertiesWithoutUndo();
            importer.SaveAndReimport();
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                throw new InvalidOperationException(
                    $"도적 Single Sprite 임포트 실패: {path}");
            }

            return sprite;
        }

        private static Sprite[] ConfigureHorizontalFrames(
            string path,
            string prefix,
            int frameCount,
            Vector2 pivot,
            int maximumSize)
        {
            return ConfigureGrid(
                path,
                prefix,
                frameCount,
                1,
                pivot,
                maximumSize);
        }

        private static Sprite[] ConfigureGrid(
            string path,
            string prefix,
            int columns,
            int rows,
            Vector2 pivot,
            int maximumSize)
        {
            TextureImporter importer = GetImporter(path);
            ConfigureCommon(importer, maximumSize);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.SaveAndReimport();

            Texture2D texture =
                AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            float cellWidth = texture.width / (float)columns;
            float cellHeight = texture.height / (float)rows;
            int frameCount = columns * rows;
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
                int column = index % columns;
                int topRow = index / columns;
                string name = $"{prefix}_{index:00}";
                rects[index] = new SpriteRect
                {
                    name = name,
                    rect = new Rect(
                        column * cellWidth,
                        texture.height - (topRow + 1) * cellHeight,
                        cellWidth,
                        cellHeight),
                    alignment = SpriteAlignment.Custom,
                    pivot = pivot,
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
                .LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .ToDictionary(sprite => sprite.name, sprite => sprite);
            return rects.Select(rect => sprites[rect.name]).ToArray();
        }

        private static TextureImporter GetImporter(string path)
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new InvalidOperationException(
                    $"도적 PNG를 찾을 수 없습니다: {path}");
            }

            return importer;
        }

        private static void ConfigureCommon(
            TextureImporter importer,
            int maximumSize)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = maximumSize;
            importer.textureCompression =
                TextureImporterCompression.Uncompressed;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
        }
    }
}
