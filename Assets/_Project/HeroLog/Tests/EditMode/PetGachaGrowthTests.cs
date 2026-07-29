using System;
using HeroLog.Party;
using HeroLog.Pets;
using HeroLog.Save;
using NUnit.Framework;

namespace HeroLog.Tests.EditMode
{
    public sealed class PetGachaGrowthTests
    {
        private PetGachaGrowthConfig config;

        [SetUp]
        public void SetUp()
        {
            config = PetGachaGrowthConfig.Load();
        }

        [Test]
        public void Config_ContainsEightPetsAndExpectedLevelOnePower()
        {
            Assert.That(config.pets, Has.Length.EqualTo(8));
            PetCollectionService service =
                new PetCollectionService(config);
            service.Restore(new PetSaveData
            {
                ownedPets = new[]
                {
                    Owned("pet_moss_slime"),
                    Owned("pet_star_dragon")
                }
            });

            Assert.That(
                service.GetPet("pet_moss_slime").CombatPower,
                Is.EqualTo(24));
            Assert.That(
                service.GetPet("pet_star_dragon").CombatPower,
                Is.EqualTo(232));
        }

        [Test]
        public void TutorialTen_IsFree_FixesFirstAndGuaranteesLastRare()
        {
            PetCollectionService service = CreateAlwaysLowService();
            PetSummonBeginResult begin = service.TryBeginSummon(
                PetSummonType.TutorialTen,
                0,
                5,
                "player",
                "tutorial-1",
                DateTimeOffset.Parse("2026-07-29T00:00:00Z"));

            Assert.That(begin.Succeeded, Is.True);
            Assert.That(begin.SpentDiamonds, Is.Zero);
            PetSaveData pending = service.Capture();
            Assert.That(
                pending.pendingResultPetIds[0],
                Is.EqualTo("pet_moss_slime"));
            Assert.That(
                config.GetPet(
                    pending.pendingResultPetIds[9]).rarity,
                Is.EqualTo(PetRarity.Rare.ToString()));
        }

        [Test]
        public void TutorialCommit_AutoEquipsHighestFirstResult()
        {
            PetCollectionService service = CreateAlwaysLowService();
            service.TryBeginSummon(
                PetSummonType.TutorialTen,
                0,
                5,
                "player",
                "tutorial-2",
                DateTimeOffset.UtcNow);

            PetGachaCommitResult commit = service.CommitPending();

            Assert.That(commit.Succeeded, Is.True);
            Assert.That(
                service.EquippedPetId,
                Is.EqualTo("pet_lantern_owl"));
            Assert.That(
                service.HasCompletedTutorialSummon,
                Is.True);
        }

        [Test]
        public void TenPull_DuplicateInsideSameBatchConvertsToEssence()
        {
            PetCollectionService service = CreateAlwaysLowService();
            service.TryBeginSummon(
                PetSummonType.Ten,
                900,
                5,
                "player",
                "ten-duplicate",
                DateTimeOffset.UtcNow);
            PetSaveData pending = service.Capture();

            Assert.That(pending.pendingResultWasDuplicate[0], Is.False);
            Assert.That(pending.pendingResultWasDuplicate[1], Is.True);
            Assert.That(pending.pendingResultEssence[1], Is.EqualTo(10));
        }

        [Test]
        public void PaidSummons_UseExactDiamondCosts()
        {
            PetCollectionService service = CreateAlwaysLowService();
            PetSummonBeginResult single = service.TryBeginSummon(
                PetSummonType.Single,
                100,
                5,
                "player",
                "single-cost",
                DateTimeOffset.UtcNow);
            Assert.That(single.RemainingDiamonds, Is.Zero);
            service.CommitPending();
            service.ClearCommittedResult();

            PetSummonBeginResult ten = service.TryBeginSummon(
                PetSummonType.Ten,
                900,
                5,
                "player",
                "ten-cost",
                DateTimeOffset.UtcNow);
            Assert.That(ten.RemainingDiamonds, Is.Zero);
        }

        [Test]
        public void Summon_BeforeStageFiveIsLockedWithoutMutation()
        {
            PetCollectionService service = CreateAlwaysLowService();
            PetSummonBeginResult result = service.TryBeginSummon(
                PetSummonType.Single,
                100,
                4,
                "player",
                "locked",
                DateTimeOffset.UtcNow);

            Assert.That(result.Status, Is.EqualTo(PetSummonStatus.Locked));
            Assert.That(service.HasPendingGacha, Is.False);
        }

        [Test]
        public void EpicPity_ForcesFiftiethPull()
        {
            PetCollectionService service = CreateAlwaysLowService();
            service.Restore(new PetSaveData
            {
                pullsSinceEpicOrHigher = 49
            });

            service.TryBeginSummon(
                PetSummonType.Single,
                100,
                5,
                "player",
                "epic-pity",
                DateTimeOffset.UtcNow);

            Assert.That(
                config.GetPet(
                    service.Capture().pendingResultPetIds[0]).rarity,
                Is.EqualTo(PetRarity.Epic.ToString()));
        }

        [Test]
        public void LegendaryPity_HasPriorityAndResetsBothCounters()
        {
            PetCollectionService service = CreateAlwaysLowService();
            service.Restore(new PetSaveData
            {
                pullsSinceEpicOrHigher = 49,
                pullsSinceLegendaryOrHigher = 199
            });
            service.TryBeginSummon(
                PetSummonType.Single,
                100,
                5,
                "player",
                "legendary-pity",
                DateTimeOffset.UtcNow);
            PetSaveData pending = service.Capture();

            Assert.That(
                config.GetPet(pending.pendingResultPetIds[0]).rarity,
                Is.EqualTo(PetRarity.Legendary.ToString()));
            Assert.That(pending.pendingPityEpicAfter, Is.Zero);
            Assert.That(pending.pendingPityLegendaryAfter, Is.Zero);
        }

        [Test]
        public void SamePlayerAndTransaction_ProducesSameOrderedResults()
        {
            PetCollectionService first =
                new PetCollectionService(config);
            PetCollectionService second =
                new PetCollectionService(config);
            DateTimeOffset now = DateTimeOffset.UtcNow;
            first.TryBeginSummon(
                PetSummonType.Ten,
                900,
                5,
                "player",
                "stable-seed",
                now);
            second.TryBeginSummon(
                PetSummonType.Ten,
                900,
                5,
                "player",
                "stable-seed",
                now);

            CollectionAssert.AreEqual(
                first.Capture().pendingResultPetIds,
                second.Capture().pendingResultPetIds);
        }

        [Test]
        public void GrowthCosts_MatchFormulaAndTotals()
        {
            int essence = 0;
            int gold = 0;
            for (int level = 1; level < 60; level++)
            {
                essence +=
                    PetCollectionService.GetLevelUpEssenceCost(level);
                gold +=
                    PetCollectionService.GetLevelUpGoldCost(level);
            }

            Assert.That(essence, Is.EqualTo(12585));
            Assert.That(gold, Is.EqualTo(330080));
        }

        [Test]
        public void LevelUp_ConsumesBothCurrenciesAndRaisesExactlyOneLevel()
        {
            PetCollectionService service =
                new PetCollectionService(config);
            service.Restore(new PetSaveData
            {
                companionEssence = 20,
                ownedPets = new[] { Owned("pet_moss_slime") }
            });

            PetGrowthResult result =
                service.TryLevelUp("pet_moss_slime", 1000);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(service.GetPet("pet_moss_slime").Level, Is.EqualTo(2));
            Assert.That(service.CompanionEssence, Is.EqualTo(5));
            Assert.That(result.RemainingGold, Is.EqualTo(890));
        }

        [Test]
        public void LevelUp_WhenCurrencyMissingDoesNotChangeAnything()
        {
            PetCollectionService service =
                new PetCollectionService(config);
            service.Restore(new PetSaveData
            {
                companionEssence = 0,
                ownedPets = new[] { Owned("pet_moss_slime") }
            });

            PetGrowthResult result =
                service.TryLevelUp("pet_moss_slime", 1000);

            Assert.That(
                result.Status,
                Is.EqualTo(PetGrowthStatus.InsufficientEssence));
            Assert.That(service.GetPet("pet_moss_slime").Level, Is.EqualTo(1));
            Assert.That(result.RemainingGold, Is.EqualTo(1000));
        }

        [Test]
        public void EquippedPet_AddsPowerAndAttackOnceAndDistributesHealth()
        {
            PetCollectionService pets =
                new PetCollectionService(config);
            pets.Restore(new PetSaveData
            {
                equippedPetId = "pet_shell_turtle",
                ownedPets = new[] { Owned("pet_shell_turtle") }
            });
            PetSnapshot pet = pets.GetEquippedPet().Value;
            AdventurerParty party = new AdventurerParty();
            party.TryPurchase(AdventurerClass.Warrior, 1000);
            party.SetEquippedPetBonuses(
                pet.CombatPower,
                pet.Attack,
                pet.MaxHealth,
                pet.CriticalChance);

            Assert.That(party.TotalCombatPower, Is.EqualTo(2658));
            Assert.That(party.TotalAttackDamage, Is.EqualTo(24));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Warrior).MaxHealth,
                Is.EqualTo(195));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Archer).MaxHealth,
                Is.EqualTo(135));
        }

        [Test]
        public void UnequippedPet_AddsNoPartyPower()
        {
            AdventurerParty party = new AdventurerParty();
            Assert.That(party.TotalCombatPower, Is.EqualTo(1100));
            Assert.That(party.TotalAttackDamage, Is.EqualTo(11));
        }

        [Test]
        public void PendingRecovery_CommitsStoredResultOnlyOnce()
        {
            PetCollectionService service = CreateAlwaysLowService();
            service.TryBeginSummon(
                PetSummonType.Single,
                100,
                5,
                "player",
                "recover-once",
                DateTimeOffset.UtcNow);
            PetSaveData pending = service.Capture();

            PetCollectionService restored =
                new PetCollectionService(config);
            restored.Restore(pending);
            PetRecoveryResult first = restored.RecoverPending();
            PetRecoveryResult second = restored.RecoverPending();

            Assert.That(first.Status, Is.EqualTo(PetRecoveryStatus.Committed));
            Assert.That(
                second.Status,
                Is.EqualTo(PetRecoveryStatus.AlreadyCommitted));
            Assert.That(restored.OwnedCount, Is.EqualTo(1));
        }

        [Test]
        public void CorruptPending_RefundsExactlyStoredCostAndClearsPending()
        {
            PetCollectionService service =
                new PetCollectionService(config);
            service.Restore(new PetSaveData
            {
                hasPendingGacha = true,
                pendingTransactionId = "broken",
                pendingSummonType = PetSummonType.Ten.ToString(),
                pendingDiamondCost = 900,
                pendingCatalogVersion = config.version,
                pendingCreatedAtUtc = DateTimeOffset.UtcNow.ToString("O"),
                pendingResultPetIds = new[] { "missing" }
            });

            PetRecoveryResult recovery = service.RecoverPending();
            PetRecoveryResult repeated = service.RecoverPending();

            Assert.That(recovery.Status, Is.EqualTo(PetRecoveryStatus.Refunded));
            Assert.That(recovery.DiamondRefund, Is.EqualTo(900));
            Assert.That(repeated.Status, Is.EqualTo(PetRecoveryStatus.None));
            Assert.That(service.HasPendingGacha, Is.False);
        }

        [Test]
        public void RecentTransactions_AreCappedAtSixtyFour()
        {
            PetCollectionService service = CreateAlwaysLowService();
            for (int index = 0; index < 70; index++)
            {
                service.TryBeginSummon(
                    PetSummonType.Single,
                    100,
                    5,
                    "player",
                    $"tx-{index}",
                    DateTimeOffset.UtcNow);
                service.CommitPending();
                service.ClearCommittedResult();
            }

            Assert.That(
                service.Capture().recentGachaTransactionIds,
                Has.Length.EqualTo(64));
            Assert.That(
                service.Capture().recentGachaTransactionIds[0],
                Is.EqualTo("tx-6"));
        }

        [Test]
        public void Migrator_V3ToV4CreatesSafePetDefaults()
        {
            HeroLogSaveData data = HeroLogInitialSaveFactory.Create(
                "test",
                DateTimeOffset.UtcNow);
            data.schemaVersion = 3;
            data.progress.pets = null;

            bool migrated = new HeroLogSaveMigrator().TryMigrate(
                data,
                out HeroLogSaveData result,
                out string error);

            Assert.That(migrated, Is.True, error);
            Assert.That(
                result.schemaVersion,
                Is.EqualTo(HeroLogSaveMigrator.CurrentSchemaVersion));
            Assert.That(result.progress.pets, Is.Not.Null);
            Assert.That(result.progress.pets.ownedPets, Is.Empty);
            Assert.That(result.progress.pets.equippedPetId, Is.Empty);
        }

        private PetCollectionService CreateAlwaysLowService()
        {
            return new PetCollectionService(
                config,
                new FixedPetRandomFactory());
        }

        private static OwnedPetSaveRecord Owned(string petId)
        {
            return new OwnedPetSaveRecord
            {
                petId = petId,
                level = 1,
                acquiredAtUtc = "2026-07-29T00:00:00Z"
            };
        }

        private sealed class FixedPetRandomFactory :
            IPetRandomFactory
        {
            public IPetRandom Create(ulong seed)
            {
                return new FixedPetRandom();
            }
        }

        private sealed class FixedPetRandom : IPetRandom
        {
            public float Next01()
            {
                return 0f;
            }

            public int NextIndex(int exclusiveMaximum)
            {
                return 0;
            }
        }
    }
}
