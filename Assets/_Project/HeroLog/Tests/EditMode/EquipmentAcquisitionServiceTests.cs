using System;
using System.Collections.Generic;
using HeroLog.Acquisition;
using HeroLog.Party;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class EquipmentAcquisitionServiceTests
    {
        [Test]
        public void SmartDrop_UsesActiveEightyAndOtherOwnedTwenty()
        {
            AdventurerClass[] active =
                { AdventurerClass.Archer };
            AdventurerClass[] owned =
            {
                AdventurerClass.Archer,
                AdventurerClass.Warrior
            };

            Assert.That(
                EquipmentAcquisitionService.SelectSmartDropClass(
                    active,
                    owned,
                    0.799f),
                Is.EqualTo(AdventurerClass.Archer));
            Assert.That(
                EquipmentAcquisitionService.SelectSmartDropClass(
                    active,
                    owned,
                    0.8f),
                Is.EqualTo(AdventurerClass.Warrior));
        }

        [Test]
        public void SmartDrop_WithNoOtherOwnedClass_UsesActiveOnly()
        {
            AdventurerClass selected =
                EquipmentAcquisitionService.SelectSmartDropClass(
                    new[] { AdventurerClass.Archer },
                    new[] { AdventurerClass.Archer },
                    0.999f);

            Assert.That(
                selected,
                Is.EqualTo(AdventurerClass.Archer));
        }

        [Test]
        public void NormalDrop_ExcludesLockedClasses()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentAcquisitionService service = CreateService(
                party,
                new FixedEquipmentRandom(
                    new[] { 0f, 0f },
                    new[] { 0 }));
            service.AutoDismantleMaximum = null;

            EquipmentAcquisitionResult result =
                service.TryNormalMonsterDrop("2-4");

            Assert.That(result.HasItem, Is.True);
            Assert.That(
                result.Item.RequiredClass,
                Is.EqualTo(AdventurerClass.Archer));
        }

        [Test]
        public void Tutorial_GrantsTwoProtectedWeapons()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentAcquisitionService service = CreateService(
                party,
                new SeededEquipmentRandom(1));

            EquipmentAcquisitionResult[] results =
                service.GrantTutorialEquipment();
            EquipmentDismantleResult dismantle =
                party.TryDismantleEquipment(
                    AdventurerClass.Archer,
                    "eqp.archer.starter.weapon");

            Assert.That(results.Length, Is.EqualTo(2));
            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Archer).Length,
                Is.EqualTo(1));
            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Warrior).Length,
                Is.EqualTo(1));
            Assert.That(
                dismantle.Status,
                Is.EqualTo(
                    EquipmentDismantleStatus.TutorialItemProtected));
        }

        [Test]
        public void HigherDungeonReward_ReleasesTutorialProtection()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentAcquisitionService service = CreateService(
                party,
                new FixedEquipmentRandom(
                    new[] { 0f },
                    new[] { 0 }));
            service.GrantTutorialEquipment();
            service.AutoDismantleMaximum = null;

            EquipmentAcquisitionResult reward =
                service.RunEquipmentDungeon(EquipmentSlot.Weapon);
            EquipmentDismantleResult dismantle =
                party.TryDismantleEquipment(
                    AdventurerClass.Archer,
                    "eqp.archer.starter.weapon");

            Assert.That(
                reward.Status,
                Is.EqualTo(
                    EquipmentAcquisitionStatus.UpgradedExisting));
            Assert.That(
                reward.Item.Rarity,
                Is.GreaterThanOrEqualTo(EquipmentRarity.Rare));
            Assert.That(dismantle.Succeeded, Is.True);
        }

        [Test]
        public void BossFirstClear_SaveRestore_PreventsDuplicateReward()
        {
            AdventurerParty firstParty = new AdventurerParty();
            EquipmentAcquisitionService firstService = CreateService(
                firstParty,
                new FixedEquipmentRandom(
                    Array.Empty<float>(),
                    new[] { 0, 0 }));
            firstService.AutoDismantleMaximum = null;

            EquipmentAcquisitionResult first =
                firstService.ClaimBossFirstClear("2-1");
            string json = firstService.CaptureJson();

            AdventurerParty restoredParty = new AdventurerParty();
            EquipmentAcquisitionService restoredService = CreateService(
                restoredParty,
                new SeededEquipmentRandom(2));
            restoredService.RestoreJson(json);
            EquipmentAcquisitionResult duplicate =
                restoredService.ClaimBossFirstClear("2-1");

            Assert.That(first.HasItem, Is.True);
            Assert.That(restoredService.FirstClearCount, Is.EqualTo(1));
            Assert.That(
                restoredService.HasClaimedBossFirstClear("2-1"),
                Is.True);
            Assert.That(
                restoredService.HasClaimedBossFirstClear("2-10"),
                Is.False);
            Assert.That(
                duplicate.Status,
                Is.EqualTo(
                    EquipmentAcquisitionStatus
                        .FirstClearAlreadyClaimed));
        }

        [Test]
        public void OfflineReward_CapsElapsedTimeAtTwelveHours()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentAcquisitionService service = CreateService(
                party,
                new SeededEquipmentRandom(3));

            OfflineEquipmentReward reward =
                service.CalculateOfflineReward(
                    "2-1",
                    TimeSpan.FromHours(20));

            Assert.That(
                reward.AppliedElapsed,
                Is.EqualTo(TimeSpan.FromHours(12)));
            Assert.That(reward.ExpectedKills, Is.EqualTo(1440));
        }

        [Test]
        public void SameSeed_ProducesSameAcquisitionSequence()
        {
            EquipmentAcquisitionResult[] first =
                RunSequence(seed: 77, attempts: 30);
            EquipmentAcquisitionResult[] second =
                RunSequence(seed: 77, attempts: 30);

            Assert.That(second.Length, Is.EqualTo(first.Length));
            for (int index = 0; index < first.Length; index++)
            {
                Assert.That(
                    second[index].Status,
                    Is.EqualTo(first[index].Status));
                Assert.That(
                    second[index].Item.Id,
                    Is.EqualTo(first[index].Item.Id));
            }
        }

        [Test]
        public void AutoDismantle_IsAppliedBeforeInventoryAdd()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentAcquisitionService service = CreateService(
                party,
                new FixedEquipmentRandom(
                    new[] { 0f, 0f },
                    new[] { 0 }));
            service.AutoDismantleMaximum = EquipmentRarity.Common;

            EquipmentAcquisitionResult result =
                service.TryNormalMonsterDrop("2-1");

            Assert.That(
                result.Status,
                Is.EqualTo(
                    EquipmentAcquisitionStatus.AutoDismantled));
            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Archer).Length,
                Is.Zero);
            Assert.That(result.GainedForgeDust, Is.GreaterThan(0));
        }

        [Test]
        public void EquipmentDungeon_RestrictsRewardToSelectedSlot()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentAcquisitionService service = CreateService(
                party,
                new FixedEquipmentRandom(
                    new[] { 0f },
                    new[] { 0 }));
            service.AutoDismantleMaximum = null;

            EquipmentAcquisitionResult result =
                service.RunEquipmentDungeon(EquipmentSlot.Ring);

            Assert.That(result.HasItem, Is.True);
            Assert.That(result.Item.Slot, Is.EqualTo(EquipmentSlot.Ring));
            Assert.That(
                result.Item.Rarity,
                Is.GreaterThanOrEqualTo(EquipmentRarity.Rare));
        }

        private static EquipmentAcquisitionService CreateService(
            AdventurerParty party,
            IEquipmentRandom random)
        {
            return new EquipmentAcquisitionService(
                party,
                new EquipmentFlowConfig(),
                random);
        }

        private static EquipmentAcquisitionResult[] RunSequence(
            int seed,
            int attempts)
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentAcquisitionService service = CreateService(
                party,
                new SeededEquipmentRandom(seed));
            service.AutoDismantleMaximum = null;
            EquipmentAcquisitionResult[] results =
                new EquipmentAcquisitionResult[attempts];
            for (int index = 0; index < attempts; index++)
            {
                results[index] =
                    service.TryNormalMonsterDrop("2-3");
            }

            return results;
        }

        private sealed class FixedEquipmentRandom : IEquipmentRandom
        {
            private readonly Queue<float> floatValues;
            private readonly Queue<int> indexValues;

            public FixedEquipmentRandom(
                IEnumerable<float> floatValues,
                IEnumerable<int> indexValues)
            {
                this.floatValues = new Queue<float>(floatValues);
                this.indexValues = new Queue<int>(indexValues);
            }

            public float Next01()
            {
                return floatValues.Count == 0
                    ? 0f
                    : floatValues.Dequeue();
            }

            public int NextIndex(int exclusiveMaximum)
            {
                int value = indexValues.Count == 0
                    ? 0
                    : indexValues.Dequeue();
                return Math.Abs(value) % exclusiveMaximum;
            }
        }
    }
}
