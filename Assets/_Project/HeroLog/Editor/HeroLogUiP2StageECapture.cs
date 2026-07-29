using System;
using System.Diagnostics;
using System.IO;
using HeroLog.Prototype;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeroLog.EditorTools
{
    public static class HeroLogUiP2StageECapture
    {
        private const string FolderName = "Unity_v033_P2_StageE";
        private const string MainScenePath =
            "Assets/_Project/HeroLog/Scenes/HeroLogMain.unity";
        private const string SessionKey =
            "HeroLog.UiP2StageE.BatchCapturePending";
        private const int FrameRate = 30;
        private const int VideoSeconds = 6;

        [InitializeOnLoadMethod]
        private static void Register()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        [MenuItem("HERO LOG/Capture/UI P2 Stage E/Capture All")]
        public static void CaptureAll()
        {
            CaptureStillImages();
            CaptureVideo(
                "skill-cooldown-to-ready-390x844-30fps.mp4",
                controller =>
                    controller
                        .PrepareSkillCooldownMotionPreviewForCapture(),
                (controller, _, elapsed) =>
                    controller
                        .AdvanceSkillCooldownMotionPreviewForCapture(
                            elapsed));
            CaptureVideo(
                "pet-gacha-10-result-390x844-30fps.mp4",
                controller =>
                    controller
                        .PreparePetGachaMotionPreviewForCapture(),
                (controller, delta, _) =>
                    controller
                        .AdvancePetGachaMotionPreviewForCapture(delta));
            CaptureVideo(
                "mage-attack-bolt-hit-390x844-30fps.mp4",
                controller =>
                    controller
                        .PrepareMageAttackMotionPreviewForCapture(),
                (controller, delta, _) =>
                    controller
                        .AdvanceMageAttackMotionPreviewForCapture(delta));
            CaptureVideo(
                "rogue-two-hit-390x844-30fps.mp4",
                controller =>
                    controller
                        .PrepareRogueAttackMotionPreviewForCapture(),
                (controller, delta, _) =>
                    controller
                        .AdvanceRogueAttackMotionPreviewForCapture(delta));
        }

        public static void CaptureStillImages()
        {
            CapturePng(
                "01-main-party-spacing-final.png",
                controller =>
                    controller.ShowMainShellPreviewForCapture());
            CapturePng(
                "35-gold-mine-single-boss-final.png",
                controller =>
                    controller.ShowGoldMineBattlePreviewForCapture());
            CapturePng(
                "07-skill-dock-ready.png",
                controller =>
                {
                    string state = controller
                        .PrepareSkillCooldownMotionPreviewForCapture();
                    controller.AdvanceSkillCooldownMotionPreviewForCapture(
                        2.4f);
                    return state;
                });
            CapturePng(
                "07-skill-dock-cooldown-down-locked.png",
                controller =>
                    controller.ShowSkillVisualStatesPreviewForCapture());
            CapturePng(
                "12-pet-gacha-result-final.png",
                controller =>
                    controller.ShowPetGachaResultPreviewForCapture());
            CapturePng(
                "27-mage-attack-vfx.png",
                controller =>
                {
                    string state = controller
                        .PrepareMageAttackMotionPreviewForCapture();
                    controller.AdvanceMageAttackMotionPreviewForCapture(
                        0.34f);
                    return state;
                });
            CapturePng(
                "32-rogue-attack-hit1.png",
                controller =>
                {
                    string state = controller
                        .PrepareRogueAttackMotionPreviewForCapture();
                    controller.AdvanceRogueAttackMotionPreviewForCapture(
                        0.14f);
                    return state;
                });
            CapturePng(
                "32-rogue-attack-hit2.png",
                controller =>
                {
                    string state = controller
                        .PrepareRogueAttackMotionPreviewForCapture();
                    controller.AdvanceRogueAttackMotionPreviewForCapture(
                        0.34f);
                    return state;
                });
        }

        public static void CaptureStillImagesFromCommandLine()
        {
            if (EditorApplication.isPlaying)
            {
                CaptureStillImages();
                EditorApplication.Exit(0);
                return;
            }

            SessionState.SetBool(SessionKey + ".Still", true);
            Register();
            EditorSceneManager.OpenScene(MainScenePath);
            EditorApplication.isPlaying = true;
        }

        public static void CaptureAllFromCommandLine()
        {
            if (EditorApplication.isPlaying)
            {
                CaptureAll();
                EditorApplication.Exit(0);
                return;
            }

            SessionState.SetBool(SessionKey, true);
            Register();
            EditorSceneManager.OpenScene(MainScenePath);
            EditorApplication.isPlaying = true;
        }

        private static void OnPlayModeChanged(
            PlayModeStateChange state)
        {
            if (!SessionState.GetBool(SessionKey, false) ||
                state != PlayModeStateChange.EnteredPlayMode)
            {
                if (!SessionState.GetBool(
                        SessionKey + ".Still",
                        false) ||
                    state != PlayModeStateChange.EnteredPlayMode)
                {
                    return;
                }

                SessionState.EraseBool(SessionKey + ".Still");
                EditorApplication.delayCall += () =>
                {
                    try
                    {
                        CaptureStillImages();
                        EditorApplication.Exit(0);
                    }
                    catch (Exception exception)
                    {
                        UnityEngine.Debug.LogException(exception);
                        EditorApplication.Exit(1);
                    }
                };
                return;
            }

            SessionState.EraseBool(SessionKey);
            EditorApplication.delayCall += () =>
            {
                try
                {
                    CaptureAll();
                    EditorApplication.Exit(0);
                }
                catch (Exception exception)
                {
                    UnityEngine.Debug.LogException(exception);
                    EditorApplication.Exit(1);
                }
            };
        }

        private static void CapturePng(
            string fileName,
            Func<HeroLogPrototypeController, string> prepare)
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                FolderName,
                fileName,
                prepare);
        }

        private static void CaptureVideo(
            string fileName,
            Func<HeroLogPrototypeController, string> prepare,
            Action<HeroLogPrototypeController, float, float> tick)
        {
            HeroLogPrototypeController controller =
                UnityEngine.Object.FindFirstObjectByType<
                    HeroLogPrototypeController>();
            if (controller == null)
            {
                throw new MissingReferenceException(
                    "HeroLogPrototypeController를 찾을 수 없습니다.");
            }

            string state = prepare(controller);
            string root = GetCaptureRoot();
            string frameDirectory = Path.Combine(
                root,
                ".frames",
                Path.GetFileNameWithoutExtension(fileName));
            if (Directory.Exists(frameDirectory))
            {
                Directory.Delete(frameDirectory, true);
            }
            Directory.CreateDirectory(frameDirectory);

            float delta = 1f / FrameRate;
            int frameCount = FrameRate * VideoSeconds;
            for (int index = 0; index < frameCount; index++)
            {
                float elapsed = index * delta;
                tick(controller, delta, elapsed);
                Canvas.ForceUpdateCanvases();
                HeroLogSkillUiCapture.RenderCanvasToPng(
                    Path.Combine(
                        frameDirectory,
                        $"frame-{index:D4}.png"));
            }

            string videos = Path.Combine(root, "Videos");
            Directory.CreateDirectory(videos);
            string output = Path.Combine(videos, fileName);
            ProcessStartInfo start = new ProcessStartInfo
            {
                FileName = "/opt/homebrew/bin/ffmpeg",
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                Arguments =
                    $"-y -framerate {FrameRate} " +
                    $"-i \"{Path.Combine(frameDirectory, "frame-%04d.png")}\" " +
                    "-c:v libx264 -pix_fmt yuv420p " +
                    $"-movflags +faststart \"{output}\""
            };
            using Process process = Process.Start(start);
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();
            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"ffmpeg failed ({process.ExitCode}): {error}");
            }

            Directory.Delete(frameDirectory, true);
            UnityEngine.Debug.Log(
                $"HERO LOG video saved: {output} ({state})");
        }

        private static string GetCaptureRoot()
        {
            string root = Path.GetFullPath(
                Path.Combine(
                    Application.dataPath,
                    "..",
                    "..",
                    "Docs",
                    "ArtResources",
                    "PrototypeCaptures",
                    FolderName));
            Directory.CreateDirectory(root);
            return root;
        }
    }
}
