using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogGoldMineUiCapture
    {
        private const string CaptureFolder = "Unity_v023";

        [MenuItem("HERO LOG/Capture/Gold Mine v001/1 Selection")]
        public static void CaptureSelection()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "gold-mine-selection-390x844.png",
                controller =>
                    controller
                        .ShowGoldMineSelectionPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Gold Mine v001/2 Entry")]
        public static void CaptureEntry()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "gold-mine-entry-390x844.png",
                controller =>
                    controller.ShowGoldMineEntryPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Gold Mine v001/3 Battle")]
        public static void CaptureBattle()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "gold-mine-battle-390x844.png",
                controller =>
                    controller.ShowGoldMineBattlePreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Gold Mine v001/4 Partial")]
        public static void CapturePartial()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "gold-mine-partial-390x844.png",
                controller =>
                    controller
                        .ShowGoldMinePartialResultPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Gold Mine v001/5 Clear")]
        public static void CaptureClear()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "gold-mine-clear-390x844.png",
                controller =>
                    controller.ShowGoldMineClearPreviewForCapture());
        }
    }
}
