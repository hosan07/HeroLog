using System;
using HeroLog.Party;
using HeroLog.Save;
using HeroLog.Skills;
using NUnit.Framework;

namespace HeroLog.Tests.EditMode
{
    public sealed class AdventurerSkillLoadoutTests
    {
        private AdventurerSkillConfig config;

        [SetUp]
        public void SetUp()
        {
            config = AdventurerSkillConfig.Load();
        }

        [Test]
        public void Config_ContainsAllFourAdventurerSkillSets()
        {
            Assert.That(config.skills, Has.Length.EqualTo(12));
            Assert.That(
                config.GetSkill("warrior_whirlwind").level,
                Is.EqualTo(3));
            Assert.That(
                config.GetSkill("archer_piercing_arrow")
                    .damageMultiplier,
                Is.EqualTo(1.8f).Within(0.001f));
            Assert.That(
                config.GetSkill("warrior_taunt")
                    .effectDurationSeconds,
                Is.EqualTo(6f));
            Assert.That(
                config.GetSkill("rogue_shadow_assault")
                    .damageMultiplier,
                Is.EqualTo(2.4f).Within(0.001f));
        }

        [Test]
        public void NewOwnedHeroes_ReceiveTheirDefaultSkills()
        {
            AdventurerParty party = CreateParty(1, 1);
            AdventurerSkillLoadoutService service = CreateService(party);

            Assert.That(
                service.GetEquippedSkill(
                    AdventurerClass.Warrior).skillId,
                Is.EqualTo("warrior_whirlwind"));
            Assert.That(
                service.GetEquippedSkill(
                    AdventurerClass.Archer).skillId,
                Is.EqualTo("archer_piercing_arrow"));
        }

        [Test]
        public void SkillUnlocks_FollowExactHeroLevels()
        {
            AdventurerParty party = CreateParty(10, 15);
            AdventurerSkillLoadoutService service = CreateService(party);

            AdventurerSkillSnapshot[] warrior =
                service.GetSkills(AdventurerClass.Warrior, party);
            AdventurerSkillSnapshot[] archer =
                service.GetSkills(AdventurerClass.Archer, party);

            Assert.That(
                Find(warrior, "warrior_guard_stance").IsUnlocked,
                Is.True);
            Assert.That(
                Find(warrior, "warrior_taunt").IsUnlocked,
                Is.False);
            Assert.That(
                Find(archer, "archer_hawkeye").IsUnlocked,
                Is.True);
            Assert.That(
                Find(archer, "archer_wind_trap").IsUnlocked,
                Is.False);
        }

        [Test]
        public void InvalidEquippedSkill_FallsBackWithoutResettingHero()
        {
            AdventurerParty party = CreateParty(10, 15);
            AdventurerSkillLoadoutService service =
                new AdventurerSkillLoadoutService(config);
            service.Restore(
                new AdventurerSkillLoadoutSaveData
                {
                    adventurerSkillLoadouts = new[]
                    {
                        new AdventurerSkillLoadoutSaveRecord
                        {
                            heroId = AdventurerClass.Archer.ToString(),
                            equippedSkillId = "deleted_skill",
                            unlockedSkillIds =
                                new[] { "deleted_skill" }
                        }
                    }
                },
                party);

            Assert.That(
                service.GetEquippedSkill(
                    AdventurerClass.Archer).skillId,
                Is.EqualTo("archer_piercing_arrow"));
            Assert.That(
                party.GetSnapshot(AdventurerClass.Archer).Level,
                Is.EqualTo(15));
        }

        [Test]
        public void SkillBar_UsesDeployedOrderThenLockedPlaceholders()
        {
            AdventurerParty party = CreateParty(1, 1);
            AdventurerSkillLoadoutService service = CreateService(party);

            AdventurerClass[] order = service.GetSkillBarOrder(party);

            Assert.That(order, Is.EqualTo(new[]
            {
                AdventurerClass.Warrior,
                AdventurerClass.Archer,
                AdventurerClass.Mage,
                AdventurerClass.Rogue
            }));
        }

        [TestCase(SkillBattleContext.Boss)]
        [TestCase(SkillBattleContext.EquipmentDungeon)]
        public void Equip_IsBlockedOutsideMainWave(
            SkillBattleContext context)
        {
            AdventurerParty party = CreateParty(10, 15);
            AdventurerSkillLoadoutService service = CreateService(party);

            SkillEquipResult result = service.TryEquip(
                AdventurerClass.Warrior,
                "warrior_guard_stance",
                context,
                party);

            Assert.That(
                result.Status,
                Is.EqualTo(SkillEquipStatus.ContextBlocked));
        }

        [Test]
        public void Equip_InMainWaveStartsFullCooldown()
        {
            AdventurerParty party = CreateParty(10, 15);
            AdventurerSkillLoadoutService service = CreateService(party);

            SkillEquipResult result = service.TryEquip(
                AdventurerClass.Warrior,
                "warrior_guard_stance",
                SkillBattleContext.MainWave,
                party);

            Assert.That(result.Succeeded, Is.True);
            Assert.That(
                service.GetRuntime(
                    "warrior_guard_stance").CooldownRemaining,
                Is.EqualTo(12f));
        }

        [Test]
        public void IncapacitatedHero_CooldownContinuesWithoutActivation()
        {
            AdventurerParty party = CreateParty(10, 15);
            AdventurerSkillLoadoutService service = CreateService(party);
            service.TryEquip(
                AdventurerClass.Warrior,
                "warrior_guard_stance",
                SkillBattleContext.MainWave,
                party);

            SkillActivation[] activations = service.Advance(
                12f,
                SkillBattleContext.MainWave,
                party,
                hero => hero != AdventurerClass.Warrior,
                _ => 0.5f,
                hasTarget: true);

            Assert.That(
                activations,
                Has.None.Matches<SkillActivation>(
                    value => value.AdventurerClass ==
                        AdventurerClass.Warrior));
            Assert.That(
                service.GetRuntime(
                    "warrior_guard_stance").IsReady,
                Is.True);
        }

        [Test]
        public void Guard_ActivatesOnlyAtSixtyPercentOrLower()
        {
            AdventurerParty party = CreateParty(10, 15);
            AdventurerSkillLoadoutService service = CreateService(party);
            service.TryEquip(
                AdventurerClass.Warrior,
                "warrior_guard_stance",
                SkillBattleContext.MainWave,
                party);

            Assert.That(
                service.Advance(
                    12f,
                    SkillBattleContext.MainWave,
                    party,
                    _ => true,
                    _ => 0.61f,
                    true),
                Has.None.Matches<SkillActivation>(
                    value => value.Skill.skillId ==
                        "warrior_guard_stance"));
            Assert.That(
                service.Advance(
                    0f,
                    SkillBattleContext.MainWave,
                    party,
                    _ => true,
                    _ => 0.60f,
                    true),
                Has.Exactly(1).Matches<SkillActivation>(
                    value => value.Skill.skillId ==
                        "warrior_guard_stance"));
        }

        [Test]
        public void Hawkeye_ActivatesOnlyInBossContext()
        {
            AdventurerParty party = CreateParty(10, 15);
            AdventurerSkillLoadoutService service = CreateService(party);
            service.TryEquip(
                AdventurerClass.Archer,
                "archer_hawkeye",
                SkillBattleContext.MainWave,
                party);

            Assert.That(
                service.Advance(
                    14f,
                    SkillBattleContext.MainWave,
                    party,
                    _ => true,
                    _ => 1f,
                    true),
                Has.None.Matches<SkillActivation>(
                    value => value.Skill.skillId ==
                        "archer_hawkeye"));
            Assert.That(
                service.Advance(
                    0f,
                    SkillBattleContext.Boss,
                    party,
                    _ => true,
                    _ => 1f,
                    true),
                Has.Exactly(1).Matches<SkillActivation>(
                    value => value.Skill.skillId ==
                        "archer_hawkeye"));
        }

        [Test]
        public void CaptureRestore_PreservesIndependentEquippedSkills()
        {
            AdventurerParty party = CreateParty(10, 15);
            AdventurerSkillLoadoutService service = CreateService(party);
            service.TryEquip(
                AdventurerClass.Warrior,
                "warrior_guard_stance",
                SkillBattleContext.MainWave,
                party);
            service.TryEquip(
                AdventurerClass.Archer,
                "archer_hawkeye",
                SkillBattleContext.MainWave,
                party);

            AdventurerSkillLoadoutService restored =
                new AdventurerSkillLoadoutService(config);
            restored.Restore(service.Capture(), party);

            Assert.That(
                restored.GetEquippedSkill(
                    AdventurerClass.Warrior).skillId,
                Is.EqualTo("warrior_guard_stance"));
            Assert.That(
                restored.GetEquippedSkill(
                    AdventurerClass.Archer).skillId,
                Is.EqualTo("archer_hawkeye"));
        }

        [Test]
        public void Migrator_V4ToV5CreatesSafeSkillDefaults()
        {
            HeroLogSaveData data = HeroLogInitialSaveFactory.Create(
                "test",
                DateTimeOffset.UtcNow);
            data.schemaVersion = 4;
            data.progress.skills = null;

            bool migrated = new HeroLogSaveMigrator().TryMigrate(
                data,
                out HeroLogSaveData result,
                out string error);

            Assert.That(migrated, Is.True, error);
            Assert.That(
                result.schemaVersion,
                Is.EqualTo(HeroLogSaveMigrator.CurrentSchemaVersion));
            Assert.That(result.progress.skills, Is.Not.Null);
            Assert.That(
                result.progress.skills.adventurerSkillLoadouts,
                Is.Empty);
        }

        [Test]
        public void SkillRuntime_IsNotIncludedInSaveData()
        {
            AdventurerParty party = CreateParty(10, 15);
            AdventurerSkillLoadoutService service = CreateService(party);
            service.TryEquip(
                AdventurerClass.Warrior,
                "warrior_guard_stance",
                SkillBattleContext.MainWave,
                party);

            AdventurerSkillLoadoutService restored =
                new AdventurerSkillLoadoutService(config);
            restored.Restore(service.Capture(), party);

            Assert.That(
                restored.GetRuntime(
                    "warrior_guard_stance").CooldownRemaining,
                Is.Zero);
        }

        [Test]
        public void PartyProtection_ExposesForcedTargetAndReduction()
        {
            AdventurerParty party = CreateParty(25, 30);
            AdventurerSkillLoadoutService service = CreateService(party);
            service.TryEquip(
                AdventurerClass.Warrior,
                "warrior_taunt",
                SkillBattleContext.MainWave,
                party);
            service.Advance(
                16f,
                SkillBattleContext.MainWave,
                party,
                _ => true,
                _ => 1f,
                true);

            Assert.That(
                service.GetForcedTarget(),
                Is.EqualTo(AdventurerClass.Warrior));
            Assert.That(
                service.GetIncomingDamageMultiplier(
                    AdventurerClass.Archer),
                Is.EqualTo(0.85f).Within(0.001f));
        }

        private AdventurerSkillLoadoutService CreateService(
            AdventurerParty party)
        {
            AdventurerSkillLoadoutService service =
                new AdventurerSkillLoadoutService(config);
            service.Restore(
                new AdventurerSkillLoadoutSaveData(),
                party);
            return service;
        }

        private static AdventurerParty CreateParty(
            int warriorLevel,
            int archerLevel)
        {
            AdventurerParty party = new AdventurerParty();
            party.RestorePartyState(
                new AdventurerPartySaveData
                {
                    adventurers = new[]
                    {
                        Record(
                            AdventurerClass.Warrior,
                            warriorLevel),
                        Record(
                            AdventurerClass.Archer,
                            archerLevel)
                    }
                });
            return party;
        }

        private static AdventurerProgressSaveRecord Record(
            AdventurerClass adventurerClass,
            int level)
        {
            return new AdventurerProgressSaveRecord
            {
                adventurerClass = adventurerClass.ToString(),
                level = level,
                isUnlocked = true,
                isDeployed = true,
                formationPosition =
                    adventurerClass == AdventurerClass.Warrior
                        ? PartyFormationPosition.Front.ToString()
                        : PartyFormationPosition.Back.ToString()
            };
        }

        private static AdventurerSkillSnapshot Find(
            AdventurerSkillSnapshot[] skills,
            string skillId)
        {
            for (int index = 0; index < skills.Length; index++)
            {
                if (skills[index].Definition.skillId == skillId)
                {
                    return skills[index];
                }
            }

            Assert.Fail($"스킬을 찾을 수 없습니다: {skillId}");
            return default;
        }
    }
}
