using HeroLog.Party;
using HeroLog.UI;
using NUnit.Framework;
using UnityEngine;

namespace HeroLog.Tests
{
    public sealed class HeroLogAdventurerManagementVisualSyncTests
    {
        [Test]
        public void MageRecruitment_MatchesApprovedCopy()
        {
            RecruitmentPresentation view =
                HeroLogAdventurerManagementVisualSync.GetRecruitment(
                    AdventurerClass.Mage);

            Assert.That(view.PartySlot, Is.EqualTo(3));
            Assert.That(view.RequiredStage, Is.EqualTo(20));
            Assert.That(view.Cost, Is.EqualTo(10000));
            Assert.That(view.HeroName, Is.EqualTo("별빛 · 마법사"));
            Assert.That(view.Placement, Is.EqualTo("파티 3번 · 후열"));
            Assert.That(view.DefaultSkill, Is.EqualTo("별빛 폭발"));
            Assert.That(view.Action, Is.EqualTo("10,000 골드로 파티 합류"));
        }

        [Test]
        public void RogueRecruitment_MatchesApprovedCopy()
        {
            RecruitmentPresentation view =
                HeroLogAdventurerManagementVisualSync.GetRecruitment(
                    AdventurerClass.Rogue);

            Assert.That(view.PartySlot, Is.EqualTo(4));
            Assert.That(view.RequiredStage, Is.EqualTo(40));
            Assert.That(view.Cost, Is.EqualTo(30000));
            Assert.That(view.HeroName, Is.EqualTo("밤그림자 · 도적"));
            Assert.That(view.Placement, Is.EqualTo("파티 4번 · 전열"));
            Assert.That(view.DefaultSkill, Is.EqualTo("그림자 습격"));
            Assert.That(view.Action, Is.EqualTo("30,000 골드로 파티 합류"));
        }

        [TestCase(AdventurerClass.Mage, 141, 123, 240)]
        [TestCase(AdventurerClass.Rogue, 85, 201, 154)]
        public void ClassAccent_UsesApprovedToken(
            AdventurerClass adventurerClass,
            byte red,
            byte green,
            byte blue)
        {
            Assert.That(
                HeroLogAdventurerManagementVisualSync.GetClassAccent(
                    adventurerClass),
                Is.EqualTo(new Color32(red, green, blue, 255)));
        }

        [Test]
        public void ApprovedDimensions_MeetTouchAndArtMinimums()
        {
            Assert.That(
                HeroLogAdventurerManagementVisualSync
                    .RecruitmentConditionHeight,
                Is.GreaterThanOrEqualTo(44f));
            Assert.That(
                HeroLogAdventurerManagementVisualSync
                    .RecruitmentActionHeight,
                Is.GreaterThanOrEqualTo(44f));
            Assert.That(
                HeroLogAdventurerManagementVisualSync
                    .GrowthPortraitSize,
                Is.GreaterThanOrEqualTo(128f));
            Assert.That(
                HeroLogAdventurerManagementVisualSync
                    .EquipmentIconSize,
                Is.InRange(40f, 44f));
        }

        [TestCase(88f, 76f, true)]
        [TestCase(87.9f, 76f, false)]
        public void BottomNavigationGap_IsTwelvePixels(
            float contentBottom,
            float navigationTop,
            bool expected)
        {
            Assert.That(
                HeroLogAdventurerManagementVisualSync
                    .HasRequiredBottomGap(
                        contentBottom,
                        navigationTop),
                Is.EqualTo(expected));
        }

        [Test]
        public void MissionScroll_DoesNotMoveChrome()
        {
            Rect card = new Rect(20f, 54f, 350f, 730f);
            Rect tabs = new Rect(34f, 610f, 322f, 44f);
            Rect action = new Rect(34f, 66f, 322f, 44f);

            Assert.That(
                HeroLogAdventurerManagementVisualSync
                    .IsMissionChromeFixed(
                        card,
                        card,
                        tabs,
                        tabs,
                        action,
                        action),
                Is.True);
        }

        [Test]
        public void EquipmentPortrait_DoesNotOverlapRingSlots()
        {
            Rect portrait = new Rect(-60f, -36f, 120f, 120f);
            Rect[] slots =
            {
                new Rect(-156f, 28f, 56f, 56f),
                new Rect(100f, 28f, 56f, 56f),
                new Rect(-156f, -28f, 56f, 56f),
                new Rect(100f, -28f, 56f, 56f),
                new Rect(-156f, -84f, 56f, 56f),
                new Rect(100f, -84f, 56f, 56f),
                new Rect(-98f, -110f, 56f, 56f),
                new Rect(-28f, -110f, 56f, 56f),
                new Rect(42f, -110f, 56f, 56f)
            };

            for (int index = 0; index < slots.Length; index++)
            {
                Assert.That(
                    HeroLogAdventurerManagementVisualSync.Overlaps(
                        portrait,
                        slots[index]),
                    Is.False,
                    $"slot {index}");
            }
        }
    }
}
