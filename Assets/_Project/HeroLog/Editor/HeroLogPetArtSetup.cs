using System;
using HeroLog.Pets;
using UnityEditor;
using UnityEngine;

namespace HeroLog.EditorTools
{
    public static class HeroLogPetArtSetup
    {
        private const string IconFolder =
            "Assets/_Project/HeroLog/Art/Pets/Icons/v007";
        private const string SummonFolder =
            "Assets/_Project/HeroLog/Art/Pets/Summon/v007";
        private const string CatalogFolder =
            "Assets/_Project/HeroLog/Resources/UI";
        private const string CatalogPath =
            CatalogFolder + "/PetSpriteCatalog_v007.asset";

        private static readonly string[] FileStems =
        {
            "pet-moss-slime",
            "pet-acorn-squirrel",
            "pet-lantern-owl",
            "pet-shell-turtle",
            "pet-ember-fox",
            "pet-moon-cat",
            "pet-sun-griffin",
            "pet-star-dragon"
        };

        [MenuItem("HERO LOG/Setup/Pet Art v007")]
        public static void ConfigureAndBuildCatalog()
        {
            ConfigureAndBuildCatalogForAutomation();
            Debug.Log(
                $"HERO LOG Pet Art v007 ready: {CatalogPath}");
        }

        public static string ConfigureAndBuildCatalogForAutomation()
        {
            for (int index = 0; index < FileStems.Length; index++)
            {
                ConfigureTexture(IconPath(index), 512);
                ConfigureTexture(SummonPath(index), 1024);
            }

            EnsureFolder(
                "Assets/_Project/HeroLog/Resources",
                "UI");
            PetSpriteCatalog catalog =
                AssetDatabase.LoadAssetAtPath<PetSpriteCatalog>(
                    CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<
                    PetSpriteCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            PetSpriteCatalogEntry[] entries =
                new PetSpriteCatalogEntry[
                    PetSpriteCatalog.ExpectedPetIds.Length];
            for (int index = 0; index < entries.Length; index++)
            {
                Sprite icon =
                    AssetDatabase.LoadAssetAtPath<Sprite>(
                        IconPath(index));
                Sprite summon =
                    AssetDatabase.LoadAssetAtPath<Sprite>(
                        SummonPath(index));
                if (icon == null || summon == null)
                {
                    throw new InvalidOperationException(
                        $"펫 Sprite 임포트 실패: " +
                        $"{PetSpriteCatalog.ExpectedPetIds[index]}");
                }

                entries[index] = new PetSpriteCatalogEntry
                {
                    petId = PetSpriteCatalog.ExpectedPetIds[index],
                    icon = icon,
                    summon = summon
                };
            }

            catalog.Entries = entries;
            catalog.ValidateOrThrow();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return CatalogPath;
        }

        private static string IconPath(int index)
        {
            return $"{IconFolder}/{FileStems[index]}-icon-512-v007.png";
        }

        private static string SummonPath(int index)
        {
            return $"{SummonFolder}/{FileStems[index]}-summon-1024-v007.png";
        }

        private static void ConfigureTexture(
            string path,
            int maximumSize)
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new InvalidOperationException(
                    $"펫 PNG를 찾을 수 없습니다: {path}");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.spritePivot = new Vector2(0.5f, 0.5f);
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = maximumSize;
            importer.textureCompression =
                TextureImporterCompression.Uncompressed;
            importer.wrapMode = TextureWrapMode.Clamp;
            TextureImporterSettings settings =
                new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        private static void EnsureFolder(
            string parent,
            string child)
        {
            string path = $"{parent}/{child}";
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }
    }
}
