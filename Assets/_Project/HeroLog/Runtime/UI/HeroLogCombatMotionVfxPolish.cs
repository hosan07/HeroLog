using System;
using HeroLog.Party;
using UnityEngine;

namespace HeroLog.UI
{
    public static class HeroLogCombatActorLayout
    {
        public const float BaselineY = -23f;
        public const float MaximumYDeviation = 4f;
        public const float MaximumAdjacentOverlap = 0.35f;

        public static float GetLocalX(AdventurerClass adventurerClass)
        {
            return adventurerClass switch
            {
                AdventurerClass.Mage => -79f,
                AdventurerClass.Archer => -45f,
                AdventurerClass.Rogue => -5f,
                AdventurerClass.Warrior => 31f,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(adventurerClass))
            };
        }

        public static float GetDesignX(AdventurerClass adventurerClass)
        {
            return GetLocalX(adventurerClass) + 195f;
        }

        public static float GetLocalY(
            AdventurerClass adventurerClass,
            float motion)
        {
            float phase = adventurerClass switch
            {
                AdventurerClass.Warrior => 0.8f,
                AdventurerClass.Rogue => 1.2f,
                AdventurerClass.Archer => 0f,
                AdventurerClass.Mage => 1.6f,
                _ => 0f
            };
            return BaselineY +
                Mathf.Sin(motion + phase) * 2f;
        }
    }

    public readonly struct GoldMineBattleActorSnapshot
    {
        public GoldMineBattleActorSnapshot(
            string activeActorId,
            int activeActorCount,
            int healthBarCount,
            int enemiesRemaining)
        {
            ActiveActorId = activeActorId ?? string.Empty;
            ActiveActorCount = activeActorCount;
            HealthBarCount = healthBarCount;
            EnemiesRemaining = enemiesRemaining;
        }

        public string ActiveActorId { get; }
        public int ActiveActorCount { get; }
        public int HealthBarCount { get; }
        public int EnemiesRemaining { get; }

        public static GoldMineBattleActorSnapshot Create(
            string runId,
            int wave,
            int enemiesRemaining)
        {
            return new GoldMineBattleActorSnapshot(
                $"gold-mine:{runId}:wave:{wave}:remaining:" +
                Math.Max(0, enemiesRemaining),
                activeActorCount: enemiesRemaining > 0 ? 1 : 0,
                healthBarCount: enemiesRemaining > 0 ? 1 : 0,
                enemiesRemaining);
        }
    }

    public sealed class PetGachaRevealTimeline
    {
        public const float CardStaggerSeconds = 0.07f;
        public const float CardRevealSeconds = 0.22f;
        public const float RareGlowSeconds = 0.24f;

        private float elapsed;
        private int cardCount;
        public int ResultCount => cardCount;

        public void Begin(int resultCount)
        {
            cardCount = Mathf.Clamp(resultCount, 0, 10);
            elapsed = 0f;
        }

        public void Advance(float unscaledDeltaTime)
        {
            elapsed += Mathf.Max(0f, unscaledDeltaTime);
        }

        public float GetCardProgress(int index)
        {
            if (index < 0 || index >= cardCount)
            {
                return 0f;
            }

            float local = elapsed - index * CardStaggerSeconds;
            return Mathf.Clamp01(local / CardRevealSeconds);
        }

        public bool IsRareGlowActive(int index, bool rareOrHigher)
        {
            if (!rareOrHigher || index < 0 || index >= cardCount)
            {
                return false;
            }

            float revealEnd =
                index * CardStaggerSeconds + CardRevealSeconds;
            return elapsed >= revealEnd &&
                elapsed < revealEnd + RareGlowSeconds;
        }
    }

    public sealed class VisualEventDeduplicator
    {
        private string lastEventId = string.Empty;

        public bool TryPlay(string eventId, bool resultVisible)
        {
            if (resultVisible ||
                string.IsNullOrWhiteSpace(eventId) ||
                string.Equals(
                    lastEventId,
                    eventId,
                    StringComparison.Ordinal))
            {
                return false;
            }

            lastEventId = eventId;
            return true;
        }
    }

    public sealed class MageAttackVisualTimeline
    {
        public const int BoltLaunchFrameIndex = 3;
        public const float AttackFramesPerSecond = 12f;
        public const float ProjectileSeconds = 0.20f;

        private float elapsed;
        private bool active;
        private bool boltLaunched;
        private bool impactRaised;

        public bool IsActive => active;
        public bool BoltLaunched => boltLaunched;
        public bool ImpactRaised => impactRaised;
        public float ProjectileProgress { get; private set; }

        public void Begin()
        {
            elapsed = 0f;
            active = true;
            boltLaunched = false;
            impactRaised = false;
            ProjectileProgress = 0f;
        }

        public void Advance(float combatDeltaTime)
        {
            if (!active)
            {
                return;
            }

            elapsed += Mathf.Max(0f, combatDeltaTime);
            float launchTime =
                BoltLaunchFrameIndex / AttackFramesPerSecond;
            if (!boltLaunched && elapsed >= launchTime)
            {
                boltLaunched = true;
            }

            if (boltLaunched)
            {
                ProjectileProgress = Mathf.Clamp01(
                    (elapsed - launchTime) / ProjectileSeconds);
                if (!impactRaised && ProjectileProgress >= 1f)
                {
                    impactRaised = true;
                    active = false;
                }
            }
        }
    }
}
