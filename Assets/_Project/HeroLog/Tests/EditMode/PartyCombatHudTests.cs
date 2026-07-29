using HeroLog.Party;
using HeroLog.Skills;
using HeroLog.UI;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests
{
    public sealed class PartyCombatHudTests
    {
        [Test]
        public void PartyHpGrid_UsesFixedFrontAndBackOrder()
        {
            CollectionAssert.AreEqual(
                new[]
                {
                    AdventurerClass.Warrior,
                    AdventurerClass.Rogue,
                    AdventurerClass.Archer,
                    AdventurerClass.Mage
                },
                PartyHpGrid.FixedOrder);
        }

        [TestCase(100, PartyHpVisualState.Healthy)]
        [TestCase(51, PartyHpVisualState.Healthy)]
        [TestCase(50, PartyHpVisualState.Warning)]
        [TestCase(26, PartyHpVisualState.Warning)]
        [TestCase(25, PartyHpVisualState.Critical)]
        [TestCase(1, PartyHpVisualState.Critical)]
        [TestCase(0, PartyHpVisualState.Incapacitated)]
        public void PartyHpGrid_MapsHealthThresholds(
            int currentHealth,
            PartyHpVisualState expected)
        {
            Assert.That(
                PartyHpGrid.GetState(
                    joined: true,
                    alive: currentHealth > 0,
                    currentHealth,
                    maximumHealth: 100),
                Is.EqualTo(expected));
        }

        [Test]
        public void PartyHpGrid_LockedAndIncapacitatedUseKoreanStatus()
        {
            Assert.That(
                PartyHpGrid.GetValueText(
                    PartyHpVisualState.Locked,
                    0,
                    100),
                Is.EqualTo("합류 전"));
            Assert.That(
                PartyHpGrid.GetValueText(
                    PartyHpVisualState.Incapacitated,
                    0,
                    100),
                Is.EqualTo("전투불능"));
        }

        [Test]
        public void PartyHpGrid_RecoveredSnapshotKeepsFixedOrder()
        {
            AdventurerClass[] before =
                (AdventurerClass[])PartyHpGrid.FixedOrder.Clone();
            PartyHpVisualState defeated = PartyHpGrid.GetState(
                true,
                false,
                0,
                100);
            PartyHpVisualState recovered = PartyHpGrid.GetState(
                true,
                true,
                100,
                100);

            CollectionAssert.AreEqual(
                before,
                PartyHpGrid.FixedOrder);
            Assert.That(
                defeated,
                Is.EqualTo(PartyHpVisualState.Incapacitated));
            Assert.That(
                recovered,
                Is.EqualTo(PartyHpVisualState.Healthy));
        }

        [Test]
        public void SkillCooldownFill_DecreasesMonotonically()
        {
            float first = PartySkillDock.GetCooldownFill(7f, 8f);
            float second = PartySkillDock.GetCooldownFill(2.4f, 8f);
            float third = PartySkillDock.GetCooldownFill(0f, 8f);

            Assert.That(first, Is.GreaterThan(second));
            Assert.That(second, Is.GreaterThan(third));
            Assert.That(third, Is.EqualTo(0f));
        }

        [Test]
        public void SkillReadyPulse_TriggersOnceAtZeroTransition()
        {
            SkillReadyPulseTracker tracker =
                new SkillReadyPulseTracker();
            tracker.Reset(SkillSlotVisualState.Cooldown);

            Assert.That(
                tracker.Update(
                    SkillSlotVisualState.Cooldown,
                    0.1f),
                Is.False);
            Assert.That(
                tracker.Update(
                    SkillSlotVisualState.Ready,
                    0.1f),
                Is.True);
            Assert.That(tracker.IsGlowing, Is.True);
            Assert.That(
                tracker.Update(
                    SkillSlotVisualState.Ready,
                    0.1f),
                Is.False);
            Assert.That(tracker.TriggerCount, Is.EqualTo(1));
            tracker.Update(
                SkillSlotVisualState.Ready,
                PartySkillDock.ReadyGlowDuration);
            Assert.That(tracker.IsGlowing, Is.False);
        }

        [Test]
        public void SkillDock_UsesSpecifiedGeometry()
        {
            Assert.That(PartySkillDock.Height, Is.EqualTo(118f));
            Assert.That(PartySkillDock.CardWidth, Is.EqualTo(82f));
            Assert.That(PartySkillDock.CardHeight, Is.EqualTo(78f));
            Assert.That(PartySkillDock.CardGap, Is.EqualTo(6f));
            Assert.That(PartySkillDock.IconSize, Is.EqualTo(39f));
        }

        [Test]
        public void HealthStateColors_MatchSharedTokens()
        {
            Assert.That(
                ColorUtility.ToHtmlStringRGB(
                    PartyHpGrid.GetFillColor(
                        PartyHpVisualState.Healthy)),
                Is.EqualTo("62C997"));
            Assert.That(
                ColorUtility.ToHtmlStringRGB(
                    PartyHpGrid.GetFillColor(
                        PartyHpVisualState.Warning)),
                Is.EqualTo("FFC748"));
            Assert.That(
                ColorUtility.ToHtmlStringRGB(
                    PartyHpGrid.GetFillColor(
                        PartyHpVisualState.Critical)),
                Is.EqualTo("FF7668"));
        }

        [TestCase(HeroLogNavigationTab.Growth, "↟", 18)]
        [TestCase(HeroLogNavigationTab.Equipment, "◇", 18)]
        [TestCase(HeroLogNavigationTab.Adventure, "⌁", 20)]
        [TestCase(HeroLogNavigationTab.Dungeon, "♜", 18)]
        [TestCase(HeroLogNavigationTab.Shop, "▣", 18)]
        public void NavigationIcons_MatchC2Mapping(
            HeroLogNavigationTab tab,
            string expected,
            int expectedSize)
        {
            Assert.That(
                BottomNavigationIconCatalog.GetIcon(tab),
                Is.EqualTo(expected));
            Assert.That(
                BottomNavigationIconCatalog.GetSize(tab),
                Is.EqualTo(expectedSize));
        }
    }
}
