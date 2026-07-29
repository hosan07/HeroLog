using HeroLog.Prototype;
using UnityEditor;

namespace HeroLog.EditorTools
{
    public static class HeroLogEquipmentDungeonArtUiCapture
    {
        private const string CaptureFolder = "Unity_v016";

        [MenuItem("HERO LOG/Capture/Dungeon Art v006/1 Selection")]
        public static void CaptureSelection()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "equipment-dungeon-selection-390x844.png",
                controller =>
                {
                    controller.ShowDungeonPreviewForCapture();
                    return "dungeon=selection,slot=boots";
                });
        }

        [MenuItem("HERO LOG/Capture/Dungeon Art v006/2 Battle")]
        public static void CaptureBattle()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "equipment-dungeon-battle-390x844.png",
                controller =>
                    controller
                        .ShowEquipmentDungeonBattlePreviewForCapture());
        }

        [MenuItem("HERO LOG/Capture/Dungeon Art v006/3 Clear")]
        public static void CaptureClear()
        {
            HeroLogSkillUiCapture.CaptureControllerPreview(
                CaptureFolder,
                "equipment-dungeon-clear-390x844.png",
                controller =>
                    controller
                        .ShowEquipmentDungeonResultPreviewForCapture());
        }
    }
}
