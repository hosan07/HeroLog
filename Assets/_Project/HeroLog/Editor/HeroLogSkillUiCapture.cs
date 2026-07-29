using System;
using System.IO;
using System.Reflection;
using HeroLog.Prototype;
using UnityEditor;
using UnityEngine;

namespace HeroLog.EditorTools
{
    public static class HeroLogSkillUiCapture
    {
        private const int CaptureWidth = 390;
        private const int CaptureHeight = 844;
        private const string CaptureFolderName = "Unity_v014";

        [MenuItem("HERO LOG/Capture/Skill UI/Configure 390x844")]
        public static void ConfigureGameView()
        {
            Type gameViewType = typeof(EditorWindow).Assembly.GetType(
                "UnityEditor.GameView");
            EditorWindow gameView = EditorWindow.GetWindow(gameViewType);
            gameView.Show();
            gameView.position = new Rect(60f, 60f, 440f, 940f);

            object group = GetGameViewSizeGroup();
            Type groupType = group.GetType();
            int builtinCount = (int)groupType
                .GetMethod("GetBuiltinCount")
                .Invoke(group, null);
            int customCount = (int)groupType
                .GetMethod("GetCustomCount")
                .Invoke(group, null);
            MethodInfo getSize = groupType.GetMethod("GetGameViewSize");
            int selectedIndex = -1;
            for (int index = 0;
                 index < builtinCount + customCount;
                 index++)
            {
                object size = getSize.Invoke(
                    group,
                    new object[] { index });
                Type sizeType = size.GetType();
                int width = (int)sizeType
                    .GetProperty("width")
                    .GetValue(size);
                int height = (int)sizeType
                    .GetProperty("height")
                    .GetValue(size);
                if (width == CaptureWidth &&
                    height == CaptureHeight)
                {
                    selectedIndex = index;
                    break;
                }
            }

            if (selectedIndex < 0)
            {
                AddFixedResolution(
                    group,
                    CaptureWidth,
                    CaptureHeight,
                    "Hero Log 390x844");
                selectedIndex = builtinCount + customCount;
            }

            PropertyInfo selectedSize = gameViewType.GetProperty(
                "selectedSizeIndex",
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic);
            selectedSize.SetValue(gameView, selectedIndex);
            gameView.Repaint();
            Debug.Log(
                $"HERO LOG Game View configured: " +
                $"{CaptureWidth}x{CaptureHeight}");
        }

        [MenuItem("HERO LOG/Capture/Skill UI/1 Skill Bar States")]
        public static void CaptureSkillBarStates()
        {
            Capture(
                "skill-bar-states-390x844.png",
                controller =>
                    controller.ShowSkillVisualStatesPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Skill UI/2 Skill Info")]
        public static void CaptureSkillInfo()
        {
            Capture(
                "skill-info-popup-390x844.png",
                controller =>
                    controller.ShowSkillInfoPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Skill UI/3 Skill Growth")]
        public static void CaptureSkillGrowth()
        {
            Capture(
                "skill-growth-tab-390x844.png",
                controller =>
                    controller.ShowSkillGrowthPreviewForCapture());
        }

        public static string CaptureDirectory =>
            Path.GetFullPath(
                Path.Combine(
                    Application.dataPath,
                    "..",
                    "..",
                    "Docs",
                    "ArtResources",
                    "PrototypeCaptures",
                    CaptureFolderName));

        private static void Capture(
            string fileName,
            Func<HeroLogPrototypeController, string> prepare)
        {
            CaptureControllerPreview(
                CaptureFolderName,
                fileName,
                prepare);
        }

        public static void CaptureControllerPreview(
            string folderName,
            string fileName,
            Func<HeroLogPrototypeController, string> prepare)
        {
            if (!EditorApplication.isPlaying)
            {
                throw new InvalidOperationException(
                    "캡처하려면 Unity Play Mode를 먼저 시작해야 합니다.");
            }

            HeroLogPrototypeController controller =
                UnityEngine.Object.FindFirstObjectByType<
                    HeroLogPrototypeController>();
            if (controller == null)
            {
                throw new MissingReferenceException(
                    "HeroLogPrototypeController를 찾을 수 없습니다.");
            }

            string state = prepare(controller);
            Canvas.ForceUpdateCanvases();
            string directory = Path.GetFullPath(
                Path.Combine(
                    Application.dataPath,
                    "..",
                    "..",
                    "Docs",
                    "ArtResources",
                    "PrototypeCaptures",
                    folderName));
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, fileName);
            RenderCanvasToPng(path);
            Debug.Log(
                $"HERO LOG capture saved: {path} ({state})");
        }

        private static void RenderCanvasToPng(string path)
        {
            Canvas[] canvases = UnityEngine.Object.FindObjectsByType<
                Canvas>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            RenderMode[] renderModes =
                new RenderMode[canvases.Length];
            Camera[] worldCameras = new Camera[canvases.Length];
            float[] planeDistances = new float[canvases.Length];
            GameObject cameraObject =
                new GameObject("HeroLogSkillUiCaptureCamera");
            Camera captureCamera =
                cameraObject.AddComponent<Camera>();
            captureCamera.clearFlags = CameraClearFlags.SolidColor;
            captureCamera.backgroundColor =
                new Color32(247, 242, 225, 255);
            captureCamera.orthographic = true;
            captureCamera.nearClipPlane = 0.01f;
            captureCamera.farClipPlane = 100f;
            RenderTexture renderTexture = new RenderTexture(
                CaptureWidth,
                CaptureHeight,
                24,
                RenderTextureFormat.ARGB32);
            renderTexture.antiAliasing = 1;
            captureCamera.targetTexture = renderTexture;

            RenderTexture previousActive = RenderTexture.active;
            try
            {
                for (int index = 0;
                     index < canvases.Length;
                     index++)
                {
                    Canvas canvas = canvases[index];
                    renderModes[index] = canvas.renderMode;
                    worldCameras[index] = canvas.worldCamera;
                    planeDistances[index] = canvas.planeDistance;
                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera = captureCamera;
                    canvas.planeDistance = 1f + index * 0.01f;
                }

                Canvas.ForceUpdateCanvases();
                captureCamera.Render();
                RenderTexture.active = renderTexture;
                Texture2D texture = new Texture2D(
                    CaptureWidth,
                    CaptureHeight,
                    TextureFormat.RGBA32,
                    false);
                texture.ReadPixels(
                    new Rect(
                        0f,
                        0f,
                        CaptureWidth,
                        CaptureHeight),
                    0,
                    0,
                    false);
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
            }
            finally
            {
                for (int index = 0;
                     index < canvases.Length;
                     index++)
                {
                    Canvas canvas = canvases[index];
                    canvas.renderMode = renderModes[index];
                    canvas.worldCamera = worldCameras[index];
                    canvas.planeDistance = planeDistances[index];
                }

                RenderTexture.active = previousActive;
                captureCamera.targetTexture = null;
                UnityEngine.Object.DestroyImmediate(renderTexture);
                UnityEngine.Object.DestroyImmediate(cameraObject);
                Canvas.ForceUpdateCanvases();
            }
        }

        private static object GetGameViewSizeGroup()
        {
            Assembly editorAssembly = typeof(EditorWindow).Assembly;
            Type sizesType = editorAssembly.GetType(
                "UnityEditor.GameViewSizes");
            Type singletonType = typeof(ScriptableSingleton<>)
                .MakeGenericType(sizesType);
            object sizes = singletonType
                .GetProperty(
                    "instance",
                    BindingFlags.Public |
                    BindingFlags.Static)
                .GetValue(null);
            return sizesType
                .GetMethod(
                    "GetGroup",
                    BindingFlags.Public |
                    BindingFlags.Instance)
                .Invoke(
                    sizes,
                    new object[]
                    {
                        GameViewSizeGroupType.Android
                    });
        }

        private static void AddFixedResolution(
            object group,
            int width,
            int height,
            string label)
        {
            Assembly editorAssembly = typeof(EditorWindow).Assembly;
            Type sizeType = editorAssembly.GetType(
                "UnityEditor.GameViewSize");
            Type sizeKindType = editorAssembly.GetType(
                "UnityEditor.GameViewSizeType");
            object fixedResolution = Enum.ToObject(sizeKindType, 1);
            object size = Activator.CreateInstance(
                sizeType,
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic,
                null,
                new[]
                {
                    fixedResolution,
                    (object)width,
                    height,
                    label
                },
                null);
            group.GetType()
                .GetMethod("AddCustomSize")
                .Invoke(group, new[] { size });
        }
    }
}
