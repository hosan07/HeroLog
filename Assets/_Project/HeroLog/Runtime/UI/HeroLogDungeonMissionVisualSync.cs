using HeroLog.Party;
using UnityEngine;

namespace HeroLog.UI
{
    public enum MissionCardVisualState
    {
        Locked,
        InProgress,
        Claimable,
        Claimed
    }

    public readonly struct ForgeEquipmentIdentity
    {
        public ForgeEquipmentIdentity(
            AdventurerClass requiredClass,
            string itemId,
            EquipmentSlot slot)
        {
            RequiredClass = requiredClass;
            ItemId = itemId ?? string.Empty;
            Slot = slot;
        }

        public AdventurerClass RequiredClass { get; }
        public string ItemId { get; }
        public EquipmentSlot Slot { get; }

        public bool Matches(
            AdventurerClass displayedClass,
            string displayedItemId,
            EquipmentSlot displayedSlot)
        {
            return RequiredClass == displayedClass &&
                ItemId == (displayedItemId ?? string.Empty) &&
                Slot == displayedSlot;
        }
    }

    public static class HeroLogDungeonMissionVisualSync
    {
        public const string DungeonEyebrow = "DAILY DUNGEON";
        public const string EquipmentDungeonTitle = "잊힌 장비 유적";
        public const string DungeonResetCopy =
            "UTC 00:00 초기화 · 이월 없음";
        public const string MissionLockedCopy =
            "잠김 · 스테이지 3을 클리어하면 열립니다.";
        public const string MissionClaimFeedback =
            "보상을 받았어요.";

        public static ForgeEquipmentIdentity GetForgeIdentity(
            EquipmentItemSnapshot item)
        {
            return new ForgeEquipmentIdentity(
                item.RequiredClass,
                item.Id,
                item.Slot);
        }

        public static MissionCardVisualState GetMissionState(
            bool unlocked,
            bool completed,
            bool claimed)
        {
            if (!unlocked)
            {
                return MissionCardVisualState.Locked;
            }

            if (claimed)
            {
                return MissionCardVisualState.Claimed;
            }

            return completed
                ? MissionCardVisualState.Claimable
                : MissionCardVisualState.InProgress;
        }

        public static int GetAchievementMedalTier(int tier)
        {
            return Mathf.Clamp(tier, 1, 3);
        }

        public static float GetProgressFill(long progress, long target)
        {
            if (target <= 0)
            {
                return 0f;
            }

            return Mathf.Clamp01((float)progress / target);
        }

        public static string GetDungeonSelectionTitle(string slotName)
        {
            return $"{slotName} 슬롯 선택됨";
        }

        public static string GetDungeonSelectionRule(string slotName)
        {
            return $"{slotName} · 레어 이상 · 스마트 드롭 적용";
        }

        public static string GetDungeonBattleReward(string slotName)
        {
            return $"{slotName} · 레어 이상 장비 1개 확정";
        }

        public static string GetClaimableBadge(int claimableCount)
        {
            return $"{Mathf.Max(0, claimableCount)}개 수령 가능";
        }

        public static Color32 DisabledButtonBackground =>
            new Color32(216, 217, 209, 255);

        public static Color32 DisabledButtonText =>
            new Color32(102, 114, 135, 255);
    }
}
