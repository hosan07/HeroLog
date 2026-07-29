using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogMissionUiCapture
    {
        private const string FolderName = "Unity_v018";

        [MenuItem("HERO LOG/Capture/Mission UI/1 Locked")]
        public static void CaptureLocked()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                FolderName,
                "mission-locked-390x844.png",
                controller =>
                    controller.ShowMissionLockedPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Mission UI/2 Daily")]
        public static void CaptureDaily()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                FolderName,
                "mission-daily-390x844.png",
                controller =>
                    controller.ShowMissionDailyPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Mission UI/3 Achievements")]
        public static void CaptureAchievements()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                FolderName,
                "mission-achievements-390x844.png",
                controller =>
                    controller.ShowMissionAchievementPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Mission UI/4 Claim Feedback")]
        public static void CaptureClaimFeedback()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                FolderName,
                "mission-claim-feedback-390x844.png",
                controller =>
                    controller.ShowMissionClaimFeedbackPreviewForCapture());
        }
    }
}
