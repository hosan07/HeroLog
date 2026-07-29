using HeroLog.Party;
using HeroLog.Skills;
using HeroLog.UI;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class HeroLogCombatMotionVfxPolishTests
    {
        [TestCase(AdventurerClass.Mage, 116f)]
        [TestCase(AdventurerClass.Archer, 150f)]
        [TestCase(AdventurerClass.Rogue, 190f)]
        [TestCase(AdventurerClass.Warrior, 226f)]
        public void PartyLayout_UsesApprovedDesignX(
            AdventurerClass adventurerClass,
            float expected)
        {
            Assert.That(
                HeroLogCombatActorLayout.GetDesignX(adventurerClass),
                Is.EqualTo(expected));
        }

        [Test]
        public void PartyLayout_YMotionStaysWithinFourPixels()
        {
            foreach (AdventurerClass adventurerClass in
                     PartyHpGrid.FixedOrder)
            {
                for (int index = 0; index < 120; index++)
                {
                    float y = HeroLogCombatActorLayout.GetLocalY(
                        adventurerClass,
                        index / 60f);
                    Assert.That(
                        y,
                        Is.InRange(
                            HeroLogCombatActorLayout.BaselineY - 4f,
                            HeroLogCombatActorLayout.BaselineY + 4f));
                }
            }
        }

        [Test]
        public void GoldMineSnapshot_ExposesOneActorAndOneHealthBar()
        {
            GoldMineBattleActorSnapshot snapshot =
                GoldMineBattleActorSnapshot.Create(
                    "run-1",
                    wave: 3,
                    enemiesRemaining: 1);

            Assert.That(snapshot.ActiveActorCount, Is.EqualTo(1));
            Assert.That(snapshot.HealthBarCount, Is.EqualTo(1));
            Assert.That(snapshot.EnemiesRemaining, Is.EqualTo(1));
            StringAssert.Contains("wave:3", snapshot.ActiveActorId);
        }

        [Test]
        public void GoldMineSnapshot_HidesActorWhenWaveIsEmpty()
        {
            GoldMineBattleActorSnapshot snapshot =
                GoldMineBattleActorSnapshot.Create(
                    "run-1",
                    wave: 3,
                    enemiesRemaining: 0);

            Assert.That(snapshot.ActiveActorCount, Is.Zero);
            Assert.That(snapshot.HealthBarCount, Is.Zero);
        }

        [Test]
        public void SkillMotion_UsesApprovedDurations()
        {
            Assert.That(
                PartySkillDock.ReadyGlowDuration,
                Is.EqualTo(0.18f));
            Assert.That(
                PartySkillDock.StateCrossfadeDuration,
                Is.EqualTo(0.08f));
        }

        [Test]
        public void SkillCrossfade_ReachesFullAlphaOnce()
        {
            SkillStateCrossfadeTracker tracker =
                new SkillStateCrossfadeTracker();
            tracker.Reset(SkillSlotVisualState.Cooldown);

            Assert.That(
                tracker.Update(
                    SkillSlotVisualState.Ready,
                    0f),
                Is.True);
            Assert.That(tracker.Alpha, Is.Zero);
            tracker.Update(
                SkillSlotVisualState.Ready,
                PartySkillDock.StateCrossfadeDuration);
            Assert.That(tracker.Alpha, Is.EqualTo(1f));
            Assert.That(
                tracker.Update(
                    SkillSlotVisualState.Ready,
                    0.1f),
                Is.False);
        }

        [Test]
        public void PetReveal_UsesFiveByTwoStaggerWithoutReordering()
        {
            PetGachaRevealTimeline timeline =
                new PetGachaRevealTimeline();
            timeline.Begin(10);
            timeline.Advance(
                PetGachaRevealTimeline.CardRevealSeconds);

            Assert.That(
                timeline.GetCardProgress(0),
                Is.EqualTo(1f));
            Assert.That(
                timeline.GetCardProgress(1),
                Is.LessThan(1f));
            Assert.That(
                timeline.GetCardProgress(9),
                Is.Zero);
        }

        [Test]
        public void PetReveal_RareGlowPlaysForTwoHundredFortyMilliseconds()
        {
            PetGachaRevealTimeline timeline =
                new PetGachaRevealTimeline();
            timeline.Begin(1);
            timeline.Advance(
                PetGachaRevealTimeline.CardRevealSeconds + 0.01f);
            Assert.That(
                timeline.IsRareGlowActive(0, rareOrHigher: true),
                Is.True);
            timeline.Advance(
                PetGachaRevealTimeline.RareGlowSeconds);
            Assert.That(
                timeline.IsRareGlowActive(0, rareOrHigher: true),
                Is.False);
        }

        [Test]
        public void VisualEventDeduplicator_BlocksDuplicateAndResultState()
        {
            VisualEventDeduplicator gate =
                new VisualEventDeduplicator();
            Assert.That(gate.TryPlay("event-1", false), Is.True);
            Assert.That(gate.TryPlay("event-1", false), Is.False);
            Assert.That(gate.TryPlay("event-2", true), Is.False);
        }

        [TestCase(60)]
        [TestCase(120)]
        public void MageTimeline_LaunchesThenImpactsAtEveryRefreshRate(
            int refreshRate)
        {
            MageAttackVisualTimeline timeline =
                new MageAttackVisualTimeline();
            timeline.Begin();
            float delta = 1f / refreshRate;
            bool observedLaunch = false;
            for (int index = 0; index < refreshRate; index++)
            {
                timeline.Advance(delta);
                observedLaunch |= timeline.BoltLaunched;
                if (timeline.ImpactRaised)
                {
                    break;
                }
            }

            Assert.That(observedLaunch, Is.True);
            Assert.That(timeline.ImpactRaised, Is.True);
            Assert.That(timeline.ProjectileProgress, Is.EqualTo(1f));
        }
    }
}
