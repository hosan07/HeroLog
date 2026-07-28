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
            Assert.That(
                party.GetSnapshot(AdventurerClass.Warrior)
                    .FormationPosition,
                Is.EqualTo(PartyFormationPosition.Front));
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
            Assert.That(
                archer.FormationPosition,
                Is.EqualTo(PartyFormationPosition.Back));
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
        public void NewParty_StartsWithoutPreFilledEquipment()
        {
            AdventurerParty party = new AdventurerParty();

            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Archer).Length,
                Is.Zero);
            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Warrior).Length,
                Is.Zero);
            Assert.That(party.GetEquipmentCatalog().Length, Is.EqualTo(18));
        }

        [Test]
        public void EquipArcherBow_UpdatesIndividualAndPartyStats()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);

            EquipmentEquipResult result = party.TryEquip(
                AdventurerClass.Archer,
                "eqp.archer.starter.weapon");
            AdventurerSnapshot archer =
                party.GetSnapshot(AdventurerClass.Archer);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(archer.AttackDamage, Is.EqualTo(231));
            Assert.That(archer.CombatPower, Is.EqualTo(3328));
            Assert.That(archer.EquipmentAttackDamage, Is.EqualTo(220));
            Assert.That(archer.EquippedItemCount, Is.EqualTo(1));
            Assert.That(party.TotalAttackDamage, Is.EqualTo(231));
            Assert.That(party.TotalCombatPower, Is.EqualTo(3328));
        }

        [Test]
        public void EquipLockedWarriorItem_IsBlocked()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);

            EquipmentEquipResult result = party.TryEquip(
                AdventurerClass.Warrior,
                "eqp.warrior.starter.weapon");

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
            GrantAllStarterEquipment(party);

            EquipmentEquipResult result = party.TryEquip(
                AdventurerClass.Archer,
                "eqp.warrior.starter.weapon");

            Assert.That(
                result.Status,
                Is.EqualTo(EquipmentEquipStatus.IncompatibleClass));
            Assert.That(party.TotalCombatPower, Is.EqualTo(1100));
        }

        [Test]
        public void EquipSameItemTwice_IsRejectedWithoutChangingBonuses()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);
            party.TryEquip(
                AdventurerClass.Archer,
                "eqp.archer.starter.weapon");

            EquipmentEquipResult result = party.TryEquip(
                AdventurerClass.Archer,
                "eqp.archer.starter.weapon");
            EquipmentItemSnapshot? equipped = party.GetEquippedItem(
                AdventurerClass.Archer,
                EquipmentSlot.Weapon);

            Assert.That(
                result.Status,
                Is.EqualTo(EquipmentEquipStatus.AlreadyEquipped));
            Assert.That(equipped.HasValue, Is.True);
            Assert.That(
                equipped.Value.Id,
                Is.EqualTo("eqp.archer.starter.weapon"));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Archer).AttackDamage,
                Is.EqualTo(231));
        }

        [Test]
        public void WarriorEquipment_RemainsIndependentFromArcher()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);
            party.TryPurchase(AdventurerClass.Warrior, 120);
            party.TryEquip(
                AdventurerClass.Archer,
                "eqp.archer.starter.weapon");

            party.TryEquip(
                AdventurerClass.Warrior,
                "eqp.warrior.starter.offhand");

            AdventurerSnapshot archer =
                party.GetSnapshot(AdventurerClass.Archer);
            AdventurerSnapshot warrior =
                party.GetSnapshot(AdventurerClass.Warrior);
            Assert.That(archer.EquippedItemCount, Is.EqualTo(1));
            Assert.That(archer.MaxHealth, Is.EqualTo(180));
            Assert.That(warrior.EquippedItemCount, Is.EqualTo(1));
            Assert.That(warrior.MaxHealth, Is.EqualTo(275));
            Assert.That(party.TotalCombatPower, Is.EqualTo(5553));
        }

        [Test]
        public void MultipleEquipmentBonuses_AreAggregated()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);

            party.TryEquip(
                AdventurerClass.Archer,
                "eqp.archer.starter.weapon");
            party.TryEquip(
                AdventurerClass.Archer,
                "eqp.archer.starter.hat");
            party.TryEquip(
                AdventurerClass.Archer,
                "eqp.archer.starter.ring");
            AdventurerSnapshot archer =
                party.GetSnapshot(AdventurerClass.Archer);

            Assert.That(archer.AttackDamage, Is.EqualTo(341));
            Assert.That(archer.MaxHealth, Is.EqualTo(1182));
            Assert.That(
                archer.CriticalChance,
                Is.EqualTo(0.12024f).Within(0.0001f));
            Assert.That(archer.EquipmentCombatPower, Is.EqualTo(3559));
            Assert.That(archer.CombatPower, Is.EqualTo(4659));
            Assert.That(archer.EquippedItemCount, Is.EqualTo(3));
        }

        [Test]
        public void EquipmentCatalog_UsesPerItemBalanceValues()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentItemSnapshot item = System.Array.Find(
                party.GetEquipmentCatalog(),
                candidate =>
                    candidate.Id ==
                    "eqp.archer.starter.gloves");

            Assert.That(item.Id, Is.EqualTo("eqp.archer.starter.gloves"));
            Assert.That(item.AttackDamage, Is.EqualTo(45));
            Assert.That(item.MaxHealth, Is.EqualTo(313));
            Assert.That(
                item.CriticalChance,
                Is.EqualTo(0.0177f).Within(0.0001f));
            Assert.That(item.CombatPower, Is.EqualTo(530));
            Assert.That(item.DropStage, Is.EqualTo("2-2"));
            Assert.That(item.DropChance, Is.EqualTo(0.06f));
            Assert.That(item.DismantleReward, Is.EqualTo(255));
            Assert.That(item.EnhancementCost, Is.EqualTo(450));
            Assert.That(item.PromotionChance, Is.EqualTo(0.48f));
            Assert.That(item.FailurePity, Is.EqualTo(0.07f));
        }

        [Test]
        public void DismantleUnequippedItem_RemovesItemAndGrantsDust()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);

            EquipmentDismantleResult result =
                party.TryDismantleEquipment(
                    AdventurerClass.Archer,
                    "eqp.archer.starter.weapon");

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.DismantledCount, Is.EqualTo(1));
            Assert.That(result.GainedForgeDust, Is.EqualTo(80));
            Assert.That(result.TotalForgeDust, Is.EqualTo(80));
            Assert.That(party.ForgeDust, Is.EqualTo(80));
            Assert.That(
                party.GetOwnedEquipment(AdventurerClass.Archer).Length,
                Is.EqualTo(8));
        }

        [Test]
        public void DismantleEquippedItem_IsProtected()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);
            party.TryEquip(
                AdventurerClass.Archer,
                "eqp.archer.starter.weapon");

            EquipmentDismantleResult result =
                party.TryDismantleEquipment(
                    AdventurerClass.Archer,
                    "eqp.archer.starter.weapon");

            Assert.That(
                result.Status,
                Is.EqualTo(
                    EquipmentDismantleStatus.EquippedItemProtected));
            Assert.That(result.GainedForgeDust, Is.Zero);
            Assert.That(party.ForgeDust, Is.Zero);
            Assert.That(
                party.GetOwnedEquipment(AdventurerClass.Archer).Length,
                Is.EqualTo(9));
            Assert.That(party.TotalCombatPower, Is.EqualTo(3328));
        }

        [Test]
        public void BulkDismantle_RemovesUnequippedCommonAndUncommon()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);
            party.TryEquip(
                AdventurerClass.Archer,
                "eqp.archer.starter.weapon");

            EquipmentDismantleResult result =
                party.TryDismantleLowRarityEquipment(
                    AdventurerClass.Archer);
            EquipmentItemSnapshot[] remaining =
                party.GetOwnedEquipment(AdventurerClass.Archer);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.DismantledCount, Is.EqualTo(5));
            Assert.That(result.GainedForgeDust, Is.EqualTo(925));
            Assert.That(remaining.Length, Is.EqualTo(4));
            Assert.That(
                party.GetEquippedItem(
                    AdventurerClass.Archer,
                    EquipmentSlot.Weapon).Value.Id,
                Is.EqualTo("eqp.archer.starter.weapon"));
            Assert.That(party.TotalCombatPower, Is.EqualTo(3328));
        }

        [Test]
        public void BulkDismantle_DoesNotChangeOtherClassInventory()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);
            party.TryPurchase(AdventurerClass.Warrior, 120);

            party.TryDismantleLowRarityEquipment(
                AdventurerClass.Archer);

            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Archer).Length,
                Is.EqualTo(3));
            Assert.That(
                party.GetOwnedEquipment(
                    AdventurerClass.Warrior).Length,
                Is.EqualTo(9));
            Assert.That(party.ForgeDust, Is.EqualTo(1005));
        }

        [Test]
        public void BulkDismantleLockedAdventurer_IsBlocked()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);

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
                Is.EqualTo(9));
        }

        [Test]
        public void BulkDismantleWithNoEligibleItems_DoesNotMutate()
        {
            AdventurerParty party = new AdventurerParty();
            GrantAllStarterEquipment(party);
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
                Is.EqualTo(3));
        }

        private static void GrantAllStarterEquipment(
            AdventurerParty party)
        {
            EquipmentItemSnapshot[] catalog =
                party.GetEquipmentCatalog();
            for (int index = 0; index < catalog.Length; index++)
            {
                EquipmentItemSnapshot item = catalog[index];
                party.GrantEquipment(
                    item.Id,
                    item.Rarity);
            }
        }
    }
}
