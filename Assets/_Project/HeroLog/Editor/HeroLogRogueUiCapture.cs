using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogRogueUiCapture
    {
        private const string CaptureFolder = "Unity_v022";

        [MenuItem("HERO LOG/Capture/Rogue v002/1 Recruitment")]
        public static void CaptureRecruitment()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "rogue-recruitment-390x844.png",
                controller =>
                    controller
                        .ShowRogueRecruitmentPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Rogue v002/2 Growth")]
        public static void CaptureGrowth()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "rogue-growth-390x844.png",
                controller =>
                    controller.ShowRogueGrowthPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Rogue v002/3 Skills")]
        public static void CaptureSkills()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "rogue-skill-390x844.png",
                controller =>
                    controller.ShowRogueSkillPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Rogue v002/4 Equipment")]
        public static void CaptureEquipment()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "rogue-equipment-390x844.png",
                controller =>
                    controller.ShowRogueEquipmentPreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Rogue v002/5 Battle")]
        public static void CaptureBattle()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "rogue-battle-390x844.png",
                controller =>
                    controller.ShowRogueBattlePreviewForCapture());
        }
    }
}
