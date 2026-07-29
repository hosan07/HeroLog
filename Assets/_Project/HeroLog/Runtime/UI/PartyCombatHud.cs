using System;
using HeroLog.Party;
using HeroLog.Skills;
using UnityEngine;

namespace HeroLog.UI
{
    public enum PartyHpVisualState
    {
        Healthy,
        Warning,
        Critical,
        Incapacitated,
        Locked
    }

    public static class PartyHpGrid
    {
        public const float CellWidth = 177f;
        public const float CellHeight = 40f;
        public const float ColumnGap = 8f;
        public const float RowGap = 6f;
        public const float ProgressHeight = 7f;

        public static readonly AdventurerClass[] FixedOrder =
        {
            AdventurerClass.Warrior,
            AdventurerClass.Rogue,
            AdventurerClass.Archer,
            AdventurerClass.Mage
        };

        public static PartyHpVisualState GetState(
            bool joined,
            bool alive,
            int currentHealth,
            int maximumHealth)
        {
            if (!joined)
            {
                return PartyHpVisualState.Locked;
            }

            if (!alive || currentHealth <= 0 || maximumHealth <= 0)
            {
                return PartyHpVisualState.Incapacitated;
            }

            float ratio = GetRatio(currentHealth, maximumHealth);
            if (ratio <= 0.25f)
            {
                return PartyHpVisualState.Critical;
            }

            return ratio <= 0.5f
                ? PartyHpVisualState.Warning
                : PartyHpVisualState.Healthy;
        }

        public static float GetRatio(
            int currentHealth,
            int maximumHealth)
        {
            if (maximumHealth <= 0)
            {
                return 0f;
            }

            return Mathf.Clamp01(
                currentHealth / (float)maximumHealth);
        }

        public static Color GetFillColor(PartyHpVisualState state)
        {
            return state switch
            {
                PartyHpVisualState.Healthy =>
                    HeroLogUiTokens.Success,
                PartyHpVisualState.Warning =>
                    HeroLogUiTokens.Action,
                PartyHpVisualState.Critical =>
                    HeroLogUiTokens.Danger,
                _ => HeroLogUiTokens.Disabled
            };
        }

        public static string GetValueText(
            PartyHpVisualState state,
            int currentHealth,
            int maximumHealth)
        {
            return state switch
            {
                PartyHpVisualState.Locked => "합류 전",
                PartyHpVisualState.Incapacitated => "전투불능",
                _ => $"{Math.Max(0, currentHealth):N0}/" +
                    $"{Math.Max(0, maximumHealth):N0}"
            };
        }
    }

    public static class PartySkillDock
    {
        public const float Height = 118f;
        public const float CardWidth = 82f;
        public const float CardHeight = 78f;
        public const float CardGap = 6f;
        public const float IconSize = 39f;
        public const float SlotNumberSize = 16f;
        public const float ReadyGlowDuration = 0.18f;
        public const float StateCrossfadeDuration = 0.08f;

        public static float GetCooldownFill(
            float remainingSeconds,
            float durationSeconds)
        {
            if (durationSeconds <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(
                remainingSeconds / durationSeconds);
        }
    }

    public sealed class SkillReadyPulseTracker
    {
        private SkillSlotVisualState previousState =
            SkillSlotVisualState.Locked;
        private float remainingGlowSeconds;

        public bool IsGlowing => remainingGlowSeconds > 0f;
        public int TriggerCount { get; private set; }

        public bool Update(
            SkillSlotVisualState state,
            float deltaTime)
        {
            remainingGlowSeconds = Mathf.Max(
                0f,
                remainingGlowSeconds - Mathf.Max(0f, deltaTime));
            bool triggered =
                state == SkillSlotVisualState.Ready &&
                previousState != SkillSlotVisualState.Ready;
            if (triggered)
            {
                remainingGlowSeconds =
                    PartySkillDock.ReadyGlowDuration;
                TriggerCount++;
            }

            previousState = state;
            return triggered;
        }

        public void Reset(SkillSlotVisualState state)
        {
            previousState = state;
            remainingGlowSeconds = 0f;
            TriggerCount = 0;
        }
    }

    public sealed class SkillStateCrossfadeTracker
    {
        private SkillSlotVisualState previousState =
            SkillSlotVisualState.Locked;
        private float elapsed = PartySkillDock.StateCrossfadeDuration;

        public float Alpha => PartySkillDock.StateCrossfadeDuration <= 0f
            ? 1f
            : Mathf.Clamp01(
                elapsed / PartySkillDock.StateCrossfadeDuration);

        public bool Update(
            SkillSlotVisualState state,
            float unscaledDeltaTime)
        {
            bool changed = state != previousState;
            if (changed)
            {
                elapsed = 0f;
                previousState = state;
            }
            else
            {
                elapsed = Mathf.Min(
                    PartySkillDock.StateCrossfadeDuration,
                    elapsed + Mathf.Max(0f, unscaledDeltaTime));
            }

            return changed;
        }

        public void Reset(SkillSlotVisualState state)
        {
            previousState = state;
            elapsed = PartySkillDock.StateCrossfadeDuration;
        }
    }

    public static class BottomNavigationIconCatalog
    {
        public static string GetIcon(HeroLogNavigationTab tab)
        {
            return tab switch
            {
                HeroLogNavigationTab.Growth => "↟",
                HeroLogNavigationTab.Equipment => "◇",
                HeroLogNavigationTab.Adventure => "⌁",
                HeroLogNavigationTab.Dungeon => "♜",
                HeroLogNavigationTab.Shop => "▣",
                _ => throw new ArgumentOutOfRangeException(
                    nameof(tab))
            };
        }

        public static int GetSize(HeroLogNavigationTab tab)
        {
            return tab == HeroLogNavigationTab.Adventure ? 20 : 18;
        }

        public static string GetSpriteKey(HeroLogNavigationTab tab)
        {
            return tab switch
            {
                HeroLogNavigationTab.Growth => "nav_growth",
                HeroLogNavigationTab.Equipment => "nav_equipment",
                HeroLogNavigationTab.Adventure => "nav_adventure",
                HeroLogNavigationTab.Dungeon => "nav_dungeon",
                HeroLogNavigationTab.Shop => "nav_shop",
                _ => throw new ArgumentOutOfRangeException(
                    nameof(tab))
            };
        }
    }
}
