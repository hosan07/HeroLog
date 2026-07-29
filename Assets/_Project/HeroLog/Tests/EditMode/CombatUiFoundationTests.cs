using HeroLog.UI;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class CombatUiFoundationTests
    {
        [Test]
        public void SafeAreaScaffold_UsesFixedTopAndBottomRegions()
        {
            UnityEngine.Rect rect =
                AppSafeAreaScaffold.ContentRect(390f, 844f);

            Assert.That(rect.x, Is.EqualTo(14f));
            Assert.That(rect.width, Is.EqualTo(362f));
            Assert.That(rect.y, Is.EqualTo(76f));
            Assert.That(rect.height, Is.EqualTo(702f));
            Assert.That(
                AppSafeAreaScaffold.CombatFieldBottom,
                Is.EqualTo(210f));
        }

        [Test]
        public void BottomSheetModal_MatchesHtmlV16Tokens()
        {
            Assert.That(BottomSheetModal.HorizontalInset, Is.EqualTo(12f));
            Assert.That(BottomSheetModal.Radius, Is.EqualTo(20f));
            Assert.That(BottomSheetModal.Dim.a, Is.EqualTo(179f / 255f));
        }

        [TestCase(
            CombatResultState.PartyDefeated,
            "파티가 전멸했어요",
            false)]
        [TestCase(
            CombatResultState.BossTimeout,
            "시간이 다 됐어요",
            true)]
        [TestCase(
            CombatResultState.BossVictory,
            "보스 격파!",
            true)]
        public void ResultSnapshot_HidesLiveHudAndUsesExpectedCta(
            CombatResultState state,
            string expectedTitle,
            bool hasCta)
        {
            CombatResultSnapshot snapshot =
                CombatResultOverlay.Snapshot(state);

            Assert.That(snapshot.Title, Is.EqualTo(expectedTitle));
            Assert.That(snapshot.HidesLiveHud, Is.True);
            Assert.That(snapshot.HasCallToAction, Is.EqualTo(hasCta));
        }

        [Test]
        public void DefeatFlow_TransitionsExactlyOncePerState()
        {
            CombatResultTransitionTracker tracker =
                new CombatResultTransitionTracker();

            Assert.That(
                tracker.TryTransition(
                    CombatResultState.PartyDefeated),
                Is.True);
            Assert.That(
                tracker.TryTransition(
                    CombatResultState.PartyDefeated),
                Is.False);
            Assert.That(
                tracker.TryTransition(
                    CombatResultState.SafeReturning),
                Is.True);
            Assert.That(
                tracker.TryTransition(
                    CombatResultState.SafeReturning),
                Is.False);
            Assert.That(
                tracker.TryTransition(
                    CombatResultState.PartyRecovered),
                Is.True);

            Assert.That(tracker.TransitionCount, Is.EqualTo(3));
        }

        [Test]
        public void BossHeader_UsesStage10CopyAndCountdown()
        {
            BattleStatusHeaderSnapshot snapshot =
                BattleStatusHeader.Stage10Boss(30);

            Assert.That(snapshot.Eyebrow, Is.EqualTo("스테이지 10 보스"));
            Assert.That(snapshot.Title, Is.EqualTo("숲지기 골렘"));
            Assert.That(snapshot.Timer, Is.EqualTo("남은 시간 00:30"));
            Assert.That(snapshot.Reward, Does.Contain("장비 1개 확정"));
        }
    }
}
