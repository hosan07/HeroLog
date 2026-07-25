using System;
using HeroLog.Combat;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class DualLaneBattleSimulationTests
    {
        [Test]
        public void CurrentTarget_SelectsNearestAliveMonster()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();

            Assert.That(simulation.HasCurrentTarget, Is.True);
            Assert.That(simulation.CurrentTarget.Side, Is.EqualTo(MonsterSide.Left));
        }

        [Test]
        public void Advance_AfterDefeat_LeavesMonsterInDefeatedState()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();

            DualLaneBattleStepResult result = simulation.Advance(1f);

            Assert.That(result.DefeatedMonsters, Is.EqualTo(1));
            Assert.That(result.LastHitMonsterId, Is.EqualTo(1));
            Assert.That(result.LastDefeatedMonsterId, Is.EqualTo(1));
            Assert.That(
                simulation.LeftMonster.LifecycleState,
                Is.EqualTo(MonsterLifecycleState.Defeated));
            Assert.That(simulation.LeftMonster.Health, Is.Zero);
        }

        [Test]
        public void CurrentTarget_ExcludesDefeatedMonster()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();

            simulation.Advance(1f);

            Assert.That(simulation.CurrentTarget.Side, Is.EqualTo(MonsterSide.Right));
        }

        [Test]
        public void Advance_AfterDefeatAndWait_RespawnsMonster()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();
            simulation.Advance(1f);

            simulation.Advance(0.3f);
            Assert.That(
                simulation.LeftMonster.LifecycleState,
                Is.EqualTo(MonsterLifecycleState.Respawning));

            DualLaneBattleStepResult result = simulation.Advance(0.36f);

            Assert.That(result.LastRespawnedMonsterId, Is.EqualTo(1));
            Assert.That(result.WasMonsterRespawned(1), Is.True);
            Assert.That(result.WasMonsterRespawned(2), Is.False);
            Assert.That(
                simulation.LeftMonster.LifecycleState,
                Is.EqualTo(MonsterLifecycleState.Alive));
            Assert.That(simulation.LeftMonster.Health, Is.EqualTo(20));
        }

        [Test]
        public void Advance_WhenBothMonstersDefeated_HasNoTarget()
        {
            DualLaneBattleSimulation simulation =
                CreateSimulation(heroDamage: 20);

            DualLaneBattleStepResult result = simulation.Advance(1f);

            Assert.That(result.AttackCount, Is.EqualTo(2));
            Assert.That(result.DefeatedMonsters, Is.EqualTo(2));
            Assert.That(simulation.HasCurrentTarget, Is.False);

            DualLaneBattleStepResult waitingResult = simulation.Advance(0.1f);
            Assert.That(waitingResult.AttackCount, Is.Zero);
        }

        [Test]
        public void Advance_WhenBothMonstersRespawn_ReportsBothEvents()
        {
            DualLaneBattleSimulation simulation =
                CreateSimulation(heroDamage: 20);
            simulation.Advance(1f);

            DualLaneBattleStepResult result = simulation.Advance(0.66f);

            Assert.That(result.WasMonsterRespawned(1), Is.True);
            Assert.That(result.WasMonsterRespawned(2), Is.True);
        }

        [Test]
        public void Advance_AfterRequiredKills_AdvancesStage()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();

            simulation.Advance(1f);
            simulation.Advance(1f);
            DualLaneBattleStepResult result = simulation.Advance(1f);

            Assert.That(result.StageAdvanced, Is.True);
            Assert.That(simulation.Stage, Is.EqualTo(2));
            Assert.That(simulation.KillsInStage, Is.Zero);
        }

        [Test]
        public void Advance_MovesOnlyAliveMonstersTowardHero()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();
            simulation.Advance(1f);
            float defeatedDistance = simulation.LeftMonster.NormalizedDistance;
            float aliveDistance = simulation.RightMonster.NormalizedDistance;

            simulation.Advance(0.1f);

            Assert.That(
                simulation.LeftMonster.NormalizedDistance,
                Is.EqualTo(defeatedDistance));
            Assert.That(
                simulation.RightMonster.NormalizedDistance,
                Is.LessThan(aliveDistance));
        }

        [Test]
        public void Advance_WithNegativeTime_Throws()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => simulation.Advance(-0.1f));
        }

        private static DualLaneBattleSimulation CreateSimulation(
            int heroDamage = 10)
        {
            return new DualLaneBattleSimulation(
                new BattleConfig(
                    heroDamage: heroDamage,
                    attackIntervalSeconds: 0.5f,
                    baseMonsterHealth: 20,
                    monsterHealthPerStage: 5,
                    killsPerStage: 3));
        }
    }
}
