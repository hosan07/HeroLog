using System.Collections.Generic;
using System.Linq;
using HeroLog.Prototype;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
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

            AssignControllersToScene(
                archerRunController,
                slimeController,
                warriorRunController,
                acornAttackController,
                warriorSprite,
                acornBanditSprite,
                forestBackgroundSprite);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(
                "HERO LOG sprite animation setup complete: " +
                "6 archer run frames, 6 archer attack frames, " +
                "6 warrior run frames, 6 slime frames, 6 acorn frames, " +
                "class roster slices, forest background, scene assets assigned.");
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
            Sprite forestBackgroundSprite)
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
            serializedController.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(prototype);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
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
    }
}
