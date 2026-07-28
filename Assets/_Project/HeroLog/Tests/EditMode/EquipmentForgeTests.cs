using HeroLog.Party;
using HeroLog.Save;
using NUnit.Framework;

namespace HeroLog.Tests.EditMode
{
    public sealed class EquipmentForgeTests
    {
        private const string ArcherWeapon =
            "eqp.archer.starter.weapon";

        [Test]
        public void ForgeConfig_ContainsConfirmedCapsCostsAndPity()
        {
            EquipmentForgeConfig config =
                EquipmentForgeConfig.Load();

            Assert.That(
                config.GetRule(EquipmentRarity.Common).enhancementCap,
                Is.EqualTo(5));
            Assert.That(
                config.GetRule(EquipmentRarity.Mythic).enhancementCap,
                Is.EqualTo(30));
            Assert.That(
                config.CalculateEnhancementGoldCost(1780, 1),
                Is.EqualTo(2050));
            Assert.That(
                config.CalculateEnhancementDustCost(
                    EquipmentRarity.Uncommon,
                    5),
                Is.EqualTo(8));
            Assert.That(
                config.CalculatePromotionGoldCost(
                    1780,
                    EquipmentRarity.Common),
                Is.EqualTo(5340));
            Assert.That(
                config.GetGuaranteedFailureCount(
                    EquipmentRarity.Legendary),
                Is.EqualTo(23));
        }

        [Test]
        public void Enhance_ConsumesGoldAndDustAndRaisesStats()
        {
            AdventurerParty party = CreateParty(
                EquipmentRarity.Common,
                enhancementLevel: 0,
                failureCount: 0,
                forgeDust: 100);

            EquipmentForgeResult result =
                party.TryEnhanceEquipment(
                    AdventurerClass.Archer,
                    ArcherWeapon,
                    availableGold: 2000);

            Assert.That(result.Status, Is.EqualTo(
                EquipmentForgeStatus.Enhanced));
            Assert.That(result.SpentGold, Is.EqualTo(1780));
            Assert.That(result.SpentForgeDust, Is.EqualTo(2));
            Assert.That(result.RemainingGold, Is.EqualTo(220));
            Assert.That(result.RemainingForgeDust, Is.EqualTo(98));
            Assert.That(result.Item.EnhancementLevel, Is.EqualTo(1));
            Assert.That(result.Item.AttackDamage, Is.EqualTo(229));
            Assert.That(result.Item.MaxHealth, Is.EqualTo(94));
            Assert.That(result.Item.CombatPower, Is.EqualTo(2319));
        }

        [Test]
        public void Enhance_InsufficientDustChangesNothing()
        {
            AdventurerParty party = CreateParty(
                EquipmentRarity.Common,
                enhancementLevel: 0,
                failureCount: 0,
                forgeDust: 1);

            EquipmentForgeResult result =
                party.TryEnhanceEquipment(
                    AdventurerClass.Archer,
                    ArcherWeapon,
                    availableGold: 2000);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    EquipmentForgeStatus.InsufficientForgeDust));
            Assert.That(result.SpentGold, Is.Zero);
            Assert.That(result.SpentForgeDust, Is.Zero);
            Assert.That(result.RemainingGold, Is.EqualTo(2000));
            Assert.That(result.RemainingForgeDust, Is.EqualTo(1));
            Assert.That(result.Item.EnhancementLevel, Is.Zero);
        }

        [Test]
        public void Promote_BeforeEnhancementCapChangesNothing()
        {
            AdventurerParty party = CreateParty(
                EquipmentRarity.Common,
                enhancementLevel: 4,
                failureCount: 0,
                forgeDust: 100);

            EquipmentForgeResult result =
                party.TryPromoteEquipment(
                    AdventurerClass.Archer,
                    ArcherWeapon,
                    availableGold: 10000,
                    promotionRoll: 0f);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    EquipmentForgeStatus.EnhancementCapRequired));
            Assert.That(result.SpentGold, Is.Zero);
            Assert.That(result.SpentForgeDust, Is.Zero);
            Assert.That(result.Item.Rarity, Is.EqualTo(
                EquipmentRarity.Common));
            Assert.That(result.Item.EnhancementLevel, Is.EqualTo(4));
        }

        [Test]
        public void PromotionFailure_ConsumesCostAndAddsIndependentPity()
        {
            AdventurerParty party = CreateParty(
                EquipmentRarity.Common,
                enhancementLevel: 5,
                failureCount: 0,
                forgeDust: 100);

            EquipmentForgeResult result =
                party.TryPromoteEquipment(
                    AdventurerClass.Archer,
                    ArcherWeapon,
                    availableGold: 6000,
                    promotionRoll: 0.99f);

            Assert.That(
                result.Status,
                Is.EqualTo(EquipmentForgeStatus.PromotionFailed));
            Assert.That(result.SpentGold, Is.EqualTo(5340));
            Assert.That(result.SpentForgeDust, Is.EqualTo(10));
            Assert.That(result.RemainingGold, Is.EqualTo(660));
            Assert.That(result.RemainingForgeDust, Is.EqualTo(90));
            Assert.That(result.AppliedPromotionChance, Is.EqualTo(
                0.65f).Within(0.0001f));
            Assert.That(result.Item.Rarity, Is.EqualTo(
                EquipmentRarity.Common));
            Assert.That(result.Item.EnhancementLevel, Is.EqualTo(5));
            Assert.That(result.Item.PromotionFailureCount, Is.EqualTo(1));
            Assert.That(result.Item.EffectivePromotionChance, Is.EqualTo(
                0.73f).Within(0.0001f));
        }

        [Test]
        public void PromotionAtGuaranteedPity_SucceedsAndKeepsLevel()
        {
            AdventurerParty party = CreateParty(
                EquipmentRarity.Common,
                enhancementLevel: 5,
                failureCount: 5,
                forgeDust: 100);
            party.TryEquip(
                AdventurerClass.Archer,
                ArcherWeapon);

            EquipmentForgeResult result =
                party.TryPromoteEquipment(
                    AdventurerClass.Archer,
                    ArcherWeapon,
                    availableGold: 6000,
                    promotionRoll: 1f);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    EquipmentForgeStatus.PromotionSucceeded));
            Assert.That(result.AppliedPromotionChance, Is.EqualTo(1f));
            Assert.That(result.Item.Rarity, Is.EqualTo(
                EquipmentRarity.Uncommon));
            Assert.That(result.Item.EnhancementLevel, Is.EqualTo(5));
            Assert.That(result.Item.EnhancementCap, Is.EqualTo(10));
            Assert.That(result.Item.PromotionFailureCount, Is.Zero);
            Assert.That(result.Item.IsEquipped, Is.True);
        }

        [Test]
        public void MythicMaximum_CannotPromoteOrConsumeCurrency()
        {
            AdventurerParty party = CreateParty(
                EquipmentRarity.Mythic,
                enhancementLevel: 30,
                failureCount: 0,
                forgeDust: 1000);

            EquipmentForgeResult result =
                party.TryPromoteEquipment(
                    AdventurerClass.Archer,
                    ArcherWeapon,
                    availableGold: 100000,
                    promotionRoll: 0f);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    EquipmentForgeStatus.MythicMaximumReached));
            Assert.That(result.SpentGold, Is.Zero);
            Assert.That(result.SpentForgeDust, Is.Zero);
            Assert.That(result.RemainingGold, Is.EqualTo(100000));
            Assert.That(result.RemainingForgeDust, Is.EqualTo(1000));
        }

        [Test]
        public void BagEnhancement_AffectsPartyOnlyAfterEquip()
        {
            AdventurerParty party = CreateParty(
                EquipmentRarity.Common,
                enhancementLevel: 0,
                failureCount: 0,
                forgeDust: 100);

            party.TryEnhanceEquipment(
                AdventurerClass.Archer,
                ArcherWeapon,
                availableGold: 2000);
            Assert.That(party.TotalCombatPower, Is.EqualTo(1100));

            party.TryEquip(
                AdventurerClass.Archer,
                ArcherWeapon);
            Assert.That(party.TotalCombatPower, Is.EqualTo(3419));
            Assert.That(party.TotalAttackDamage, Is.EqualTo(240));
        }

        [Test]
        public void EpicLevelTwenty_UsesRarityAndEnhancementMultipliers()
        {
            AdventurerParty party = CreateParty(
                EquipmentRarity.Epic,
                enhancementLevel: 20,
                failureCount: 0,
                forgeDust: 0);
            EquipmentItemSnapshot item =
                party.GetOwnedEquipment(
                    AdventurerClass.Archer)[0];

            Assert.That(item.AttackDamage, Is.EqualTo(665));
            Assert.That(item.MaxHealth, Is.EqualTo(272));
            Assert.That(item.CriticalChance, Is.EqualTo(
                0.03024f).Within(0.00001f));
            Assert.That(item.CombatPower, Is.EqualTo(6735));
        }

        [Test]
        public void ForgeState_RoundTripsEnhancementAndFailureCount()
        {
            AdventurerParty party = CreateParty(
                EquipmentRarity.Rare,
                enhancementLevel: 15,
                failureCount: 7,
                forgeDust: 321);

            EquipmentInventorySaveData saved =
                party.CaptureEquipmentState();
            AdventurerParty restored = new AdventurerParty();
            restored.RestoreEquipmentState(saved);
            EquipmentItemSnapshot item =
                restored.GetOwnedEquipment(
                    AdventurerClass.Archer)[0];

            Assert.That(restored.ForgeDust, Is.EqualTo(321));
            Assert.That(item.Rarity, Is.EqualTo(
                EquipmentRarity.Rare));
            Assert.That(item.EnhancementLevel, Is.EqualTo(15));
            Assert.That(item.PromotionFailureCount, Is.EqualTo(7));
        }

        [Test]
        public void SchemaOneMigration_ClampsForgeValuesToRarityLimits()
        {
            HeroLogSaveData data = new HeroLogSaveData
            {
                schemaVersion = 1
            };
            data.progress.equipmentFlow.equipment =
                new EquipmentInventorySaveData
                {
                    ownedItems = new[]
                    {
                        new EquipmentOwnedSaveRecord
                        {
                            itemId = ArcherWeapon,
                            requiredClass =
                                AdventurerClass.Archer.ToString(),
                            rarity = EquipmentRarity.Common.ToString(),
                            enhancementLevel = 99,
                            promotionFailureCount = 99
                        }
                    }
                };

            bool migrated = new HeroLogSaveMigrator().TryMigrate(
                data,
                out HeroLogSaveData result,
                out string error);

            Assert.That(migrated, Is.True, error);
            Assert.That(
                result.schemaVersion,
                Is.EqualTo(
                    HeroLogSaveMigrator.CurrentSchemaVersion));
            Assert.That(
                result.progress.equipmentFlow.equipment
                    .ownedItems[0].enhancementLevel,
                Is.EqualTo(5));
            Assert.That(
                result.progress.equipmentFlow.equipment
                    .ownedItems[0].promotionFailureCount,
                Is.EqualTo(5));
        }

        private static AdventurerParty CreateParty(
            EquipmentRarity rarity,
            int enhancementLevel,
            int failureCount,
            int forgeDust)
        {
            AdventurerParty party = new AdventurerParty();
            party.GrantEquipment(ArcherWeapon, rarity);
            EquipmentInventorySaveData state =
                party.CaptureEquipmentState();
            state.forgeDust = forgeDust;
            state.ownedItems[0].rarity = rarity.ToString();
            state.ownedItems[0].enhancementLevel =
                enhancementLevel;
            state.ownedItems[0].promotionFailureCount =
                failureCount;
            party.RestoreEquipmentState(state);
            return party;
        }
    }
}
