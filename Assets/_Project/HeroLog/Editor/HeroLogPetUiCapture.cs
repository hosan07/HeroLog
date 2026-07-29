using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogPetUiCapture
    {
        private const string FolderName = "Unity_v015";

        [MenuItem("HERO LOG/Capture/Pet UI/1 Locked Empty")]
        public static void CaptureLockedEmpty()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                FolderName,
                "pet-locked-empty-390x844.png",
                controller =>
                    controller.ShowPetLockedPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Pet UI/2 Growth Equipped")]
        public static void CaptureGrowthEquipped()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                FolderName,
                "pet-growth-equipped-390x844.png",
                controller =>
                    controller.ShowPetGrowthPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Pet UI/3 Gacha Result")]
        public static void CaptureGachaResult()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                FolderName,
                "pet-gacha-result-390x844.png",
                controller =>
                    controller.ShowPetGachaResultPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Pet UI/4 Level 2")]
        public static void CaptureLevelTwo()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                FolderName,
                "pet-level2-equipped-390x844.png",
                controller =>
                    controller.ShowPetLevelTwoPreviewForCapture());
        }
    }
}
