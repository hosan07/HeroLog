using HeroLog.Party;
using UnityEngine;

namespace HeroLog.UI
{
    public readonly struct RecruitmentPresentation
    {
        public RecruitmentPresentation(
            int partySlot,
            int requiredStage,
            int cost,
            string title,
            string heroName,
            string requiredClass,
            string placement,
            string defaultSkill,
            int partyPower)
        {
            PartySlot = partySlot;
            RequiredStage = requiredStage;
            Cost = cost;
            Title = title;
            HeroName = heroName;
            RequiredClass = requiredClass;
            Placement = placement;
            DefaultSkill = defaultSkill;
            PartyPower = partyPower;
        }

        public int PartySlot { get; }
        public int RequiredStage { get; }
        public int Cost { get; }
        public string Title { get; }
        public string HeroName { get; }
        public string RequiredClass { get; }
        public string Placement { get; }
        public string DefaultSkill { get; }
        public int PartyPower { get; }

        public string Eyebrow =>
            $"NEW ADVENTURER · PARTY {PartySlot}";
        public string Action =>
            $"{Cost:N0} 골드로 파티 합류";
    }

    public static class HeroLogAdventurerManagementVisualSync
    {
        public const float RecruitmentWidth = 350f;
        public const float RecruitmentMaximumHeight = 736f;
        public const float RecruitmentCutoutSize = 234f;
        public const float RecruitmentConditionHeight = 44f;
        public const float RecruitmentActionHeight = 52f;
        public const float GrowthProfileHeight = 150f;
        public const float GrowthPortraitSize = 128f;
        public const float EquipmentPortraitSize = 120f;
        public const float EquipmentSlotSize = 56f;
        public const float EquipmentIconSize = 42f;
        public const float BottomNavigationGap = 12f;

        public static RecruitmentPresentation GetRecruitment(
            AdventurerClass adventurerClass)
        {
            return adventurerClass == AdventurerClass.Rogue
                ? new RecruitmentPresentation(
                    4,
                    40,
                    30000,
                    "마지막 모험가 합류",
                    "밤그림자 · 도적",
                    "마법사",
                    "파티 4번 · 전열",
                    "그림자 습격",
                    3200)
                : new RecruitmentPresentation(
                    3,
                    20,
                    10000,
                    "새로운 모험가 합류",
                    "별빛 · 마법사",
                    "전사",
                    "파티 3번 · 후열",
                    "별빛 폭발",
                    2200);
        }

        public static Color32 GetClassAccent(
            AdventurerClass adventurerClass)
        {
            return adventurerClass switch
            {
                AdventurerClass.Mage =>
                    new Color32(141, 123, 240, 255),
                AdventurerClass.Rogue =>
                    new Color32(85, 201, 154, 255),
                _ => new Color32(255, 118, 104, 255)
            };
        }

        public static bool HasRequiredBottomGap(
            float contentBottom,
            float navigationTop)
        {
            return contentBottom - navigationTop >=
                BottomNavigationGap;
        }

        public static bool IsMissionChromeFixed(
            Rect cardBefore,
            Rect cardAfter,
            Rect tabsBefore,
            Rect tabsAfter,
            Rect actionBefore,
            Rect actionAfter)
        {
            return cardBefore == cardAfter &&
                tabsBefore == tabsAfter &&
                actionBefore == actionAfter;
        }

        public static bool Overlaps(Rect first, Rect second)
        {
            return first.Overlaps(second);
        }
    }
}
