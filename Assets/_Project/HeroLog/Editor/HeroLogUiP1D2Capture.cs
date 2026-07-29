using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeroLog.EditorTools
{
    public static class HeroLogUiP1D2Capture
    {
        private const string FolderName = "Unity_v030_P1_D2";
        private const string MainScenePath =
            "Assets/_Project/HeroLog/Scenes/HeroLogMain.unity";
        private const string BatchCaptureSessionKey =
            "HeroLog.UiP1D2.BatchCapturePending";

        [InitializeOnLoadMethod]
        private static void RegisterBatchCaptureCallback()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        [MenuItem("HERO LOG/Capture/UI P1 D2/Capture All")]
        public static void CaptureAll()
        {
            Capture(
                "09-skill-management-tabs-390x844.png",
                controller =>
                    controller.ShowSkillGrowthPreviewForCapture());
            Capture(
                "10-pet-locked-disabled-390x844.png",
                controller =>
                    controller.ShowPetLockedPreviewForCapture());
            Capture(
                "11-pet-growth-portrait-390x844.png",
                controller =>
                    controller.ShowPetLevelTwoPreviewForCapture());
            Capture(
                "14-forge-job-item-consistency-390x844.png",
                controller =>
                    controller
                        .ShowEquipmentForgeEnhancementPreviewForCapture());
            Capture(
                "16-equipment-dungeon-selection-390x844.png",
                controller =>
                {
                    controller.ShowDungeonPreviewForCapture();
                    return "dungeon=selection,slot=boots";
                });
            Capture(
                "17-equipment-dungeon-battle-390x844.png",
                controller =>
                    controller
                        .ShowEquipmentDungeonBattlePreviewForCapture());
            Capture(
                "19-mission-locked-390x844.png",
                controller =>
                    controller.ShowMissionLockedPreviewForCapture());
            Capture(
                "20-mission-daily-390x844.png",
                controller =>
                    controller.ShowMissionDailyPreviewForCapture());
            Capture(
                "21-mission-achievements-390x844.png",
                controller =>
                    controller
                        .ShowMissionAchievementPreviewForCapture());
            Capture(
                "22-mission-claim-feedback-390x844.png",
                controller =>
                    controller
                        .ShowMissionClaimFeedbackPreviewForCapture());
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
