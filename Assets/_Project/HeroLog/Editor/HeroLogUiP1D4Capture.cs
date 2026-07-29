using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeroLog.EditorTools
{
    public static class HeroLogUiP1D4Capture
    {
        private const string FolderName = "Unity_v032_P1_D4";
        private const string MainScenePath =
            "Assets/_Project/HeroLog/Scenes/HeroLogMain.unity";
        private const string BatchCaptureSessionKey =
            "HeroLog.UiP1D4.BatchCapturePending";

        [InitializeOnLoadMethod]
        private static void RegisterBatchCaptureCallback()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        [MenuItem("HERO LOG/Capture/UI P1 D4/Capture All")]
        public static void CaptureAll()
        {
            Capture(
                "16-equipment-dungeon-selection-final-390x844.png",
                controller =>
                    controller
                        .ShowEquipmentDungeonShellPreviewForCapture());
            Capture(
                "22-mission-claim-feedback-final-390x844.png",
                controller =>
                    controller
                        .ShowMissionClaimFeedbackPreviewForCapture());
            Capture(
                "25-mage-skills-cta-final-390x844.png",
                controller =>
                    controller.ShowMageSkillPreviewForCapture());
            Capture(
                "30-rogue-skills-cta-final-390x844.png",
                controller =>
                    controller.ShowRogueSkillPreviewForCapture());
            Capture(
                "01-main-combat-stable-390x844.png",
                controller =>
                    controller.ShowMainShellPreviewForCapture());
            Capture(
                "06-offline-reward-390x844.png",
                controller =>
                    controller.ShowOfflinePreviewForCapture());
            Capture(
                "33-gold-mine-selection-390x844.png",
                controller =>
                    controller.ShowGoldMineShellPreviewForCapture());
            Capture(
                "35-gold-mine-battle-390x844.png",
                controller =>
                    controller.ShowGoldMineBattlePreviewForCapture());
        }

        public static void CaptureAllFromCommandLine()
        {
            if (EditorApplication.isPlaying)
            {
                CaptureAll();
                EditorApplication.Exit(0);
                return;
            }

            SessionState.SetBool(BatchCaptureSessionKey, true);
            RegisterBatchCaptureCallback();
            EditorSceneManager.OpenScene(MainScenePath);
            EditorApplication.isPlaying = true;
        }

        private static void OnPlayModeChanged(
            PlayModeStateChange state)
        {
            if (!SessionState.GetBool(
                    BatchCaptureSessionKey,
                    false) ||
                state != PlayModeStateChange.EnteredPlayMode)
            {
                return;
            }

            SessionState.EraseBool(BatchCaptureSessionKey);
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.delayCall += () =>
            {
                try
                {
                    CaptureAll();
                    EditorApplication.Exit(0);
                }
                catch (System.Exception exception)
                {
                    Debug.LogException(exception);
                    EditorApplication.Exit(1);
                }
            };
        }

        private static void Capture(
            string fileName,
            System.Func<
                HeroLog.Prototype.HeroLogPrototypeController,
                string> prepare)
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                FolderName,
                fileName,
                prepare);
        }
    }
}
