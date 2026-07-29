using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogMageUiCapture
    {
        private const string CaptureFolder = "Unity_v019";

        [MenuItem("HERO LOG/Capture/Mage v001/1 Recruitment")]
        public static void CaptureRecruitment()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "mage-recruitment-390x844.png",
                controller =>
                    controller
                        .ShowMageRecruitmentPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Mage v001/2 Growth")]
        public static void CaptureGrowth()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "mage-growth-390x844.png",
                controller =>
                    controller.ShowMageGrowthPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Mage v001/3 Equipment")]
        public static void CaptureEquipment()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "mage-equipment-390x844.png",
                controller =>
                    controller.ShowMageEquipmentPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Mage v001/4 Battle")]
        public static void CaptureBattle()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "mage-battle-390x844.png",
                controller =>
                    controller.ShowMageBattlePreviewForCapture());
        }
    }
}
