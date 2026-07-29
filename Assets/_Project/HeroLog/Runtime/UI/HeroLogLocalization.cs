using System.Collections.Generic;
using HeroLog.Party;

namespace HeroLog.UI
{
    public enum HeroLogLanguage
    {
        Korean
    }

    public enum HeroLogTextKey
    {
        AppTitle,
        ChapterForest,
        ChapterMeadow,
        ChapterCrystalCave,
        ChapterWindDesert,
        Stage,
        AutoBattle,
        Wave,
        TotalDefeats,
        PartyPower,
        PartyManaging,
        Gold,
        Target,
        WaitingForRespawn,
        NextEncounter,
        NewMonster,
        MonsterDefeated,
        StageOpened,
        BossSafeReturn,
        AdventurerHealth,
        AdventurerHit,
        AdventurerFallen,
        PartyDefeated,
        ReturningSafeStage,
        PartyRecovered,
        BossIntro,
        BossTimer,
        BossVictory,
        BossTimeout,
        BossContinue,
        BossRepeatReward,
        SkillAuto,
        BattleLog,
        BuyWarrior,
        WarriorJoined,
        NeedMoreGold,
        MageJoinImmediate,
        MageJoinPartySlot,
        MageJoinActionWithCost,
        MageJoinStageTransition,
        MageJoinSuccessFull,
        MageSkillLockedLevel15,
        MageSkillLockedLevel30,
        GrowthEyebrow,
        GrowthTitle,
        OwnedLocked,
        GrowthSelection,
        GrowthAppliedToSelected,
        Level,
        Grow,
        MaximumLevel,
        Locked,
        UnlockRequired,
        EquipmentEyebrow,
        EquipmentTitle,
        BagCapacity,
        EquipmentSelection,
        CombatPower,
        ForgeDust,
        Empty,
        Equipped,
        Selected,
        Equip,
        Dismantle,
        BulkDismantle,
        PromotionInfo,
        ForgeTitle,
        ForgeEnhanceTab,
        ForgePromoteTab,
        ForgeOpen,
        ForgeEnhanceAction,
        ForgePromoteAction,
        ForgeDustShortage,
        ForgeGoldShortage,
        ForgeMaximumEnhancement,
        ForgePromotionLocked,
        ForgeEnhanceSuccess,
        ForgePromotionSuccess,
        ForgePromotionFailure,
        ForgeSafeFailure,
        ForgePityGuaranteed,
        RecentEquipment,
        CompareBeforeEquip,
        NoEquipment,
        CannotEquip,
        CannotDismantle,
        EquippedProtected,
        NoLowRarity,
        NormalDrop,
        LowChance,
        Rules,
        EquipmentAcquired,
        EquipmentAutoDismantled,
        BossFirstClearReward,
        EquipmentAcquisitionRoute,
        SmartDropRule,
        DungeonEyebrow,
        DungeonTitle,
        DungeonSelection,
        DungeonRewardRule,
        StartExpedition,
        DungeonLocked,
        DungeonTicketRemaining,
        DungeonTier,
        DungeonSlotSelected,
        DungeonEntryConfirm,
        DungeonEntryConsume,
        DungeonWave,
        DungeonTimer,
        DungeonBossWave,
        DungeonClear,
        DungeonReward,
        DungeonPartyDefeated,
        DungeonTimeout,
        DungeonInterrupted,
        DungeonTicketEmpty,
        DungeonReturn,
        DungeonRetry,
        OfflineTitle,
        OfflineDescription,
        OfflineGold,
        OfflineExperience,
        OfflineEquipment,
        OfflineAutoDismantle,
        ClaimOfflineRecord,
        GrowthStatsTab,
        GrowthSkillsTab,
        SkillEquipped,
        SkillManage,
        SkillChangeBlocked,
        SkillReady,
        SkillCooldown,
        SkillIncapacitated,
        SkillJoinRequired,
        SkillAutoActivated,
        Adventure,
        Growth,
        Equipment,
        Dungeon,
        Shop
    }

    public static class HeroLogLocalization
    {
        private static readonly IReadOnlyDictionary<HeroLogTextKey, string>
            Korean = new Dictionary<HeroLogTextKey, string>
            {
                [HeroLogTextKey.AppTitle] = "히어로 로그",
                [HeroLogTextKey.ChapterForest] = "2장 · 속삭이는 숲길",
                [HeroLogTextKey.ChapterMeadow] = "1장 · 햇살 가득 들판",
                [HeroLogTextKey.ChapterCrystalCave] =
                    "3장 · 수정 동굴",
                [HeroLogTextKey.ChapterWindDesert] =
                    "5장 · 바람 사막",
                [HeroLogTextKey.Stage] = "스테이지 {0}",
                [HeroLogTextKey.AutoBattle] = "자동 전투",
                [HeroLogTextKey.Wave] = "웨이브 {0} / {1}",
                [HeroLogTextKey.TotalDefeats] = "누적 처치 {0}",
                [HeroLogTextKey.PartyPower] = "파티 전투력 {0:N0}",
                [HeroLogTextKey.PartyManaging] =
                    "파티 {0}명 · {1} 관리 중",
                [HeroLogTextKey.Gold] = "골드 {0:N0}",
                [HeroLogTextKey.Target] = "공격 대상 ▶",
                [HeroLogTextKey.WaitingForRespawn] = "다음 적을 기다리는 중",
                [HeroLogTextKey.NextEncounter] = "다음 적이 다가옵니다.",
                [HeroLogTextKey.NewMonster] = "새로운 적이 다가옵니다.",
                [HeroLogTextKey.MonsterDefeated] =
                    "처치 {0} · 골드 획득",
                [HeroLogTextKey.StageOpened] =
                    "스테이지 {0} 진입",
                [HeroLogTextKey.BossSafeReturn] =
                    "보스 실패 시 안전 복귀",
                [HeroLogTextKey.AdventurerHealth] =
                    "{0} HP {1:N0}/{2:N0}",
                [HeroLogTextKey.AdventurerHit] =
                    "{0} 피격 · 피해 {1:N0}",
                [HeroLogTextKey.AdventurerFallen] =
                    "{0} 전투 불능",
                [HeroLogTextKey.PartyDefeated] =
                    "파티 전멸 · 스테이지 {0} 실패",
                [HeroLogTextKey.ReturningSafeStage] =
                    "안전 스테이지 {0}로 복귀 중",
                [HeroLogTextKey.PartyRecovered] =
                    "파티 회복 완료 · 자동 파밍 재개",
                [HeroLogTextKey.BossIntro] =
                    "30초 안에 숲의 수호자를 쓰러뜨리세요",
                [HeroLogTextKey.BossTimer] =
                    "제한 시간 {0:00}:{1:00}",
                [HeroLogTextKey.BossVictory] = "보스 격파!",
                [HeroLogTextKey.BossTimeout] = "시간이 다 됐어요",
                [HeroLogTextKey.BossContinue] = "다음 스테이지로",
                [HeroLogTextKey.BossRepeatReward] =
                    "보스 반복 처치 · 일반 보상 적용",
                [HeroLogTextKey.SkillAuto] = "스킬 자동 사용",
                [HeroLogTextKey.BattleLog] = "전투 기록 보기",
                [HeroLogTextKey.BuyWarrior] = "전사 영입 {0:N0}",
                [HeroLogTextKey.WarriorJoined] = "전사가 파티에 합류했습니다!",
                [HeroLogTextKey.NeedMoreGold] = "골드가 {0:N0} 더 필요해요.",
                [HeroLogTextKey.MageJoinImmediate] = "합류 즉시",
                [HeroLogTextKey.MageJoinPartySlot] =
                    "파티 3번 후열 자동 배치",
                [HeroLogTextKey.MageJoinActionWithCost] =
                    "10,000 골드로 마법사 합류",
                [HeroLogTextKey.MageJoinStageTransition] =
                    "다음 모험은 3장 3-1부터 시작합니다.",
                [HeroLogTextKey.MageJoinSuccessFull] =
                    "별빛 마법사가 파티 3번에 합류했어요. " +
                    "3-1 모험을 시작합니다.",
                [HeroLogTextKey.MageSkillLockedLevel15] =
                    "마법사 레벨 15 해금",
                [HeroLogTextKey.MageSkillLockedLevel30] =
                    "마법사 레벨 30 해금",
                [HeroLogTextKey.GrowthEyebrow] = "모험가 성장",
                [HeroLogTextKey.GrowthTitle] = "모험가 관리",
                [HeroLogTextKey.OwnedLocked] = "보유 {0}명 · 잠김 {1}명",
                [HeroLogTextKey.GrowthSelection] = "관리할 모험가",
                [HeroLogTextKey.GrowthAppliedToSelected] =
                    "선택한 {0}의 능력치에만 적용됩니다.",
                [HeroLogTextKey.Level] = "레벨 {0}",
                [HeroLogTextKey.Grow] = "성장 / {0:N0}",
                [HeroLogTextKey.MaximumLevel] = "최대 레벨",
                [HeroLogTextKey.Locked] = "잠김",
                [HeroLogTextKey.UnlockRequired] = "해금 필요",
                [HeroLogTextKey.EquipmentEyebrow] = "장비 관리",
                [HeroLogTextKey.EquipmentTitle] = "{0} 장비",
                [HeroLogTextKey.BagCapacity] = "가방 {0} / {1}",
                [HeroLogTextKey.EquipmentSelection] =
                    "장비를 관리할 모험가",
                [HeroLogTextKey.CombatPower] = "전투력 {0:N0}",
                [HeroLogTextKey.ForgeDust] = "강화 가루 {0:N0}",
                [HeroLogTextKey.Empty] = "빈 슬롯",
                [HeroLogTextKey.Equipped] = "장착 중",
                [HeroLogTextKey.Selected] = "선택됨",
                [HeroLogTextKey.Equip] = "장착하기",
                [HeroLogTextKey.Dismantle] = "분해",
                [HeroLogTextKey.BulkDismantle] = "일괄 분해",
                [HeroLogTextKey.PromotionInfo] = "승급 정보",
                [HeroLogTextKey.ForgeTitle] = "대장간",
                [HeroLogTextKey.ForgeEnhanceTab] = "강화",
                [HeroLogTextKey.ForgePromoteTab] = "등급 승급",
                [HeroLogTextKey.ForgeOpen] = "대장간",
                [HeroLogTextKey.ForgeEnhanceAction] = "강화하기",
                [HeroLogTextKey.ForgePromoteAction] = "등급 승급 도전",
                [HeroLogTextKey.ForgeDustShortage] =
                    "강화 가루가 부족해요",
                [HeroLogTextKey.ForgeGoldShortage] =
                    "골드가 부족해요",
                [HeroLogTextKey.ForgeMaximumEnhancement] =
                    "최대 강화에 도달했어요",
                [HeroLogTextKey.ForgePromotionLocked] =
                    "현재 등급의 최대 강화가 필요해요",
                [HeroLogTextKey.ForgeEnhanceSuccess] =
                    "강화 성공! 장비 전투력이 올랐어요",
                [HeroLogTextKey.ForgePromotionSuccess] =
                    "승급 성공! 장비 등급이 올랐어요",
                [HeroLogTextKey.ForgePromotionFailure] =
                    "승급 실패 · 장비는 안전하며 성공 확률이 올랐어요",
                [HeroLogTextKey.ForgeSafeFailure] =
                    "실패해도 장비와 강화 레벨은 유지됩니다.",
                [HeroLogTextKey.ForgePityGuaranteed] =
                    "다음 승급 확정",
                [HeroLogTextKey.RecentEquipment] = "최근 획득 장비",
                [HeroLogTextKey.CompareBeforeEquip] =
                    "현재 장비와 비교한 뒤 장착하세요.",
                [HeroLogTextKey.NoEquipment] = "보유 장비 없음",
                [HeroLogTextKey.CannotEquip] = "장착할 수 없는 장비입니다.",
                [HeroLogTextKey.CannotDismantle] = "분해할 수 없습니다.",
                [HeroLogTextKey.EquippedProtected] =
                    "장착 중인 장비는 보호됩니다.",
                [HeroLogTextKey.NoLowRarity] =
                    "분해할 낮은 등급 장비가 없습니다.",
                [HeroLogTextKey.NormalDrop] = "일반 드롭",
                [HeroLogTextKey.LowChance] = "낮은 확률",
                [HeroLogTextKey.Rules] = "규칙 보기",
                [HeroLogTextKey.EquipmentAcquired] =
                    "{0} 획득 · {1}",
                [HeroLogTextKey.EquipmentAutoDismantled] =
                    "{0} 자동 분해 · 강화 가루 +{1:N0}",
                [HeroLogTextKey.BossFirstClearReward] =
                    "보스 첫 처치 확정 · {0}",
                [HeroLogTextKey.EquipmentAcquisitionRoute] =
                    "장비 획득 경로",
                [HeroLogTextKey.SmartDropRule] =
                    "출전 직업 80% · 다른 보유 직업 20%",
                [HeroLogTextKey.DungeonEyebrow] = "장비 던전",
                [HeroLogTextKey.DungeonTitle] = "잊힌 장비 유적",
                [HeroLogTextKey.DungeonSelection] =
                    "집중 파밍할 슬롯을 선택하세요.",
                [HeroLogTextKey.DungeonRewardRule] =
                    "선택 슬롯 · 레어 이상 · 스마트 드롭 적용",
                [HeroLogTextKey.StartExpedition] = "원정 시작",
                [HeroLogTextKey.DungeonLocked] =
                    "스테이지 10을 클리어하면 열립니다.",
                [HeroLogTextKey.DungeonTicketRemaining] =
                    "오늘 남은 입장 {0} / 3",
                [HeroLogTextKey.DungeonTier] = "유적 단계 {0}",
                [HeroLogTextKey.DungeonSlotSelected] =
                    "{0} 슬롯 선택됨",
                [HeroLogTextKey.DungeonEntryConfirm] =
                    "이 슬롯으로 입장할까요?",
                [HeroLogTextKey.DungeonEntryConsume] =
                    "입장권 1개를 사용합니다.",
                [HeroLogTextKey.DungeonWave] = "웨이브 {0} / 3",
                [HeroLogTextKey.DungeonTimer] =
                    "남은 시간 {0:00}:{1:00}",
                [HeroLogTextKey.DungeonBossWave] = "마지막 수호자",
                [HeroLogTextKey.DungeonClear] = "유적 정복!",
                [HeroLogTextKey.DungeonReward] =
                    "선택한 {0} 장비 1개 확정",
                [HeroLogTextKey.DungeonPartyDefeated] =
                    "원정대가 전투불능이 되었어요",
                [HeroLogTextKey.DungeonTimeout] = "시간이 다 됐어요",
                [HeroLogTextKey.DungeonInterrupted] =
                    "중단된 원정은 실패로 기록됐어요",
                [HeroLogTextKey.DungeonTicketEmpty] =
                    "오늘 사용할 수 있는 장비 던전 입장권이 없습니다.",
                [HeroLogTextKey.DungeonReturn] = "던전 선택으로",
                [HeroLogTextKey.DungeonRetry] = "다시 도전",
                [HeroLogTextKey.OfflineTitle] =
                    "모험은 계속되고 있었어요",
                [HeroLogTextKey.OfflineDescription] =
                    "꺼져 있는 동안 {0}시간 {1}분의 기록이 쌓였습니다.",
                [HeroLogTextKey.OfflineGold] = "골드 {0:N0}",
                [HeroLogTextKey.OfflineExperience] = "경험치 {0:N0}",
                [HeroLogTextKey.OfflineEquipment] = "장비 {0}개",
                [HeroLogTextKey.OfflineAutoDismantle] =
                    "자동 분해 {0}개 · 강화 가루 +{1:N0}",
                [HeroLogTextKey.ClaimOfflineRecord] =
                    "모험 기록 받기",
                [HeroLogTextKey.GrowthStatsTab] = "능력치",
                [HeroLogTextKey.GrowthSkillsTab] = "스킬",
                [HeroLogTextKey.SkillEquipped] = "장착 전투 스킬",
                [HeroLogTextKey.SkillManage] = "스킬 관리",
                [HeroLogTextKey.SkillChangeBlocked] =
                    "현재 전투가 끝난 후 스킬을 변경할 수 있습니다.",
                [HeroLogTextKey.SkillReady] = "사용 가능",
                [HeroLogTextKey.SkillCooldown] = "재사용 대기 {0}초",
                [HeroLogTextKey.SkillIncapacitated] = "전투불능",
                [HeroLogTextKey.SkillJoinRequired] = "합류 전",
                [HeroLogTextKey.SkillAutoActivated] =
                    "{0} · {1} 자동 발동",
                [HeroLogTextKey.Adventure] = "모험",
                [HeroLogTextKey.Growth] = "성장",
                [HeroLogTextKey.Equipment] = "장비",
                [HeroLogTextKey.Dungeon] = "던전",
                [HeroLogTextKey.Shop] = "상점"
            };

        public static HeroLogLanguage CurrentLanguage { get; set; } =
            HeroLogLanguage.Korean;

        public static string Get(HeroLogTextKey key)
        {
            return Korean[key];
        }

        public static string Format(HeroLogTextKey key, params object[] args)
        {
            return string.Format(Get(key), args);
        }

        public static string ClassName(AdventurerClass adventurerClass)
        {
            return adventurerClass switch
            {
                AdventurerClass.Archer => "궁수",
                AdventurerClass.Warrior => "전사",
                AdventurerClass.Mage => "마법사",
                AdventurerClass.Rogue => "도적",
                _ => "모험가"
            };
        }

        public static string ClassNickname(AdventurerClass adventurerClass)
        {
            return adventurerClass switch
            {
                AdventurerClass.Archer => "바람길잡이",
                AdventurerClass.Warrior => "강철심장",
                AdventurerClass.Mage => "별빛",
                AdventurerClass.Rogue => "밤그림자",
                _ => "모험가"
            };
        }

        public static string SlotName(EquipmentSlot slot)
        {
            return slot switch
            {
                EquipmentSlot.Weapon => "무기",
                EquipmentSlot.Offhand => "보조",
                EquipmentSlot.Head => "모자",
                EquipmentSlot.Chest => "상의",
                EquipmentSlot.Legs => "하의",
                EquipmentSlot.Gloves => "장갑",
                EquipmentSlot.Boots => "신발",
                EquipmentSlot.Necklace => "목걸이",
                EquipmentSlot.Ring => "반지",
                _ => "슬롯"
            };
        }

        public static string RarityName(EquipmentRarity rarity)
        {
            return rarity switch
            {
                EquipmentRarity.Common => "커먼",
                EquipmentRarity.Uncommon => "언커먼",
                EquipmentRarity.Rare => "레어",
                EquipmentRarity.Epic => "에픽",
                EquipmentRarity.Legendary => "레전더리",
                EquipmentRarity.Mythic => "신화",
                _ => "등급 없음"
            };
        }

        public static string EquipmentName(string itemId, string fallback)
        {
            return itemId switch
            {
                "eqp.archer.starter.weapon" => "새벽나무 활",
                "eqp.archer.starter.offhand" => "산들바람 화살통",
                "eqp.archer.starter.hat" => "여행자의 모자",
                "eqp.archer.starter.top" => "푸른 모험복",
                "eqp.archer.starter.bottom" => "튼튼한 반바지",
                "eqp.archer.starter.gloves" => "손끝 장갑",
                "eqp.archer.starter.shoes" => "구름 워커",
                "eqp.archer.starter.necklace" => "초록별 펜던트",
                "eqp.archer.starter.ring" => "숲의 약속",
                "eqp.warrior.starter.weapon" => "무쇠검",
                "eqp.warrior.starter.offhand" => "수습 방패",
                "eqp.warrior.starter.hat" => "무쇠 투구",
                "eqp.warrior.starter.top" => "선봉대 갑옷",
                "eqp.warrior.starter.bottom" => "수호 바지",
                "eqp.warrior.starter.gloves" => "수호 장갑",
                "eqp.warrior.starter.shoes" => "행군 장화",
                "eqp.warrior.starter.necklace" => "맹세의 펜던트",
                "eqp.warrior.starter.ring" => "무쇠의 약속",
                _ => fallback
            };
        }
    }
}
