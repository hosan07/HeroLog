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
    public sealed class RogueAdventurerTests
    {
        [Test]
        public void Config_LoadsAndValidatesSingleSourceValues()
        {
            RogueAdventurerConfig config =
                RogueAdventurerConfig.Load();

            Assert.That(config.version, Is.EqualTo("v001"));
            Assert.That(config.saveSchema, Is.EqualTo(6));
            Assert.That(
                config.unlock.requiredHighestStage,
                Is.EqualTo(40));
            Assert.That(config.unlock.goldCost, Is.EqualTo(30000));
            Assert.That(config.skills, Has.Length.EqualTo(3));
            Assert.That(config.GetLevelUpGoldCost(1), Is.EqualTo(120));
            Assert.That(config.GetLevelUpGoldCost(2), Is.EqualTo(180));
            Assert.That(config.GetLevelUpGoldCost(59), Is.EqualTo(3600));
            Assert.That(
                config.battle.basicAttackHitCount,
                Is.EqualTo(2));
            Assert.That(
                config.battle.basicAttackDamageMultiplierPerHit,
                Is.EqualTo(0.5f).Within(0.0001f));
        }

        [TestCase(40, "4-10")]
        [TestCase(41, "5-1")]
        public void StageIdMapping_UsesRogueDropBoundaries(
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
        public void RecruitRogue_BeforeStage40IsBlockedWithoutMutation()
        {
            AdventurerParty party = PartyWithMage();

            AdventurerPurchaseResult result =
                party.TryRecruitRogue(39, 30000);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    AdventurerPurchaseStatus.StageRequirementNotMet));
            Assert.That(result.SpentGold, Is.Zero);
            Assert.That(result.RemainingGold, Is.EqualTo(30000));
            Assert.That(
                party.IsUnlocked(AdventurerClass.Rogue),
                Is.False);
        }

        [Test]
        public void RecruitRogue_WithoutMageIsBlocked()
        {
            AdventurerParty party = PartyWithWarrior();

            AdventurerPurchaseResult result =
                party.TryRecruitRogue(40, 30000);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    AdventurerPurchaseStatus.PreviousClassRequired));
            Assert.That(result.SpentGold, Is.Zero);
            Assert.That(result.RemainingGold, Is.EqualTo(30000));
        }

        [Test]
        public void RecruitRogue_WithInsufficientGoldIsBlocked()
        {
            AdventurerParty party = PartyWithMage();

            AdventurerPurchaseResult result =
                party.TryRecruitRogue(40, 29999);

            Assert.That(
                result.Status,
                Is.EqualTo(
                    AdventurerPurchaseStatus.InsufficientGold));
            Assert.That(result.SpentGold, Is.Zero);
            Assert.That(result.RemainingGold, Is.EqualTo(29999));
        }

        [Test]
        public void RecruitRogue_DeploysFrontlineAndAddsCombatPowerOnce()
        {
            AdventurerParty party = PartyWithMage();
            int before = party.TotalCombatPower;

            AdventurerPurchaseResult result =
                party.TryRecruitRogue(40, 32000);
            AdventurerPurchaseResult duplicate =
                party.TryRecruitRogue(40, result.RemainingGold);
            AdventurerSnapshot rogue =
                party.GetSnapshot(AdventurerClass.Rogue);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.SpentGold, Is.EqualTo(30000));
            Assert.That(result.RemainingGold, Is.EqualTo(2000));
            Assert.That(rogue.IsUnlocked, Is.True);
            Assert.That(rogue.IsDeployed, Is.True);
            Assert.That(
                rogue.FormationPosition,
                Is.EqualTo(PartyFormationPosition.Front));
            Assert.That(
                party.TotalCombatPower - before,
                Is.EqualTo(3200));
            Assert.That(
                duplicate.Status,
                Is.EqualTo(AdventurerPurchaseStatus.AlreadyOwned));
            Assert.That(duplicate.SpentGold, Is.Zero);
            Assert.That(duplicate.RemainingGold, Is.EqualTo(2000));
        }

        [Test]
        public void RogueGrowth_UsesIndependentExactFormula()
        {
            AdventurerParty party = PartyWithRogue();

            AdventurerGrowthResult result =
                party.TryLevelUp(AdventurerClass.Rogue, 1000);
            AdventurerSnapshot rogue =
                party.GetSnapshot(AdventurerClass.Rogue);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(result.SpentGold, Is.EqualTo(120));
            Assert.That(rogue.Level, Is.EqualTo(2));
            Assert.That(rogue.CombatPower, Is.EqualTo(3600));
            Assert.That(rogue.AttackDamage, Is.EqualTo(22));
            Assert.That(rogue.MaxHealth, Is.EqualTo(96));
            Assert.That(
                rogue.CriticalChance,
                Is.EqualTo(0.126f).Within(0.0001f));
            Assert.That(rogue.LevelUpCost, Is.EqualTo(180));
        }

        [Test]
        public void RogueEquipmentCatalog_HasNineUniqueSlots()
        {
            AdventurerParty party = new AdventurerParty();
            EquipmentItemSnapshot[] rogueItems =
                party.GetEquipmentCatalog()
                    .Where(item =>
                        item.RequiredClass ==
                        AdventurerClass.Rogue)
                    .ToArray();

            Assert.That(rogueItems, Has.Length.EqualTo(9));
            Assert.That(
                rogueItems.Select(item => item.Slot).Distinct().Count(),
                Is.EqualTo(9));
            Assert.That(
                rogueItems.Single(item =>
                    item.Id == "eqp.rogue.starter.weapon")
                    .DisplayName,
                Is.EqualTo("달그림자 쌍단검"));
        }

        [Test]
        public void RogueEquipment_IsIndependentAndUpdatesPartyPower()
        {
            AdventurerParty party = PartyWithRogue();
            EquipmentGrantResult grant = party.GrantEquipment(
                "eqp.rogue.starter.weapon",
                EquipmentRarity.Common);
            EquipmentEquipResult equip = party.TryEquip(
                AdventurerClass.Rogue,
                "eqp.rogue.starter.weapon");
            AdventurerSnapshot rogue =
                party.GetSnapshot(AdventurerClass.Rogue);

            Assert.That(grant.AddedToInventory, Is.True);
            Assert.That(equip.Succeeded, Is.True);
            Assert.That(rogue.EquippedItemCount, Is.EqualTo(1));
            Assert.That(rogue.EquipmentAttackDamage, Is.EqualTo(290));
            Assert.That(rogue.EquipmentCombatPower, Is.EqualTo(2925));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Mage)
                    .EquippedItemCount,
                Is.Zero);
        }

        [Test]
        public void SmartDrop_ExcludesRogueAt40AndIncludesAt41()
        {
            EquipmentAcquisitionResult before =
                CreateAcquisition(PartyWithRogue())
                    .TryNormalMonsterDrop("4-10");
            EquipmentAcquisitionResult after =
                CreateAcquisition(PartyWithRogue())
                    .TryNormalMonsterDrop("5-1");

            Assert.That(before.HasItem, Is.True);
            Assert.That(
                before.Item.RequiredClass,
                Is.Not.EqualTo(AdventurerClass.Rogue));
            Assert.That(after.HasItem, Is.True);
            Assert.That(
                after.Item.RequiredClass,
                Is.EqualTo(AdventurerClass.Rogue));
        }

        [Test]
        public void BossAndOfflineDrops_RespectStage41RogueBoundary()
        {
            EquipmentAcquisitionResult before =
                CreateAcquisition(PartyWithRogue())
                    .ClaimBossFirstClear("4-10");
            EquipmentAcquisitionResult after =
                CreateAcquisition(PartyWithRogue())
                    .ClaimBossFirstClear("5-1");
            OfflineEquipmentReward beforeOffline =
                CreateAcquisition(PartyWithRogue())
                    .CalculateOfflineReward(
                        "4-10",
                        TimeSpan.FromHours(1));
            OfflineEquipmentReward afterOffline =
                CreateAcquisition(PartyWithRogue())
                    .CalculateOfflineReward(
                        "5-1",
                        TimeSpan.FromHours(1));

            Assert.That(
                before.Item.RequiredClass,
                Is.Not.EqualTo(AdventurerClass.Rogue));
            Assert.That(
                after.Item.RequiredClass,
                Is.EqualTo(AdventurerClass.Rogue));
            Assert.That(
                beforeOffline.EquipmentResults,
                Has.None.Matches<EquipmentAcquisitionResult>(
                    result => result.Item.RequiredClass ==
                        AdventurerClass.Rogue));
            Assert.That(
                afterOffline.EquipmentResults,
                Has.Some.Matches<EquipmentAcquisitionResult>(
                    result => result.Item.RequiredClass ==
                        AdventurerClass.Rogue));
        }

        [Test]
        public void EquipmentDungeon_IncludesRogueImmediatelyAfterRecruitment()
        {
            EquipmentAcquisitionResult result =
                CreateAcquisition(PartyWithRogue())
                    .RunEquipmentDungeon(EquipmentSlot.Weapon);

            Assert.That(result.HasItem, Is.True);
            Assert.That(
                result.Item.RequiredClass,
                Is.EqualTo(AdventurerClass.Rogue));
            Assert.That(
                result.Item.Slot,
                Is.EqualTo(EquipmentSlot.Weapon));
        }

        [Test]
        public void RogueSkills_DefaultUnlockAndLevelThresholds()
        {
            AdventurerParty party = PartyWithRogue();
            AdventurerSkillLoadoutService skills =
                CreateSkills(party);

            Assert.That(
                skills.GetEquippedSkill(
                    AdventurerClass.Rogue).skillId,
                Is.EqualTo("rogue_shadow_assault"));
            AdventurerSkillSnapshot[] snapshots =
                skills.GetSkills(AdventurerClass.Rogue, party);
            Assert.That(
                snapshots.Single(skill =>
                    skill.Definition.skillId ==
                    "rogue_shadow_assault").IsUnlocked,
                Is.True);
            Assert.That(
                snapshots.Single(skill =>
                    skill.Definition.skillId ==
                    "rogue_smoke_step").IsUnlocked,
                Is.False);
            Assert.That(
                snapshots.Single(skill =>
                    skill.Definition.skillId ==
                    "rogue_weakness_mark").IsUnlocked,
                Is.False);
        }

        [Test]
        public void RogueSmokeStep_ReducesOnlyRogueIncomingDamage()
        {
            AdventurerParty party = PartyWithRogueAtLevel(15);
            AdventurerSkillLoadoutService skills =
                CreateSkills(party);
            SkillEquipResult equip = skills.TryEquip(
                AdventurerClass.Rogue,
                "rogue_smoke_step",
                SkillBattleContext.MainWave,
                party);

            Assert.That(equip.Succeeded, Is.True);
            skills.Advance(
                13f,
                SkillBattleContext.MainWave,
                party,
                _ => true,
                hero => hero == AdventurerClass.Rogue ? 0.5f : 1f,
                hasTarget: true);

            Assert.That(
                skills.GetIncomingDamageMultiplier(
                    AdventurerClass.Rogue),
                Is.EqualTo(0.6f).Within(0.0001f));
            Assert.That(
                skills.GetIncomingDamageMultiplier(
                    AdventurerClass.Archer),
                Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void SchemaV6RoundTrip_PreservesRoguePartyEquipmentAndSkill()
        {
            AdventurerParty party = PartyWithRogue();
            party.TryLevelUp(AdventurerClass.Rogue, 120);
            party.GrantEquipment(
                "eqp.rogue.starter.weapon",
                EquipmentRarity.Rare);
            party.TryEquip(
                AdventurerClass.Rogue,
                "eqp.rogue.starter.weapon");
            AdventurerSkillLoadoutService skills =
                CreateSkills(party);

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
                restored.GetSnapshot(AdventurerClass.Rogue).Level,
                Is.EqualTo(2));
            Assert.That(
                restored.GetSnapshot(AdventurerClass.Rogue)
                    .EquippedItemCount,
                Is.EqualTo(1));
            Assert.That(
                restoredSkills.GetEquippedSkill(
                    AdventurerClass.Rogue).skillId,
                Is.EqualTo("rogue_shadow_assault"));
        }

        [Test]
        public void Survival_TargetsWarriorRogueArcherMage()
        {
            AdventurerParty party = PartyWithRogue();
            PartySurvivalSimulation survival =
                new PartySurvivalSimulation(
                    new PartySurvivalConfig(
                        1f,
                        10000,
                        0,
                        0f),
                    party.GetDeployedClasses()
                        .Select(party.GetSnapshot));

            AdventurerClass[] targets = new AdventurerClass[4];
            for (int index = 0; index < targets.Length; index++)
            {
                targets[index] =
                    survival.Advance(1f, 1, true).LastTargetClass;
            }

            Assert.That(
                targets,
                Is.EqualTo(new[]
                {
                    AdventurerClass.Warrior,
                    AdventurerClass.Rogue,
                    AdventurerClass.Archer,
                    AdventurerClass.Mage
                }));
            Assert.That(survival.IsPartyDefeated, Is.True);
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

        private static AdventurerParty PartyWithRogue()
        {
            AdventurerParty party = PartyWithMage();
            party.TryRecruitRogue(40, 30000);
            return party;
        }

        private static AdventurerParty PartyWithRogueAtLevel(int level)
        {
            AdventurerParty party = PartyWithRogue();
            for (int current = 1; current < level; current++)
            {
                party.TryLevelUp(
                    AdventurerClass.Rogue,
                    1000000);
            }

            return party;
        }

        private static AdventurerSkillLoadoutService CreateSkills(
            AdventurerParty party)
        {
            AdventurerSkillLoadoutService skills =
                new AdventurerSkillLoadoutService(
                    AdventurerSkillConfig.Load());
            skills.Restore(
                new AdventurerSkillLoadoutSaveData(),
                party);
            return skills;
        }

        private static EquipmentAcquisitionService CreateAcquisition(
            AdventurerParty party)
        {
            EquipmentAcquisitionService service =
                new EquipmentAcquisitionService(
                    party,
                    EquipmentFlowConfig.Load(),
                    new RogueSelectionRandom());
            service.AutoDismantleMaximum = null;
            return service;
        }

        private sealed class RogueSelectionRandom : IEquipmentRandom
        {
            private int floatIndex;
            private readonly float[] floats = { 0.99f, 0f };

            public float Next01()
            {
                float value = floats[floatIndex % floats.Length];
                floatIndex++;
                return value;
            }

            public int NextIndex(int exclusiveMaximum)
            {
                return exclusiveMaximum - 1;
            }
        }
    }
}
