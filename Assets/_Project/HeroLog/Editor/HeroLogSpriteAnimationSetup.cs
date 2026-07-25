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
        private const string AnimationDirectory =
            "Assets/_Project/HeroLog/Animations";
        private const string ArcherAttackClipPath =
            AnimationDirectory + "/ArcherAttackLoop.anim";
        private const string ArcherRunClipPath =
            AnimationDirectory + "/ArcherRunLoop.anim";
        private const string SlimeClipPath =
            AnimationDirectory + "/SlimeBounceLoop.anim";
        private const string ArcherAttackControllerPath =
            AnimationDirectory + "/ArcherAttack.controller";
        private const string ArcherRunControllerPath =
            AnimationDirectory + "/ArcherRun.controller";
        private const string SlimeControllerPath =
            AnimationDirectory + "/SlimeBounce.controller";

        [MenuItem("HERO LOG/Setup/Rebuild Sprite Animations")]
        public static void RebuildAll()
        {
            ConfigureSixFrameSheet(ArcherAttackSheetPath, "ArcherAttack");
            ConfigureSixFrameSheet(ArcherRunSheetPath, "ArcherRun");
            ConfigureSixFrameSheet(SlimeSheetPath, "SlimeBounce");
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

            AssignControllersToScene(archerRunController, slimeController);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(
                "HERO LOG sprite animation setup complete: " +
                "6 archer run frames, 6 archer attack frames, " +
                "6 slime frames, scene controllers assigned.");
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
                    alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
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
            foreach (ChildAnimatorState childState in stateMachine.states)
            {
                stateMachine.RemoveState(childState.state);
            }

            AnimatorState state = stateMachine.AddState(stateName);
            state.motion = clip;
            stateMachine.defaultState = state;
            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static void AssignControllersToScene(
            RuntimeAnimatorController archerRunController,
            RuntimeAnimatorController slimeController)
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
