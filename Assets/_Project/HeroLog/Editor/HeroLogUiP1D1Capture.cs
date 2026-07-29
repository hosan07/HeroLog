using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogUiP1D1Capture
    {
        private const string FolderName = "Unity_v029_P1_D1";

        [MenuItem("HERO LOG/Capture/UI P1 D1/Capture All")]
        public static void CaptureAll()
        {
            Capture(
                "08-skill-info-main-390x844.png",
                controller =>
                    controller.ShowSkillInfoPreviewForCapture());
            Capture(
                "08b-skill-info-restricted-390x844.png",
                controller =>
                    controller
                        .ShowRestrictedSkillInfoPreviewForCapture());
            Capture(
                "09-skill-management-compare-390x844.png",
                controller =>
                    controller.ShowSkillGrowthPreviewForCapture());
            Capture(
                "10-pet-locked-or-empty-390x844.png",
                controller =>
                    controller.ShowPetLockedPreviewForCapture());
            Capture(
                "11-pet-growth-390x844.png",
                controller =>
                    controller.ShowPetLevelTwoPreviewForCapture());
            Capture(
                "14-forge-enhancement-390x844.png",
                controller =>
                    controller
                        .ShowEquipmentForgeEnhancementPreviewForCapture());
            Capture(
                "15-forge-promotion-390x844.png",
                controller =>
                    controller
                        .ShowEquipmentForgePromotionPreviewForCapture());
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
