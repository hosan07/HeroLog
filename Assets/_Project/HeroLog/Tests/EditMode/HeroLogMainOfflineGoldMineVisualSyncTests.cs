using System;
using HeroLog.Acquisition;
using HeroLog.Combat;
using HeroLog.Party;
using HeroLog.UI;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class HeroLogMainOfflineGoldMineVisualSyncTests
    {
        [Test]
        public void MainStage41_UsesWindDesertHierarchy()
        {
            MainCombatPresentation view =
                HeroLogMainOfflineGoldMineVisualSync.GetMainCombat(
                    41,
                    1,
                    5,
                    28);

            Assert.That(view.Chapter, Is.EqualTo("5장 · 바람 사막"));
            Assert.That(
                view.Stage,
                Is.EqualTo("스테이지 5-1 · 웨이브 1 / 5"));
            Assert.That(
                view.BattleState,
                Is.EqualTo("자동 전투 · 누적 처치 28"));
        }

        [Test]
        public void OfflineReward_SeparatesPartyAndOtherOwnedDrops()
        {
            OfflineEquipmentReward reward =
                new OfflineEquipmentReward(
                    TimeSpan.FromHours(4.3d),
                    TimeSpan.FromHours(4.3d),
                    516,
                    3612,
                    7740,
                    new[]
                    {
                        Acquisition(AdventurerClass.Archer, false, 0),
                        Acquisition(AdventurerClass.Mage, true, 25),
                        Acquisition(AdventurerClass.Warrior, false, 0)
                    });

            OfflineRewardPresentation view =
                HeroLogMainOfflineGoldMineVisualSync.GetOfflineReward(
                    reward,
                    new[]
                    {
                        AdventurerClass.Archer,
                        AdventurerClass.Warrior
                    });

            Assert.That(view.Duration, Is.EqualTo("4시간 18분"));
            Assert.That(view.Gold, Is.EqualTo("골드 3,612"));
            Assert.That(view.Equipment, Is.EqualTo("장비 2개"));
            Assert.That(
                view.Dismantle,
                Is.EqualTo("자동 분해 1개\n강화 가루 +25"));
            Assert.That(
                view.SmartDrop,
                Does.Contain("출전 직업 장비 2개"));
            Assert.That(
                view.SmartDrop,
                Does.Contain("다른 보유 직업 장비 1개"));
        }

        [Test]
        public void GoldMineTier3_UsesRuntimeCheckpointValues()
        {
            GoldMineBattleConfig config =
                GoldMineBattleConfig.Load();

            GoldMineSelectionPresentation view =
                HeroLogMainOfflineGoldMineVisualSync
                    .GetGoldMineSelection(config, 3, 2);

            Assert.That(view.Tier, Is.EqualTo(3));
            Assert.That(view.RemainingEntries, Is.EqualTo(2));
            Assert.That(view.TotalGold, Is.EqualTo(12000));
            Assert.That(view.Checkpoints[0], Does.Contain("3,000G"));
            Assert.That(view.Checkpoints[1], Does.Contain("6,600G"));
            Assert.That(view.Checkpoints[2], Does.Contain("12,000G"));
        }

        [Test]
        public void GoldMineBattle_FormatsSnapshotWithoutStaleValues()
        {
            GoldMineBattleConfig config =
                GoldMineBattleConfig.Load();
            EquipmentDungeonWaveConfig actor =
                config.GetWave(2);

            GoldMineBattlePresentation view =
                HeroLogMainOfflineGoldMineVisualSync
                    .GetGoldMineBattle(
                        3,
                        2,
                        6600,
                        52f,
                        actor,
                        1,
                        163,
                        163);

            Assert.That(
                view.Header,
                Is.EqualTo(
                    "채굴 구역 3 / 3  ·  확보한 골드 6,600"));
            Assert.That(view.Timer, Is.EqualTo("남은 시간 00:52"));
            Assert.That(view.Actor, Does.Contain(actor.monsterName));
            Assert.That(
                view.Checkpoint,
                Is.EqualTo(
                    "채굴 구역 2/3 완료 · 확보한 골드 6,600"));
        }

        [TestCase(113f, 105f, 8f, true)]
        [TestCase(112.9f, 105f, 8f, false)]
        [TestCase(88f, 76f, 12f, true)]
        [TestCase(87.9f, 76f, 12f, false)]
        public void RequiredVerticalGaps_AreInclusive(
            float upperBottom,
            float lowerTop,
            float required,
            bool expected)
        {
            Assert.That(
                HeroLogMainOfflineGoldMineVisualSync.HasVerticalGap(
                    upperBottom,
                    lowerTop,
                    required),
                Is.EqualTo(expected));
        }

        [Test]
        public void ApprovedTouchAndFieldDimensionsMeetMinimums()
        {
            Assert.That(
                HeroLogMainOfflineGoldMineVisualSync
                    .SkillEquipActionHeight,
                Is.GreaterThanOrEqualTo(44f));
            Assert.That(
                HeroLogMainOfflineGoldMineVisualSync
                    .SkillComparePanelHeight,
                Is.GreaterThanOrEqualTo(92f));
            Assert.That(
                HeroLogMainOfflineGoldMineVisualSync
                    .OfflineActionHeight,
                Is.GreaterThanOrEqualTo(44f));
            Assert.That(
                HeroLogMainOfflineGoldMineVisualSync
                    .GoldMineBattleFieldMinimumHeight,
                Is.GreaterThanOrEqualTo(300f));
        }

        private static EquipmentAcquisitionResult Acquisition(
            AdventurerClass adventurerClass,
            bool dismantled,
            int dust)
        {
            EquipmentItemSnapshot item =
                new EquipmentItemSnapshot(
                    $"test:{adventurerClass}",
                    "테스트 장비",
                    adventurerClass,
                    EquipmentSlot.Weapon,
                    EquipmentRarity.Rare,
                    1,
                    1,
                    0f,
                    10,
                    "5-1",
                    1f,
                    1,
                    100,
                    0.5f,
                    0.1f,
                    0,
                    15,
                    0,
                    0.5f,
                    100,
                    1,
                    300,
                    5,
                    false,
                    false);
            return new EquipmentAcquisitionResult(
                EquipmentAcquisitionSource.OfflineReward,
                dismantled
                    ? EquipmentAcquisitionStatus.AutoDismantled
                    : EquipmentAcquisitionStatus.AddedToInventory,
                item,
                dust);
        }
    }
}
