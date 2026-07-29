using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogUiP0StepBCapture
    {
        private const string CaptureFolder =
            "Unity_v026_P0_StepB";

        [MenuItem("HERO LOG/Capture/P0 Step B/13 Pet Level 2")]
        public static void CapturePetLevelTwo()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "13-pet-level2-390x844.png",
                controller =>
                    controller.ShowPetLevelTwoPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/P0 Step B/18 Dungeon Clear")]
        public static void CaptureDungeonClear()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "18-equipment-dungeon-clear-390x844.png",
                controller =>
                    controller
                        .ShowEquipmentDungeonResultPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/P0 Step B/34 Mine Confirm")]
        public static void CaptureMineConfirm()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "34-gold-mine-entry-confirm-390x844.png",
                controller =>
                    controller.ShowGoldMineEntryPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/P0 Step B/36 Mine Partial")]
        public static void CaptureMinePartial()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "36-gold-mine-partial-390x844.png",
                controller =>
                    controller
                        .ShowGoldMinePartialResultPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/P0 Step B/37 Mine Clear")]
        public static void CaptureMineClear()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "37-gold-mine-clear-390x844.png",
                controller =>
                    controller.ShowGoldMineClearPreviewForCapture());
        }
    }
}
