using System.Collections.Generic;
using System.IO;
using System.Linq;
using HeroLog.Prototype;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.PackageManager;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace HeroLog.EditorTools
{
    public static class HeroLogSpriteAnimationSetup
    {
        private const int FrameCount = 6;
        private const string ScenePath =
            "Assets/_Project/HeroLog/Scenes/HeroLogMain.unity";
        private const string ArcherAttackSheetPath =
            "Assets/_Project/HeroLog/Art/Characters/Heroes/Archer/" +
            "Animations/Attack/ANM_CHR_Archer_Attack_6F_v001.png";
        private const string ArcherRunSheetPath =
            "Assets/_Project/HeroLog/Art/Characters/Heroes/Archer/" +
            "Animations/Run/ANM_CHR_Archer_Run_6F_v001.png";
        private const string SlimeSheetPath =
            "Assets/_Project/HeroLog/Art/Characters/Monsters/SlimeGreen/" +
            "Animations/ANM_MON_SlimeGreen_BounceAttack_6F_v001.png";
        private const string WarriorRunSheetPath =
            "Assets/_Project/HeroLog/Art/Characters/Heroes/Warrior/" +
            "Animations/Run/ANM_CHR_Warrior_Run_6F_v002.png";
        private const string AcornAttackSheetPath =
            "Assets/_Project/HeroLog/Art/Characters/Monsters/AcornBandit/" +
            "Animations/ANM_MON_AcornBandit_Attack_6F_v002.png";
        private const string PartyActionPath =
            "Assets/_Project/HeroLog/Art/Characters/Heroes/Party/Sprites/" +
            "CHR_Party_WarriorArcherPet_Action_v002.png";
        private const string ForestBackgroundPath =
            "Assets/_Project/HeroLog/Art/Backgrounds/Forest/" +
            "BG_Forest_Stage02_Portrait_v002.png";
        private const string ClassRosterPath =
            "Assets/_Project/HeroLog/Art/Characters/Heroes/ClassRoster/" +
            "CHR_Hero_ClassRoster_v001.png";
        private const string PretendardFontPath =
            "Assets/_Project/HeroLog/Art/Fonts/PretendardVariable.ttf";
        private const string PretendardFontAssetPath =
            "Assets/_Project/HeroLog/Art/Fonts/PretendardVariable SDF.asset";
        private const string TmpSettingsPath =
            "Assets/_Project/HeroLog/Resources/TMP Settings.asset";
        private const string EquipmentIconAtlasPath =
            "Assets/_Project/HeroLog/Art/Equipment/StarterSet/" +
            "EQP_StarterSet_IconAtlas_3x3_v001.png";
        private const string EquipmentRarityFramesPath =
            "Assets/_Project/HeroLog/Art/Equipment/RarityFrames/" +
            "EQP_RarityFrames_3x2_v003.png";
        private const string EquipmentForgeEffectsPath =
            "Assets/_Project/HeroLog/Art/VFX/Forge/v005/" +
            "forge-vfx-atlas-6c-v005.png";
        private const string AnimationDirectory =
            "Assets/_Project/HeroLog/Animations";
        private const string ArcherAttackClipPath =
            AnimationDirectory + "/ArcherAttackLoop.anim";
        private const string ArcherRunClipPath =
            AnimationDirectory + "/ArcherRunLoop.anim";
        private const string SlimeClipPath =
            AnimationDirectory + "/SlimeBounceLoop.anim";
        private const string WarriorRunClipPath =
            AnimationDirectory + "/WarriorRunLoop.anim";
        private const string AcornAttackClipPath =
            AnimationDirectory + "/AcornAttackLoop.anim";
        private const string ArcherAttackControllerPath =
            AnimationDirectory + "/ArcherAttack.controller";
        private const string ArcherRunControllerPath =
            AnimationDirectory + "/ArcherRun.controller";
        private const string SlimeControllerPath =
            AnimationDirectory + "/SlimeBounce.controller";
        private const string WarriorRunControllerPath =
            AnimationDirectory + "/WarriorRun.controller";
        private const string AcornAttackControllerPath =
            AnimationDirectory + "/AcornAttack.controller";

        [MenuItem("HERO LOG/Setup/Rebuild Sprite Animations")]
        public static void RebuildAll()
        {
            ConfigureSixFrameSheet(ArcherAttackSheetPath, "ArcherAttack");
            ConfigureSixFrameSheet(ArcherRunSheetPath, "ArcherRun");
            ConfigureSixFrameSheet(SlimeSheetPath, "SlimeBounce");
            ConfigureSixFrameSheet(WarriorRunSheetPath, "WarriorRun");
            ConfigureSixFrameSheet(AcornAttackSheetPath, "AcornAttack");
            ConfigureSingleSprite(
                PartyActionPath,
                new Vector2(0.5f, 0.08f));
            ConfigureSingleSprite(
                ForestBackgroundPath,
                new Vector2(0.5f, 0.5f));
            Sprite warriorSprite = ConfigureClassRoster();
            Sprite[] equipmentSlotSprites = ConfigureGridSheet(
                EquipmentIconAtlasPath,
                3,
                3,
                new[]
                {
                    "Weapon",
                    "Offhand",
                    "Head",
                    "Chest",
                    "Legs",
                    "Gloves",
                    "Boots",
                    "Necklace",
                    "Ring"
                },
                "EquipmentSlot");
            Sprite[] equipmentRarityFrames = ConfigureGridSheet(
                EquipmentRarityFramesPath,
                3,
                2,
                new[]
                {
                    "Common",
                    "Uncommon",
                    "Rare",
                    "Epic",
                    "Legendary",
                    "Mythic"
                },
                "RarityFrame");
            Sprite[] equipmentForgeEffects = ConfigureGridSheet(
                EquipmentForgeEffectsPath,
                3,
                2,
                new[]
                {
                    "HammerApproach",
                    "HammerImpact",
                    "EnhanceSuccess",
                    "PromotionStart",
                    "PromotionSuccess",
                    "PromotionSafeFailure"
                },
                "ForgeEffect");
            EnsureAnimationDirectory();

            AnimationClip archerAttackClip = BuildLoopClip(
                ArcherAttackSheetPath,
                ArcherAttackClipPath,
                12f);
            AnimationClip archerRunClip = BuildLoopClip(
                ArcherRunSheetPath,
                ArcherRunClipPath,
                12f);
            AnimationClip slimeClip = BuildLoopClip(
                SlimeSheetPath,
                SlimeClipPath,
                8f);
            AnimationClip warriorRunClip = BuildLoopClip(
                WarriorRunSheetPath,
                WarriorRunClipPath,
                12f);
            AnimationClip acornAttackClip = BuildLoopClip(
                AcornAttackSheetPath,
                AcornAttackClipPath,
                8f);
            BuildController(
                ArcherAttackControllerPath,
                "Archer Attack",
                archerAttackClip);
            AnimatorController archerRunController = BuildController(
                ArcherRunControllerPath,
                "Archer Run",
                archerRunClip);
            AnimatorController slimeController = BuildController(
                SlimeControllerPath,
                "Slime Bounce",
                slimeClip);
            AnimatorController warriorRunController = BuildController(
                WarriorRunControllerPath,
                "Warrior Run",
                warriorRunClip);
            AnimatorController acornAttackController = BuildController(
                AcornAttackControllerPath,
                "Acorn Attack",
                acornAttackClip);
            Sprite acornBanditSprite = AssetDatabase
                .LoadAllAssetsAtPath(AcornAttackSheetPath)
                .OfType<Sprite>()
                .OrderBy(sprite => sprite.name)
                .First();
            Sprite forestBackgroundSprite =
                AssetDatabase.LoadAssetAtPath<Sprite>(
                    ForestBackgroundPath);
            Font koreanFont =
                AssetDatabase.LoadAssetAtPath<Font>(PretendardFontPath);
            if (koreanFont == null)
            {
                throw new MissingReferenceException(
                    $"Pretendard font not found: {PretendardFontPath}");
            }
            TMP_FontAsset koreanFontAsset =
                BuildPretendardFontAsset(koreanFont);

            AssignControllersToScene(
                archerRunController,
                slimeController,
                warriorRunController,
                acornAttackController,
                warriorSprite,
                acornBanditSprite,
                forestBackgroundSprite,
                koreanFont,
                koreanFontAsset,
                equipmentSlotSprites,
                equipmentRarityFrames,
                equipmentForgeEffects);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(
                "HERO LOG sprite animation setup complete: " +
                "6 archer run frames, 6 archer attack frames, " +
                "6 warrior run frames, 6 slime frames, 6 acorn frames, " +
                "class roster slices, forest background, Pretendard font, " +
                "9 equipment icons, 6 rarity frames, 6 forge effects, " +
                "scene assets assigned.");
        }

        private static TMP_FontAsset BuildPretendardFontAsset(Font sourceFont)
        {
            EnsureTmpSettings();
            TMP_FontAsset existing =
                AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                    PretendardFontAssetPath);
            if (existing != null)
            {
                TMP_Settings.defaultFontAsset = existing;
                return existing;
            }

            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                sourceFont,
                90,
                9,
                GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                true);
            fontAsset.name = "PretendardVariable SDF";
            AssetDatabase.CreateAsset(fontAsset, PretendardFontAssetPath);

            for (int index = 0;
                 index < fontAsset.atlasTextures.Length;
                 index++)
            {
                Texture2D atlas = fontAsset.atlasTextures[index];
                if (atlas != null && !AssetDatabase.Contains(atlas))
                {
                    AssetDatabase.AddObjectToAsset(atlas, fontAsset);
                }
            }

            if (fontAsset.material != null &&
                !AssetDatabase.Contains(fontAsset.material))
            {
                AssetDatabase.AddObjectToAsset(
                    fontAsset.material,
                    fontAsset);
            }

            TMP_Settings.defaultFontAsset = fontAsset;
            EditorUtility.SetDirty(TMP_Settings.instance);
            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            return fontAsset;
        }

        private static void EnsureTmpSettings()
        {
            TMP_Settings settings =
                Resources.Load<TMP_Settings>("TMP Settings");
            if (settings != null &&
                Shader.Find("TextMeshPro/Distance Field") != null)
            {
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<TMP_Settings>(
                    TmpSettingsPath) != null)
            {
                AssetDatabase.DeleteAsset(TmpSettingsPath);
            }

            UnityEditor.PackageManager.PackageInfo package =
                UnityEditor.PackageManager.PackageInfo.FindForAssembly(
                    typeof(TMP_FontAsset).Assembly);
            string essentialResources = Path.Combine(
                package.resolvedPath,
                "Package Resources",
                "TMP Essential Resources.unitypackage");
            AssetDatabase.ImportPackage(essentialResources, false);
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            settings = Resources.Load<TMP_Settings>("TMP Settings");
            if (settings != null)
            {
                TMP_Settings.LoadDefaultSettings();
                return;
            }

            EnsureFolder("Assets/_Project/HeroLog", "Resources");
            settings = ScriptableObject.CreateInstance<TMP_Settings>();
            settings.name = "TMP Settings";
            AssetDatabase.CreateAsset(settings, TmpSettingsPath);
            AssetDatabase.SaveAssets();
            TMP_Settings.LoadDefaultSettings();
        }

        private static Sprite[] ConfigureGridSheet(
            string assetPath,
            int columns,
            int rows,
            IReadOnlyList<string> cellNames,
            string namePrefix)
        {
            if (cellNames.Count != columns * rows)
            {
                throw new System.ArgumentException(
                    $"{namePrefix} requires {columns * rows} names.");
            }

            TextureImporter importer =
                AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                throw new MissingReferenceException(
                    $"Texture importer not found: {assetPath}");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 4096;
            importer.SaveAndReimport();

            Texture2D texture =
                AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            float cellWidth = texture.width / (float)columns;
            float cellHeight = texture.height / (float)rows;

            SpriteDataProviderFactories factories =
                new SpriteDataProviderFactories();
            factories.Init();
            ISpriteEditorDataProvider dataProvider =
                factories.GetSpriteEditorDataProviderFromObject(importer);
            dataProvider.InitSpriteEditorDataProvider();

            Dictionary<string, GUID> existingIds = dataProvider
                .GetSpriteRects()
                .ToDictionary(rect => rect.name, rect => rect.spriteID);
            SpriteRect[] spriteRects = new SpriteRect[cellNames.Count];
            for (int index = 0; index < cellNames.Count; index++)
            {
                int column = index % columns;
                int topRow = index / columns;
                string spriteName =
                    $"{namePrefix}_{index:00}_{cellNames[index]}";
                spriteRects[index] = new SpriteRect
                {
                    name = spriteName,
                    rect = new Rect(
                        column * cellWidth,
                        texture.height - (topRow + 1) * cellHeight,
                        cellWidth,
                        cellHeight),
                    alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                    spriteID = existingIds.TryGetValue(
                        spriteName,
                        out GUID id)
                            ? id
                            : GUID.Generate()
                };
            }

            dataProvider.SetSpriteRects(spriteRects);
            ISpriteNameFileIdDataProvider nameProvider =
                dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            nameProvider.SetNameFileIdPairs(
                spriteRects
                    .Select(rect => new SpriteNameFileIdPair(
                        rect.name,
                        rect.spriteID))
                    .ToList());
            dataProvider.Apply();
            importer.SaveAndReimport();

            Dictionary<string, Sprite> spritesByName = AssetDatabase
                .LoadAllAssetsAtPath(assetPath)
                .OfType<Sprite>()
                .ToDictionary(sprite => sprite.name, sprite => sprite);
            return spriteRects
                .Select(rect => spritesByName[rect.name])
                .ToArray();
        }

        private static Sprite ConfigureClassRoster()
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(ClassRosterPath) as TextureImporter;
            if (importer == null)
            {
                throw new MissingReferenceException(
                    $"Texture importer not found: {ClassRosterPath}");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 4096;
            importer.SaveAndReimport();

            SpriteDataProviderFactories factories =
                new SpriteDataProviderFactories();
            factories.Init();
            ISpriteEditorDataProvider dataProvider =
                factories.GetSpriteEditorDataProviderFromObject(importer);
            dataProvider.InitSpriteEditorDataProvider();

            Dictionary<string, GUID> existingIds = dataProvider
                .GetSpriteRects()
                .ToDictionary(rect => rect.name, rect => rect.spriteID);
            SpriteRect[] spriteRects =
            {
                CreateRosterRect(
                    "Warrior",
                    new Rect(60f, 215f, 420f, 545f),
                    existingIds),
                CreateRosterRect(
                    "Archer",
                    new Rect(400f, 190f, 535f, 570f),
                    existingIds),
                CreateRosterRect(
                    "Mage",
                    new Rect(915f, 200f, 455f, 550f),
                    existingIds),
                CreateRosterRect(
                    "Rogue",
                    new Rect(1235f, 205f, 480f, 500f),
                    existingIds)
            };

            dataProvider.SetSpriteRects(spriteRects);
            ISpriteNameFileIdDataProvider nameProvider =
                dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            nameProvider.SetNameFileIdPairs(
                spriteRects
                    .Select(rect => new SpriteNameFileIdPair(
                        rect.name,
                        rect.spriteID))
                    .ToList());
            dataProvider.Apply();
            importer.SaveAndReimport();

            Sprite warrior = AssetDatabase
                .LoadAllAssetsAtPath(ClassRosterPath)
                .OfType<Sprite>()
                .FirstOrDefault(sprite => sprite.name == "Warrior");
            if (warrior == null)
            {
                throw new MissingReferenceException(
                    $"Warrior sprite not generated at {ClassRosterPath}.");
            }

            return warrior;
        }

        private static SpriteRect CreateRosterRect(
            string name,
            Rect rect,
            IReadOnlyDictionary<string, GUID> existingIds)
        {
            return new SpriteRect
            {
                name = name,
                rect = rect,
                alignment = SpriteAlignment.Custom,
                pivot = new Vector2(0.5f, 0.08f),
                spriteID = existingIds.TryGetValue(name, out GUID id)
                    ? id
                    : GUID.Generate()
            };
        }

        private static void ConfigureSixFrameSheet(
            string assetPath,
            string frameNamePrefix)
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                throw new MissingReferenceException(
                    $"Texture importer not found: {assetPath}");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 4096;
            importer.SaveAndReimport();

            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            float frameWidth = texture.width / (float)FrameCount;

            SpriteDataProviderFactories factories =
                new SpriteDataProviderFactories();
            factories.Init();
            ISpriteEditorDataProvider dataProvider =
                factories.GetSpriteEditorDataProviderFromObject(importer);
            dataProvider.InitSpriteEditorDataProvider();

            Dictionary<string, GUID> existingIds = dataProvider
                .GetSpriteRects()
                .ToDictionary(rect => rect.name, rect => rect.spriteID);
            SpriteRect[] spriteRects = new SpriteRect[FrameCount];
            for (int index = 0; index < FrameCount; index++)
            {
                string frameName = $"{frameNamePrefix}_{index:00}";
                spriteRects[index] = new SpriteRect
                {
                    name = frameName,
                    rect = new Rect(
                        frameWidth * index,
                        0f,
                        frameWidth,
                        texture.height),
                    alignment = SpriteAlignment.Custom,
                    pivot = new Vector2(0.5f, 0.08f),
                    spriteID = existingIds.TryGetValue(frameName, out GUID id)
                        ? id
                        : GUID.Generate()
                };
            }

            dataProvider.SetSpriteRects(spriteRects);
            ISpriteNameFileIdDataProvider nameProvider =
                dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            nameProvider.SetNameFileIdPairs(
                spriteRects
                    .Select(rect => new SpriteNameFileIdPair(
                        rect.name,
                        rect.spriteID))
                    .ToList());
            dataProvider.Apply();
            importer.SaveAndReimport();
        }

        private static void ConfigureSingleSprite(
            string assetPath,
            Vector2 pivot)
        {
            TextureImporter importer =
                AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                throw new MissingReferenceException(
                    $"Texture importer not found: {assetPath}");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 4096;
            TextureImporterSettings settings =
                new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        private static AnimationClip BuildLoopClip(
            string spriteSheetPath,
            string clipPath,
            float frameRate)
        {
            Sprite[] frames = AssetDatabase
                .LoadAllAssetsAtPath(spriteSheetPath)
                .OfType<Sprite>()
                .OrderBy(sprite => sprite.name)
                .ToArray();
            if (frames.Length != FrameCount)
            {
                throw new MissingReferenceException(
                    $"Expected {FrameCount} frames at {spriteSheetPath}, " +
                    $"found {frames.Length}.");
            }

            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(
                clipPath);
            if (clip == null)
            {
                clip = new AnimationClip
                {
                    name = System.IO.Path.GetFileNameWithoutExtension(clipPath)
                };
                AssetDatabase.CreateAsset(clip, clipPath);
            }
            else
            {
                AnimationUtility.SetObjectReferenceCurve(
                    clip,
                    new EditorCurveBinding
                    {
                        path = string.Empty,
                        type = typeof(Image),
                        propertyName = "m_Sprite"
                    },
                    null);
            }

            clip.frameRate = frameRate;
            clip.wrapMode = WrapMode.Loop;
            ObjectReferenceKeyframe[] keyframes =
                new ObjectReferenceKeyframe[FrameCount + 1];
            for (int index = 0; index < FrameCount; index++)
            {
                keyframes[index] = new ObjectReferenceKeyframe
                {
                    time = index / frameRate,
                    value = frames[index]
                };
            }

            keyframes[FrameCount] = new ObjectReferenceKeyframe
            {
                time = FrameCount / frameRate,
                value = frames[0]
            };

            EditorCurveBinding binding = new EditorCurveBinding
            {
                path = string.Empty,
                type = typeof(Image),
                propertyName = "m_Sprite"
            };
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

            AnimationClipSettings settings =
                AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            return clip;
        }

        private static AnimatorController BuildController(
            string controllerPath,
            string stateName,
            AnimationClip clip)
        {
            AnimatorController controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(
                    controllerPath);
            }

            AnimatorStateMachine stateMachine =
                controller.layers[0].stateMachine;
            ChildAnimatorState[] childStates = stateMachine.states;
            AnimatorState state;
            if (childStates.Length == 0)
            {
                state = stateMachine.AddState(stateName);
            }
            else
            {
                state = childStates[0].state;
                for (int index = 1; index < childStates.Length; index++)
                {
                    stateMachine.RemoveState(childStates[index].state);
                }
            }

            state.name = stateName;
            state.motion = clip;
            stateMachine.defaultState = state;
            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static void AssignControllersToScene(
            RuntimeAnimatorController archerRunController,
            RuntimeAnimatorController slimeController,
            RuntimeAnimatorController warriorRunController,
            RuntimeAnimatorController acornAttackController,
            Sprite warriorSprite,
            Sprite acornBanditSprite,
            Sprite forestBackgroundSprite,
            Font koreanFont,
            TMP_FontAsset koreanFontAsset,
            IReadOnlyList<Sprite> equipmentSlotSprites,
            IReadOnlyList<Sprite> equipmentRarityFrames,
            IReadOnlyList<Sprite> equipmentForgeEffects)
        {
            Scene scene = EditorSceneManager.OpenScene(
                ScenePath,
                OpenSceneMode.Single);
            HeroLogPrototypeController prototype =
                Object.FindFirstObjectByType<HeroLogPrototypeController>();
            if (prototype == null)
            {
                throw new MissingReferenceException(
                    $"HeroLogPrototypeController not found in {ScenePath}.");
            }

            SerializedObject serializedController =
                new SerializedObject(prototype);
            serializedController
                .FindProperty("heroRunAnimatorController")
                .objectReferenceValue = archerRunController;
            serializedController
                .FindProperty("monsterBounceAnimatorController")
                .objectReferenceValue = slimeController;
            serializedController
                .FindProperty("warriorRunAnimatorController")
                .objectReferenceValue = warriorRunController;
            serializedController
                .FindProperty("acornAttackAnimatorController")
                .objectReferenceValue = acornAttackController;
            serializedController
                .FindProperty("warriorSprite")
                .objectReferenceValue = warriorSprite;
            serializedController
                .FindProperty("acornBanditSprite")
                .objectReferenceValue = acornBanditSprite;
            serializedController
                .FindProperty("forestBackgroundSprite")
                .objectReferenceValue = forestBackgroundSprite;
            serializedController
                .FindProperty("koreanFont")
                .objectReferenceValue = koreanFont;
            serializedController
                .FindProperty("koreanFontAsset")
                .objectReferenceValue = koreanFontAsset;
            AssignSpriteArray(
                serializedController.FindProperty("equipmentSlotSprites"),
                equipmentSlotSprites);
            AssignSpriteArray(
                serializedController.FindProperty(
                    "equipmentRarityFrameSprites"),
                equipmentRarityFrames);
            AssignSpriteArray(
                serializedController.FindProperty(
                    "equipmentForgeEffectSprites"),
                equipmentForgeEffects);
            serializedController.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(prototype);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void AssignSpriteArray(
            SerializedProperty property,
            IReadOnlyList<Sprite> sprites)
        {
            property.arraySize = sprites.Count;
            for (int index = 0; index < sprites.Count; index++)
            {
                property.GetArrayElementAtIndex(index)
                    .objectReferenceValue = sprites[index];
            }
        }

        private static void EnsureAnimationDirectory()
        {
            if (AssetDatabase.IsValidFolder(AnimationDirectory))
            {
                return;
            }

            AssetDatabase.CreateFolder(
                "Assets/_Project/HeroLog",
                "Animations");
        }

        private static void EnsureFolder(string parent, string child)
        {
            string path = $"{parent}/{child}";
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }
    }
}
