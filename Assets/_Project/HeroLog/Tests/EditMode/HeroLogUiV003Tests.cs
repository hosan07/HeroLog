using HeroLog.Party;
using HeroLog.UI;
using NUnit.Framework;

namespace HeroLog.Tests
{
    public sealed class HeroLogUiV003Tests
    {
        [Test]
        public void KoreanCopy_UsesFinalUiV003Terms()
        {
            Assert.That(
                HeroLogLocalization.Get(HeroLogTextKey.AutoBattle),
                Is.EqualTo("자동 전투"));
            Assert.That(
                HeroLogLocalization.Get(HeroLogTextKey.UnlockRequired),
                Is.EqualTo("해금 필요"));
            Assert.That(
                HeroLogLocalization.Get(HeroLogTextKey.Equip),
                Is.EqualTo("장착하기"));
            Assert.That(
                HeroLogLocalization.RarityName(EquipmentRarity.Mythic),
                Is.EqualTo("신화"));
        }

        [Test]
        public void EquipmentVisualOrder_MatchesDesignCatalogV003()
        {
            EquipmentSlot[] slots =
            {
                EquipmentSlot.Weapon,
                EquipmentSlot.Offhand,
                EquipmentSlot.Head,
                EquipmentSlot.Chest,
                EquipmentSlot.Legs,
                EquipmentSlot.Gloves,
                EquipmentSlot.Boots,
                EquipmentSlot.Necklace,
                EquipmentSlot.Ring
            };
            string[] expected =
            {
                "무기",
                "보조",
                "모자",
                "상의",
                "하의",
                "장갑",
                "신발",
                "목걸이",
                "반지"
            };

            for (int index = 0; index < slots.Length; index++)
            {
                Assert.That(
                    HeroLogLocalization.SlotName(slots[index]),
                    Is.EqualTo(expected[index]));
            }
        }

        [Test]
        public void UiTokens_EnforceMinimumTypeAndTouchTargets()
        {
            Assert.That(HeroLogUiTheme.MicroSize, Is.GreaterThanOrEqualTo(9));
            Assert.That(
                HeroLogUiTheme.MinimumTouchSize,
                Is.GreaterThanOrEqualTo(44f));
            Assert.That(
                HeroLogUiTheme.EquipmentSlotSize,
                Is.EqualTo(58f));
        }
    }
}
