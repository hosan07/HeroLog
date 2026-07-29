using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeroLog.EditorTools
{
    public static class HeroLogUiP1D3Capture
    {
        private const string FolderName = "Unity_v031_P1_D3";
        private const string MainScenePath =
            "Assets/_Project/HeroLog/Scenes/HeroLogMain.unity";
        private const string BatchCaptureSessionKey =
            "HeroLog.UiP1D3.BatchCapturePending";

        [InitializeOnLoadMethod]
        private static void RegisterBatchCaptureCallback()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        [MenuItem("HERO LOG/Capture/UI P1 D3/Capture All")]
        public static void CaptureAll()
        {
            Capture(
                "16-equipment-dungeon-selection-fixed-390x844.png",
                controller =>
                {
                    controller.ShowDungeonPreviewForCapture();
                    return "dungeon=selection,cta-gap=12";
                });
            Capture(
                "19-mission-locked-fixed-390x844.png",
                controller =>
                    controller.ShowMissionLockedPreviewForCapture());
            Capture(
                "20-mission-daily-scrolled-fixed-390x844.png",
                controller =>
                    controller
                        .ShowMissionDailyScrolledPreviewForCapture());
            Capture(
                "22-mission-claim-feedback-fixed-390x844.png",
                controller =>
                    controller
                        .ShowMissionClaimFeedbackPreviewForCapture());
            Capture(
                "23-mage-recruitment-390x844.png",
                controller =>
                    controller.ShowMageRecruitmentPreviewForCapture());
            Capture(
                "24-mage-growth-390x844.png",
                controller =>
                    controller.ShowMageGrowthPreviewForCapture());
            Capture(
                "25-mage-skills-compare-390x844.png",
                controller =>
                    controller.ShowMageSkillPreviewForCapture());
            Capture(
                "26-mage-equipment-390x844.png",
                controller =>
                    controller.ShowMageEquipmentPreviewForCapture());
            Capture(
                "28-rogue-recruitment-390x844.png",
                controller =>
                    controller.ShowRogueRecruitmentPreviewForCapture());
            Capture(
                "29-rogue-growth-390x844.png",
                controller =>
                    controller.ShowRogueGrowthPreviewForCapture());
            Capture(
                "30-rogue-skills-compare-390x844.png",
                controller =>
                    controller.ShowRogueSkillPreviewForCapture());
            Capture(
                "31-rogue-equipment-390x844.png",
                controller =>
                    controller.ShowRogueEquipmentPreviewForCapture());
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
