using System;
using HeroLog.Combat;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class BossBattleSimulationTests
    {
        [Test]
        public void Config_LoadsStage10ForestWardenValues()
        {
            Stage10BossConfig config = Stage10BossConfig.Load();

            Assert.That(config.stageNumber, Is.EqualTo(10));
            Assert.That(config.stageId, Is.EqualTo("2-10"));
            Assert.That(config.bossName, Is.EqualTo("숲지기 골렘"));
            Assert.That(config.battleDurationSeconds, Is.EqualTo(30f));
            Assert.That(config.maxHealth, Is.EqualTo(900));
        }

        [Test]
        public void Start_RestoresFullHealthAndThirtySeconds()
        {
            BossBattleSimulation battle = CreateBattle();

            battle.Start();

            Assert.That(battle.Outcome, Is.EqualTo(BossBattleOutcome.Active));
            Assert.That(battle.CurrentHealth, Is.EqualTo(900));
            Assert.That(battle.TimeRemainingSeconds, Is.EqualTo(30f));
        }

        [Test]
        public void Advance_DealsDamageAtConfiguredAttackInterval()
        {
            BossBattleSimulation battle = CreateBattle();
            battle.Start();

            BossBattleStepResult result = battle.Advance(1.1f, 25);

            Assert.That(result.AttackCount, Is.EqualTo(2));
            Assert.That(result.DamageDealt, Is.EqualTo(50));
            Assert.That(battle.CurrentHealth, Is.EqualTo(850));
            Assert.That(
                battle.TimeRemainingSeconds,
                Is.EqualTo(28.9f).Within(0.001f));
        }

        [Test]
        public void Advance_WithLivingBossAtZeroTime_TimesOutOnce()
        {
            BossBattleSimulation battle = CreateBattle();
            battle.Start();

            BossBattleStepResult first = battle.Advance(30f, 1);
            BossBattleStepResult second = battle.Advance(1f, 1);

            Assert.That(first.TimedOut, Is.True);
            Assert.That(first.BossDefeated, Is.False);
            Assert.That(
                battle.Outcome,
                Is.EqualTo(BossBattleOutcome.TimedOut));
            Assert.That(second.OutcomeChanged, Is.False);
        }

        [Test]
        public void Advance_KillingBossBeforeLimit_Wins()
        {
            BossBattleSimulation battle = CreateBattle();
            battle.Start();

            BossBattleStepResult result = battle.Advance(0.55f, 900);

            Assert.That(result.BossDefeated, Is.True);
            Assert.That(result.TimedOut, Is.False);
            Assert.That(
                battle.Outcome,
                Is.EqualTo(BossBattleOutcome.Victory));
        }

        [Test]
        public void Advance_KillAtExactTimeBoundary_PrioritizesVictory()
        {
            Stage10BossConfig config = CreateConfig();
            config.maxHealth = 100;
            config.battleDurationSeconds = 0.55f;
            BossBattleSimulation battle = new BossBattleSimulation(config);
            battle.Start();

            BossBattleStepResult result = battle.Advance(0.55f, 100);

            Assert.That(battle.TimeRemainingSeconds, Is.EqualTo(0f));
            Assert.That(result.BossDefeated, Is.True);
            Assert.That(result.TimedOut, Is.False);
            Assert.That(
                battle.Outcome,
                Is.EqualTo(BossBattleOutcome.Victory));
        }

        [Test]
        public void Reset_AfterOutcome_ReturnsToInactiveFullState()
        {
            BossBattleSimulation battle = CreateBattle();
            battle.Start();
            battle.Advance(30f, 1);

            battle.Reset();

            Assert.That(
                battle.Outcome,
                Is.EqualTo(BossBattleOutcome.Inactive));
            Assert.That(battle.CurrentHealth, Is.EqualTo(900));
            Assert.That(battle.TimeRemainingSeconds, Is.EqualTo(30f));
        }

        [Test]
        public void Advance_RejectsNegativeDeltaAndDamage()
        {
            BossBattleSimulation battle = CreateBattle();
            battle.Start();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => battle.Advance(-0.1f, 1));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => battle.Advance(0.1f, -1));
        }

        private static BossBattleSimulation CreateBattle()
        {
            return new BossBattleSimulation(CreateConfig());
        }

        private static Stage10BossConfig CreateConfig()
        {
            return new Stage10BossConfig
            {
                stageNumber = 10,
                stageId = "2-10",
                bossId = "monster.forestWardenGolem",
                bossName = "숲지기 골렘",
                maxHealth = 900,
                battleDurationSeconds = 30f,
                partyAttackIntervalSeconds = 0.55f,
                bossAttackDamage = 14
            };
        }
    }
}
