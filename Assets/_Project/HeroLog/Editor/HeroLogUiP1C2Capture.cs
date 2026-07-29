using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogUiP1C2Capture
    {
        private const string FolderName = "Unity_v028_P1_C2";

        [MenuItem("HERO LOG/Capture/UI P1 C2/Capture All")]
        public static void CaptureAll()
        {
            Capture(
                "01-main-combat-390x844.png",
                controller =>
                    controller.ShowMainShellPreviewForCapture());
            Capture(
                "03-stage10-boss-390x844.png",
                controller =>
                    controller.ShowStage10BossPreviewForCapture());
            Capture(
                "07-skill-dock-states-390x844.png",
                controller =>
                    controller.ShowSkillVisualStatesPreviewForCapture());
            Capture(
                "17-equipment-dungeon-battle-390x844.png",
                controller =>
                    controller
                        .ShowEquipmentDungeonBattlePreviewForCapture());
            Capture(
                "35-gold-mine-battle-390x844.png",
                controller =>
                    controller.ShowGoldMineBattlePreviewForCapture());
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
