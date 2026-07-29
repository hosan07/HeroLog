using System;
using System.Linq;
using HeroLog.Acquisition;
using HeroLog.Combat;
using HeroLog.Party;
using HeroLog.Save;
using HeroLog.Skills;
using NUnit.Framework;

namespace HeroLog.Tests.EditMode
{
    public sealed class MageAdventurerTests
    {
        [Test]
        public void Config_LoadsAndValidatesSingleSourceValues()
        {
            MageAdventurerConfig config =
                MageAdventurerConfig.Load();

            Assert.That(config.version, Is.EqualTo("v001"));
            Assert.That(config.saveSchema, Is.EqualTo(6));
            Assert.That(
                config.unlock.requiredHighestStage,
                Is.EqualTo(20));
            Assert.That(config.unlock.goldCost, Is.EqualTo(10000));
            Assert.That(config.skills, Has.Length.EqualTo(3));
            Assert.That(config.GetLevelUpGoldCost(1), Is.EqualTo(90));
            Assert.That(config.GetLevelUpGoldCost(2), Is.EqualTo(135));
            Assert.That(config.GetLevelUpGoldCost(59), Is.EqualTo(2700));
        }

        [TestCase(20, "2-20")]
        [TestCase(21, "3-1")]
        [TestCase(30, "3-10")]
        [TestCase(31, "4-1")]
        public void StageIdMapping_UsesGlobalProgressBoundaries(
            int globalStage,
            string expectedStageId)
        {
            Assert.That(
                StageIdMappingPolicy.ToContentStageId(globalStage),
                Is.EqualTo(expectedStageId));
            Assert.That(
                StageIdMappingPolicy.TryToGlobalStage(
                    expectedStageId,
                    out int restored),
                Is.True);
            Assert.That(restored, Is.EqualTo(globalStage));
        }

        [Test]
        public void RecruitMage_BeforeStage20IsBlockedWithoutMutation()
        {
            AdventurerParty party = PartyWithWarrior();

            AdventurerPurchaseResult result =
                party.TryRecruitMage(19, 10000);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    AdventurerPurchaseStatus.StageRequirementNotMet));
            Assert.That(result.SpentGold, Is.Zero);
            Assert.That(result.RemainingGold, Is.EqualTo(10000));
            Assert.That(
                party.IsUnlocked(AdventurerClass.Mage),
                Is.False);
        }

        [Test]
        public void RecruitMage_WithoutWarriorIsBlocked()
        {
            AdventurerParty party = new AdventurerParty();

            AdventurerPurchaseResult result =
                party.TryRecruitMage(20, 10000);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    AdventurerPurchaseStatus.PreviousClassRequired));
            Assert.That(result.RemainingGold, Is.EqualTo(10000));
        }

        [Test]
        public void RecruitMage_WithInsufficientGoldIsBlocked()
        {
            AdventurerParty party = PartyWithWarrior();

            AdventurerPurchaseResult result =
                party.TryRecruitMage(20, 9999);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    AdventurerPurchaseStatus.InsufficientGold));
            Assert.That(result.RemainingGold, Is.EqualTo(9999));
            Assert.That(
                party.IsUnlocked(AdventurerClass.Mage),
                Is.False);
        }

        [Test]
        public void RecruitMage_DeploysBacklineAndAddsCombatPowerOnce()
        {
            AdventurerParty party = PartyWithWarrior();
            int before = party.TotalCombatPower;

            AdventurerPurchaseResult result =
                party.TryRecruitMage(20, 12000);
            AdventurerPurchaseResult duplicate =
                party.TryRecruitMage(20, result.RemainingGold);
            AdventurerSnapshot mage =
                party.GetSnapshot(AdventurerClass.Mage);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.SpentGold, Is.EqualTo(10000));
            Assert.That(result.RemainingGold, Is.EqualTo(2000));
            Assert.That(mage.IsUnlocked, Is.True);
            Assert.That(mage.IsDeployed, Is.True);
            Assert.That(
                mage.FormationPosition,
                Is.EqualTo(PartyFormationPosition.Back));
            Assert.That(
                party.TotalCombatPower - before,
                Is.EqualTo(2200));
            Assert.That(
                duplicate.Status,
                Is.EqualTo(AdventurerPurchaseStatus.AlreadyOwned));
            Assert.That(duplicate.SpentGold, Is.Zero);
            Assert.That(duplicate.RemainingGold, Is.EqualTo(2000));
        }

        [Test]
        public void MageGrowth_UsesIndependentExactFormula()
        {
            AdventurerParty party = PartyWithMage();

            AdventurerGrowthResult result =
                party.TryLevelUp(AdventurerClass.Mage, 1000);
            AdventurerSnapshot mage =
                party.GetSnapshot(AdventurerClass.Mage);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.SpentGold, Is.EqualTo(90));
            Assert.That(mage.Level, Is.EqualTo(2));
            Assert.That(mage.CombatPower, Is.EqualTo(2500));
            Assert.That(mage.AttackDamage, Is.EqualTo(17));
            Assert.That(mage.MaxHealth, Is.EqualTo(90));
            Assert.That(
                mage.CriticalChance,
                Is.EqualTo(0.054f).Within(0.0001f));
            Assert.That(mage.LevelUpCost, Is.EqualTo(135));
        }

        [Test]
        public void MageEquipmentCatalog_HasNineUniqueSlots()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentItemSnapshot[] mageItems =
                party.GetEquipmentCatalog()
                    .Where(item =>
                        item.RequiredClass ==
                        AdventurerClass.Mage)
                    .ToArray();

            Assert.That(mageItems, Has.Length.EqualTo(9));
            Assert.That(
                mageItems.Select(item => item.Slot).Distinct().Count(),
                Is.EqualTo(9));
            Assert.That(
                mageItems.Single(item =>
                    item.Id == "eqp.mage.starter.weapon")
                    .DisplayName,
                Is.EqualTo("별빛 지팡이"));
        }

        [Test]
        public void MageEquipment_IsIndependentAndUpdatesPartyPower()
        {
            AdventurerParty party = PartyWithMage();
            EquipmentGrantResult grant = party.GrantEquipment(
                "eqp.mage.starter.weapon",
                EquipmentRarity.Common);
            EquipmentEquipResult equip = party.TryEquip(
                AdventurerClass.Mage,
                "eqp.mage.starter.weapon");
            AdventurerSnapshot mage =
                party.GetSnapshot(AdventurerClass.Mage);

            Assert.That(grant.AddedToInventory, Is.True);
            Assert.That(equip.Succeeded, Is.True);
            Assert.That(mage.EquippedItemCount, Is.EqualTo(1));
            Assert.That(mage.EquipmentAttackDamage, Is.EqualTo(245));
            Assert.That(mage.EquipmentCombatPower, Is.EqualTo(2474));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Archer)
                    .EquippedItemCount,
                Is.Zero);
        }

        [Test]
        public void SmartDrop_ExcludesMageAt20AndIncludesAt21()
        {
            AdventurerParty stage20Party = PartyWithMage();
            EquipmentAcquisitionService stage20 =
                CreateAcquisition(stage20Party);
            EquipmentAcquisitionResult before =
                stage20.TryNormalMonsterDrop("2-20");

            AdventurerParty stage21Party = PartyWithMage();
            EquipmentAcquisitionService stage21 =
                CreateAcquisition(stage21Party);
            EquipmentAcquisitionResult after =
                stage21.TryNormalMonsterDrop("3-1");

            Assert.That(before.HasItem, Is.True);
            Assert.That(
                before.Item.RequiredClass,
                Is.Not.EqualTo(AdventurerClass.Mage));
            Assert.That(after.HasItem, Is.True);
            Assert.That(
                after.Item.RequiredClass,
                Is.EqualTo(AdventurerClass.Mage));
        }

        [Test]
        public void BossAndOfflineDrops_RespectStage21MageBoundary()
        {
            EquipmentAcquisitionService boss20 =
                CreateAcquisition(PartyWithMage());
            EquipmentAcquisitionService boss21 =
                CreateAcquisition(PartyWithMage());
            EquipmentAcquisitionResult before =
                boss20.ClaimBossFirstClear("2-20");
            EquipmentAcquisitionResult after =
                boss21.ClaimBossFirstClear("3-1");

            EquipmentAcquisitionService offline20 =
                CreateAcquisition(PartyWithMage());
            EquipmentAcquisitionService offline21 =
                CreateAcquisition(PartyWithMage());
            OfflineEquipmentReward beforeOffline =
                offline20.CalculateOfflineReward(
                    "2-20",
                    TimeSpan.FromHours(1));
            OfflineEquipmentReward afterOffline =
                offline21.CalculateOfflineReward(
                    "3-1",
                    TimeSpan.FromHours(1));

            Assert.That(
                before.Item.RequiredClass,
                Is.Not.EqualTo(AdventurerClass.Mage));
            Assert.That(
                after.Item.RequiredClass,
                Is.EqualTo(AdventurerClass.Mage));
            Assert.That(
                beforeOffline.EquipmentResults,
                Has.None.Matches<EquipmentAcquisitionResult>(
                    result => result.Item.RequiredClass ==
                        AdventurerClass.Mage));
            Assert.That(
                afterOffline.EquipmentResults,
                Has.Some.Matches<EquipmentAcquisitionResult>(
                    result => result.Item.RequiredClass ==
                        AdventurerClass.Mage));
        }

        [Test]
        public void EquipmentDungeon_IncludesMageImmediatelyAfterRecruitment()
        {
            EquipmentAcquisitionService service =
                CreateAcquisition(PartyWithMage());

            EquipmentAcquisitionResult result =
                service.RunEquipmentDungeon(EquipmentSlot.Weapon);

            Assert.That(result.HasItem, Is.True);
            Assert.That(
                result.Item.RequiredClass,
                Is.EqualTo(AdventurerClass.Mage));
            Assert.That(
                result.Item.Slot,
                Is.EqualTo(EquipmentSlot.Weapon));
        }

        [Test]
        public void MageSkills_DefaultUnlockAndLevelThresholds()
        {
            AdventurerParty party = PartyWithMage();
            AdventurerSkillLoadoutService skills =
                new AdventurerSkillLoadoutService(
                    AdventurerSkillConfig.Load());
            skills.Restore(
                new AdventurerSkillLoadoutSaveData(),
                party);

            Assert.That(
                skills.GetEquippedSkill(
                    AdventurerClass.Mage).skillId,
                Is.EqualTo("mage_starlight_burst"));
            AdventurerSkillSnapshot[] snapshots =
                skills.GetSkills(AdventurerClass.Mage, party);
            Assert.That(
                snapshots.Single(skill =>
                    skill.Definition.skillId ==
                    "mage_starlight_burst").IsUnlocked,
                Is.True);
            Assert.That(
                snapshots.Single(skill =>
                    skill.Definition.skillId ==
                    "mage_comet_focus").IsUnlocked,
                Is.False);
            Assert.That(
                snapshots.Single(skill =>
                    skill.Definition.skillId ==
                    "mage_frost_veil").IsUnlocked,
                Is.False);
        }

        [Test]
        public void SchemaV6RoundTrip_PreservesMagePartyEquipmentAndSkill()
        {
            AdventurerParty party = PartyWithMage();
            party.TryLevelUp(AdventurerClass.Mage, 90);
            party.GrantEquipment(
                "eqp.mage.starter.weapon",
                EquipmentRarity.Rare);
            party.TryEquip(
                AdventurerClass.Mage,
                "eqp.mage.starter.weapon");
            AdventurerSkillLoadoutService skills =
                new AdventurerSkillLoadoutService(
                    AdventurerSkillConfig.Load());
            skills.Restore(
                new AdventurerSkillLoadoutSaveData(),
                party);

            HeroLogSaveData data = HeroLogInitialSaveFactory.Create(
                "test",
                DateTimeOffset.UtcNow);
            data.progress.party = party.CapturePartyState();
            data.progress.equipmentFlow.equipment =
                party.CaptureEquipmentState();
            data.progress.skills = skills.Capture();

            Assert.That(
                data.schemaVersion,
                Is.EqualTo(HeroLogSaveMigrator.CurrentSchemaVersion));
            Assert.That(
                HeroLogSaveValidator.TryValidate(
                    data,
                    out string error),
                Is.True,
                error);

            AdventurerParty restored = new AdventurerParty();
            restored.RestorePartyState(data.progress.party);
            restored.RestoreEquipmentState(
                data.progress.equipmentFlow.equipment);
            AdventurerSkillLoadoutService restoredSkills =
                new AdventurerSkillLoadoutService(
                    AdventurerSkillConfig.Load());
            restoredSkills.Restore(data.progress.skills, restored);

            Assert.That(
                restored.GetSnapshot(AdventurerClass.Mage).Level,
                Is.EqualTo(2));
            Assert.That(
                restored.GetSnapshot(AdventurerClass.Mage)
                    .EquippedItemCount,
                Is.EqualTo(1));
            Assert.That(
                restoredSkills.GetEquippedSkill(
                    AdventurerClass.Mage).skillId,
                Is.EqualTo("mage_starlight_burst"));
        }

        [Test]
        public void Survival_TargetsWarriorThenArcherThenMage()
        {
            AdventurerParty party = PartyWithMage();
            PartySurvivalSimulation survival =
                new PartySurvivalSimulation(
                    new PartySurvivalConfig(
                        1f,
                        1000,
                        0,
                        0f),
                    party.GetDeployedClasses()
                        .Select(party.GetSnapshot));

            PartySurvivalStepResult first =
                survival.Advance(1f, 1, true);
            PartySurvivalStepResult second =
                survival.Advance(1f, 1, true);
            PartySurvivalStepResult third =
                survival.Advance(1f, 1, true);

            Assert.That(
                first.LastTargetClass,
                Is.EqualTo(AdventurerClass.Warrior));
            Assert.That(
                second.LastTargetClass,
                Is.EqualTo(AdventurerClass.Archer));
            Assert.That(
                third.LastTargetClass,
                Is.EqualTo(AdventurerClass.Mage));
        }

        private static AdventurerParty PartyWithWarrior()
        {
            AdventurerParty party = new AdventurerParty();
            party.TryPurchase(AdventurerClass.Warrior, 120);
            return party;
        }

        private static AdventurerParty PartyWithMage()
        {
            AdventurerParty party = PartyWithWarrior();
            party.TryRecruitMage(20, 10000);
            return party;
        }

        private static EquipmentAcquisitionService CreateAcquisition(
            AdventurerParty party)
        {
            EquipmentAcquisitionService service =
                new EquipmentAcquisitionService(
                    party,
                    EquipmentFlowConfig.Load(),
                    new MageSelectionRandom());
            service.AutoDismantleMaximum = null;
            return service;
        }

        private sealed class MageSelectionRandom : IEquipmentRandom
        {
            private int floatIndex;
            private int indexIndex;
            private readonly float[] floats = { 0.7f, 0f };
            private readonly int[] indices = { 2, 0 };

            public float Next01()
            {
                float value = floats[floatIndex % floats.Length];
                floatIndex++;
                return value;
            }

            public int NextIndex(int exclusiveMaximum)
            {
                int value = indices[indexIndex % indices.Length];
                indexIndex++;
                return Math.Min(value, exclusiveMaximum - 1);
            }
        }
    }
}
