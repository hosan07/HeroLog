using System;
using HeroLog.Combat;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class ForwardBattleSimulationTests
    {
        [Test]
        public void CurrentTarget_SelectsNearestRightSideMonster()
        {
            ForwardBattleSimulation simulation = CreateSimulation();

            Assert.That(simulation.HasCurrentTarget, Is.True);
            Assert.That(simulation.CurrentTarget.Id, Is.EqualTo(1));
            Assert.That(simulation.CurrentTarget.Side, Is.EqualTo(MonsterSide.Right));
        }

        [Test]
        public void Monsters_AreAlwaysOnRightSide()
        {
            ForwardBattleSimulation simulation = CreateSimulation();

            Assert.That(simulation.FirstMonster.Side, Is.EqualTo(MonsterSide.Right));
            Assert.That(simulation.SecondMonster.Side, Is.EqualTo(MonsterSide.Right));
            Assert.That(
                simulation.FirstMonster.NormalizedDistance,
                Is.LessThan(simulation.SecondMonster.NormalizedDistance));
        }

        [Test]
        public void HasMonsterInAttackRange_BecomesTrueAtBattleLine()
        {
            ForwardBattleSimulation simulation =
                CreateSimulation(attackIntervalSeconds: 10f);

            Assert.That(simulation.HasMonsterInAttackRange, Is.False);

            simulation.Advance(3.4f);

            Assert.That(simulation.HasMonsterInAttackRange, Is.True);
            Assert.That(
                simulation.FirstMonster.NormalizedDistance,
                Is.EqualTo(0.24f).Within(0.005f));
        }

        [Test]
        public void Advance_AfterDefeat_LeavesMonsterInDefeatedState()
        {
            ForwardBattleSimulation simulation = CreateSimulation();

            ForwardBattleStepResult result = simulation.Advance(1f);

            Assert.That(result.DefeatedMonsters, Is.EqualTo(1));
            Assert.That(result.LastHitMonsterId, Is.EqualTo(1));
            Assert.That(result.LastDefeatedMonsterId, Is.EqualTo(1));
            Assert.That(
                simulation.FirstMonster.LifecycleState,
                Is.EqualTo(MonsterLifecycleState.Defeated));
            Assert.That(simulation.FirstMonster.Health, Is.Zero);
        }

        [Test]
        public void CurrentTarget_ExcludesDefeatedMonster()
        {
            ForwardBattleSimulation simulation = CreateSimulation();

            simulation.Advance(1f);

            Assert.That(simulation.CurrentTarget.Id, Is.EqualTo(2));
            Assert.That(simulation.CurrentTarget.Side, Is.EqualTo(MonsterSide.Right));
        }

        [Test]
        public void Advance_AfterDefeatAndWait_RespawnsMonster()
        {
            ForwardBattleSimulation simulation = CreateSimulation();
            simulation.Advance(1f);

            simulation.Advance(0.3f);
            Assert.That(
                simulation.FirstMonster.LifecycleState,
                Is.EqualTo(MonsterLifecycleState.Respawning));

            ForwardBattleStepResult result = simulation.Advance(0.36f);

            Assert.That(result.LastRespawnedMonsterId, Is.EqualTo(1));
            Assert.That(result.WasMonsterRespawned(1), Is.True);
            Assert.That(result.WasMonsterRespawned(2), Is.False);
            Assert.That(
                simulation.FirstMonster.LifecycleState,
                Is.EqualTo(MonsterLifecycleState.Alive));
            Assert.That(simulation.FirstMonster.Health, Is.EqualTo(20));
            Assert.That(simulation.FirstMonster.Side, Is.EqualTo(MonsterSide.Right));
            Assert.That(
                simulation.FirstMonster.NormalizedDistance,
                Is.EqualTo(0.84f).Within(0.005f));
        }

        [Test]
        public void Advance_WhenBothMonstersDefeated_HasNoTarget()
        {
            ForwardBattleSimulation simulation =
                CreateSimulation(heroDamage: 20);

            ForwardBattleStepResult result = simulation.Advance(1f);

            Assert.That(result.AttackCount, Is.EqualTo(2));
            Assert.That(result.DefeatedMonsters, Is.EqualTo(2));
            Assert.That(simulation.HasCurrentTarget, Is.False);

            ForwardBattleStepResult waitingResult = simulation.Advance(0.1f);
            Assert.That(waitingResult.AttackCount, Is.Zero);
        }

        [Test]
        public void Advance_WhenBothMonstersRespawn_ReportsBothEvents()
        {
            ForwardBattleSimulation simulation =
                CreateSimulation(heroDamage: 20);
            simulation.Advance(1f);

            ForwardBattleStepResult result = simulation.Advance(0.66f);

            Assert.That(result.WasMonsterRespawned(1), Is.True);
            Assert.That(result.WasMonsterRespawned(2), Is.True);
        }

        [Test]
        public void Advance_AfterRequiredKills_AdvancesStage()
        {
            ForwardBattleSimulation simulation = CreateSimulation();

            simulation.Advance(1f);
            simulation.Advance(1f);
            ForwardBattleStepResult result = simulation.Advance(1f);

            Assert.That(result.StageAdvanced, Is.True);
            Assert.That(simulation.Stage, Is.EqualTo(2));
            Assert.That(simulation.KillsInStage, Is.Zero);
        }

        [Test]
        public void Advance_MovesOnlyAliveMonstersTowardHero()
        {
            ForwardBattleSimulation simulation = CreateSimulation();
            simulation.Advance(1f);
            float defeatedDistance = simulation.FirstMonster.NormalizedDistance;
            float aliveDistance = simulation.SecondMonster.NormalizedDistance;

            simulation.Advance(0.1f);

            Assert.That(
                simulation.FirstMonster.NormalizedDistance,
                Is.EqualTo(defeatedDistance));
            Assert.That(
                simulation.SecondMonster.NormalizedDistance,
                Is.LessThan(aliveDistance));
        }

        [Test]
        public void Advance_WithNegativeTime_Throws()
        {
            ForwardBattleSimulation simulation = CreateSimulation();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => simulation.Advance(-0.1f));
        }

        [Test]
        public void SetHeroDamage_ChangesDamageFromNextAttack()
        {
            ForwardBattleSimulation simulation = CreateSimulation();
            simulation.SetHeroDamage(20);

            ForwardBattleStepResult result = simulation.Advance(0.5f);

            Assert.That(simulation.HeroDamage, Is.EqualTo(20));
            Assert.That(result.DefeatedMonsters, Is.EqualTo(1));
            Assert.That(simulation.FirstMonster.Health, Is.Zero);
        }

        [Test]
        public void SetHeroDamage_WithNonPositiveValue_Throws()
        {
            ForwardBattleSimulation simulation = CreateSimulation();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => simulation.SetHeroDamage(0));
        }

        private static ForwardBattleSimulation CreateSimulation(
            int heroDamage = 10,
            float attackIntervalSeconds = 0.5f)
        {
            return new ForwardBattleSimulation(
                new BattleConfig(
                    heroDamage: heroDamage,
                    attackIntervalSeconds: attackIntervalSeconds,
                    baseMonsterHealth: 20,
                    monsterHealthPerStage: 5,
                    killsPerStage: 3));
        }
    }
}
