using System;
using UnityEngine;

namespace HeroLog.UI
{
    public static class AppSafeAreaScaffold
    {
        public const float TopBarHeight =
            HeroLogUiTokens.TopResourceBarHeight;
        public const float BottomNavigationHeight =
            HeroLogUiTokens.BottomNavigationHeight;
        public const float HorizontalPadding =
            HeroLogUiTokens.ContentHorizontalPadding;
        public const float CombatDockHeight = 118f;
        public const float SectionGap = 8f;

        public static Rect ContentRect(float width, float height)
        {
            float contentWidth = Mathf.Max(
                0f,
                width - HorizontalPadding * 2f);
            float contentHeight = Mathf.Max(
                0f,
                height - TopBarHeight - BottomNavigationHeight);
            return new Rect(
                HorizontalPadding,
                BottomNavigationHeight,
                contentWidth,
                contentHeight);
        }

        public static float CombatFieldBottom =>
            BottomNavigationHeight +
            SectionGap +
            CombatDockHeight +
            SectionGap;
    }

    public static class BottomSheetModal
    {
        public const float HorizontalInset = 12f;
        public const float Radius = 20f;
        public static readonly Color Dim =
            new Color32(24, 34, 48, 179);
    }

    public enum CombatResultState
    {
        None,
        PartyDefeated,
        SafeReturning,
        PartyRecovered,
        BossTimeout,
        BossVictory
    }

    public readonly struct CombatResultSnapshot
    {
        public CombatResultSnapshot(
            CombatResultState state,
            string title,
            string description,
            string reward,
            string callToAction,
            bool hidesLiveHud)
        {
            State = state;
            Title = title ?? string.Empty;
            Description = description ?? string.Empty;
            Reward = reward ?? string.Empty;
            CallToAction = callToAction ?? string.Empty;
            HidesLiveHud = hidesLiveHud;
        }

        public CombatResultState State { get; }
        public string Title { get; }
        public string Description { get; }
        public string Reward { get; }
        public string CallToAction { get; }
        public bool HidesLiveHud { get; }
        public bool IsVisible => State != CombatResultState.None;
        public bool HasCallToAction =>
            !string.IsNullOrWhiteSpace(CallToAction);
    }

    public static class CombatResultOverlay
    {
        public static CombatResultSnapshot Snapshot(
            CombatResultState state,
            bool firstBossClear = true)
        {
            return state switch
            {
                CombatResultState.PartyDefeated =>
                    new CombatResultSnapshot(
                        state,
                        "파티가 전멸했어요",
                        "최고 기록은 그대로 유지됩니다.",
                        "안전 스테이지로 복귀 중\n" +
                        "1.5초 후 자동전투를 재개합니다.",
                        string.Empty,
                        hidesLiveHud: true),
                CombatResultState.SafeReturning =>
                    new CombatResultSnapshot(
                        state,
                        "안전 스테이지로 복귀 중",
                        "최고 기록은 그대로 유지됩니다.",
                        "1.5초 후 자동전투를 재개합니다.",
                        string.Empty,
                        hidesLiveHud: true),
                CombatResultState.PartyRecovered =>
                    new CombatResultSnapshot(
                        state,
                        "전원 회복 · 자동전투 재개",
                        "안전 스테이지에서 다시 전진합니다.",
                        string.Empty,
                        string.Empty,
                        hidesLiveHud: true),
                CombatResultState.BossTimeout =>
                    new CombatResultSnapshot(
                        state,
                        "시간이 다 됐어요",
                        "최고 기록은 유지하고 이전 안전 " +
                        "스테이지로 돌아갑니다.",
                        "첫 처치 보상은 다음 도전에서도 유지됩니다.",
                        "안전 복귀",
                        hidesLiveHud: true),
                CombatResultState.BossVictory =>
                    new CombatResultSnapshot(
                        state,
                        "보스 격파!",
                        firstBossClear
                            ? "현재 파티 직업 장비 1개 확정"
                            : "보스 반복 처치 · 일반 보상 적용",
                        firstBossClear
                            ? "첫 처치 확정 보상이 가방에 반영됐어요."
                            : "반복 처치 보상이 반영됐어요.",
                        "다음 스테이지로",
                        hidesLiveHud: true),
                _ => new CombatResultSnapshot(
                    CombatResultState.None,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    hidesLiveHud: false)
            };
        }
    }

    public readonly struct BattleStatusHeaderSnapshot
    {
        public BattleStatusHeaderSnapshot(
            string eyebrow,
            string title,
            string timer,
            string instruction,
            string reward)
        {
            Eyebrow = eyebrow ?? string.Empty;
            Title = title ?? string.Empty;
            Timer = timer ?? string.Empty;
            Instruction = instruction ?? string.Empty;
            Reward = reward ?? string.Empty;
        }

        public string Eyebrow { get; }
        public string Title { get; }
        public string Timer { get; }
        public string Instruction { get; }
        public string Reward { get; }
    }

    public static class BattleStatusHeader
    {
        public static BattleStatusHeaderSnapshot Stage10Boss(
            int secondsRemaining)
        {
            int seconds = Mathf.Max(0, secondsRemaining);
            return new BattleStatusHeaderSnapshot(
                "스테이지 10 보스",
                "숲지기 골렘",
                $"남은 시간 {seconds / 60:00}:{seconds % 60:00}",
                "30초 안에 숲의 수호자를 쓰러뜨리세요",
                "첫 처치 보상 · 현재 파티 직업 장비 1개 확정");
        }
    }

    public sealed class CombatResultTransitionTracker
    {
        public CombatResultState State { get; private set; }
        public int TransitionCount { get; private set; }

        public bool TryTransition(CombatResultState next)
        {
            if (next == State)
            {
                return false;
            }

            if (!IsAllowed(State, next))
            {
                return false;
            }

            State = next;
            TransitionCount++;
            return true;
        }

        public void Reset()
        {
            State = CombatResultState.None;
            TransitionCount = 0;
        }

        private static bool IsAllowed(
            CombatResultState current,
            CombatResultState next)
        {
            if (next == CombatResultState.None)
            {
                return true;
            }

            if (current == CombatResultState.None)
            {
                return next == CombatResultState.PartyDefeated ||
                    next == CombatResultState.BossTimeout ||
                    next == CombatResultState.BossVictory;
            }

            return
                current == CombatResultState.PartyDefeated &&
                next == CombatResultState.SafeReturning ||
                current == CombatResultState.SafeReturning &&
                next == CombatResultState.PartyRecovered;
        }
    }
}
