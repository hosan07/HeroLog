using System;
using HeroLog.Combat;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class DualLaneBattleSimulationTests
    {
        [Test]
        public void CurrentTarget_SelectsNearestMonster()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();

            Assert.That(simulation.CurrentTarget.Side, Is.EqualTo(MonsterSide.Left));
        }

        [Test]
        public void Advance_AfterDefeat_RespawnsTargetAndChangesNearestSide()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();

            DualLaneBattleStepResult result = simulation.Advance(1f);

            Assert.That(result.DefeatedMonsters, Is.EqualTo(1));
            Assert.That(result.LastTargetId, Is.EqualTo(1));
            Assert.That(simulation.LeftMonster.NormalizedDistance, Is.EqualTo(1f));
            Assert.That(simulation.CurrentTarget.Side, Is.EqualTo(MonsterSide.Right));
        }

        [Test]
        public void Advance_AfterRequiredKills_AdvancesStage()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();

            DualLaneBattleStepResult result = simulation.Advance(3f);

            Assert.That(result.DefeatedMonsters, Is.EqualTo(3));
            Assert.That(result.StageAdvanced, Is.True);
            Assert.That(simulation.Stage, Is.EqualTo(2));
            Assert.That(simulation.KillsInStage, Is.Zero);
        }

        [Test]
        public void Advance_MovesBothMonstersTowardHero()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();
            float leftStart = simulation.LeftMonster.NormalizedDistance;
            float rightStart = simulation.RightMonster.NormalizedDistance;

            simulation.Advance(0.1f);

            Assert.That(simulation.LeftMonster.NormalizedDistance, Is.LessThan(leftStart));
            Assert.That(simulation.RightMonster.NormalizedDistance, Is.LessThan(rightStart));
        }

        [Test]
        public void Advance_WithNegativeTime_Throws()
        {
            DualLaneBattleSimulation simulation = CreateSimulation();

            Assert.Throws<ArgumentOutOfRangeException>(() => simulation.Advance(-0.1f));
        }

        private static DualLaneBattleSimulation CreateSimulation()
        {
            return new DualLaneBattleSimulation(
                new BattleConfig(
                    heroDamage: 10,
                    attackIntervalSeconds: 0.5f,
                    baseMonsterHealth: 20,
                    monsterHealthPerStage: 5,
                    killsPerStage: 3));
        }
    }
}
