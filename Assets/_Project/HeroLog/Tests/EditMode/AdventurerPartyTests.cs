using HeroLog.Party;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class AdventurerPartyTests
    {
        [Test]
        public void NewParty_StartsWithArcherOnly()
        {
            AdventurerParty party = new AdventurerParty();

            Assert.That(party.UnlockedCount, Is.EqualTo(1));
            Assert.That(
                party.IsUnlocked(AdventurerClass.Archer),
                Is.True);
            Assert.That(
                party.IsUnlocked(AdventurerClass.Warrior),
                Is.False);
            Assert.That(party.TotalCombatPower, Is.EqualTo(1100));
            Assert.That(party.TotalAttackDamage, Is.EqualTo(11));
        }

        [Test]
        public void PurchaseWarrior_DeductsGoldAndDeploysImmediately()
        {
            AdventurerParty party = new AdventurerParty();

            AdventurerPurchaseResult result = party.TryPurchase(
                AdventurerClass.Warrior,
                150);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.SpentGold, Is.EqualTo(120));
            Assert.That(result.RemainingGold, Is.EqualTo(30));
            Assert.That(party.UnlockedCount, Is.EqualTo(2));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Warrior).IsDeployed,
                Is.True);
            Assert.That(party.TotalCombatPower, Is.EqualTo(2600));
            Assert.That(party.TotalAttackDamage, Is.EqualTo(20));
        }

        [Test]
        public void PurchaseWarrior_WithInsufficientGold_DoesNotMutateParty()
        {
            AdventurerParty party = new AdventurerParty();

            AdventurerPurchaseResult result = party.TryPurchase(
                AdventurerClass.Warrior,
                119);

            Assert.That(
                result.Status,
                Is.EqualTo(AdventurerPurchaseStatus.InsufficientGold));
            Assert.That(result.RemainingGold, Is.EqualTo(119));
            Assert.That(party.UnlockedCount, Is.EqualTo(1));
            Assert.That(party.TotalCombatPower, Is.EqualTo(1100));
        }

        [Test]
        public void PurchaseMage_BeforeWarrior_IsBlocked()
        {
            AdventurerParty party = new AdventurerParty();

            AdventurerPurchaseResult result = party.TryPurchase(
                AdventurerClass.Mage,
                1000);

            Assert.That(
                result.Status,
                Is.EqualTo(AdventurerPurchaseStatus.PreviousClassRequired));
            Assert.That(result.RemainingGold, Is.EqualTo(1000));
            Assert.That(party.UnlockedCount, Is.EqualTo(1));
        }

        [Test]
        public void PurchaseWarrior_Twice_DoesNotChargeAgain()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryPurchase(AdventurerClass.Warrior, 120);

            AdventurerPurchaseResult result = party.TryPurchase(
                AdventurerClass.Warrior,
                500);

            Assert.That(
                result.Status,
                Is.EqualTo(AdventurerPurchaseStatus.AlreadyOwned));
            Assert.That(result.SpentGold, Is.Zero);
            Assert.That(result.RemainingGold, Is.EqualTo(500));
            Assert.That(party.UnlockedCount, Is.EqualTo(2));
        }

        [Test]
        public void NewParty_ArcherHasIndependentGrowthStats()
        {
            AdventurerParty party = new AdventurerParty();

            AdventurerSnapshot archer =
                party.GetSnapshot(AdventurerClass.Archer);

            Assert.That(archer.Level, Is.EqualTo(1));
            Assert.That(archer.LevelUpCost, Is.EqualTo(40));
            Assert.That(archer.MaxHealth, Is.EqualTo(90));
            Assert.That(archer.CriticalChance, Is.EqualTo(0.08f));
        }

        [Test]
        public void LevelUpArcher_DeductsGoldAndUpdatesPartyStats()
        {
            AdventurerParty party = new AdventurerParty();

            AdventurerGrowthResult result = party.TryLevelUp(
                AdventurerClass.Archer,
                50);
            AdventurerSnapshot archer =
                party.GetSnapshot(AdventurerClass.Archer);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.SpentGold, Is.EqualTo(40));
            Assert.That(result.RemainingGold, Is.EqualTo(10));
            Assert.That(archer.Level, Is.EqualTo(2));
            Assert.That(archer.CombatPower, Is.EqualTo(1280));
            Assert.That(archer.AttackDamage, Is.EqualTo(13));
            Assert.That(archer.MaxHealth, Is.EqualTo(102));
            Assert.That(archer.LevelUpCost, Is.EqualTo(60));
            Assert.That(party.TotalCombatPower, Is.EqualTo(1280));
            Assert.That(party.TotalAttackDamage, Is.EqualTo(13));
        }

        [Test]
        public void LevelUpArcher_WithInsufficientGold_DoesNotMutate()
        {
            AdventurerParty party = new AdventurerParty();

            AdventurerGrowthResult result = party.TryLevelUp(
                AdventurerClass.Archer,
                39);

            Assert.That(
                result.Status,
                Is.EqualTo(AdventurerGrowthStatus.InsufficientGold));
            Assert.That(result.RemainingGold, Is.EqualTo(39));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Archer).Level,
                Is.EqualTo(1));
            Assert.That(party.TotalCombatPower, Is.EqualTo(1100));
        }

        [Test]
        public void LevelUpWarrior_WhileLocked_IsBlocked()
        {
            AdventurerParty party = new AdventurerParty();

            AdventurerGrowthResult result = party.TryLevelUp(
                AdventurerClass.Warrior,
                1000);

            Assert.That(
                result.Status,
                Is.EqualTo(AdventurerGrowthStatus.Locked));
            Assert.That(result.RemainingGold, Is.EqualTo(1000));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Warrior).Level,
                Is.EqualTo(1));
        }

        [Test]
        public void LevelUpArcher_DoesNotChangeWarriorLevel()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryPurchase(AdventurerClass.Warrior, 120);

            party.TryLevelUp(AdventurerClass.Archer, 40);

            Assert.That(
                party.GetSnapshot(AdventurerClass.Archer).Level,
                Is.EqualTo(2));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Warrior).Level,
                Is.EqualTo(1));
            Assert.That(party.TotalCombatPower, Is.EqualTo(2780));
            Assert.That(party.TotalAttackDamage, Is.EqualTo(22));
        }
    }
}
