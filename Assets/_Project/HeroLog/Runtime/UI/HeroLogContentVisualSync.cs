using UnityEngine;

namespace HeroLog.UI
{
    public enum SkillManagementSelectionState
    {
        Initial,
        Equipped,
        UnlockedAlternative,
        Locked
    }

    public readonly struct SkillManagementVisibility
    {
        public SkillManagementVisibility(
            bool showComparison,
            bool showEquipAction,
            bool showUnlockCondition)
        {
            ShowComparison = showComparison;
            ShowEquipAction = showEquipAction;
            ShowUnlockCondition = showUnlockCondition;
        }

        public bool ShowComparison { get; }
        public bool ShowEquipAction { get; }
        public bool ShowUnlockCondition { get; }
    }

    public static class HeroLogContentVisualSync
    {
        public const string SkillManageLabel = "스킬 관리";
        public const string SkillManageBlocked =
            "현재 전투가 끝난 후 스킬을 변경할 수 있습니다.";
        public const string PetLockedMessage =
            "스테이지 5를 클리어하면 펫 소환이 열립니다.";
        public const string PetEmptyTitle =
            "아직 함께하는 펫이 없어요";
        public const string PetEmptyDescription =
            "첫 무료 소환으로 숲의 동행을 만나 보세요.";
        public const string PetTutorialAction = "무료 10회 소환";
        public const string ForgeMaximumMessage =
            "최대 강화 단계입니다.";
        public const string ForgePromotionLockedMessage =
            "현재 등급의 최대 강화가 필요해요.";
        public const string ForgePromotionLevelPreserved =
            "승급 성공 시 강화 레벨이 유지됩니다.";
        public const string ForgeFailureIsSafe =
            "실패해도 장비와 강화 레벨은 유지됩니다.";

        public static string GetPetPityText(
            int epicRemaining,
            int legendaryRemaining)
        {
            return
                $"에픽 이상 확정까지 {Mathf.Max(0, epicRemaining)}회\n" +
                "레전더리 이상 확정까지 " +
                $"{Mathf.Max(0, legendaryRemaining)}회";
        }

        public static SkillManagementVisibility GetSkillVisibility(
            SkillManagementSelectionState state)
        {
            return state switch
            {
                SkillManagementSelectionState.UnlockedAlternative =>
                    new SkillManagementVisibility(true, true, false),
                SkillManagementSelectionState.Locked =>
                    new SkillManagementVisibility(false, false, true),
                _ => new SkillManagementVisibility(false, false, false)
            };
        }

        public static string GetForgeShortageMessage(
            bool enoughGold,
            bool enoughDust)
        {
            if (!enoughGold)
            {
                return "골드가 부족합니다.";
            }

            return !enoughDust
                ? "강화 가루가 부족합니다."
                : string.Empty;
        }

        public static float GetPromotionPityFill(
            int failureCount,
            float baseChance,
            float pityPerFailure)
        {
            if (baseChance >= 1f)
            {
                return 1f;
            }

            if (pityPerFailure <= 0f)
            {
                return 0f;
            }

            int failuresToGuarantee = Mathf.CeilToInt(
                (1f - baseChance) / pityPerFailure);
            if (failuresToGuarantee <= 0)
            {
                return 1f;
            }

            return Mathf.Clamp01(
                failureCount / (float)failuresToGuarantee);
        }
    }
}
