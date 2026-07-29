using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogUiP1C1Capture
    {
        private const string FolderName = "Unity_v027_P1_C1";

        [MenuItem("HERO LOG/Capture/UI P1 C1/Capture All")]
        public static void CaptureAll()
        {
            Capture(
                "01-main-combat-390x844.png",
                controller =>
                    controller.ShowMainShellPreviewForCapture());
            Capture(
                "11-pet-growth-390x844.png",
                controller =>
                    controller.ShowPetGrowthShellPreviewForCapture());
            Capture(
                "16-equipment-dungeon-selection-390x844.png",
                controller =>
                    controller
                        .ShowEquipmentDungeonShellPreviewForCapture());
            Capture(
                "20-daily-mission-390x844.png",
                controller =>
                    controller.ShowMissionShellPreviewForCapture());
            Capture(
                "24-mage-growth-390x844.png",
                controller =>
                    controller.ShowMageGrowthShellPreviewForCapture());
            Capture(
                "33-gold-mine-selection-390x844.png",
                controller =>
                    controller.ShowGoldMineShellPreviewForCapture());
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
