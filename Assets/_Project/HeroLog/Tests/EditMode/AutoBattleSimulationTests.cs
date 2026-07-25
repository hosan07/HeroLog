using System;
using HeroLog.Combat;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class AutoBattleSimulationTests
    {
        [Test]
        public void Advance_BeforeAttackInterval_DoesNotDamageMonster()
        {
            AutoBattleSimulation simulation = CreateSimulation();

            BattleStepResult result = simulation.Advance(0.49f);

            Assert.That(result.AttackCount, Is.Zero);
            Assert.That(simulation.MonsterHealth, Is.EqualTo(20));
        }

        [Test]
        public void Advance_AfterEnoughAttacks_DefeatsMonster()
        {
            AutoBattleSimulation simulation = CreateSimulation();

            BattleStepResult result = simulation.Advance(1f);

            Assert.That(result.AttackCount, Is.EqualTo(2));
            Assert.That(result.DefeatedMonsters, Is.EqualTo(1));
            Assert.That(simulation.TotalKills, Is.EqualTo(1));
            Assert.That(simulation.MonsterHealth, Is.EqualTo(20));
        }

        [Test]
        public void Advance_AfterRequiredKills_AdvancesStage()
        {
            AutoBattleSimulation simulation = CreateSimulation();

            BattleStepResult result = simulation.Advance(3f);

            Assert.That(result.DefeatedMonsters, Is.EqualTo(3));
            Assert.That(result.StageAdvanced, Is.True);
            Assert.That(simulation.Stage, Is.EqualTo(2));
            Assert.That(simulation.KillsInStage, Is.Zero);
            Assert.That(simulation.MonsterMaxHealth, Is.EqualTo(25));
        }

        [Test]
        public void Advance_WithNegativeTime_Throws()
        {
            AutoBattleSimulation simulation = CreateSimulation();

            Assert.Throws<ArgumentOutOfRangeException>(() => simulation.Advance(-0.1f));
        }

        private static AutoBattleSimulation CreateSimulation()
        {
            return new AutoBattleSimulation(
                new BattleConfig(
                    heroDamage: 10,
                    attackIntervalSeconds: 0.5f,
                    baseMonsterHealth: 20,
                    monsterHealthPerStage: 5,
                    killsPerStage: 3));
        }
    }
}
