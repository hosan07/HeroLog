using HeroLog.UI;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests
{
    public sealed class HeroLogUiTokensTests
    {
        [Test]
        public void LayoutTokens_MatchC1Specification()
        {
            Assert.That(
                HeroLogUiTokens.TopResourceBarHeight,
                Is.EqualTo(66f));
            Assert.That(
                HeroLogUiTokens.BottomNavigationHeight,
                Is.EqualTo(76f));
            Assert.That(
                HeroLogUiTokens.ContentHorizontalPadding,
                Is.EqualTo(14f));
            Assert.That(
                HeroLogUiTokens.MinimumTouchSize,
                Is.EqualTo(44f));
        }

        [Test]
        public void ColorTokens_MatchC1Palette()
        {
            Assert.That(
                ColorUtility.ToHtmlStringRGB(HeroLogUiTokens.Ink),
                Is.EqualTo("233149"));
            Assert.That(
                ColorUtility.ToHtmlStringRGB(HeroLogUiTokens.Action),
                Is.EqualTo("FFC748"));
            Assert.That(
                ColorUtility.ToHtmlStringRGB(HeroLogUiTokens.Paper),
                Is.EqualTo("FFFDF7"));
            Assert.That(
                ColorUtility.ToHtmlStringRGB(HeroLogUiTokens.Violet),
                Is.EqualTo("8D7BF0"));
        }

        [Test]
        public void TypographyTokens_MatchC1Scale()
        {
            Assert.That(HeroLogTypography.Caption.Size, Is.EqualTo(10));
            Assert.That(HeroLogTypography.Label.Size, Is.EqualTo(11));
            Assert.That(HeroLogTypography.Body.Size, Is.EqualTo(12));
            Assert.That(HeroLogTypography.Subtitle.Size, Is.EqualTo(14));
            Assert.That(HeroLogTypography.Title.Size, Is.EqualTo(22));
            Assert.That(HeroLogTypography.Number.Size, Is.EqualTo(28));
        }

        [TestCase(HeroLogNavigationTab.Growth)]
        [TestCase(HeroLogNavigationTab.Equipment)]
        [TestCase(HeroLogNavigationTab.Adventure)]
        [TestCase(HeroLogNavigationTab.Dungeon)]
        [TestCase(HeroLogNavigationTab.Shop)]
        public void Navigation_HasExactlyOneActiveTab(
            HeroLogNavigationTab tab)
        {
            HeroLogNavigationState state =
                new HeroLogNavigationState(tab);
            int active = 0;
            for (int index = 0; index < 5; index++)
            {
                if (state.IsActive((HeroLogNavigationTab)index))
                {
                    active++;
                }
            }

            Assert.That(active, Is.EqualTo(1));
            Assert.That(state.ActiveCount, Is.EqualTo(1));
        }

        [Test]
        public void ResourceSnapshot_FormatsRuntimeValues()
        {
            TopResourceBarSnapshot snapshot =
                new TopResourceBarSnapshot(
                    4,
                    true,
                    46612,
                    53172,
                    320);

            Assert.That(
                snapshot.PartyMeta,
                Is.EqualTo("파티 4명 · 대표 펫 1"));
            Assert.That(
                snapshot.PartyPowerText,
                Is.EqualTo("파티 전투력\n46,612"));
            Assert.That(snapshot.GoldText, Is.EqualTo("● 53,172"));
            Assert.That(snapshot.DiamondText, Is.EqualTo("◆ 320"));
        }

        [Test]
        public void ComponentMinimums_AreTouchSafe()
        {
            Assert.That(
                HeroLogUiTokens.MinimumTouchSize,
                Is.GreaterThanOrEqualTo(44f));
            Assert.That(
                HeroLogUiTokens.AdventureIconSize,
                Is.GreaterThanOrEqualTo(43f));
            Assert.That(
                HeroLogUiTokens.BrandBadgeSize,
                Is.EqualTo(37f));
        }
    }
}
