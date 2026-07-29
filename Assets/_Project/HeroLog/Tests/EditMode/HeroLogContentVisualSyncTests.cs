using HeroLog.UI;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class HeroLogContentVisualSyncTests
    {
        [Test]
        public void RestrictedSkillInfo_KeepsManageLabelAndSeparateReason()
        {
            Assert.That(
                HeroLogContentVisualSync.SkillManageLabel,
                Is.EqualTo("스킬 관리"));
            Assert.That(
                HeroLogContentVisualSync.SkillManageBlocked,
                Is.EqualTo(
                    "현재 전투가 끝난 후 스킬을 변경할 수 있습니다."));
        }

        [TestCase(
            SkillManagementSelectionState.Initial,
            false,
            false,
            false)]
        [TestCase(
            SkillManagementSelectionState.Equipped,
            false,
            false,
            false)]
        [TestCase(
            SkillManagementSelectionState.UnlockedAlternative,
            true,
            true,
            false)]
        [TestCase(
            SkillManagementSelectionState.Locked,
            false,
            false,
            true)]
        public void SkillManagement_OnlyAlternativeShowsComparison(
            SkillManagementSelectionState state,
            bool comparison,
            bool action,
            bool unlock)
        {
            SkillManagementVisibility visibility =
                HeroLogContentVisualSync.GetSkillVisibility(state);

            Assert.That(
                visibility.ShowComparison,
                Is.EqualTo(comparison));
            Assert.That(
                visibility.ShowEquipAction,
                Is.EqualTo(action));
            Assert.That(
                visibility.ShowUnlockCondition,
                Is.EqualTo(unlock));
        }

        [Test]
        public void PetPity_UsesKoreanGradeNames()
        {
            string text =
                HeroLogContentVisualSync.GetPetPityText(50, 190);

            Assert.That(
                text,
                Is.EqualTo(
                    "에픽 이상 확정까지 50회\n" +
                    "레전더리 이상 확정까지 190회"));
            Assert.That(text, Does.Not.Contain("Epic"));
            Assert.That(text, Does.Not.Contain("Legendary"));
        }

        [Test]
        public void PetEmptyAndLockedCopy_MatchesD1()
        {
            Assert.That(
                HeroLogContentVisualSync.PetLockedMessage,
                Is.EqualTo(
                    "스테이지 5를 클리어하면 펫 소환이 열립니다."));
            Assert.That(
                HeroLogContentVisualSync.PetEmptyTitle,
                Is.EqualTo("아직 함께하는 펫이 없어요"));
            Assert.That(
                HeroLogContentVisualSync.PetTutorialAction,
                Is.EqualTo("무료 10회 소환"));
        }

        [TestCase(false, false, "골드가 부족합니다.")]
        [TestCase(false, true, "골드가 부족합니다.")]
        [TestCase(true, false, "강화 가루가 부족합니다.")]
        [TestCase(true, true, "")]
        public void ForgeShortage_ReportsOnePrimaryCause(
            bool enoughGold,
            bool enoughDust,
            string expected)
        {
            Assert.That(
                HeroLogContentVisualSync.GetForgeShortageMessage(
                    enoughGold,
                    enoughDust),
                Is.EqualTo(expected));
        }

        [TestCase(0, 0.18f, 0.05f, 0f)]
        [TestCase(8, 0.18f, 0.05f, 8f / 17f)]
        [TestCase(17, 0.18f, 0.05f, 1f)]
        [TestCase(99, 0.18f, 0.05f, 1f)]
        public void PromotionPityFill_IsClamped(
            int failureCount,
            float baseChance,
            float pity,
            float expected)
        {
            Assert.That(
                HeroLogContentVisualSync.GetPromotionPityFill(
                    failureCount,
                    baseChance,
                    pity),
                Is.EqualTo(expected).Within(0.001f));
        }
    }
}
