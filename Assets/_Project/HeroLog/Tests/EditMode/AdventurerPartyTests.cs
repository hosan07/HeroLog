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

        [Test]
        public void EquipmentModel_ContainsNineSlotsAndSixRarities()
        {
            Assert.That(AdventurerEquipment.Slots.Count, Is.EqualTo(9));
            Assert.That(
                System.Enum.GetValues(typeof(EquipmentRarity)).Length,
                Is.EqualTo(6));
        }

        [Test]
        public void NewParty_ArcherOwnsStarterEquipment()
        {
            AdventurerParty party = new AdventurerParty();

            EquipmentItemSnapshot[] items =
                party.GetOwnedEquipment(AdventurerClass.Archer);

            Assert.That(items.Length, Is.EqualTo(5));
            Assert.That(
                items[0].RequiredClass,
                Is.EqualTo(AdventurerClass.Archer));
            Assert.That(items[0].IsEquipped, Is.False);
        }

        [Test]
        public void EquipArcherBow_UpdatesIndividualAndPartyStats()
        {
            AdventurerParty party = new AdventurerParty();

            EquipmentEquipResult result = party.TryEquip(
                AdventurerClass.Archer,
                "archer_sprout_bow");
            AdventurerSnapshot archer =
                party.GetSnapshot(AdventurerClass.Archer);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(archer.AttackDamage, Is.EqualTo(13));
            Assert.That(archer.CombatPower, Is.EqualTo(1300));
            Assert.That(archer.EquipmentAttackDamage, Is.EqualTo(2));
            Assert.That(archer.EquippedItemCount, Is.EqualTo(1));
            Assert.That(party.TotalAttackDamage, Is.EqualTo(13));
            Assert.That(party.TotalCombatPower, Is.EqualTo(1300));
        }

        [Test]
        public void EquipLockedWarriorItem_IsBlocked()
        {
            AdventurerParty party = new AdventurerParty();

            EquipmentEquipResult result = party.TryEquip(
                AdventurerClass.Warrior,
                "warrior_iron_sword");

            Assert.That(
                result.Status,
                Is.EqualTo(EquipmentEquipStatus.LockedAdventurer));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Warrior)
                    .EquippedItemCount,
                Is.Zero);
        }

        [Test]
        public void EquipItemFromAnotherClass_IsIncompatible()
        {
            AdventurerParty party = new AdventurerParty();

            EquipmentEquipResult result = party.TryEquip(
                AdventurerClass.Archer,
                "warrior_iron_sword");

            Assert.That(
                result.Status,
                Is.EqualTo(EquipmentEquipStatus.IncompatibleClass));
            Assert.That(party.TotalCombatPower, Is.EqualTo(1100));
        }

        [Test]
        public void ReplaceWeapon_ReturnsPreviousItemAndUsesNewBonuses()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryEquip(
                AdventurerClass.Archer,
                "archer_sprout_bow");

            EquipmentEquipResult result = party.TryEquip(
                AdventurerClass.Archer,
                "archer_dawn_bow");
            EquipmentItemSnapshot? equipped = party.GetEquippedItem(
                AdventurerClass.Archer,
                EquipmentSlot.Weapon);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(
                result.ReplacedItemId,
                Is.EqualTo("archer_sprout_bow"));
            Assert.That(equipped.HasValue, Is.True);
            Assert.That(
                equipped.Value.Id,
                Is.EqualTo("archer_dawn_bow"));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Archer).AttackDamage,
                Is.EqualTo(16));
        }

        [Test]
        public void WarriorEquipment_RemainsIndependentFromArcher()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryPurchase(AdventurerClass.Warrior, 120);
            party.TryEquip(
                AdventurerClass.Archer,
                "archer_sprout_bow");

            party.TryEquip(
                AdventurerClass.Warrior,
                "warrior_apprentice_shield");

            AdventurerSnapshot archer =
                party.GetSnapshot(AdventurerClass.Archer);
            AdventurerSnapshot warrior =
                party.GetSnapshot(AdventurerClass.Warrior);
            Assert.That(archer.EquippedItemCount, Is.EqualTo(1));
            Assert.That(archer.MaxHealth, Is.EqualTo(90));
            Assert.That(warrior.EquippedItemCount, Is.EqualTo(1));
            Assert.That(warrior.MaxHealth, Is.EqualTo(185));
            Assert.That(party.TotalCombatPower, Is.EqualTo(2975));
        }

        [Test]
        public void MultipleEquipmentBonuses_AreAggregated()
        {
            AdventurerParty party = new AdventurerParty();

            party.TryEquip(
                AdventurerClass.Archer,
                "archer_dawn_bow");
            party.TryEquip(
                AdventurerClass.Archer,
                "archer_traveler_hat");
            party.TryEquip(
                AdventurerClass.Archer,
                "archer_forest_ring");
            AdventurerSnapshot archer =
                party.GetSnapshot(AdventurerClass.Archer);

            Assert.That(archer.AttackDamage, Is.EqualTo(16));
            Assert.That(archer.MaxHealth, Is.EqualTo(110));
            Assert.That(
                archer.CriticalChance,
                Is.EqualTo(0.10f).Within(0.0001f));
            Assert.That(archer.EquipmentCombatPower, Is.EqualTo(1000));
            Assert.That(archer.CombatPower, Is.EqualTo(2100));
            Assert.That(archer.EquippedItemCount, Is.EqualTo(3));
        }

        [Test]
        public void DismantleReward_UsesRarityTable()
        {
            Assert.That(
                AdventurerEquipment.GetDismantleReward(
                    EquipmentRarity.Common),
                Is.EqualTo(5));
            Assert.That(
                AdventurerEquipment.GetDismantleReward(
                    EquipmentRarity.Uncommon),
                Is.EqualTo(12));
            Assert.That(
                AdventurerEquipment.GetDismantleReward(
                    EquipmentRarity.Rare),
                Is.EqualTo(30));
            Assert.That(
                AdventurerEquipment.GetDismantleReward(
                    EquipmentRarity.Epic),
                Is.EqualTo(75));
            Assert.That(
                AdventurerEquipment.GetDismantleReward(
                    EquipmentRarity.Legendary),
                Is.EqualTo(180));
            Assert.That(
                AdventurerEquipment.GetDismantleReward(
                    EquipmentRarity.Mythic),
                Is.EqualTo(450));
        }

        [Test]
        public void DismantleUnequippedItem_RemovesItemAndGrantsDust()
        {
            AdventurerParty party = new AdventurerParty();

            EquipmentDismantleResult result =
                party.TryDismantleEquipment(
                    AdventurerClass.Archer,
                    "archer_sprout_bow");

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.DismantledCount, Is.EqualTo(1));
            Assert.That(result.GainedForgeDust, Is.EqualTo(5));
            Assert.That(result.TotalForgeDust, Is.EqualTo(5));
            Assert.That(party.ForgeDust, Is.EqualTo(5));
            Assert.That(
                party.GetOwnedEquipment(AdventurerClass.Archer).Length,
                Is.EqualTo(4));
        }

        [Test]
        public void DismantleEquippedItem_IsProtected()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryEquip(
                AdventurerClass.Archer,
                "archer_sprout_bow");

            EquipmentDismantleResult result =
                party.TryDismantleEquipment(
                    AdventurerClass.Archer,
                    "archer_sprout_bow");

            Assert.That(
                result.Status,
                Is.EqualTo(
                    EquipmentDismantleStatus.EquippedItemProtected));
            Assert.That(result.GainedForgeDust, Is.Zero);
            Assert.That(party.ForgeDust, Is.Zero);
            Assert.That(
                party.GetOwnedEquipment(AdventurerClass.Archer).Length,
                Is.EqualTo(5));
            Assert.That(party.TotalCombatPower, Is.EqualTo(1300));
        }

        [Test]
        public void BulkDismantle_RemovesUnequippedCommonAndUncommon()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryEquip(
                AdventurerClass.Archer,
                "archer_sprout_bow");

            EquipmentDismantleResult result =
                party.TryDismantleLowRarityEquipment(
                    AdventurerClass.Archer);
            EquipmentItemSnapshot[] remaining =
                party.GetOwnedEquipment(AdventurerClass.Archer);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.DismantledCount, Is.EqualTo(3));
            Assert.That(result.GainedForgeDust, Is.EqualTo(29));
            Assert.That(remaining.Length, Is.EqualTo(2));
            Assert.That(
                party.GetEquippedItem(
                    AdventurerClass.Archer,
                    EquipmentSlot.Weapon).Value.Id,
                Is.EqualTo("archer_sprout_bow"));
            Assert.That(party.TotalCombatPower, Is.EqualTo(1300));
        }

        [Test]
        public void BulkDismantle_DoesNotChangeOtherClassInventory()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryPurchase(AdventurerClass.Warrior, 120);

            party.TryDismantleLowRarityEquipment(
                AdventurerClass.Archer);

            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Archer).Length,
                Is.EqualTo(1));
            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Warrior).Length,
                Is.EqualTo(4));
            Assert.That(party.ForgeDust, Is.EqualTo(34));
        }

        [Test]
        public void BulkDismantleLockedAdventurer_IsBlocked()
        {
            AdventurerParty party = new AdventurerParty();

            EquipmentDismantleResult result =
                party.TryDismantleLowRarityEquipment(
                    AdventurerClass.Warrior);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    EquipmentDismantleStatus.LockedAdventurer));
            Assert.That(result.DismantledCount, Is.Zero);
            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Warrior).Length,
                Is.EqualTo(4));
        }

        [Test]
        public void BulkDismantleWithNoEligibleItems_DoesNotMutate()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryDismantleLowRarityEquipment(
                AdventurerClass.Archer);
            int dustBefore = party.ForgeDust;

            EquipmentDismantleResult result =
                party.TryDismantleLowRarityEquipment(
                    AdventurerClass.Archer);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    EquipmentDismantleStatus.NoEligibleItems));
            Assert.That(result.DismantledCount, Is.Zero);
            Assert.That(result.TotalForgeDust, Is.EqualTo(dustBefore));
            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Archer).Length,
                Is.EqualTo(1));
        }
    }
}
