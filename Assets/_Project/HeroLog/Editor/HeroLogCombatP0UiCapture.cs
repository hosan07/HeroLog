using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogCombatP0UiCapture
    {
        private const string CaptureFolder =
            "Unity_v025_P0_StepA";

        [MenuItem("HERO LOG/Capture/P0 Step A/02 Party Defeat")]
        public static void CapturePartyDefeat()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "02-party-defeat-safe-return-390x844.png",
                controller =>
                    controller.ShowPartyDefeatPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/P0 Step A/03 Stage 10 Boss")]
        public static void CaptureStage10Boss()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "03-stage10-boss-390x844.png",
                controller =>
                    controller.ShowStage10BossPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/P0 Step A/04 Boss Timeout")]
        public static void CaptureBossTimeout()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "04-boss-timeout-390x844.png",
                controller =>
                    controller.ShowBossTimeoutPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/P0 Step A/05 Boss Victory")]
        public static void CaptureBossVictory()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "05-boss-victory-390x844.png",
                controller =>
                    controller.ShowBossVictoryPreviewForCapture());
        }
    }
}
