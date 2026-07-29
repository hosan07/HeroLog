using HeroLog.UI;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests
{
    public sealed class SkillUiVisualFactoryTests
    {
        [TestCase("skill_warrior_whirlwind")]
        [TestCase("skill_warrior_guard_stance")]
        [TestCase("skill_warrior_taunt")]
        [TestCase("skill_archer_piercing_arrow")]
        [TestCase("skill_archer_hawkeye")]
        [TestCase("skill_archer_wind_trap")]
        public void LoadSkillIcon_ProvidesVisibleFallback(
            string resourceId)
        {
            Sprite sprite =
                SkillUiVisualFactory.LoadSkillIcon(resourceId);

            Assert.That(sprite, Is.Not.Null);
            Assert.That(sprite.texture, Is.Not.Null);
            Assert.That(sprite.texture.width, Is.GreaterThanOrEqualTo(64));
            Assert.That(sprite.name, Does.Contain(resourceId));
        }

        [Test]
        public void GuardFallback_UsesDedicatedShieldSprite()
        {
            Sprite guard = SkillUiVisualFactory.GetFallbackIcon(
                "skill_warrior_guard_stance");
            Sprite whirlwind = SkillUiVisualFactory.GetFallbackIcon(
                "skill_warrior_whirlwind");

            Assert.That(guard, Is.Not.SameAs(whirlwind));
            Assert.That(guard.name, Does.Contain("guard_stance"));
        }

        [Test]
        public void SharedShapeSprites_AreCached()
        {
            Sprite firstCard = SkillUiVisualFactory.RoundedRectangle;
            Sprite secondCard = SkillUiVisualFactory.RoundedRectangle;
            Sprite firstCircle = SkillUiVisualFactory.Circle;
            Sprite secondCircle = SkillUiVisualFactory.Circle;

            Assert.That(secondCard, Is.SameAs(firstCard));
            Assert.That(secondCircle, Is.SameAs(firstCircle));
            Assert.That(firstCard.border.x, Is.GreaterThan(0f));
        }

        [Test]
        public void DestroyedFallback_IsRecreatedSafely()
        {
            Sprite first = SkillUiVisualFactory.GetFallbackIcon(
                "capture_lifecycle");
            Object.DestroyImmediate(first);

            Sprite recreated = SkillUiVisualFactory.GetFallbackIcon(
                "capture_lifecycle");

            Assert.That(recreated, Is.Not.Null);
            Assert.That(recreated.texture, Is.Not.Null);
        }
    }
}
