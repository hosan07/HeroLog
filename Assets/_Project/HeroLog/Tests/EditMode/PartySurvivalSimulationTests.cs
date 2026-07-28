using System.Linq;
using HeroLog.Combat;
using HeroLog.Party;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class PartySurvivalSimulationTests
    {
        [Test]
        public void NewBattle_StartsDeployedAdventurersAtFullHealth()
        {
            AdventurerParty party = new AdventurerParty();
            PartySurvivalSimulation survival = CreateSurvival(party);

            AdventurerBattleSnapshot archer =
                survival.GetSnapshot(AdventurerClass.Archer);

            Assert.That(archer.CurrentHealth, Is.EqualTo(90));
            Assert.That(archer.MaxHealth, Is.EqualTo(90));
            Assert.That(archer.IsAlive, Is.True);
            Assert.That(survival.AliveCount, Is.EqualTo(1));
        }

        [Test]
        public void Advance_WhenMonsterIsOutOfRange_DoesNotDamageParty()
        {
            AdventurerParty party = new AdventurerParty();
            PartySurvivalSimulation survival = CreateSurvival(party);

            PartySurvivalStepResult result =
                survival.Advance(5f, 1, canMonsterAttack: false);

            Assert.That(result.AttackCount, Is.Zero);
            Assert.That(
                survival.GetSnapshot(AdventurerClass.Archer).CurrentHealth,
                Is.EqualTo(90));
        }

        [Test]
        public void Advance_WhenWarriorIsDeployed_TargetsFrontLineFirst()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryPurchase(AdventurerClass.Warrior, 120);
            PartySurvivalSimulation survival = CreateSurvival(party);

            PartySurvivalStepResult result =
                survival.Advance(1f, 1, canMonsterAttack: true);

            Assert.That(result.AttackCount, Is.EqualTo(1));
            Assert.That(
                result.LastTargetClass,
                Is.EqualTo(AdventurerClass.Warrior));
            Assert.That(
                survival.GetSnapshot(AdventurerClass.Warrior).CurrentHealth,
                Is.EqualTo(140));
            Assert.That(
                survival.GetSnapshot(AdventurerClass.Archer).CurrentHealth,
                Is.EqualTo(90));
        }

        [Test]
        public void Advance_AfterFrontLineFalls_TargetsBackLine()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryPurchase(AdventurerClass.Warrior, 120);
            PartySurvivalSimulation survival = CreateSurvival(
                party,
                baseDamage: 150);

            PartySurvivalStepResult warriorDefeat =
                survival.Advance(1f, 1, canMonsterAttack: true);
            PartySurvivalStepResult archerHit =
                survival.Advance(1f, 1, canMonsterAttack: true);

            Assert.That(warriorDefeat.AdventurerDefeated, Is.True);
            Assert.That(
                warriorDefeat.LastDefeatedClass,
                Is.EqualTo(AdventurerClass.Warrior));
            Assert.That(
                archerHit.LastTargetClass,
                Is.EqualTo(AdventurerClass.Archer));
        }

        [Test]
        public void Advance_WhenLastAdventurerFalls_ReportsPartyDefeatOnce()
        {
            AdventurerParty party = new AdventurerParty();
            PartySurvivalSimulation survival = CreateSurvival(
                party,
                baseDamage: 100);

            PartySurvivalStepResult defeat =
                survival.Advance(1f, 1, canMonsterAttack: true);
            PartySurvivalStepResult repeated =
                survival.Advance(1f, 1, canMonsterAttack: true);

            Assert.That(defeat.PartyDefeated, Is.True);
            Assert.That(survival.IsPartyDefeated, Is.True);
            Assert.That(repeated.PartyDefeated, Is.False);
            Assert.That(repeated.AttackCount, Is.Zero);
        }

        [Test]
        public void RestoreFullHealth_RevivesPartyAndAllowsCombat()
        {
            AdventurerParty party = new AdventurerParty();
            PartySurvivalSimulation survival = CreateSurvival(
                party,
                baseDamage: 100);
            survival.Advance(1f, 1, canMonsterAttack: true);

            survival.RestoreFullHealth();

            Assert.That(survival.IsPartyDefeated, Is.False);
            Assert.That(survival.AliveCount, Is.EqualTo(1));

            PartySurvivalStepResult nextAttack =
                survival.Advance(1f, 1, canMonsterAttack: true);

            Assert.That(survival.IsPartyDefeated, Is.True);
            Assert.That(nextAttack.PartyDefeated, Is.True);
            Assert.That(nextAttack.AttackCount, Is.EqualTo(1));
        }

        [TestCase(1, 1)]
        [TestCase(2, 1)]
        [TestCase(10, 9)]
        public void SafeReturnPolicy_ReturnsPreviousStageWithMinimumOne(
            int failedStage,
            int expectedReturnStage)
        {
            Assert.That(
                PartySafeReturnPolicy.GetReturnStage(failedStage),
                Is.EqualTo(expectedReturnStage));
        }

        [Test]
        public void SynchronizeParty_AddsPurchasedWarriorAtFullHealth()
        {
            AdventurerParty party = new AdventurerParty();
            PartySurvivalSimulation survival = CreateSurvival(party);
            party.TryPurchase(AdventurerClass.Warrior, 120);

            survival.SynchronizeParty(GetDeployedSnapshots(party));

            Assert.That(survival.AliveCount, Is.EqualTo(2));
            Assert.That(
                survival.GetSnapshot(AdventurerClass.Warrior).CurrentHealth,
                Is.EqualTo(150));
        }

        [Test]
        public void ConfigResource_LoadsVersionedBalanceValues()
        {
            PartySurvivalConfig config =
                PartySurvivalConfigData.Load();

            Assert.That(
                config.MonsterAttackIntervalSeconds,
                Is.EqualTo(1.15f).Within(0.001f));
            Assert.That(config.GetMonsterAttackDamage(1), Is.EqualTo(8));
            Assert.That(config.GetMonsterAttackDamage(5), Is.EqualTo(24));
            Assert.That(
                config.SafeReturnDelaySeconds,
                Is.EqualTo(1.5f).Within(0.001f));
        }

        [Test]
        public void AdvanceWithDamage_UsesBossDamageInsteadOfStageFormula()
        {
            AdventurerParty party = new AdventurerParty();
            PartySurvivalSimulation survival = CreateSurvival(party);

            PartySurvivalStepResult result =
                survival.AdvanceWithDamage(
                    1f,
                    attackDamage: 14,
                    canMonsterAttack: true);

            Assert.That(result.AttackCount, Is.EqualTo(1));
            Assert.That(result.LastDamage, Is.EqualTo(14));
            Assert.That(
                survival.GetSnapshot(AdventurerClass.Archer).CurrentHealth,
                Is.EqualTo(76));
        }

        private static PartySurvivalSimulation CreateSurvival(
            AdventurerParty party,
            int baseDamage = 10)
        {
            return new PartySurvivalSimulation(
                new PartySurvivalConfig(
                    monsterAttackIntervalSeconds: 1f,
                    baseMonsterAttackDamage: baseDamage,
                    monsterAttackDamagePerStage: 0,
                    safeReturnDelaySeconds: 1.5f),
                GetDeployedSnapshots(party));
        }

        private static AdventurerSnapshot[] GetDeployedSnapshots(
            AdventurerParty party)
        {
            return party.GetDeployedClasses()
                .Select(party.GetSnapshot)
                .ToArray();
        }
    }
}
