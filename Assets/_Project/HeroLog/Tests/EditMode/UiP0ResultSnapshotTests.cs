using HeroLog.UI;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class UiP0ResultSnapshotTests
    {
        [Test]
        public void PetSnapshot_UsesOneSaveRevisionForAllValues()
        {
            PetViewSnapshot snapshot = new PetViewSnapshot(
                "pet_ember_fox",
                "불꽃 여우",
                2,
                8,
                62,
                0.0082f,
                102,
                42102,
                15,
                140,
                75,
                51847,
                true,
                42);

            Assert.That(snapshot.Level, Is.EqualTo(2));
            Assert.That(snapshot.PartyPower, Is.EqualTo(42102));
            Assert.That(snapshot.NextEssenceCost, Is.EqualTo(15));
            Assert.That(snapshot.SaveRevision, Is.EqualTo(42));
        }

        [Test]
        public void DungeonSnapshot_ContainsSingleGrantedInstance()
        {
            DungeonResultSnapshot snapshot =
                new DungeonResultSnapshot(
                    "clear",
                    3,
                    7.5f,
                    "신발",
                    "run-1:eq_boots_cloud",
                    "eq_boots_cloud",
                    "구름 워커",
                    "레어",
                    "boots",
                    new[] { "전사 100/100" },
                    true,
                    "run-1",
                    43);

            Assert.That(snapshot.HasReward, Is.True);
            Assert.That(
                snapshot.RewardEquipmentInstanceId,
                Is.EqualTo("run-1:eq_boots_cloud"));
            Assert.That(snapshot.BossDead, Is.True);
        }

        [TestCase("timeout", 3, 2, 6600, false)]
        [TestCase("clear", 3, 3, 12000, true)]
        public void GoldMineSnapshot_MatchesResultFrame(
            string resultCode,
            int currentWave,
            int completedWave,
            int securedGold,
            bool bossDead)
        {
            GoldMineResultSnapshot snapshot =
                new GoldMineResultSnapshot(
                    resultCode,
                    currentWave,
                    completedWave,
                    securedGold,
                    0f,
                    System.Array.Empty<string>(),
                    bossDead,
                    "mine-result",
                    44);

            Assert.That(snapshot.CurrentWave, Is.EqualTo(3));
            Assert.That(
                snapshot.CompletedWave,
                Is.EqualTo(completedWave));
            Assert.That(snapshot.SecuredGold, Is.EqualTo(securedGold));
            Assert.That(snapshot.BossDead, Is.EqualTo(bossDead));
        }

        [Test]
        public void ConfirmationCancel_DoesNotCommit()
        {
            TransactionalConfirmationState state =
                new TransactionalConfirmationState();
            int commits = 0;

            state.Open("mine:1");
            state.Cancel();
            bool confirmed = state.TryConfirm(
                _ =>
                {
                    commits++;
                    return true;
                });

            Assert.That(confirmed, Is.False);
            Assert.That(commits, Is.Zero);
            Assert.That(state.ConfirmedCount, Is.Zero);
        }

        [Test]
        public void ConfirmationDoubleTap_CommitsOnlyOnce()
        {
            TransactionalConfirmationState state =
                new TransactionalConfirmationState();
            int commits = 0;
            state.Open("mine:2");

            bool first = state.TryConfirm(
                _ =>
                {
                    commits++;
                    return true;
                });
            bool second = state.TryConfirm(
                _ =>
                {
                    commits++;
                    return true;
                });

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(commits, Is.EqualTo(1));
            Assert.That(state.ConfirmedCount, Is.EqualTo(1));
        }

        [Test]
        public void ResultVfx_PlaysOnlyForFirstCommittedTransaction()
        {
            ResultVfxGate gate = new ResultVfxGate();

            Assert.That(
                gate.TryPlay("tx-1", true, false, false),
                Is.True);
            Assert.That(
                gate.TryPlay("tx-1", true, false, false),
                Is.False);
            Assert.That(
                gate.TryPlay("tx-2", false, false, false),
                Is.False);
            Assert.That(
                gate.TryPlay("tx-3", true, true, false),
                Is.False);
            Assert.That(
                gate.TryPlay("tx-4", true, false, true),
                Is.False);
            Assert.That(gate.PlayCount, Is.EqualTo(1));
        }
    }
}
