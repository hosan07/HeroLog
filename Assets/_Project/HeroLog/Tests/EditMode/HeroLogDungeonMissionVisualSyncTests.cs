using HeroLog.Party;
using HeroLog.UI;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests
{
    public sealed class HeroLogDungeonMissionVisualSyncTests
    {
        [TestCase(AdventurerClass.Archer)]
        [TestCase(AdventurerClass.Warrior)]
        [TestCase(AdventurerClass.Mage)]
        [TestCase(AdventurerClass.Rogue)]
        public void ForgeIdentity_UsesItemRequiredClass(
            AdventurerClass requiredClass)
        {
            ForgeEquipmentIdentity identity =
                new ForgeEquipmentIdentity(
                    requiredClass,
                    $"item.{requiredClass}",
                    EquipmentSlot.Weapon);

            Assert.That(
                identity.Matches(
                    requiredClass,
                    $"item.{requiredClass}",
                    EquipmentSlot.Weapon),
                Is.True);
            Assert.That(
                identity.Matches(
                    requiredClass == AdventurerClass.Archer
                        ? AdventurerClass.Rogue
                        : AdventurerClass.Archer,
                    $"item.{requiredClass}",
                    EquipmentSlot.Weapon),
                Is.False);
        }

        [TestCase(false, false, false, MissionCardVisualState.Locked)]
        [TestCase(true, false, false, MissionCardVisualState.InProgress)]
        [TestCase(true, true, false, MissionCardVisualState.Claimable)]
        [TestCase(true, true, true, MissionCardVisualState.Claimed)]
        public void MissionState_IsDeterministic(
            bool unlocked,
            bool completed,
            bool claimed,
            MissionCardVisualState expected)
        {
            Assert.That(
                HeroLogDungeonMissionVisualSync.GetMissionState(
                    unlocked,
                    completed,
                    claimed),
                Is.EqualTo(expected));
        }

        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(2, 2)]
        [TestCase(3, 3)]
        [TestCase(4, 3)]
        public void AchievementMedalTier_ClampsToThree(
            int tier,
            int expected)
        {
            Assert.That(
                HeroLogDungeonMissionVisualSync
                    .GetAchievementMedalTier(tier),
                Is.EqualTo(expected));
        }

        [TestCase(0, 10, 0f)]
        [TestCase(5, 10, 0.5f)]
        [TestCase(10, 10, 1f)]
        [TestCase(25, 10, 1f)]
        [TestCase(1, 0, 0f)]
        public void ProgressFill_IsClamped(
            long progress,
            long target,
            float expected)
        {
            Assert.That(
                HeroLogDungeonMissionVisualSync.GetProgressFill(
                    progress,
                    target),
                Is.EqualTo(expected).Within(0.001f));
        }

        [Test]
        public void DungeonKoreanCopy_HasNoRarePlus()
        {
            string title =
                HeroLogDungeonMissionVisualSync
                    .GetDungeonSelectionTitle("신발");
            string rule =
                HeroLogDungeonMissionVisualSync
                    .GetDungeonSelectionRule("신발");
            string reward =
                HeroLogDungeonMissionVisualSync
                    .GetDungeonBattleReward("신발");

            Assert.That(title, Is.EqualTo("신발 슬롯 선택됨"));
            Assert.That(
                rule,
                Is.EqualTo("신발 · 레어 이상 · 스마트 드롭 적용"));
            Assert.That(
                reward,
                Is.EqualTo("신발 · 레어 이상 장비 1개 확정"));
            Assert.That(title + rule + reward, Does.Not.Contain("RARE"));
        }

        [Test]
        public void DisabledButton_UsesSharedNeutralTokens()
        {
            Assert.That(
                HeroLogDungeonMissionVisualSync
                    .DisabledButtonBackground,
                Is.EqualTo(new Color32(216, 217, 209, 255)));
            Assert.That(
                HeroLogDungeonMissionVisualSync.DisabledButtonText,
                Is.EqualTo(new Color32(102, 114, 135, 255)));
        }
    }
}
