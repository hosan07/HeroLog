using HeroLog.Pets;
using UnityEngine;

namespace HeroLog.UI
{
    public static class PetUiTokens
    {
        public static readonly Color Card = SkillUiTokens.Card;
        public static readonly Color CardMuted =
            new Color32(239, 237, 229, 255);
        public static readonly Color Selected =
            new Color32(104, 67, 171, 255);
        public static readonly Color Equipped =
            new Color32(239, 91, 102, 255);
        public static readonly Color Locked =
            new Color32(159, 163, 158, 255);
        public static readonly Color SummonHeader =
            new Color32(218, 244, 247, 255);

        public const float CardRadius = 14f;
        public const float GridGap = 6f;
    }

    public static class PetUiVisualFactory
    {
        public static Color RarityColor(PetRarity rarity)
        {
            return rarity switch
            {
                PetRarity.Common => new Color32(132, 145, 139, 255),
                PetRarity.Uncommon => new Color32(74, 156, 103, 255),
                PetRarity.Rare => new Color32(65, 135, 198, 255),
                PetRarity.Epic => new Color32(133, 80, 190, 255),
                PetRarity.Legendary => new Color32(225, 151, 44, 255),
                PetRarity.Mythic => new Color32(222, 75, 87, 255),
                _ => SkillUiTokens.Outline
            };
        }

        public static Color MutedSpriteColor =>
            new Color32(92, 99, 99, 105);

        public static string RepresentativeEffect(PetSnapshot pet)
        {
            return pet.Rarity switch
            {
                PetRarity.Common => "파티의 기초 체력을 단단하게 보태요.",
                PetRarity.Uncommon => "공격과 생존을 고르게 지원해요.",
                PetRarity.Rare => "모험가의 전투 흐름을 안정시켜요.",
                PetRarity.Epic => "파티 전체에 강력한 동행 보너스를 더해요.",
                PetRarity.Legendary => "전장을 압도하는 전설의 힘을 나눠요.",
                PetRarity.Mythic => "신화의 힘으로 파티 능력을 크게 높여요.",
                _ => "대표 펫의 능력치를 파티에 나눠요."
            };
        }
    }
}
