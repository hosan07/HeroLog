using System;
using HeroLog.Acquisition;
using HeroLog.Combat;
using HeroLog.Missions;
using HeroLog.Party;
using HeroLog.Pets;
using HeroLog.Save;
using HeroLog.Skills;
using HeroLog.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HeroLog.Prototype
{
    public sealed class HeroLogPrototypeController : MonoBehaviour
    {
        [SerializeField]
        private Sprite backgroundSprite;

        [SerializeField]
        private Sprite forestBackgroundSprite;

        [SerializeField]
        private Sprite heroSprite;

        [SerializeField]
        private Sprite warriorSprite;

        [SerializeField]
        private Sprite monsterSprite;

        [SerializeField]
        private Sprite acornBanditSprite;

        [SerializeField]
        private RuntimeAnimatorController heroRunAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController monsterBounceAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController warriorRunAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController acornAttackAnimatorController;

        [SerializeField]
        private Sprite forestWardenGolemSprite;

        [SerializeField]
        private RuntimeAnimatorController heroHitAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController heroDeathAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController warriorAttackAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController warriorHitAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController warriorDeathAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController forestWardenGolemIdleAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController forestWardenGolemAttackAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController forestWardenGolemHitAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController forestWardenGolemDeathAnimatorController;

        [SerializeField]
        private Sprite hitEffectSprite;

        [SerializeField]
        private Sprite incapacitatedEffectSprite;

        [SerializeField]
        private Sprite safeReturnEffectSprite;

        [SerializeField]
        private Font koreanFont;

        [SerializeField]
        private TMP_FontAsset koreanFontAsset;

        [SerializeField]
        private Sprite[] equipmentSlotSprites = new Sprite[9];

        [SerializeField]
        private Sprite[] equipmentRarityFrameSprites = new Sprite[6];

        [SerializeField]
        private Sprite[] equipmentForgeEffectSprites = new Sprite[6];

        private static readonly Color Navy = HeroLogUiTheme.Primary;
        private static readonly Color Sky = new Color32(208, 239, 245, 255);
        private static readonly Color Cream = HeroLogUiTheme.Surface;
        private static readonly Color Mint = HeroLogUiTheme.Success;
        private static readonly Color Lime = new Color32(174, 220, 95, 255);
        private static readonly Color Coral = HeroLogUiTheme.Danger;
        private static readonly Color Gold = HeroLogUiTheme.Action;
        private const float BackgroundLoopWidth = 390f;
        private const float BackgroundScrollSpeed = 13f;
        private const float GroundLoopWidth = 360f;
        private const float GroundScrollSpeed = 46f;
        private const string LegacyEquipmentFlowSaveKey =
            "HeroLog.EquipmentFlow.v001";

        private ForwardBattleSimulation simulation;
        private BossBattleSimulation bossBattle;
        private PartySurvivalSimulation partySurvival;
        private EquipmentDungeonBattleConfig dungeonBattleConfig;
        private EquipmentDungeonBattleSimulation dungeonBattle;
        private GoldMineBattleConfig goldMineBattleConfig;
        private GoldMineBattleSimulation goldMineBattle;
        private DailyMissionAchievementService missions;
        private AdventurerSkillLoadoutService skillLoadouts;
        private EquipmentDungeonRunPolicy dungeonRunPolicy;
        private GoldMineRunPolicy goldMineRunPolicy;
        private PartySurvivalSimulation dungeonPartySurvival;
        private AdventurerParty party;
        private EquipmentAcquisitionService equipmentFlow;
        private PetGachaGrowthConfig petConfig;
        private PetCollectionService petCollection;
        private PetSpriteCatalog petSpriteCatalog;
        private EquipmentDungeonArtCatalog dungeonArtCatalog;
        private GoldMineArtCatalog goldMineArtCatalog;
        private MissionArtCatalog missionArtCatalog;
        private MageArtCatalog mageArtCatalog;
        private RogueArtCatalog rogueArtCatalog;
        private readonly MissionClaimVfxState missionClaimVfx =
            new MissionClaimVfxState();
        private HeroLogSaveStore saveStore;
        private HeroLogSaveCoordinator saveCoordinator;
        private HeroLogSettingsStore settingsStore;
        private HeroLogSettingsData deviceSettings;
        private DungeonSaveData dungeonState;
        private GoldMineSaveData goldMineState;
        private Font font;
        private TMP_FontAsset fontAsset;
        private TMP_Text stageText;
        private TMP_Text locationText;
        private TMP_Text progressText;
        private TMP_Text monsterHealthText;
        private TMP_Text goldText;
        private TMP_Text diamondText;
        private TMP_Text partyNameText;
        private TMP_Text partyPowerText;
        private TMP_Text statusText;
        private TMP_Text targetMarker;
        private TMP_Text warriorPurchaseText;
        private TMP_Text growNavigationText;
        private TMP_Text gearNavigationText;
        private TMP_Text adventureNavigationText;
        private TMP_Text dungeonNavigationText;
        private TMP_Text shopNavigationText;
        private TMP_Text growthClassText;
        private TMP_Text growthRosterText;
        private TMP_Text growthLevelText;
        private TMP_Text growthPowerText;
        private TMP_Text growthAttackText;
        private TMP_Text growthHealthText;
        private TMP_Text growthCriticalText;
        private TMP_Text growthStatusText;
        private TMP_Text growthLevelUpText;
        private TMP_Text petSummaryText;
        private TMP_Text petDetailText;
        private TMP_Text petStatsText;
        private TMP_Text petStatusText;
        private TMP_Text petEffectText;
        private TMP_Text petPityText;
        private TMP_Text petUnlockText;
        private TMP_Text petUnlockEyebrowText;
        private TMP_Text petLevelCostText;
        private Image petRepresentativeImage;
        private RectTransform petLockCard;
        private RectTransform petRepresentativeCard;
        private Button adventurerGrowthTabButton;
        private Button petGrowthTabButton;
        private Button petEquipButton;
        private Button petLevelUpButton;
        private Button petSummonSingleButton;
        private Button petSummonTenButton;
        private Button petSummonTutorialButton;
        private Button petGachaCloseButton;
        private RectTransform petGrowthRoot;
        private RectTransform petGachaResultOverlay;
        private TMP_Text petGachaResultText;
        private TMP_Text petGachaRecoveryText;
        private Button missionEntryButton;
        private TMP_Text missionEntryBadgeText;
        private RectTransform missionOverlay;
        private RectTransform missionCardRoot;
        private RectTransform missionDailyRoot;
        private RectTransform missionAchievementRoot;
        private ScrollRect missionDailyListScroll;
        private ScrollRect missionAchievementListScroll;
        private Button missionDailyTabButton;
        private Button missionAchievementTabButton;
        private TMP_Text missionActivityText;
        private TMP_Text missionClaimableBadgeText;
        private TMP_Text missionStatusText;
        private TMP_Text missionLockBannerText;
        private RectTransform missionLockBanner;
        private RectTransform missionActivityCard;
        private Image missionActivityFill;
        private Button missionClaimAllButton;
        private Image missionClaimVfxImage;
        private RectTransform missionClaimFeedbackCard;
        private TMP_Text missionClaimFeedbackText;
        private MissionDailyRowView[] missionDailyRows =
            Array.Empty<MissionDailyRowView>();
        private MissionMilestoneView[] missionMilestones =
            Array.Empty<MissionMilestoneView>();
        private MissionAchievementRowView[] missionAchievementRows =
            Array.Empty<MissionAchievementRowView>();
        private Button[] missionAchievementFilterButtons =
            Array.Empty<Button>();
        private string missionAchievementFilter = "all";
        private bool isMissionAchievementTab;
        private TMP_Text equipmentClassText;
        private TMP_Text equipmentTitleText;
        private TMP_Text equipmentPowerText;
        private TMP_Text equipmentDetailTitleText;
        private TMP_Text equipmentDetailStatsText;
        private TMP_Text equipmentStatusText;
        private TMP_Text battleDropLogText;
        private TMP_Text dungeonResultText;
        private TMP_Text dungeonRuleText;
        private TMP_Text dungeonTicketText;
        private TMP_Text dungeonTierText;
        private TMP_Text dungeonTitleText;
        private TMP_Text dungeonSelectionText;
        private TMP_Text goldMinePreviewText;
        private TMP_Text dungeonBattleWaveText;
        private TMP_Text dungeonBattleEyebrowText;
        private TMP_Text dungeonBattleTimerText;
        private TMP_Text dungeonBattleEnemyText;
        private TMP_Text dungeonBattlePartyText;
        private TMP_Text dungeonBattleResultText;
        private TMP_Text offlineDescriptionText;
        private TMP_Text offlineGoldText;
        private TMP_Text offlineExperienceText;
        private TMP_Text offlineEquipmentText;
        private TMP_Text offlineDismantleText;
        private TMP_Text offlineSmartDropText;
        private TMP_Text archerHealthText;
        private TMP_Text warriorHealthText;
        private TMP_Text mageHealthText;
        private TMP_Text rogueHealthText;
        private TMP_Text bossTimerText;
        private TMP_Text battleStatusEyebrowText;
        private TMP_Text battleStatusTitleText;
        private TMP_Text battleStatusTimerText;
        private TMP_Text battleStatusInstructionText;
        private TMP_Text battleStatusRewardText;
        private TMP_Text combatResultTitleText;
        private TMP_Text combatResultDescriptionText;
        private TMP_Text combatResultRewardText;
        private Image monsterHealthFill;
        private Image dungeonBattleEnemyFill;
        private Image dungeonBattleMonsterImage;
        private Image dungeonBattleBackgroundImage;
        private Image dungeonTicketIcon;
        private Image dungeonResultIcon;
        private Image goldMinePreviewIcon;
        private Image dungeonClearVfxImage;
        private Image archerHealthFill;
        private Image warriorHealthFill;
        private Image mageHealthFill;
        private Image rogueHealthFill;
        private Image survivalEffectImage;
        private Image growthPortraitImage;
        private Image equipmentPortraitImage;
        private Image battleDropIcon;
        private Image battleDropFrame;
        private Button warriorPurchaseButton;
        private Button growNavigationButton;
        private Button gearNavigationButton;
        private Button adventureNavigationButton;
        private Button dungeonNavigationButton;
        private Button shopNavigationButton;
        private RectTransform adventureNavigationIcon;
        private Button archerGrowthButton;
        private Button warriorGrowthButton;
        private Button mageGrowthButton;
        private Button rogueGrowthButton;
        private Button growthLevelUpButton;
        private Button archerEquipmentButton;
        private Button warriorEquipmentButton;
        private Button mageEquipmentButton;
        private Button rogueEquipmentButton;
        private Button equipmentEquipButton;
        private Button equipmentDismantleButton;
        private Button equipmentBulkDismantleButton;
        private Button equipmentForgeOpenButton;
        private Button equipmentForgeEnhanceTabButton;
        private Button equipmentForgePromoteTabButton;
        private Button equipmentForgeActionButton;
        private Button dungeonEnterButton;
        private Button equipmentDungeonModeButton;
        private Button goldMineModeButton;
        private Button dungeonBattleReturnButton;
        private Button dungeonBattleRetryButton;
        private Button combatResultCtaButton;
        private Button dungeonResultSecondaryButton;
        private Button dungeonResultPrimaryButton;
        private Button goldMineConfirmCancelButton;
        private Button goldMineConfirmAcceptButton;
        private Button offlineClaimButton;
        private RectTransform battlefieldRoot;
        private RectTransform topResourceBarRoot;
        private RectTransform bottomNavigationRoot;
        private RectTransform battleStatusHeaderRoot;
        private RectTransform combatResultOverlayRoot;
        private RectTransform combatResultCard;
        private RectTransform growthPanel;
        private RectTransform equipmentPanel;
        private RectTransform equipmentForgeOverlay;
        private RectTransform dungeonPanel;
        private RectTransform goldMinePreviewCard;
        private RectTransform goldMineCheckpointRoot;
        private readonly TMP_Text[] goldMineCheckpointTexts =
            new TMP_Text[3];
        private RectTransform goldMineSafetyCard;
        private TMP_Text goldMineSafetyText;
        private RectTransform dungeonSelectionResultCard;
        private RectTransform dungeonBattlePanel;
        private RectTransform dungeonBattleResultCard;
        private RectTransform dungeonBattleHeaderCard;
        private RectTransform dungeonBattleEnemyCard;
        private RectTransform dungeonBattleActorViewport;
        private RectTransform dungeonBattlePartyCard;
        private RectTransform battlePartyHpGrid;
        private RectTransform dungeonPartyHpGrid;
        private RectTransform dungeonResultOverlay;
        private RectTransform goldMineConfirmOverlay;
        private Image dungeonResultRewardIcon;
        private TMP_Text dungeonResultTitleText;
        private TMP_Text dungeonResultDescriptionText;
        private TMP_Text dungeonResultRewardText;
        private RectTransform offlinePanel;
        private RectTransform offlineOverlay;
        private RectTransform saveStatusPanel;
        private TMP_Text saveStatusTitleText;
        private TMP_Text saveStatusDescriptionText;
        private TMP_Text saveToastText;
        private TMP_Text equipmentForgeCurrencyText;
        private TMP_Text equipmentForgeEyebrowText;
        private TMP_Text equipmentForgeItemText;
        private TMP_Text equipmentForgeProgressText;
        private TMP_Text equipmentForgeCostText;
        private TMP_Text equipmentForgeStatusText;
        private Image equipmentForgeItemIcon;
        private Image equipmentForgeCurrentIcon;
        private Image equipmentForgeNextIcon;
        private RectTransform equipmentForgeCurrentFrame;
        private RectTransform equipmentForgeNextFrame;
        private Image equipmentForgePityFill;
        private Image equipmentForgeEffectImage;
        private bool isForgePromotionTab;
        private Button saveStatusPrimaryButton;
        private RectTransform heroAvatar;
        private RectTransform warriorAvatar;
        private RectTransform mageAvatar;
        private RectTransform rogueAvatar;
        private CanvasGroup heroCanvasGroup;
        private CanvasGroup warriorCanvasGroup;
        private CanvasGroup mageCanvasGroup;
        private CanvasGroup rogueCanvasGroup;
        private Image heroAvatarImage;
        private Image warriorAvatarImage;
        private Image mageAvatarImage;
        private Image rogueAvatarImage;
        private RectTransform mageMagicBolt;
        private Image mageMagicBoltImage;
        private RectTransform mageStarlightBurst;
        private Image mageStarlightBurstImage;
        private RectTransform rogueTwinDaggerTrail;
        private Image rogueTwinDaggerTrailImage;
        private RectTransform rogueShadowAssault;
        private Image rogueShadowAssaultImage;
        private RectTransform rogueSmokeStep;
        private Image rogueSmokeStepImage;
        private Animator heroAnimator;
        private Animator warriorAnimator;
        private MonsterVisual firstMonster;
        private MonsterVisual secondMonster;
        private RectTransform backgroundTileA;
        private RectTransform backgroundTileB;
        private RectTransform groundTileA;
        private RectTransform groundTileB;
        private RectTransform arrow;
        private Image arrowImage;
        private int gold;
        private int diamonds;
        private int highestClearedStage;
        private bool resetConfirmationArmed;
        private float lastLifecycleSaveRealtime = -10f;
        private float missionPartialSaveElapsed;
        private float missionClaimFeedbackRemaining;
        private bool hasUnsavedMissionProgress;
        private float attackPulse;
        private float projectileProgress = 1f;
        private int projectileTargetId;
        private float backgroundScrollOffset;
        private float groundScrollOffset;
        private float warriorJoinReveal;
        private float mageJoinReveal;
        private float rogueJoinReveal;
        private float archerHitPulse;
        private float warriorHitPulse;
        private float mageHitPulse;
        private float rogueHitPulse;
        private float mageAttackTimeRemaining;
        private float mageDeathElapsed;
        private float mageStarlightBurstTimeRemaining;
        private float rogueAttackTimeRemaining;
        private float rogueDeathElapsed;
        private float rogueTwinDaggerTrailTimeRemaining;
        private float rogueShadowAssaultTimeRemaining;
        private float rogueSmokeStepTimeRemaining;
        private float rogueIdleAfterSafeReturnTimeRemaining;
        private float goldMineSettlementRetryRemaining;
        private string pendingGoldMineResultCode = string.Empty;
        private int rogueAttackPreviousFrame = -1;
        private int rogueVfxTargetId;
        private float safeReturnTimeRemaining;
        private float bossAttackPulse;
        private float bossVictoryTimeRemaining;
        private int lastFailedStage;
        private bool isReturningToSafeStage;
        private bool isBossVictoryTransition;
        private bool isBossTimeoutReturn;
        private bool bossRewardWasFirstClear;
        private bool isGrowthView;
        private bool isEquipmentView;
        private bool isDungeonView;
        private bool isGoldMineSelected;
        private bool isGoldMineBattleActive;
        private float combatResultHoldRemaining;
        private readonly CombatResultTransitionTracker combatResultTransitions =
            new CombatResultTransitionTracker();
        private readonly TransactionalConfirmationState
            goldMineEntryConfirmation =
                new TransactionalConfirmationState();
        private readonly ResultVfxGate dungeonResultVfxGate =
            new ResultVfxGate();
        private readonly ResultVfxGate goldMineResultVfxGate =
            new ResultVfxGate();
        private readonly PetGachaRevealTimeline petGachaRevealTimeline =
            new PetGachaRevealTimeline();
        private readonly MageAttackVisualTimeline mageAttackVisualTimeline =
            new MageAttackVisualTimeline();
        private GoldMineBattleActorSnapshot activeGoldMineActorSnapshot;
        private bool mageCaptureImpactVfxStarted;
        private PetViewSnapshot? activePetViewSnapshot;
        private DungeonResultSnapshot? activeDungeonResultSnapshot;
        private GoldMineResultSnapshot? activeGoldMineResultSnapshot;
        private bool recoveredInterruptedDungeonRun;
        private GoldMineSettlementResult startupGoldMineRecovery;
        private PetRecoveryStatus startupPetRecoveryStatus;
        private PetGachaCommitResult startupPetCommitResult;
        private AdventurerClass selectedGrowthClass = AdventurerClass.Archer;
        private string selectedPetId = string.Empty;
        private bool isPetGrowthTab;
        private AdventurerClass selectedEquipmentClass =
            AdventurerClass.Archer;
        private int selectedEquipmentItemIndex;
        private readonly TMP_Text[] equipmentSlotTexts = new TMP_Text[9];
        private readonly Image[] equipmentSlotIcons = new Image[9];
        private readonly Image[] equipmentSlotFrames = new Image[9];
        private readonly Outline[] equipmentSlotOutlines = new Outline[9];
        private readonly Button[] equipmentInventoryButtons = new Button[3];
        private readonly TMP_Text[] equipmentInventoryTexts = new TMP_Text[3];
        private readonly Button[] dungeonSlotButtons = new Button[9];
        private readonly Image[] dungeonSlotIcons = new Image[9];
        private readonly Button[] petSelectionButtons = new Button[8];
        private readonly PetCollectionCardView[] petCollectionCardViews =
            new PetCollectionCardView[8];
        private readonly PetGachaResultCardView[] petGachaResultCardViews =
            new PetGachaResultCardView[10];
        private readonly Button[] battleSkillButtons = new Button[4];
        private readonly TMP_Text[] battleSkillTexts = new TMP_Text[4];
        private readonly Button[] dungeonSkillButtons = new Button[4];
        private readonly TMP_Text[] dungeonSkillTexts = new TMP_Text[4];
        private readonly Button[] growthSkillButtons = new Button[3];
        private readonly SkillCardView[] battleSkillCardViews =
            new SkillCardView[4];
        private readonly SkillCardView[] dungeonSkillCardViews =
            new SkillCardView[4];
        private readonly PartyHpCardView[] battlePartyHpCardViews =
            new PartyHpCardView[4];
        private readonly PartyHpCardView[] dungeonPartyHpCardViews =
            new PartyHpCardView[4];
        private readonly GrowthSkillCardView[] growthSkillCardViews =
            new GrowthSkillCardView[3];
        private RectTransform battleSkillSection;
        private RectTransform dungeonSkillSection;
        private RectTransform skillInfoOverlay;
        private RectTransform skillInfoCard;
        private Image skillInfoIcon;
        private TMP_Text skillInfoPartyText;
        private TMP_Text skillInfoHeroText;
        private TMP_Text skillInfoLabelText;
        private TMP_Text skillInfoRoleText;
        private TMP_Text skillInfoNameText;
        private TMP_Text skillInfoEffectText;
        private TMP_Text skillInfoTargetText;
        private TMP_Text skillInfoCooldownText;
        private TMP_Text skillInfoStateText;
        private TMP_Text skillInfoBlockedText;
        private Button skillManageButton;
        private TMP_Text skillManageButtonText;
        private RectTransform growthSkillRoot;
        private Button growthStatsTabButton;
        private Button growthSkillsTabButton;
        private TMP_Text growthSkillEquippedText;
        private TMP_Text growthSkillCompareText;
        private TMP_Text growthSkillStatusText;
        private Image growthEquippedSkillIcon;
        private TMP_Text growthEquippedSkillRoleText;
        private TMP_Text growthEquippedSkillNameText;
        private TMP_Text growthEquippedSkillEffectText;
        private RectTransform growthSkillComparePanel;
        private Button growthSkillEquipButton;
        private string selectedGrowthSkillId = string.Empty;
        private bool isGrowthSkillSubtab;
        private float dungeonClearVfxElapsed;
        private bool isDungeonClearVfxPlaying;
        private Sprite[] activeDungeonVfxFrames =
            Array.Empty<Sprite>();
        private AdventurerClass selectedSkillInfoClass;
        private SkillBattleContext selectedSkillInfoContext;
        private readonly GameObject[] adventurerGrowthObjects =
            new GameObject[10];
        private RectTransform mageRecruitmentOverlay;
        private TMP_Text mageRecruitmentEyebrowText;
        private TMP_Text mageRecruitmentTitleText;
        private TMP_Text mageRecruitmentNameText;
        private TMP_Text mageRecruitmentConditionText;
        private readonly TMP_Text[] mageRecruitmentConditionTexts =
            new TMP_Text[3];
        private TMP_Text mageRecruitmentPlacementText;
        private TMP_Text mageRecruitmentSkillText;
        private TMP_Text mageRecruitmentStatusText;
        private Button mageRecruitmentConfirmButton;
        private Image mageRecruitmentCutoutImage;
        private Image mageRecruitmentArtCardImage;
        private Outline mageRecruitmentArtCardOutline;
        private AdventurerClass pendingRecruitmentClass =
            AdventurerClass.Mage;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            saveStore = new HeroLogSaveStore(
                Application.persistentDataPath);
            settingsStore = new HeroLogSettingsStore(
                Application.persistentDataPath);
            deviceSettings = settingsStore.Load();
            SaveLoadResult saveLoad = saveStore.Load();
            HeroLogSaveData activeSave = saveLoad.HasData
                ? saveLoad.Data
                : HeroLogInitialSaveFactory.Create(
                    Application.version,
                    DateTimeOffset.UtcNow);
            saveCoordinator = new HeroLogSaveCoordinator(
                saveStore,
                Application.version,
                activeSave)
            {
                IsReadOnly =
                    saveLoad.Status == SaveLoadStatus.AllFilesCorrupt ||
                    saveLoad.Status == SaveLoadStatus.UpdateRequired
            };

            party = new AdventurerParty();
            if (saveLoad.HasData)
            {
                party.RestorePartyState(activeSave.progress.party);
            }
            skillLoadouts = new AdventurerSkillLoadoutService(
                AdventurerSkillConfig.Load());
            skillLoadouts.Restore(
                activeSave.progress.skills,
                party);

            equipmentFlow = new EquipmentAcquisitionService(
                party,
                EquipmentFlowConfig.Load(),
                new SeededEquipmentRandom(
                    unchecked((int)DateTime.UtcNow.Ticks)));
            if (saveLoad.HasData)
            {
                equipmentFlow.RestoreState(
                    activeSave.progress.equipmentFlow);
            }
            else if (saveLoad.Status == SaveLoadStatus.NoSave)
            {
                string legacyEquipmentFlow =
                    PlayerPrefs.GetString(
                        LegacyEquipmentFlowSaveKey,
                        string.Empty);
                if (!string.IsNullOrWhiteSpace(legacyEquipmentFlow))
                {
                    equipmentFlow.RestoreJson(legacyEquipmentFlow);
                }
            }

            if (!saveCoordinator.IsReadOnly)
            {
                equipmentFlow.GrantTutorialEquipment();
            }

            gold = activeSave.progress.gold;
            diamonds = activeSave.progress.diamonds;
            highestClearedStage =
                activeSave.progress.highestClearedStage;
            missions = new DailyMissionAchievementService(
                DailyMissionAchievementConfig.Load());
            missions.Restore(
                activeSave.progress.missions,
                DateTimeOffset.UtcNow);
            petConfig = PetGachaGrowthConfig.Load();
            petSpriteCatalog = PetSpriteCatalog.Load();
            dungeonArtCatalog = EquipmentDungeonArtCatalog.Load();
            goldMineArtCatalog = GoldMineArtCatalog.Load();
            missionArtCatalog = MissionArtCatalog.Load();
            mageArtCatalog = MageArtCatalog.Load();
            rogueArtCatalog = RogueArtCatalog.Load();
            petCollection = new PetCollectionService(petConfig);
            petCollection.Restore(activeSave.progress.pets);
            PetRecoveryResult petRecovery =
                petCollection.RecoverPending();
            startupPetRecoveryStatus = petRecovery.Status;
            startupPetCommitResult = petRecovery.CommitResult;
            diamonds += petRecovery.DiamondRefund;
            if (startupPetCommitResult.Succeeded)
            {
                RecordMissionEvent(
                    "pet_summon_committed",
                    1,
                    startupPetCommitResult.TransactionId,
                    eventWillBeSavedAtomically: true);
                RecordMissionEvent(
                    "unique_pets_owned",
                    petCollection.OwnedCount,
                    $"unique-pets:{startupPetCommitResult.TransactionId}",
                    eventWillBeSavedAtomically: true,
                    useMaximum: true);
            }
            SynchronizePetPartyBonuses();
            dungeonState = activeSave.progress.dungeon ??
                new DungeonSaveData();
            dungeonBattleConfig =
                EquipmentDungeonBattleConfig.Load();
            dungeonRunPolicy =
                new EquipmentDungeonRunPolicy(dungeonBattleConfig);
            dungeonBattle =
                new EquipmentDungeonBattleSimulation(
                    dungeonBattleConfig);
            goldMineState = dungeonState.goldMine ??
                new GoldMineSaveData();
            dungeonState.goldMine = goldMineState;
            goldMineBattleConfig =
                GoldMineBattleConfig.Load();
            goldMineRunPolicy =
                new GoldMineRunPolicy(goldMineBattleConfig);
            goldMineBattle =
                new GoldMineBattleSimulation(
                    goldMineBattleConfig);
            if (dungeonState.selectedSlot >= 0 &&
                dungeonState.selectedSlot <
                AdventurerEquipment.Slots.Count)
            {
                equipmentFlow.SelectedDungeonSlot =
                    AdventurerEquipment.Slots[
                        dungeonState.selectedSlot];
            }

            recoveredInterruptedDungeonRun =
                dungeonRunPolicy.ResolveInterrupted(
                    dungeonState,
                    out string interruptedRunId);
            if (recoveredInterruptedDungeonRun &&
                !string.IsNullOrWhiteSpace(interruptedRunId))
            {
                equipmentFlow.TryRecordRewardTransaction(
                    interruptedRunId);
                dungeonRunPolicy.RefreshDailyTickets(
                    dungeonState,
                    DateTimeOffset.UtcNow);
            }
            selectedGrowthClass = ParseClass(
                activeSave.progress.selectedGrowthClass,
                AdventurerClass.Archer);
            selectedEquipmentClass = ParseClass(
                activeSave.progress.selectedEquipmentClass,
                AdventurerClass.Archer);
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            OfflineEquipmentReward offlineReward = default;
            bool hasOfflineReward =
                saveLoad.HasData &&
                equipmentFlow.LastSeenUnixSeconds > 0 &&
                now > equipmentFlow.LastSeenUnixSeconds + 59;
            if (hasOfflineReward)
            {
                string transactionId =
                    $"offline:{equipmentFlow.LastSeenUnixSeconds}:{now}";
                hasOfflineReward =
                    equipmentFlow.TryClaimOfflineReward(
                        equipmentFlow.LastSafeStageId,
                        TimeSpan.FromSeconds(
                            now - equipmentFlow.LastSeenUnixSeconds),
                        transactionId,
                        out offlineReward);
                if (hasOfflineReward)
                {
                    gold += offlineReward.Gold;
                    RecordMissionEvent(
                        "offline_reward_claimed",
                        1,
                        transactionId,
                        eventWillBeSavedAtomically: true);
                }
            }

            equipmentFlow.LastSeenUnixSeconds = now;
            simulation = new ForwardBattleSimulation(
                new BattleConfig(
                    heroDamage: party.TotalAttackDamage,
                    attackIntervalSeconds: 0.55f,
                    baseMonsterHealth: 33,
                    monsterHealthPerStage: 9,
                    killsPerStage: 5));
            int restoredStage = saveLoad.Status ==
                SaveLoadStatus.RecoveredBackup
                    ? activeSave.progress.safeStage
                    : activeSave.progress.currentStage;
            simulation.RestoreStage(Mathf.Max(1, restoredStage));
            bossBattle = new BossBattleSimulation(
                Stage10BossConfig.Load());
            if (simulation.Stage == bossBattle.StageNumber)
            {
                bossBattle.Start();
            }
            partySurvival = new PartySurvivalSimulation(
                PartySurvivalConfigData.Load(),
                GetDeployedAdventurerSnapshots());
            startupGoldMineRecovery =
                goldMineRunPolicy.RecoverPendingAtomic(
                    goldMineState,
                    ref gold,
                    SaveEquipmentFlowState);

            fontAsset = koreanFontAsset;
            if (fontAsset == null)
            {
                font = koreanFont != null
                    ? koreanFont
                    : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                fontAsset = TMP_FontAsset.CreateFontAsset(font);
                fontAsset.name = "Hero Log Runtime SDF";
            }
            BuildInterface();
            RefreshInterface();
            ShowStartupSaveStatus(saveLoad);
            if (hasOfflineReward)
            {
                ShowOfflineReward(offlineReward);
            }
            if (recoveredInterruptedDungeonRun)
            {
                dungeonResultText.text =
                    T(HeroLogTextKey.DungeonInterrupted);
            }
            if (startupGoldMineRecovery.Status ==
                GoldMineSettlementStatus.Committed)
            {
                dungeonResultText.text =
                    $"중단된 채굴 기록을 정리하고 골드 " +
                    $"{startupGoldMineRecovery.AwardedGold:N0}을 복구했어요.";
            }
            ShowStartupPetRecovery();

            SaveEquipmentFlowState();
        }

        private void Update()
        {
            if (simulation == null)
            {
                return;
            }

            AdvanceMissionClaimVfx(Time.deltaTime);
            AdvancePetGachaReveal(Time.unscaledDeltaTime);
            AdvanceCombatResultPresentation(Time.deltaTime);
            if (dungeonBattlePanel != null &&
                dungeonBattlePanel.gameObject.activeSelf)
            {
                AdvanceDungeonClearVfx(Time.deltaTime);
                if (isGoldMineBattleActive &&
                    goldMineBattle.IsRunning)
                {
                    AdvanceGoldMineBattle(Time.deltaTime);
                }
                else if (isGoldMineBattleActive &&
                    !string.IsNullOrWhiteSpace(
                        pendingGoldMineResultCode))
                {
                    goldMineSettlementRetryRemaining =
                        Mathf.Max(
                            0f,
                            goldMineSettlementRetryRemaining -
                            Time.deltaTime);
                    if (goldMineSettlementRetryRemaining <= 0f)
                    {
                        CompleteGoldMine(
                            pendingGoldMineResultCode);
                    }
                }
                else if (!isGoldMineBattleActive &&
                    dungeonBattle.IsRunning)
                {
                    AdvanceEquipmentDungeonBattle(
                        Time.deltaTime);
                }

                RefreshDungeonBattleInterface();
                return;
            }

            if (isReturningToSafeStage)
            {
                AdvanceSafeReturn(Time.deltaTime);
                archerHitPulse = Mathf.MoveTowards(
                    archerHitPulse,
                    0f,
                    Time.deltaTime * 6f);
                warriorHitPulse = Mathf.MoveTowards(
                    warriorHitPulse,
                    0f,
                    Time.deltaTime * 6f);
                mageHitPulse = Mathf.MoveTowards(
                    mageHitPulse,
                    0f,
                    Time.deltaTime * 6f);
                rogueHitPulse = Mathf.MoveTowards(
                    rogueHitPulse,
                    0f,
                    Time.deltaTime * 6f);
                AnimateTravel(Time.deltaTime);
                AnimateBattle();
                RefreshInterface();
                SaveWriteResult returnSave = saveCoordinator.Tick(
                    Time.deltaTime,
                    CaptureProgressData(),
                    DateTimeOffset.UtcNow);
                HandleSaveWriteResult(returnSave);
                return;
            }

            if (isBossVictoryTransition)
            {
                AdvanceBossVictoryTransition(Time.deltaTime);
                FinishBattleFrame(Time.deltaTime);
                return;
            }

            if (simulation.Stage == bossBattle.StageNumber)
            {
                EnsureBossBattleStarted();
                AdvanceBossBattle(Time.deltaTime);
                FinishBattleFrame(Time.deltaTime);
                return;
            }

            AdvanceRepresentativeSkills(
                Time.deltaTime,
                SkillBattleContext.MainWave,
                partySurvival,
                simulation.HasCurrentTarget);
            ForwardBattleStepResult result = simulation.Advance(Time.deltaTime);
            HandleForwardBattleStep(result);
            PartySurvivalStepResult survivalResult =
                partySurvival.Advance(
                    Time.deltaTime *
                        skillLoadouts.GetEnemyAttackTimeMultiplier(),
                    simulation.Stage,
                    simulation.HasMonsterInAttackRange,
                    skillLoadouts.GetForcedTarget(),
                    skillLoadouts.GetIncomingDamageMultiplier);
            HandlePartySurvivalResult(survivalResult);

            FinishBattleFrame(Time.deltaTime);
        }

        private void HandleForwardBattleStep(
            ForwardBattleStepResult result)
        {
            if (result.AttackCount > 0)
            {
                attackPulse = 1f;
                mageAttackTimeRemaining =
                    MageArtCatalog.AttackFrameCount /
                    MageArtCatalog.AttackFramesPerSecond;
                projectileProgress = 0f;
                projectileTargetId = result.LastTargetId;
                arrowImage.enabled = true;
                mageAttackVisualTimeline.Begin();
                StartRogueAttackVisual(result.LastTargetId);
            }

            if (result.LastHitMonsterId > 0)
            {
                GetMonsterVisual(result.LastHitMonsterId).HitPulse = 1f;
            }

            if (result.DefeatedMonsters > 0)
            {
                RecordMissionEvent(
                    "monster_killed",
                    result.DefeatedMonsters,
                    $"main-kill:{Guid.NewGuid():N}");
                gold += result.DefeatedMonsters * (5 + simulation.Stage * 2);
                saveCoordinator.MarkDirty();
                statusText.text = result.StageAdvanced
                    ? F(HeroLogTextKey.StageOpened, simulation.Stage)
                    : F(
                        HeroLogTextKey.MonsterDefeated,
                        result.DefeatedMonsters);
                bool equipmentStateChanged = false;
                for (int index = 0;
                     index < result.DefeatedMonsters;
                     index++)
                {
                    EquipmentAcquisitionResult normalDrop =
                        equipmentFlow.TryNormalMonsterDrop(
                            CurrentStageId());
                    equipmentStateChanged |= HandleAcquisitionResult(
                        normalDrop);
                }

                if (equipmentStateChanged || result.StageAdvanced)
                {
                    if (result.StageAdvanced)
                    {
                        equipmentFlow.LastSafeStageId =
                            StageIdMappingPolicy.ToContentStageId(
                                simulation.Stage - 1);
                        RecordMissionEvent(
                            "main_stage_cleared",
                            1,
                            $"main-stage:{Guid.NewGuid():N}",
                            eventWillBeSavedAtomically: true);
                    }
                    highestClearedStage = Mathf.Max(
                        highestClearedStage,
                        simulation.Stage - 1);
                    if (simulation.Stage == bossBattle.StageNumber)
                    {
                        EnsureBossBattleStarted();
                    }
                    SaveEquipmentFlowState();
                }
            }

            if (result.WasMonsterRespawned(firstMonster.Id))
            {
                firstMonster.BeginRespawnReveal();
            }

            if (result.WasMonsterRespawned(secondMonster.Id))
            {
                secondMonster.BeginRespawnReveal();
            }

            if (result.RespawnedMonsterMask != 0)
            {
                statusText.text = T(HeroLogTextKey.NewMonster);
            }
        }

        private void FinishBattleFrame(float deltaTime)
        {
            attackPulse = Mathf.MoveTowards(
                attackPulse,
                0f,
                deltaTime * 5f);
            bossAttackPulse = Mathf.MoveTowards(
                bossAttackPulse,
                0f,
                deltaTime * 5f);
            archerHitPulse = Mathf.MoveTowards(
                archerHitPulse,
                0f,
                deltaTime * 6f);
            warriorHitPulse = Mathf.MoveTowards(
                warriorHitPulse,
                0f,
                deltaTime * 6f);
            mageHitPulse = Mathf.MoveTowards(
                mageHitPulse,
                0f,
                deltaTime * 6f);
            rogueHitPulse = Mathf.MoveTowards(
                rogueHitPulse,
                0f,
                deltaTime * 6f);
            mageAttackTimeRemaining = Mathf.Max(
                0f,
                mageAttackTimeRemaining - deltaTime);
            if (partySurvival.IsAlive(AdventurerClass.Mage))
            {
                mageDeathElapsed = 0f;
            }
            else
            {
                mageDeathElapsed += deltaTime;
            }
            mageStarlightBurstTimeRemaining = Mathf.Max(
                0f,
                mageStarlightBurstTimeRemaining - deltaTime);
            mageAttackVisualTimeline.Advance(deltaTime);
            AdvanceRogueVisualTimers(deltaTime);
            projectileProgress = Mathf.MoveTowards(
                projectileProgress,
                1f,
                deltaTime / 0.2f);
            AnimateTravel(deltaTime);
            AnimateBattle();
            RefreshInterface();
            SaveWriteResult periodicSave = saveCoordinator.Tick(
                deltaTime,
                CaptureProgressData(),
                DateTimeOffset.UtcNow);
            HandleSaveWriteResult(periodicSave);
            if (periodicSave.Succeeded)
            {
                ClearMissionSaveSchedule();
            }
            else if (hasUnsavedMissionProgress)
            {
                missionPartialSaveElapsed += deltaTime;
                if (missionPartialSaveElapsed >= 10f)
                {
                    SaveEquipmentFlowState();
                }
            }
        }

        private void StartRogueAttackVisual(int targetId)
        {
            if (!party.GetSnapshot(
                    AdventurerClass.Rogue).IsDeployed ||
                !partySurvival.IsAlive(AdventurerClass.Rogue))
            {
                return;
            }

            rogueAttackTimeRemaining =
                RogueArtCatalog.AttackFrameCount /
                RogueArtCatalog.AttackFramesPerSecond;
            rogueAttackPreviousFrame = -1;
            rogueVfxTargetId = targetId;
        }

        private void AdvanceRogueVisualTimers(float deltaTime)
        {
            if (rogueAttackTimeRemaining > 0f)
            {
                float attackDuration =
                    RogueArtCatalog.AttackFrameCount /
                    RogueArtCatalog.AttackFramesPerSecond;
                float elapsed =
                    attackDuration - rogueAttackTimeRemaining;
                int currentFrame =
                    rogueArtCatalog.GetAttackFrameIndex(elapsed);
                for (int frame = rogueAttackPreviousFrame + 1;
                     frame <= currentFrame;
                     frame++)
                {
                    if (RogueArtCatalog.IsAttackImpactFrame(frame))
                    {
                        rogueTwinDaggerTrailTimeRemaining =
                            RogueArtCatalog.TwinDaggerTrailFrameCount /
                            RogueArtCatalog
                                .TwinDaggerTrailFramesPerSecond;
                    }
                }

                rogueAttackPreviousFrame = currentFrame;
                rogueAttackTimeRemaining = Mathf.Max(
                    0f,
                    rogueAttackTimeRemaining - deltaTime);
            }

            rogueTwinDaggerTrailTimeRemaining = Mathf.Max(
                0f,
                rogueTwinDaggerTrailTimeRemaining - deltaTime);
            rogueShadowAssaultTimeRemaining = Mathf.Max(
                0f,
                rogueShadowAssaultTimeRemaining - deltaTime);
            rogueSmokeStepTimeRemaining = Mathf.Max(
                0f,
                rogueSmokeStepTimeRemaining - deltaTime);
            rogueIdleAfterSafeReturnTimeRemaining = Mathf.Max(
                0f,
                rogueIdleAfterSafeReturnTimeRemaining - deltaTime);
            if (partySurvival.IsAlive(AdventurerClass.Rogue))
            {
                rogueDeathElapsed = 0f;
            }
            else
            {
                rogueDeathElapsed += deltaTime;
            }
        }

        private void EnsureBossBattleStarted()
        {
            if (bossBattle.IsActive ||
                isBossVictoryTransition ||
                isReturningToSafeStage)
            {
                return;
            }

            bossBattle.Start();
            skillLoadouts.ResetRuntime();
            projectileProgress = 1f;
            arrowImage.enabled = false;
            statusText.text = T(HeroLogTextKey.BossIntro);
        }

        private void AdvanceBossBattle(float deltaTime)
        {
            if (AdvanceRepresentativeSkills(
                    deltaTime,
                    SkillBattleContext.Boss,
                    partySurvival,
                    bossBattle.IsActive))
            {
                return;
            }

            BossBattleStepResult bossResult = bossBattle.Advance(
                deltaTime,
                GetAlivePartyDamage());
            if (bossResult.AttackCount > 0)
            {
                attackPulse = 1f;
                mageAttackTimeRemaining =
                    MageArtCatalog.AttackFrameCount /
                    MageArtCatalog.AttackFramesPerSecond;
                projectileProgress = 0f;
                projectileTargetId = firstMonster.Id;
                arrowImage.enabled = true;
                mageAttackVisualTimeline.Begin();
                StartRogueAttackVisual(firstMonster.Id);
            }

            if (bossResult.DamageDealt > 0)
            {
                firstMonster.HitPulse = 1f;
            }

            if (bossResult.BossDefeated)
            {
                HandleBossVictory();
                return;
            }

            if (bossResult.TimedOut)
            {
                BeginBossTimeoutReturn();
                return;
            }

            PartySurvivalStepResult survivalResult =
                partySurvival.AdvanceWithDamage(
                    deltaTime *
                        skillLoadouts.GetEnemyAttackTimeMultiplier(),
                    bossBattle.BossAttackDamage,
                    canMonsterAttack: true,
                    skillLoadouts.GetForcedTarget(),
                    skillLoadouts.GetIncomingDamageMultiplier);
            if (survivalResult.AttackCount > 0)
            {
                bossAttackPulse = 1f;
            }
            HandlePartySurvivalResult(survivalResult);
        }

        private void HandleBossVictory()
        {
            RecordMissionEvent(
                "monster_killed",
                1,
                $"boss-kill:{Guid.NewGuid():N}",
                eventWillBeSavedAtomically: true);
            RecordMissionEvent(
                "boss_defeated",
                1,
                $"boss-defeat:{Guid.NewGuid():N}",
                eventWillBeSavedAtomically: true);
            RecordMissionEvent(
                "main_stage_cleared",
                1,
                $"boss-stage-clear:{Guid.NewGuid():N}",
                eventWillBeSavedAtomically: true);
            bool isFirstClear =
                !equipmentFlow.HasClaimedBossFirstClear(
                    bossBattle.StageId);
            bossRewardWasFirstClear = isFirstClear;
            EquipmentAcquisitionResult reward = isFirstClear
                ? equipmentFlow.ClaimBossFirstClear(
                    bossBattle.StageId)
                : equipmentFlow.TryRepeatBossDrop(
                    bossBattle.StageId);
            bool equipmentChanged = HandleAcquisitionResult(
                reward,
                isBossReward: isFirstClear);
            if (!equipmentChanged && !isFirstClear)
            {
                battleDropLogText.text =
                    T(HeroLogTextKey.BossRepeatReward);
            }

            highestClearedStage = Mathf.Max(
                highestClearedStage,
                bossBattle.StageNumber);
            equipmentFlow.LastSafeStageId = bossBattle.StageId;
            partySurvival.RestoreFullHealth();
            skillLoadouts.ResetRuntime();
            rogueDeathElapsed = 0f;
            rogueAttackTimeRemaining = 0f;
            rogueTwinDaggerTrailTimeRemaining = 0f;
            rogueShadowAssaultTimeRemaining = 0f;
            rogueSmokeStepTimeRemaining = 0f;
            rogueIdleAfterSafeReturnTimeRemaining = 0.75f;
            RefreshActivePartyDamage();
            isBossVictoryTransition = true;
            bossVictoryTimeRemaining = 0.9f;
            projectileProgress = 1f;
            arrowImage.enabled = false;
            statusText.text = T(HeroLogTextKey.BossVictory) +
                " · " +
                (isFirstClear
                    ? "현재 파티 직업 장비 1개 확정"
                    : T(HeroLogTextKey.BossRepeatReward));
            SetCombatResultState(CombatResultState.BossVictory);
            SaveEquipmentFlowState();
        }

        private void AdvanceBossVictoryTransition(float deltaTime)
        {
            bossVictoryTimeRemaining = Mathf.Max(
                0f,
                bossVictoryTimeRemaining - deltaTime);
            if (bossVictoryTimeRemaining > 0f)
            {
                statusText.text = T(HeroLogTextKey.BossVictory);
                return;
            }

            isBossVictoryTransition = false;
            simulation.RestoreStage(bossBattle.StageNumber + 1);
            bossBattle.Reset();
            ClearCombatResult();
            statusText.text =
                T(HeroLogTextKey.BossContinue) +
                " · " +
                F(HeroLogTextKey.StageOpened, simulation.Stage);
            SaveEquipmentFlowState();
        }

        private void BeginBossTimeoutReturn()
        {
            lastFailedStage = bossBattle.StageNumber;
            int returnStage =
                PartySafeReturnPolicy.GetReturnStage(lastFailedStage);
            isReturningToSafeStage = true;
            isBossTimeoutReturn = true;
            safeReturnTimeRemaining =
                partySurvival.SafeReturnDelaySeconds;
            equipmentFlow.LastSafeStageId =
                StageIdMappingPolicy.ToContentStageId(returnStage);
            simulation.RestoreStage(returnStage);
            bossBattle.Reset();
            projectileProgress = 1f;
            arrowImage.enabled = false;
            statusText.text =
                T(HeroLogTextKey.BossTimeout) +
                " · " +
                F(HeroLogTextKey.ReturningSafeStage, returnStage);
            SetCombatResultState(CombatResultState.BossTimeout);
            SaveEquipmentFlowState();
        }

        private int GetAlivePartyDamage()
        {
            int totalDamage = 0;
            AdventurerClass[] deployedClasses =
                party.GetDeployedClasses();
            for (int index = 0; index < deployedClasses.Length; index++)
            {
                AdventurerClass adventurerClass =
                    deployedClasses[index];
                if (partySurvival.IsAlive(adventurerClass))
                {
                    int attack =
                        party.GetSnapshot(adventurerClass).AttackDamage;
                    totalDamage += Mathf.RoundToInt(
                        attack *
                        skillLoadouts.GetOutgoingDamageMultiplier(
                            adventurerClass,
                            SkillBattleContext.Boss));
                }
            }

            return Mathf.Max(0, totalDamage);
        }

        private bool AdvanceRepresentativeSkills(
            float deltaTime,
            SkillBattleContext context,
            PartySurvivalSimulation survival,
            bool hasTarget)
        {
            if (skillLoadouts == null || survival == null)
            {
                return false;
            }

            SkillActivation[] activations = skillLoadouts.Advance(
                deltaTime,
                context,
                party,
                survival.IsAlive,
                hero => survival.GetSnapshot(hero).HealthRatio,
                hasTarget);
            for (int index = 0; index < activations.Length; index++)
            {
                SkillActivation activation = activations[index];
                AdventurerSkillDefinition skill =
                    activation.Skill;
                statusText.text =
                    F(
                        HeroLogTextKey.SkillAutoActivated,
                        GetClassDisplayName(
                            activation.AdventurerClass),
                        skill.koreanName);
                if (activation.AdventurerClass ==
                        AdventurerClass.Mage &&
                    string.Equals(
                        skill.skillId,
                        "mage_starlight_burst",
                        StringComparison.Ordinal) &&
                    context != SkillBattleContext.EquipmentDungeon)
                {
                    mageStarlightBurstTimeRemaining =
                        MageArtCatalog.StarlightBurstFrameCount /
                        MageArtCatalog.VfxFramesPerSecond;
                    projectileTargetId =
                        context == SkillBattleContext.Boss
                            ? firstMonster.Id
                            : simulation.CurrentTarget.Id;
                }
                if (activation.AdventurerClass ==
                        AdventurerClass.Rogue &&
                    context != SkillBattleContext.EquipmentDungeon)
                {
                    rogueVfxTargetId =
                        context == SkillBattleContext.Boss
                            ? firstMonster.Id
                            : simulation.CurrentTarget.Id;
                    if (string.Equals(
                            skill.skillId,
                            "rogue_shadow_assault",
                            StringComparison.Ordinal))
                    {
                        rogueShadowAssaultTimeRemaining =
                            RogueArtCatalog.ShadowAssaultFrameCount /
                            RogueArtCatalog
                                .ShadowAssaultFramesPerSecond;
                    }
                    else if (string.Equals(
                                 skill.skillId,
                                 "rogue_smoke_step",
                                 StringComparison.Ordinal))
                    {
                        rogueSmokeStepTimeRemaining =
                            RogueArtCatalog.SmokeStepFrameCount /
                            RogueArtCatalog
                                .SmokeStepFramesPerSecond;
                    }
                }
                if (skill.EffectType !=
                    AdventurerSkillEffectType.AreaDamage)
                {
                    continue;
                }

                int damage = Mathf.Max(
                    1,
                    Mathf.RoundToInt(
                        party.GetSnapshot(
                            activation.AdventurerClass).AttackDamage *
                        skill.damageMultiplier));
                if (context == SkillBattleContext.MainWave)
                {
                    HandleForwardBattleStep(
                        simulation.ApplySkillDamage(
                            damage,
                            skill.maximumTargets));
                }
                else if (context == SkillBattleContext.Boss)
                {
                    BossBattleStepResult result =
                        bossBattle.ApplySkillDamage(damage);
                    if (result.BossDefeated)
                    {
                        HandleBossVictory();
                        return true;
                    }
                }
                else
                {
                    if (isGoldMineBattleActive)
                    {
                        GoldMineBattleStepResult result =
                            goldMineBattle.ApplySkillDamage(
                                damage,
                                skill.maximumTargets);
                        RecordGoldMineCheckpoint(
                            result.CompletedWave);
                        if (result.BattleStep.Cleared)
                        {
                            CompleteGoldMine(
                                GoldMineRunPolicy.ClearResult);
                            return true;
                        }
                    }
                    else
                    {
                        EquipmentDungeonBattleStepResult result =
                            dungeonBattle.ApplySkillDamage(
                                damage,
                                skill.maximumTargets);
                        if (result.Cleared)
                        {
                            CompleteEquipmentDungeon(
                                EquipmentDungeonRunPolicy.ClearResult);
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private void HandlePartySurvivalResult(
            PartySurvivalStepResult result)
        {
            if (result.AttackCount == 0 || !result.HasTarget)
            {
                return;
            }

            if (result.LastTargetClass == AdventurerClass.Archer)
            {
                archerHitPulse = 1f;
            }
            else if (result.LastTargetClass == AdventurerClass.Warrior)
            {
                warriorHitPulse = 1f;
            }
            else if (result.LastTargetClass == AdventurerClass.Mage)
            {
                mageHitPulse = 1f;
            }
            else if (result.LastTargetClass == AdventurerClass.Rogue)
            {
                rogueHitPulse = 1f;
            }

            statusText.text = F(
                HeroLogTextKey.AdventurerHit,
                GetClassDisplayName(result.LastTargetClass),
                result.LastDamage);
            if (result.AdventurerDefeated)
            {
                statusText.text = F(
                    HeroLogTextKey.AdventurerFallen,
                    GetClassDisplayName(result.LastDefeatedClass));
                RefreshActivePartyDamage();
            }

            if (result.PartyDefeated)
            {
                BeginSafeStageReturn();
            }
        }

        private void BeginSafeStageReturn()
        {
            lastFailedStage = simulation.Stage;
            int returnStage =
                PartySafeReturnPolicy.GetReturnStage(lastFailedStage);
            isReturningToSafeStage = true;
            isBossTimeoutReturn = false;
            safeReturnTimeRemaining =
                partySurvival.SafeReturnDelaySeconds;
            equipmentFlow.LastSafeStageId =
                StageIdMappingPolicy.ToContentStageId(returnStage);
            simulation.RestoreStage(returnStage);
            if (lastFailedStage == bossBattle.StageNumber)
            {
                bossBattle.Reset();
            }
            projectileProgress = 1f;
            arrowImage.enabled = false;
            statusText.text =
                F(HeroLogTextKey.PartyDefeated, lastFailedStage) +
                " · " +
                F(HeroLogTextKey.ReturningSafeStage, returnStage);
            SetCombatResultState(CombatResultState.PartyDefeated);
            SaveEquipmentFlowState();
        }

        private void AdvanceSafeReturn(float deltaTime)
        {
            safeReturnTimeRemaining = Mathf.Max(
                0f,
                safeReturnTimeRemaining - deltaTime);
            if (safeReturnTimeRemaining > 0f)
            {
                if (!isBossTimeoutReturn &&
                    safeReturnTimeRemaining <=
                    partySurvival.SafeReturnDelaySeconds - 0.4f)
                {
                    SetCombatResultState(
                        CombatResultState.SafeReturning);
                }
                statusText.text = F(
                    HeroLogTextKey.ReturningSafeStage,
                    simulation.Stage);
                return;
            }

            partySurvival.RestoreFullHealth();
            skillLoadouts.ResetRuntime();
            RefreshActivePartyDamage();
            isReturningToSafeStage = false;
            statusText.text = T(HeroLogTextKey.PartyRecovered);
            if (isBossTimeoutReturn)
            {
                isBossTimeoutReturn = false;
                ClearCombatResult();
            }
            else
            {
                SetCombatResultState(
                    CombatResultState.PartyRecovered);
                combatResultHoldRemaining = 0.75f;
            }
        }

        private void AdvanceCombatResultPresentation(float deltaTime)
        {
            if (combatResultTransitions.State !=
                CombatResultState.PartyRecovered)
            {
                return;
            }

            combatResultHoldRemaining = Mathf.Max(
                0f,
                combatResultHoldRemaining - deltaTime);
            if (combatResultHoldRemaining <= 0f)
            {
                ClearCombatResult();
            }
        }

        private void SetCombatResultState(CombatResultState state)
        {
            if (combatResultTransitions.State == CombatResultState.None &&
                state != CombatResultState.None)
            {
                combatResultHoldRemaining = 0f;
            }

            combatResultTransitions.TryTransition(state);
        }

        private void ClearCombatResult()
        {
            combatResultTransitions.Reset();
            combatResultHoldRemaining = 0f;
            if (combatResultOverlayRoot != null)
            {
                combatResultOverlayRoot.gameObject.SetActive(false);
            }
        }

        private void HandleCombatResultCallToAction()
        {
            if (combatResultTransitions.State ==
                CombatResultState.BossTimeout)
            {
                AdvanceSafeReturn(
                    partySurvival.SafeReturnDelaySeconds);
                RefreshInterface();
                return;
            }

            if (combatResultTransitions.State ==
                CombatResultState.BossVictory)
            {
                bossVictoryTimeRemaining = 0f;
                AdvanceBossVictoryTransition(0f);
                RefreshInterface();
            }
        }

        private void SynchronizePartySurvival()
        {
            partySurvival.SynchronizeParty(
                GetDeployedAdventurerSnapshots());
            RefreshActivePartyDamage();
        }

        private AdventurerSnapshot[] GetDeployedAdventurerSnapshots()
        {
            AdventurerClass[] deployedClasses =
                party.GetDeployedClasses();
            AdventurerSnapshot[] snapshots =
                new AdventurerSnapshot[deployedClasses.Length];
            for (int index = 0; index < deployedClasses.Length; index++)
            {
                snapshots[index] =
                    party.GetSnapshot(deployedClasses[index]);
            }

            return snapshots;
        }

        private void RefreshActivePartyDamage()
        {
            int totalDamage = 0;
            AdventurerClass[] deployedClasses =
                party.GetDeployedClasses();
            for (int index = 0; index < deployedClasses.Length; index++)
            {
                AdventurerClass adventurerClass =
                    deployedClasses[index];
                if (partySurvival.IsAlive(adventurerClass))
                {
                    totalDamage +=
                        party.GetSnapshot(adventurerClass).AttackDamage;
                }
            }

            if (totalDamage > 0)
            {
                PetSnapshot? pet = petCollection?.GetEquippedPet();
                if (pet.HasValue)
                {
                    totalDamage += pet.Value.Attack;
                }
                simulation.SetHeroDamage(totalDamage);
            }
        }

        private void AnimateBattle()
        {
            bool showBoss =
                simulation.Stage == bossBattle.StageNumber &&
                (bossBattle.IsActive || isBossVictoryTransition);
            if (showBoss)
            {
                UpdateBossVisual(Time.deltaTime);
            }
            else
            {
                RestoreRegularMonsterVisuals();
                BattleMonsterSnapshot firstSnapshot =
                    simulation.FirstMonster;
                BattleMonsterSnapshot secondSnapshot =
                    simulation.SecondMonster;
                UpdateMonsterVisual(
                    firstMonster,
                    firstSnapshot,
                    Time.deltaTime);
                UpdateMonsterVisual(
                    secondMonster,
                    secondSnapshot,
                    Time.deltaTime);
            }

            if (!isReturningToSafeStage &&
                (showBoss || simulation.HasCurrentTarget))
            {
                targetMarker.gameObject.SetActive(true);
                targetMarker.rectTransform.anchoredPosition =
                    Vector2.zero;
                targetMarker.text = T(HeroLogTextKey.Target);
            }
            else
            {
                targetMarker.gameObject.SetActive(false);
                arrowImage.enabled = false;
                mageMagicBoltImage.enabled = false;
                mageStarlightBurstImage.enabled = false;
                rogueTwinDaggerTrailImage.enabled = false;
                rogueShadowAssaultImage.enabled = false;
                rogueSmokeStepImage.enabled = false;
                if (!isReturningToSafeStage)
                {
                    statusText.text = T(HeroLogTextKey.NextEncounter);
                }
            }

            bool archerAlive =
                partySurvival.IsAlive(AdventurerClass.Archer);
            float heroScale = archerAlive
                ? 1f + attackPulse * 0.05f +
                    archerHitPulse * 0.04f
                : 0.82f;
            heroScale *= GetBattlePartyVisualScale();
            heroAvatar.localScale = new Vector3(
                heroScale,
                heroScale,
                1f);
            heroAvatar.localRotation = Quaternion.Euler(
                0f,
                0f,
                archerAlive ? 0f : -8f);
            heroCanvasGroup.alpha = archerAlive ? 1f : 0.35f;
            heroAvatarImage.color = archerAlive
                ? Color.Lerp(
                    Color.white,
                    new Color(1f, 0.42f, 0.38f, 1f),
                    archerHitPulse)
                : new Color(0.45f, 0.48f, 0.52f, 1f);
            if (heroAnimator != null)
            {
                RuntimeAnimatorController heroController = !archerAlive
                    ? heroDeathAnimatorController
                    : archerHitPulse > 0f
                        ? heroHitAnimatorController
                        : heroRunAnimatorController;
                ApplyAnimatorController(
                    heroAnimator,
                    heroController,
                    archerAlive || heroDeathAnimatorController != null);
            }
            heroAvatar.anchoredPosition = new Vector2(
                HeroLogCombatActorLayout.GetLocalX(
                    AdventurerClass.Archer),
                HeroLogCombatActorLayout.GetLocalY(
                    AdventurerClass.Archer,
                    Time.time * 2.4f));
            AnimateWarrior();
            AnimateRogue();
            AnimateMage();
            RefreshSurvivalEffect();

            if (projectileProgress >= 1f &&
                (!mageAttackVisualTimeline.BoltLaunched ||
                 mageAttackVisualTimeline.ImpactRaised))
            {
                arrowImage.enabled = false;
                mageMagicBoltImage.enabled = false;
            }
            else
            {
                MonsterVisual projectileTarget =
                    GetMonsterVisual(projectileTargetId);
                const float direction = 1f;
                Vector2 destination =
                    projectileTarget.Root.anchoredPosition +
                    new Vector2(-direction * 25f, 10f);
                float easedProgress =
                    1f - Mathf.Pow(1f - projectileProgress, 2f);
                if (archerAlive && projectileProgress < 1f)
                {
                    Vector2 origin =
                        new Vector2(direction * 22f, -8f);
                    arrowImage.enabled = true;
                    arrow.anchoredPosition = Vector2.Lerp(
                        origin,
                        destination,
                        easedProgress);
                    arrow.localScale =
                        new Vector3(direction, 1f, 1f);
                }
                else
                {
                    arrowImage.enabled = false;
                }

                bool mageAlive =
                    party.GetSnapshot(AdventurerClass.Mage).IsDeployed &&
                    partySurvival.IsAlive(AdventurerClass.Mage);
                mageMagicBoltImage.enabled =
                    mageAlive &&
                    mageAttackVisualTimeline.BoltLaunched;
                if (mageMagicBoltImage.enabled)
                {
                    float mageProjectileProgress =
                        mageAttackVisualTimeline.ProjectileProgress;
                    float boltDuration =
                        MageArtCatalog.MagicBoltFrameCount /
                        MageArtCatalog.VfxFramesPerSecond;
                    mageMagicBoltImage.sprite =
                        mageArtCatalog.GetFrame(
                            mageArtCatalog.MagicBoltFrames,
                            mageProjectileProgress * boltDuration,
                            MageArtCatalog.VfxFramesPerSecond,
                            loop: false);
                    mageMagicBolt.anchoredPosition = Vector2.Lerp(
                        mageAvatar.anchoredPosition +
                            new Vector2(20f, 16f),
                        destination,
                        1f - Mathf.Pow(
                            1f - mageProjectileProgress,
                            2f));
                }
            }

            if (mageStarlightBurstTimeRemaining > 0f)
            {
                float duration =
                    MageArtCatalog.StarlightBurstFrameCount /
                    MageArtCatalog.VfxFramesPerSecond;
                float elapsed =
                    duration - mageStarlightBurstTimeRemaining;
                mageStarlightBurstImage.enabled = true;
                mageStarlightBurstImage.sprite =
                    mageArtCatalog.GetFrame(
                        mageArtCatalog.StarlightBurstFrames,
                        elapsed,
                        MageArtCatalog.VfxFramesPerSecond,
                        loop: false);
                MonsterVisual target = GetMonsterVisual(
                    projectileTargetId);
                mageStarlightBurst.anchoredPosition =
                    target.Root.anchoredPosition +
                    new Vector2(0f, 14f);
            }
            else
            {
                mageStarlightBurstImage.enabled = false;
            }

            AnimateRogueVfx();
        }

        private void AnimateRogueVfx()
        {
            bool rogueAlive =
                party.GetSnapshot(AdventurerClass.Rogue).IsDeployed &&
                partySurvival.IsAlive(AdventurerClass.Rogue);
            if (!rogueAlive || isReturningToSafeStage)
            {
                rogueTwinDaggerTrailImage.enabled = false;
                rogueShadowAssaultImage.enabled = false;
                rogueSmokeStepImage.enabled = false;
                return;
            }

            if (rogueTwinDaggerTrailTimeRemaining > 0f)
            {
                float duration =
                    RogueArtCatalog.TwinDaggerTrailFrameCount /
                    RogueArtCatalog.TwinDaggerTrailFramesPerSecond;
                float elapsed =
                    duration - rogueTwinDaggerTrailTimeRemaining;
                rogueTwinDaggerTrailImage.enabled = true;
                rogueTwinDaggerTrailImage.sprite =
                    rogueArtCatalog.GetFrame(
                        rogueArtCatalog.TwinDaggerTrailFrames,
                        elapsed,
                        RogueArtCatalog
                            .TwinDaggerTrailFramesPerSecond,
                        loop: false);
                MonsterVisual target =
                    GetMonsterVisual(rogueVfxTargetId);
                rogueTwinDaggerTrail.anchoredPosition =
                    Vector2.Lerp(
                        rogueAvatar.anchoredPosition,
                        target.Root.anchoredPosition,
                        0.58f) +
                    new Vector2(0f, 8f);
            }
            else
            {
                rogueTwinDaggerTrailImage.enabled = false;
            }

            if (rogueShadowAssaultTimeRemaining > 0f)
            {
                float duration =
                    RogueArtCatalog.ShadowAssaultFrameCount /
                    RogueArtCatalog.ShadowAssaultFramesPerSecond;
                float elapsed =
                    duration - rogueShadowAssaultTimeRemaining;
                rogueShadowAssaultImage.enabled = true;
                rogueShadowAssaultImage.sprite =
                    rogueArtCatalog.GetFrame(
                        rogueArtCatalog.ShadowAssaultFrames,
                        elapsed,
                        RogueArtCatalog
                            .ShadowAssaultFramesPerSecond,
                        loop: false);
                MonsterVisual target =
                    GetMonsterVisual(rogueVfxTargetId);
                rogueShadowAssault.anchoredPosition =
                    target.Root.anchoredPosition +
                    new Vector2(-8f, 10f);
            }
            else
            {
                rogueShadowAssaultImage.enabled = false;
            }

            if (rogueSmokeStepTimeRemaining > 0f)
            {
                float duration =
                    RogueArtCatalog.SmokeStepFrameCount /
                    RogueArtCatalog.SmokeStepFramesPerSecond;
                float elapsed =
                    duration - rogueSmokeStepTimeRemaining;
                rogueSmokeStepImage.enabled = true;
                rogueSmokeStepImage.sprite =
                    rogueArtCatalog.GetFrame(
                        rogueArtCatalog.SmokeStepFrames,
                        elapsed,
                        RogueArtCatalog.SmokeStepFramesPerSecond,
                        loop: false);
                rogueSmokeStep.anchoredPosition =
                    rogueAvatar.anchoredPosition +
                    new Vector2(0f, 6f);
            }
            else
            {
                rogueSmokeStepImage.enabled = false;
            }
        }

        private void AnimateWarrior()
        {
            bool isDeployed =
                party.GetSnapshot(AdventurerClass.Warrior).IsDeployed;
            if (!isDeployed)
            {
                warriorAvatar.gameObject.SetActive(false);
                return;
            }

            warriorAvatar.gameObject.SetActive(true);
            bool warriorAlive =
                partySurvival.IsAlive(AdventurerClass.Warrior);
            warriorJoinReveal = Mathf.MoveTowards(
                warriorJoinReveal,
                1f,
                Time.deltaTime * 3.5f);
            warriorCanvasGroup.alpha = warriorAlive
                ? warriorJoinReveal
                : 0.35f;

            float joinScale = Mathf.Lerp(
                0.55f,
                1f,
                1f - Mathf.Pow(1f - warriorJoinReveal, 2f));
            float runPulse = 1f + Mathf.Sin(Time.time * 7f) * 0.015f;
            float survivalScale = warriorAlive
                ? 1f + warriorHitPulse * 0.04f
                : 0.82f;
            warriorAvatar.localScale = new Vector3(
                joinScale * runPulse * survivalScale *
                    GetBattlePartyVisualScale(),
                joinScale * runPulse * survivalScale *
                    GetBattlePartyVisualScale(),
                1f);
            warriorAvatar.localRotation = Quaternion.Euler(
                0f,
                0f,
                warriorAlive ? 0f : 8f);
            warriorAvatarImage.color = warriorAlive
                ? Color.Lerp(
                    Color.white,
                    new Color(1f, 0.42f, 0.38f, 1f),
                    warriorHitPulse)
                : new Color(0.45f, 0.48f, 0.52f, 1f);
            if (warriorAnimator != null)
            {
                RuntimeAnimatorController warriorController =
                    !warriorAlive
                        ? warriorDeathAnimatorController
                        : warriorHitPulse > 0f
                            ? warriorHitAnimatorController
                            : attackPulse > 0f
                                ? warriorAttackAnimatorController
                                : warriorRunAnimatorController;
                ApplyAnimatorController(
                    warriorAnimator,
                    warriorController,
                    warriorAlive ||
                    warriorDeathAnimatorController != null);
            }
            warriorAvatar.anchoredPosition = new Vector2(
                HeroLogCombatActorLayout.GetLocalX(
                    AdventurerClass.Warrior),
                HeroLogCombatActorLayout.GetLocalY(
                    AdventurerClass.Warrior,
                    Time.time * 2.4f));
        }

        private void AnimateRogue()
        {
            bool isDeployed =
                party.GetSnapshot(AdventurerClass.Rogue).IsDeployed;
            if (!isDeployed)
            {
                rogueAvatar.gameObject.SetActive(false);
                return;
            }

            rogueAvatar.gameObject.SetActive(true);
            bool rogueAlive =
                partySurvival.IsAlive(AdventurerClass.Rogue);
            rogueJoinReveal = Mathf.MoveTowards(
                rogueJoinReveal,
                1f,
                Time.deltaTime * 3.5f);
            rogueCanvasGroup.alpha = rogueAlive
                ? rogueJoinReveal
                : 0.35f;
            float joinScale = Mathf.Lerp(
                0.55f,
                1f,
                1f - Mathf.Pow(1f - rogueJoinReveal, 2f));
            float pulse = rogueAlive
                ? 1f + rogueHitPulse * 0.05f +
                    Mathf.Sin(Time.time * 8f) * 0.012f
                : 0.82f;
            rogueAvatar.localScale = new Vector3(
                joinScale * pulse * GetBattlePartyVisualScale(),
                joinScale * pulse * GetBattlePartyVisualScale(),
                1f);
            rogueAvatar.localRotation = Quaternion.Euler(
                0f,
                0f,
                rogueAlive ? 0f : 8f);
            Sprite[] frames;
            float elapsed;
            float framesPerSecond;
            bool loop;
            RogueAnimationState animationState =
                RogueArtCatalog.SelectAnimationState(
                    rogueAlive,
                    rogueHitPulse > 0f,
                    rogueAttackTimeRemaining > 0f,
                    rogueIdleAfterSafeReturnTimeRemaining > 0f,
                    simulation.HasCurrentTarget);
            if (animationState == RogueAnimationState.Death)
            {
                frames = rogueArtCatalog.DeathFrames;
                elapsed = rogueDeathElapsed;
                framesPerSecond =
                    RogueArtCatalog.DeathFramesPerSecond;
                loop = false;
            }
            else if (animationState == RogueAnimationState.Hit)
            {
                frames = rogueArtCatalog.HitFrames;
                elapsed = 1f - rogueHitPulse;
                framesPerSecond =
                    RogueArtCatalog.HitFramesPerSecond;
                loop = false;
            }
            else if (animationState == RogueAnimationState.Attack)
            {
                frames = rogueArtCatalog.AttackFrames;
                elapsed =
                    RogueArtCatalog.AttackFrameCount /
                    RogueArtCatalog.AttackFramesPerSecond -
                    rogueAttackTimeRemaining;
                framesPerSecond =
                    RogueArtCatalog.AttackFramesPerSecond;
                loop = false;
            }
            else if (animationState == RogueAnimationState.Idle)
            {
                frames = rogueArtCatalog.IdleFrames;
                elapsed = Time.time;
                framesPerSecond =
                    RogueArtCatalog.IdleFramesPerSecond;
                loop = true;
            }
            else
            {
                frames = rogueArtCatalog.RunFrames;
                elapsed = Time.time;
                framesPerSecond =
                    RogueArtCatalog.RunFramesPerSecond;
                loop = true;
            }

            rogueAvatarImage.sprite = rogueArtCatalog.GetFrame(
                frames,
                elapsed,
                framesPerSecond,
                loop);
            rogueAvatarImage.color = rogueAlive
                ? Color.Lerp(
                    Color.white,
                    new Color(1f, 0.55f, 0.58f, 1f),
                    rogueHitPulse)
                : new Color(0.48f, 0.5f, 0.54f, 1f);
            rogueAvatar.anchoredPosition = new Vector2(
                HeroLogCombatActorLayout.GetLocalX(
                    AdventurerClass.Rogue),
                HeroLogCombatActorLayout.GetLocalY(
                    AdventurerClass.Rogue,
                    Time.time * 2.4f));
        }

        private void AnimateMage()
        {
            bool isDeployed =
                party.GetSnapshot(AdventurerClass.Mage).IsDeployed;
            if (!isDeployed)
            {
                mageAvatar.gameObject.SetActive(false);
                return;
            }

            mageAvatar.gameObject.SetActive(true);
            bool mageAlive =
                partySurvival.IsAlive(AdventurerClass.Mage);
            mageJoinReveal = Mathf.MoveTowards(
                mageJoinReveal,
                1f,
                Time.deltaTime * 3.5f);
            mageCanvasGroup.alpha = mageAlive
                ? mageJoinReveal
                : 0.35f;
            float joinScale = Mathf.Lerp(
                0.55f,
                1f,
                1f - Mathf.Pow(1f - mageJoinReveal, 2f));
            float pulse = mageAlive
                ? 1f + mageHitPulse * 0.05f
                : 0.82f;
            mageAvatar.localScale = new Vector3(
                joinScale * pulse * GetBattlePartyVisualScale(),
                joinScale * pulse * GetBattlePartyVisualScale(),
                1f);
            mageAvatar.localRotation = Quaternion.Euler(
                0f,
                0f,
                mageAlive ? 0f : -7f);
            Sprite[] frames;
            float elapsed;
            float framesPerSecond;
            bool loop;
            if (!mageAlive)
            {
                frames = mageArtCatalog.DeathFrames;
                elapsed = mageDeathElapsed;
                framesPerSecond =
                    MageArtCatalog.DeathFramesPerSecond;
                loop = false;
            }
            else if (mageHitPulse > 0f)
            {
                frames = mageArtCatalog.HitFrames;
                elapsed = 1f - mageHitPulse;
                framesPerSecond =
                    MageArtCatalog.HitFramesPerSecond;
                loop = false;
            }
            else if (mageAttackTimeRemaining > 0f)
            {
                frames = mageArtCatalog.AttackFrames;
                elapsed =
                    MageArtCatalog.AttackFrameCount /
                    MageArtCatalog.AttackFramesPerSecond -
                    mageAttackTimeRemaining;
                framesPerSecond =
                    MageArtCatalog.AttackFramesPerSecond;
                loop = false;
            }
            else if (!simulation.HasCurrentTarget)
            {
                frames = mageArtCatalog.IdleFrames;
                elapsed = Time.time;
                framesPerSecond =
                    MageArtCatalog.IdleFramesPerSecond;
                loop = true;
            }
            else
            {
                frames = mageArtCatalog.RunFrames;
                elapsed = Time.time;
                framesPerSecond =
                    MageArtCatalog.RunFramesPerSecond;
                loop = true;
            }

            mageAvatarImage.sprite = mageArtCatalog.GetFrame(
                frames,
                elapsed,
                framesPerSecond,
                loop);
            mageAvatarImage.color = mageAlive
                ? Color.Lerp(
                    Color.white,
                    new Color(1f, 0.55f, 0.58f, 1f),
                    mageHitPulse)
                : new Color(0.48f, 0.5f, 0.54f, 1f);
            mageAvatar.anchoredPosition = new Vector2(
                HeroLogCombatActorLayout.GetLocalX(
                    AdventurerClass.Mage),
                HeroLogCombatActorLayout.GetLocalY(
                    AdventurerClass.Mage,
                    Time.time * 2.4f));
        }

        private float GetBattlePartyVisualScale()
        {
            return party != null &&
                party.GetDeployedClasses().Length >= 4
                    ? 0.62f
                    : 1f;
        }

        private static void UpdateMonsterVisual(
            MonsterVisual visual,
            BattleMonsterSnapshot snapshot,
            float deltaTime)
        {
            const float direction = 1f;
            visual.HitPulse = Mathf.MoveTowards(
                visual.HitPulse,
                0f,
                deltaTime * 8f);
            visual.RespawnReveal = Mathf.MoveTowards(
                visual.RespawnReveal,
                1f,
                deltaTime * 4f);

            float x = direction *
                (48f + snapshot.NormalizedDistance * 82f);
            float y = visual.Id == 1 ? -14f : -22f;
            float scale = 1f;
            float alpha = 1f;
            float rotation = 0f;

            if (snapshot.LifecycleState == MonsterLifecycleState.Alive)
            {
                x += direction * visual.HitPulse * 10f;
                scale = Mathf.Lerp(0.55f, 1f, visual.RespawnReveal) *
                    (1f + visual.HitPulse * 0.08f);
                alpha = visual.RespawnReveal;
                visual.Image.color = Color.Lerp(
                    Color.white,
                    new Color(1f, 0.45f, 0.4f, 1f),
                    visual.HitPulse);
                if (visual.Animator != null)
                {
                    visual.Animator.enabled = true;
                }
            }
            else if (
                snapshot.LifecycleState == MonsterLifecycleState.Defeated)
            {
                float progress = snapshot.TransitionProgress;
                y += progress * 22f;
                scale = Mathf.Lerp(1f, 0.2f, progress);
                alpha = 1f - progress;
                rotation = direction * 28f * progress;
                visual.Image.color = Color.white;
                if (visual.Animator != null)
                {
                    visual.Animator.enabled = false;
                }
            }
            else
            {
                scale = 0.2f;
                alpha = 0f;
                visual.Image.color = Color.white;
                if (visual.Animator != null)
                {
                    visual.Animator.enabled = false;
                }
            }

            visual.Root.anchoredPosition = new Vector2(x, y);
            visual.Root.localScale = new Vector3(
                visual.FacingScaleX * scale,
                scale,
                1f);
            visual.Root.localRotation = Quaternion.Euler(0f, 0f, rotation);
            visual.CanvasGroup.alpha = alpha;
        }

        private void UpdateBossVisual(float deltaTime)
        {
            firstMonster.HitPulse = Mathf.MoveTowards(
                firstMonster.HitPulse,
                0f,
                deltaTime * 8f);
            secondMonster.CanvasGroup.alpha = 0f;
            if (secondMonster.Animator != null)
            {
                secondMonster.Animator.enabled = false;
            }

            if (forestWardenGolemSprite != null)
            {
                firstMonster.Image.sprite = forestWardenGolemSprite;
            }
            firstMonster.Root.sizeDelta = new Vector2(158f, 196f);
            firstMonster.Root.anchoredPosition = new Vector2(102f, -8f);
            float hitScale = 1f + firstMonster.HitPulse * 0.06f;
            firstMonster.Root.localScale =
                new Vector3(-hitScale, hitScale, 1f);
            firstMonster.Root.localRotation = Quaternion.identity;
            firstMonster.CanvasGroup.alpha = 1f;
            firstMonster.Image.color = Color.Lerp(
                Color.white,
                new Color(1f, 0.45f, 0.4f, 1f),
                firstMonster.HitPulse);

            RuntimeAnimatorController controller =
                isBossVictoryTransition
                    ? forestWardenGolemDeathAnimatorController
                    : firstMonster.HitPulse > 0f
                        ? forestWardenGolemHitAnimatorController
                        : bossAttackPulse > 0f
                            ? forestWardenGolemAttackAnimatorController
                            : forestWardenGolemIdleAnimatorController;
            ApplyAnimatorController(
                firstMonster.Animator,
                controller,
                enabled: true);
        }

        private void RestoreRegularMonsterVisuals()
        {
            firstMonster.Root.sizeDelta = new Vector2(94f, 122f);
            if (monsterSprite != null)
            {
                firstMonster.Image.sprite = monsterSprite;
            }
            ApplyAnimatorController(
                firstMonster.Animator,
                monsterBounceAnimatorController,
                enabled: true);

            secondMonster.CanvasGroup.alpha = 1f;
            if (acornBanditSprite != null)
            {
                secondMonster.Image.sprite = acornBanditSprite;
            }
            ApplyAnimatorController(
                secondMonster.Animator,
                acornAttackAnimatorController,
                enabled: true);
        }

        private static void ApplyAnimatorController(
            Animator animator,
            RuntimeAnimatorController controller,
            bool enabled)
        {
            if (animator == null)
            {
                return;
            }

            if (controller != null &&
                animator.runtimeAnimatorController != controller)
            {
                animator.runtimeAnimatorController = controller;
                animator.Rebind();
                animator.Update(0f);
            }

            animator.enabled = enabled && controller != null;
        }

        private void RefreshSurvivalEffect()
        {
            if (survivalEffectImage == null)
            {
                return;
            }

            Sprite effect = null;
            Vector2 position = Vector2.zero;
            if (isReturningToSafeStage)
            {
                effect = safeReturnEffectSprite;
                position = new Vector2(0f, 6f);
            }
            else if (partySurvival.IsPartyDefeated)
            {
                effect = incapacitatedEffectSprite;
                position = new Vector2(0f, -4f);
            }
            else if (warriorHitPulse > 0f)
            {
                effect = hitEffectSprite;
                position = new Vector2(-64f, -16f);
            }
            else if (rogueHitPulse > 0f)
            {
                effect = hitEffectSprite;
                position = new Vector2(-18f, -16f);
            }
            else if (archerHitPulse > 0f)
            {
                effect = hitEffectSprite;
                position = new Vector2(18f, -10f);
            }
            else if (mageHitPulse > 0f)
            {
                effect = hitEffectSprite;
                position = new Vector2(62f, -12f);
            }

            survivalEffectImage.sprite = effect;
            survivalEffectImage.enabled = effect != null;
            survivalEffectImage.rectTransform.anchoredPosition = position;
            float pulse = 1f + Mathf.Sin(Time.time * 18f) * 0.05f;
            survivalEffectImage.rectTransform.localScale =
                new Vector3(pulse, pulse, 1f);
        }

        private void RefreshInterface()
        {
            bool isForestStage = simulation.Stage >= 2;
            bool isCrystalCaveStage = simulation.Stage >= 21;
            bool isWindDesertStage = simulation.Stage >= 41;
            bool isBossPresentation =
                simulation.Stage == bossBattle.StageNumber &&
                (bossBattle.IsActive || isBossVictoryTransition);
            TopResourceBarSnapshot topBar =
                new TopResourceBarSnapshot(
                    party.GetDeployedClasses().Length,
                    petCollection != null &&
                    petCollection.GetEquippedPet().HasValue,
                    party.TotalCombatPower,
                    gold,
                    diamonds);
            MainCombatPresentation mainCombat =
                HeroLogMainOfflineGoldMineVisualSync.GetMainCombat(
                    simulation.Stage,
                    simulation.KillsInStage + 1,
                    simulation.KillsRequiredForStage,
                    simulation.TotalKills);
            stageText.text = topBar.PartyMeta;
            partyNameText.text = "바람결 원정대";
            if (locationText != null)
            {
                locationText.text = isWindDesertStage
                    ? mainCombat.Chapter
                    : isCrystalCaveStage
                        ? T(HeroLogTextKey.ChapterCrystalCave)
                        : isForestStage
                            ? T(HeroLogTextKey.ChapterForest)
                            : T(HeroLogTextKey.ChapterMeadow);
            }

            ApplyBackgroundSprite(backgroundTileA);
            ApplyBackgroundSprite(backgroundTileB);
            progressText.text = isBossPresentation
                ? F(HeroLogTextKey.Stage, CurrentStageId()) +
                    "  ·  BOSS"
                : mainCombat.Stage;
            statusText.text = mainCombat.BattleState;
            bossTimerText.gameObject.SetActive(isBossPresentation);
            if (isBossPresentation)
            {
                int displaySeconds = Mathf.CeilToInt(
                    bossBattle.TimeRemainingSeconds);
                bossTimerText.text = F(
                    HeroLogTextKey.BossTimer,
                    displaySeconds / 60,
                    displaySeconds % 60);
                bossTimerText.color =
                    displaySeconds <= 5 ? Coral : Navy;
            }
            goldText.text = topBar.GoldText;
            diamondText.text = topBar.DiamondText;
            partyPowerText.text = topBar.PartyPowerText;
            RefreshPartyHealthInterface();

            AdventurerSnapshot warrior =
                party.GetSnapshot(AdventurerClass.Warrior);
            warriorPurchaseButton.interactable = !warrior.IsUnlocked;
            warriorPurchaseButton.gameObject.SetActive(
                !warrior.IsUnlocked);
            warriorPurchaseButton.targetGraphic.color = warrior.IsUnlocked
                ? new Color32(166, 205, 171, 255)
                : Gold;
            warriorPurchaseText.text = warrior.IsUnlocked
                ? T(HeroLogTextKey.WarriorJoined)
                : F(HeroLogTextKey.BuyWarrior, warrior.PurchaseCost);
            RefreshGrowthInterface();
            RefreshPetInterface();
            RefreshEquipmentInterface();
            RefreshNavigation();
            RefreshMissionInterface();
            RefreshSkillBar(
                battleSkillButtons,
                battleSkillTexts,
                partySurvival);
            RefreshCombatFoundation(isBossPresentation);

            if (isBossPresentation)
            {
                monsterHealthText.text =
                    $"{bossBattle.BossName}  " +
                    $"{bossBattle.CurrentHealth}/" +
                    $"{bossBattle.MaxHealth}";
                monsterHealthFill.fillAmount =
                    bossBattle.HealthRatio;
                return;
            }

            if (!simulation.HasCurrentTarget)
            {
                monsterHealthText.text =
                    T(HeroLogTextKey.WaitingForRespawn);
                monsterHealthFill.fillAmount = 0f;
                return;
            }

            BattleMonsterSnapshot target = simulation.CurrentTarget;
            string targetName = isWindDesertStage
                ? "사막 도굴꾼"
                : isCrystalCaveStage
                    ? "수정 동굴 마물"
                    : "오른쪽 적";
            monsterHealthText.text =
                $"{targetName}  {target.Health}/{target.MaxHealth}";
            monsterHealthFill.fillAmount = target.HealthRatio;
        }

        private void RefreshCombatFoundation(bool isBossPresentation)
        {
            CombatResultSnapshot result =
                CombatResultOverlay.Snapshot(
                    combatResultTransitions.State,
                    bossRewardWasFirstClear);
            bool showBossHeader =
                isBossPresentation ||
                result.State == CombatResultState.BossTimeout ||
                result.State == CombatResultState.BossVictory;

            if (battleStatusHeaderRoot != null)
            {
                battleStatusHeaderRoot.gameObject.SetActive(
                    showBossHeader);
            }
            if (locationText != null)
            {
                locationText.gameObject.SetActive(!showBossHeader);
            }
            if (progressText != null)
            {
                progressText.gameObject.SetActive(!showBossHeader);
            }
            if (bossTimerText != null)
            {
                bossTimerText.gameObject.SetActive(false);
            }

            if (showBossHeader)
            {
                int seconds = result.State ==
                    CombatResultState.BossTimeout ||
                    result.State == CombatResultState.BossVictory
                        ? 0
                        : Mathf.CeilToInt(
                            bossBattle.TimeRemainingSeconds);
                BattleStatusHeaderSnapshot header =
                    BattleStatusHeader.Stage10Boss(seconds);
                battleStatusEyebrowText.text = header.Eyebrow;
                battleStatusTitleText.text = header.Title;
                battleStatusTimerText.text = header.Timer;
                battleStatusTimerText.color =
                    seconds <= 5
                        ? HeroLogUiTheme.Danger
                        : HeroLogUiTheme.Primary;
                battleStatusInstructionText.text =
                    header.Instruction;
                battleStatusRewardText.text = header.Reward;
            }

            if (combatResultOverlayRoot == null)
            {
                return;
            }

            combatResultOverlayRoot.gameObject.SetActive(
                result.IsVisible);
            SetLiveCombatHudVisible(!result.HidesLiveHud);
            if (!result.IsVisible)
            {
                return;
            }

            StopLiveCombatVfxForResult();
            combatResultOverlayRoot.SetAsLastSibling();
            combatResultTitleText.text = result.Title;
            combatResultDescriptionText.text = result.Description;
            combatResultRewardText.text = result.Reward;
            combatResultRewardText.transform.parent.gameObject.SetActive(
                !string.IsNullOrWhiteSpace(result.Reward));
            combatResultCtaButton.gameObject.SetActive(
                result.HasCallToAction);
            if (result.HasCallToAction)
            {
                combatResultCtaButton
                    .GetComponentInChildren<TMP_Text>()
                    .text = result.CallToAction;
                combatResultCtaButton.interactable = true;
            }

            Color markColor = result.State switch
            {
                CombatResultState.BossVictory =>
                    HeroLogUiTheme.Success,
                CombatResultState.PartyRecovered =>
                    HeroLogUiTheme.Success,
                CombatResultState.BossTimeout =>
                    HeroLogUiTheme.Danger,
                CombatResultState.PartyDefeated =>
                    HeroLogUiTheme.Danger,
                _ => HeroLogUiTheme.Action
            };
            Transform mark = combatResultCard.Find("ResultMark");
            if (mark != null)
            {
                mark.GetComponent<Image>().color = markColor;
            }
        }

        private void SetLiveCombatHudVisible(bool visible)
        {
            if (battlePartyHpGrid != null)
            {
                battlePartyHpGrid.gameObject.SetActive(visible);
            }
            SetParentActive(monsterHealthFill, visible);

            if (targetMarker != null)
            {
                targetMarker.gameObject.SetActive(visible);
            }
            if (statusText != null)
            {
                statusText.gameObject.SetActive(
                    visible && !isBossPresentationVisible());
            }
            if (warriorPurchaseButton != null)
            {
                warriorPurchaseButton.gameObject.SetActive(
                    visible &&
                    party != null &&
                    !party.IsUnlocked(AdventurerClass.Warrior) &&
                    !isBossPresentationVisible());
            }
            if (battleDropLogText != null)
            {
                battleDropLogText.transform.parent.gameObject.SetActive(
                    visible);
            }
            if (battleSkillSection != null)
            {
                battleSkillSection.gameObject.SetActive(
                    visible &&
                    !isGrowthView &&
                    !isEquipmentView &&
                    !isDungeonView);
            }
            if (missionEntryButton != null)
            {
                missionEntryButton.gameObject.SetActive(
                    visible && !isBossPresentationVisible());
            }
        }

        private static void SetParentActive(
            Graphic child,
            bool active)
        {
            if (child != null && child.transform.parent != null)
            {
                child.transform.parent.gameObject.SetActive(active);
            }
        }

        private bool isBossPresentationVisible()
        {
            return battleStatusHeaderRoot != null &&
                battleStatusHeaderRoot.gameObject.activeSelf;
        }

        private void RefreshSkillBar(
            Button[] buttons,
            TMP_Text[] labels,
            PartySurvivalSimulation survival)
        {
            if (buttons == null || labels == null ||
                skillLoadouts == null)
            {
                return;
            }

            SkillCardView[] views =
                ReferenceEquals(buttons, battleSkillButtons)
                    ? battleSkillCardViews
                    : dungeonSkillCardViews;
            SkillBarSlotSnapshot[] slots = skillLoadouts.GetSkillBar(
                party,
                hero => survival != null && survival.IsAlive(hero));
            for (int index = 0;
                 index < buttons.Length && index < slots.Length;
                 index++)
            {
                SkillBarSlotSnapshot slot = slots[index];
                Button button = buttons[index];
                SkillCardView view = views[index];
                if (button == null || view == null)
                {
                    continue;
                }

                ApplySkillCardVisual(view, slot);
            }
        }

        private void ApplySkillCardVisual(
            SkillCardView view,
            SkillBarSlotSnapshot slot)
        {
            string className =
                GetClassDisplayName(slot.AdventurerClass);
            view.PartyNumberText.text =
                slot.PartySlot.ToString();
            view.CooldownMask.gameObject.SetActive(false);
            view.CooldownText.gameObject.SetActive(false);
            view.IncapacitatedText.transform.parent.gameObject.SetActive(
                false);
            bool reduceMotion =
                deviceSettings != null &&
                deviceSettings.reduceMotion;
            if (reduceMotion)
            {
                view.ReadyPulse.Reset(slot.State);
                view.Crossfade.Reset(slot.State);
                view.CanvasGroup.alpha = 1f;
            }
            else
            {
                view.ReadyPulse.Update(
                    slot.State,
                    Time.unscaledDeltaTime);
                view.Crossfade.Update(
                    slot.State,
                    Time.unscaledDeltaTime);
                view.CanvasGroup.alpha = Mathf.Lerp(
                    0.35f,
                    1f,
                    view.Crossfade.Alpha);
            }
            view.ReadyGlow.effectColor =
                view.ReadyPulse.IsGlowing
                    ? new Color32(98, 201, 151, 115)
                    : new Color32(98, 201, 151, 0);
            view.ReadyGlow.effectDistance =
                view.ReadyPulse.IsGlowing
                    ? new Vector2(0f, -2f)
                    : Vector2.zero;
            view.Icon.color = Navy;
            view.NameText.color = Navy;
            view.StateText.color = HeroLogUiTheme.Secondary;
            view.CardImage.color = HeroLogUiTokens.Paper;
            view.IconTile.color = HeroLogUiTokens.Cream;
            view.Border.effectDistance = new Vector2(
                HeroLogUiTokens.StandardBorderWidth,
                -HeroLogUiTokens.StandardBorderWidth);
            if (!slot.IsJoined || slot.Skill == null)
            {
                view.Icon.sprite =
                    SkillUiVisualFactory.GetFallbackIcon("locked");
                view.Icon.color = SkillUiTokens.Locked;
                view.NameText.text = className;
                view.StateText.text = "합류 전";
                view.CardImage.color = SkillUiTokens.CardMuted;
                view.IconTile.color =
                    new Color32(217, 216, 211, 255);
                view.Border.effectColor =
                    new Color32(176, 179, 176, 255);
                view.ReadyGlow.effectColor =
                    new Color32(98, 201, 151, 0);
                return;
            }

            view.Icon.sprite =
                LoadSkillIcon(
                    slot.Skill.iconResourceId);
            bool usesFinalIcon =
                IsFinalSkillIcon(slot.Skill.iconResourceId);
            view.Icon.color = usesFinalIcon
                ? Color.white
                : Navy;
            view.NameText.text = slot.Skill.koreanName;
            view.StateText.text = className;
            view.Border.effectColor = slot.State switch
            {
                SkillSlotVisualState.Ready => SkillUiTokens.Ready,
                SkillSlotVisualState.Cooldown =>
                    SkillUiTokens.Outline,
                SkillSlotVisualState.Incapacitated =>
                    SkillUiTokens.Locked,
                _ => SkillUiTokens.Locked
            };
            if (slot.State == SkillSlotVisualState.Ready)
            {
                view.Border.effectDistance = new Vector2(
                    HeroLogUiTokens.StrongBorderWidth,
                    -HeroLogUiTokens.StrongBorderWidth);
            }

            if (slot.State == SkillSlotVisualState.Cooldown)
            {
                view.CooldownMask.gameObject.SetActive(true);
                view.CooldownMask.color =
                    new Color32(24, 34, 48, 148);
                view.CooldownMask.fillAmount =
                    PartySkillDock.GetCooldownFill(
                        slot.CooldownRemaining,
                        slot.Skill.cooldownSeconds);
                view.CooldownText.gameObject.SetActive(true);
                view.CooldownText.text =
                    slot.CooldownRemaining.ToString("0.0");
                view.ReadyGlow.effectColor =
                    new Color32(98, 201, 151, 0);
            }

            if (slot.State ==
                SkillSlotVisualState.Incapacitated)
            {
                view.CardImage.color = SkillUiTokens.CardMuted;
                view.IconTile.color =
                    new Color32(205, 206, 202, 255);
                view.Icon.color = SkillUiTokens.Locked;
                view.StateText.text = "전투불능";
                view.IncapacitatedText.transform.parent.gameObject
                    .SetActive(true);
                view.IncapacitatedText.text = "전투불능";
                view.CooldownText.gameObject.SetActive(false);
                view.ReadyGlow.effectColor =
                    new Color32(98, 201, 151, 0);
            }
        }

        private void RefreshPartyHealthInterface()
        {
            RefreshPartyHpGrid(
                battlePartyHpCardViews,
                partySurvival);
        }

        private void RefreshPartyHpGrid(
            PartyHpCardView[] views,
            PartySurvivalSimulation survival)
        {
            if (party == null || views == null)
            {
                return;
            }

            for (int index = 0; index < views.Length; index++)
            {
                PartyHpCardView view = views[index];
                if (view == null)
                {
                    continue;
                }

                AdventurerSnapshot progress =
                    party.GetSnapshot(view.AdventurerClass);
                bool joined = progress.IsDeployed;
                int currentHealth = 0;
                int maximumHealth = Mathf.Max(
                    0,
                    progress.MaxHealth);
                bool alive = false;
                if (joined && survival != null)
                {
                    AdventurerBattleSnapshot battle =
                        survival.GetSnapshot(
                            view.AdventurerClass);
                    currentHealth = battle.CurrentHealth;
                    maximumHealth = battle.MaxHealth;
                    alive = battle.IsAlive;
                }

                PartyHpVisualState state =
                    PartyHpGrid.GetState(
                        joined,
                        alive,
                        currentHealth,
                        maximumHealth);
                view.ValueText.text =
                    PartyHpGrid.GetValueText(
                        state,
                        currentHealth,
                        maximumHealth);
                view.Fill.fillAmount =
                    PartyHpGrid.GetRatio(
                        currentHealth,
                        maximumHealth);
                view.Fill.color =
                    PartyHpGrid.GetFillColor(state);
                bool muted =
                    state == PartyHpVisualState.Locked ||
                    state == PartyHpVisualState.Incapacitated;
                view.CardImage.color = muted
                    ? new Color32(231, 229, 220, 255)
                    : HeroLogUiTokens.Paper;
                view.NameText.color = muted
                    ? HeroLogUiTokens.Secondary
                    : HeroLogUiTokens.Ink;
                view.ValueText.color = state switch
                {
                    PartyHpVisualState.Critical =>
                        HeroLogUiTokens.Danger,
                    PartyHpVisualState.Warning =>
                        new Color32(164, 113, 15, 255),
                    _ => HeroLogUiTokens.Secondary
                };
            }
        }

        private void BuildInterface()
        {
            EnsureEventSystem();

            GameObject cameraObject = CreateObject("UICamera", transform);
            Camera uiCamera = cameraObject.AddComponent<Camera>();
            uiCamera.clearFlags = CameraClearFlags.SolidColor;
            uiCamera.backgroundColor = Sky;
            uiCamera.orthographic = true;
            uiCamera.transform.localPosition = new Vector3(0f, 0f, -10f);

            GameObject canvasObject = CreateObject("HeroLogCanvas", transform);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = uiCamera;
            canvas.planeDistance = 1f;
            canvasObject.AddComponent<GraphicRaycaster>();

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(390f, 844f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            BuildTravelBackground(canvasObject.transform);

            GameObject safeAreaObject = CreateObject("SafeArea", canvasObject.transform);
            RectTransform safeArea = safeAreaObject.AddComponent<RectTransform>();
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeAreaObject.AddComponent<SafeAreaFitter>();

            BuildHeader(safeArea);
            BuildMissionEntry(safeArea);
            BuildBattlefield(safeArea);
            BuildGrowthPanel(safeArea);
            BuildEquipmentPanel(safeArea);
            BuildEquipmentForgeOverlay(safeArea);
            BuildDungeonPanel(safeArea);
            BuildDungeonBattlePanel(safeArea);
            BuildStepBResultInterfaces(safeArea);
            BuildSkillInterfaces(safeArea);
            BuildBottomNavigation(safeArea);
            BuildCombatResultInterfaces(safeArea);
            BuildMissionOverlay(safeArea);
            BuildOfflinePanel(safeArea);
            BuildSaveStatusInterface(safeArea);
            BuildMageRecruitmentOverlay(safeArea);
        }

        private void BuildMissionEntry(RectTransform safeArea)
        {
            missionEntryButton = CreateButton(
                "MissionEntry",
                safeArea,
                "오늘 할 일",
                Cream,
                Navy,
                new Vector2(0.68f, 0.785f),
                new Vector2(0.96f, 0.83f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedButton(missionEntryButton, Cream);
            missionEntryButton.onClick.AddListener(ShowMissionOverlay);
            RectTransform badge = CreateImage(
                "ClaimableBadge",
                missionEntryButton.transform,
                Coral,
                new Vector2(0.82f, 0.62f),
                new Vector2(1f, 1f),
                Vector2.zero,
                Vector2.zero);
            badge.GetComponent<Image>().sprite =
                SkillUiVisualFactory.Circle;
            badge.GetComponent<Image>().preserveAspect = true;
            missionEntryBadgeText = CreateText(
                "Value",
                badge,
                "0",
                HeroLogUiTheme.MicroSize,
                Color.white,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
        }

        private void BuildMageRecruitmentOverlay(
            RectTransform safeArea)
        {
            mageRecruitmentOverlay = CreateImage(
                "MageRecruitmentOverlay",
                safeArea,
                new Color32(18, 31, 46, 220),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            mageRecruitmentOverlay
                .GetComponent<Image>().raycastTarget = true;

            RectTransform card = CreateImage(
                "MageRecruitmentCard",
                mageRecruitmentOverlay,
                Cream,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            card.sizeDelta = new Vector2(350f, 736f);
            StyleRoundedPanel(
                card,
                Cream,
                Gold,
                addShadow: true);

            mageRecruitmentEyebrowText = CreateText(
                "Eyebrow",
                card,
                "NEW ADVENTURER · PARTY 3",
                HeroLogUiTheme.MicroSize,
                Gold,
                TextAnchor.MiddleCenter,
                new Vector2(0.08f, 0.945f),
                new Vector2(0.92f, 0.992f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            RectTransform artCard = CreateImage(
                "MageJoinArtCard",
                card,
                new Color32(226, 227, 251, 255),
                new Vector2(0.5f, 0.785f),
                new Vector2(0.5f, 0.785f),
                Vector2.zero,
                Vector2.zero);
            artCard.sizeDelta = Vector2.one * 234f;
            StyleRoundedPanel(
                artCard,
                new Color32(226, 227, 251, 255),
                new Color32(95, 79, 178, 180),
                addShadow: false);
            mageRecruitmentArtCardImage =
                artCard.GetComponent<Image>();
            mageRecruitmentArtCardOutline =
                artCard.GetComponent<Outline>();
            RectTransform cutout = CreateImage(
                "MageJoinCutout",
                artCard,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            cutout.sizeDelta = Vector2.one * 220f;
            mageRecruitmentCutoutImage =
                cutout.GetComponent<Image>();
            mageRecruitmentCutoutImage.sprite =
                mageArtCatalog.JoinCutout;
            mageRecruitmentCutoutImage.preserveAspect = true;
            mageRecruitmentCutoutImage.raycastTarget = false;

            mageRecruitmentTitleText = CreateText(
                "Title",
                card,
                "새로운 모험가 합류",
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.06f, 0.568f),
                new Vector2(0.94f, 0.63f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            mageRecruitmentNameText = CreateText(
                "MageName",
                card,
                "별빛 · 마법사",
                HeroLogUiTheme.SubtitleSize,
                Coral,
                TextAnchor.MiddleCenter,
                new Vector2(0.06f, 0.525f),
                new Vector2(0.94f, 0.57f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            RectTransform conditions = CreateImage(
                "Conditions",
                card,
                Color.clear,
                new Vector2(0.07f, 0.337f),
                new Vector2(0.93f, 0.517f),
                Vector2.zero,
                Vector2.zero);
            for (int index = 0; index < 3; index++)
            {
                float top = 1f - index / 3f;
                float bottom = top - 0.30f;
                RectTransform row = CreateImage(
                    $"Condition{index + 1}",
                    conditions,
                    HeroLogUiTheme.SurfaceSubtle,
                    new Vector2(0f, bottom),
                    new Vector2(1f, top),
                    Vector2.zero,
                    Vector2.zero);
                StyleRoundedPanel(
                    row,
                    HeroLogUiTheme.SurfaceSubtle,
                    new Color32(37, 52, 67, 50),
                    addShadow: false);
                mageRecruitmentConditionTexts[index] = CreateText(
                    "Value",
                    row,
                    string.Empty,
                    HeroLogUiTheme.LabelSize,
                    Navy,
                    TextAnchor.MiddleLeft,
                    Vector2.zero,
                    Vector2.one,
                    new Vector2(12f, 4f),
                    new Vector2(-12f, -4f),
                    FontStyle.Bold);
                mageRecruitmentConditionTexts[index].enableAutoSizing = true;
                mageRecruitmentConditionTexts[index].fontSizeMin = 10f;
                mageRecruitmentConditionTexts[index].fontSizeMax =
                    HeroLogUiTheme.LabelSize;
            }
            mageRecruitmentConditionText =
                mageRecruitmentConditionTexts[0];

            RectTransform assignmentCard = CreateImage(
                "Assignment",
                card,
                HeroLogUiTokens.Paper,
                new Vector2(0.07f, 0.222f),
                new Vector2(0.93f, 0.328f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                assignmentCard,
                HeroLogUiTokens.Paper,
                HeroLogUiTokens.Line,
                addShadow: false);
            mageRecruitmentPlacementText = CreateText(
                "Placement",
                assignmentCard,
                "파티 3번 · 후열",
                10,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.04f, 0.51f),
                new Vector2(0.96f, 0.96f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            mageRecruitmentSkillText = CreateText(
                "DefaultSkill",
                assignmentCard,
                "기본 스킬 · 별빛 폭발",
                10,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.04f, 0.04f),
                new Vector2(0.96f, 0.49f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            mageRecruitmentStatusText = CreateText(
                "Status",
                card,
                "10,000 골드를 사용해 마법사를 파티에 합류시킬까요?",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.07f, 0.145f),
                new Vector2(0.93f, 0.215f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            mageRecruitmentStatusText.enableAutoSizing = true;
            mageRecruitmentStatusText.fontSizeMin = 10f;
            mageRecruitmentStatusText.fontSizeMax =
                HeroLogUiTheme.LabelSize;

            Button close = CreateButton(
                "Close",
                card,
                "×",
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                Vector2.zero,
                Vector2.zero);
            close.GetComponent<RectTransform>().pivot =
                new Vector2(1f, 1f);
            close.GetComponent<RectTransform>().anchoredPosition =
                new Vector2(-8f, -8f);
            close.GetComponent<RectTransform>().sizeDelta =
                Vector2.one * 44f;
            StyleRoundedButton(
                close,
                HeroLogUiTheme.SurfaceSubtle);
            close.onClick.AddListener(HideMageRecruitmentOverlay);

            mageRecruitmentConfirmButton = CreateButton(
                "Confirm",
                card,
                T(HeroLogTextKey.MageJoinActionWithCost),
                Gold,
                Navy,
                new Vector2(0.07f, 0.016f),
                new Vector2(0.93f, 0.087f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedButton(
                mageRecruitmentConfirmButton,
                Gold);
            mageRecruitmentConfirmButton.onClick.AddListener(
                TryConfirmRecruitment);

            mageRecruitmentOverlay.gameObject.SetActive(false);
        }

        private void ShowMageRecruitmentOverlay()
        {
            ShowRecruitmentOverlay(AdventurerClass.Mage);
        }

        private void ShowRogueRecruitmentOverlay()
        {
            ShowRecruitmentOverlay(AdventurerClass.Rogue);
        }

        private void ShowRecruitmentOverlay(
            AdventurerClass adventurerClass)
        {
            if (party.IsUnlocked(adventurerClass))
            {
                selectedGrowthClass = adventurerClass;
                ShowGrowthView();
                return;
            }

            pendingRecruitmentClass = adventurerClass;
            bool isRogue = adventurerClass == AdventurerClass.Rogue;
            RecruitmentPresentation presentation =
                HeroLogAdventurerManagementVisualSync.GetRecruitment(
                    adventurerClass);
            int requiredStage = presentation.RequiredStage;
            int cost = presentation.Cost;
            AdventurerClass requiredClass = isRogue
                ? AdventurerClass.Mage
                : AdventurerClass.Warrior;
            bool stageReady = highestClearedStage >= requiredStage;
            bool previousReady = party.IsUnlocked(requiredClass);
            bool goldReady = gold >= cost;
            mageRecruitmentEyebrowText.text =
                presentation.Eyebrow;
            mageRecruitmentTitleText.text = presentation.Title;
            mageRecruitmentNameText.text = presentation.HeroName;
            mageRecruitmentNameText.color = isRogue
                ? new Color32(58, 152, 120, 255)
                : Coral;
            mageRecruitmentCutoutImage.sprite = isRogue
                ? rogueArtCatalog.JoinCutout
                : mageArtCatalog.JoinCutout;
            mageRecruitmentCutoutImage.color = Color.white;
            mageRecruitmentArtCardImage.color = isRogue
                ? new Color32(221, 244, 233, 255)
                : new Color32(226, 227, 251, 255);
            if (mageRecruitmentArtCardOutline != null)
            {
                mageRecruitmentArtCardOutline.effectColor = isRogue
                    ? new Color32(58, 152, 120, 180)
                    : new Color32(95, 79, 178, 180);
            }
            string[] conditions =
            {
                $"메인 스테이지 {requiredStage} 클리어",
                $"{GetClassDisplayName(requiredClass)} 보유",
                $"보유 골드 {cost:N0} 이상"
            };
            bool[] conditionStates =
            {
                stageReady,
                previousReady,
                goldReady
            };
            for (int index = 0;
                 index < mageRecruitmentConditionTexts.Length;
                 index++)
            {
                bool ready = conditionStates[index];
                mageRecruitmentConditionTexts[index].text =
                    $"{(ready ? "✓" : "▣")}  {conditions[index]}";
                mageRecruitmentConditionTexts[index].color = ready
                    ? HeroLogUiTokens.Success
                    : HeroLogUiTokens.Secondary;
            }
            mageRecruitmentPlacementText.text =
                $"배치 · {presentation.Placement}";
            mageRecruitmentSkillText.text =
                $"기본 스킬 · {presentation.DefaultSkill}";
            mageRecruitmentStatusText.text =
                $"합류 즉시 Lv.1 · 파티 전투력 " +
                $"+{presentation.PartyPower:N0}";
            TMP_Text confirmText =
                mageRecruitmentConfirmButton
                    .GetComponentInChildren<TMP_Text>();
            confirmText.text = presentation.Action;
            mageRecruitmentConfirmButton.interactable =
                stageReady && previousReady && goldReady;
            mageRecruitmentConfirmButton.targetGraphic.color =
                stageReady && previousReady && goldReady
                    ? Gold
                    : HeroLogUiTheme.Disabled;
            mageRecruitmentOverlay.gameObject.SetActive(true);
            mageRecruitmentOverlay.SetAsLastSibling();
        }

        private void HideMageRecruitmentOverlay()
        {
            mageRecruitmentOverlay?.gameObject.SetActive(false);
        }

        private void TryConfirmRecruitment()
        {
            AdventurerPartySaveData partyBefore =
                party.CapturePartyState();
            AdventurerSkillLoadoutSaveData skillsBefore =
                skillLoadouts.Capture();
            int goldBefore = gold;
            AdventurerClass previousGrowthClass =
                selectedGrowthClass;

            AdventurerClass target = pendingRecruitmentClass;
            AdventurerPurchaseResult result =
                target == AdventurerClass.Rogue
                    ? party.TryRecruitRogue(
                        highestClearedStage,
                        gold)
                    : party.TryRecruitMage(
                        highestClearedStage,
                        gold);
            if (!result.Succeeded)
            {
                mageRecruitmentStatusText.text =
                    GetRecruitmentFailureText(target, result.Status);
                return;
            }

            gold = result.RemainingGold;
            selectedGrowthClass = target;
            skillLoadouts.SynchronizeUnlocks(party);
            if (!SaveEquipmentFlowState())
            {
                party.RestorePartyState(partyBefore);
                skillLoadouts.Restore(skillsBefore, party);
                gold = goldBefore;
                selectedGrowthClass = previousGrowthClass;
                mageRecruitmentStatusText.text =
                    "저장에 실패해 합류를 완료하지 못했습니다.";
                RefreshInterface();
                return;
            }

            SynchronizePartySurvival();
            if (target == AdventurerClass.Rogue)
            {
                rogueJoinReveal = 0f;
                mageRecruitmentStatusText.text =
                    "그림자 도적이 파티 4번에 합류했어요. " +
                    "5-1 모험을 시작합니다.";
            }
            else
            {
                mageJoinReveal = 0f;
                mageRecruitmentStatusText.text =
                    T(HeroLogTextKey.MageJoinSuccessFull);
            }
            HideMageRecruitmentOverlay();
            ShowGrowthView();
        }

        private static string GetRecruitmentFailureText(
            AdventurerClass adventurerClass,
            AdventurerPurchaseStatus status)
        {
            bool isRogue = adventurerClass == AdventurerClass.Rogue;
            string className = GetClassDisplayName(adventurerClass);
            string previousName = GetClassDisplayName(
                isRogue
                    ? AdventurerClass.Mage
                    : AdventurerClass.Warrior);
            int requiredStage = isRogue ? 40 : 20;
            return status switch
            {
                AdventurerPurchaseStatus.StageRequirementNotMet =>
                    $"메인 스테이지 {requiredStage}을 클리어하면 " +
                    $"{className}이 찾아옵니다.",
                AdventurerPurchaseStatus.PreviousClassRequired =>
                    $"{previousName}가 먼저 파티에 합류해야 합니다.",
                AdventurerPurchaseStatus.InsufficientGold =>
                    $"{className} 합류에 필요한 골드가 부족해요.",
                AdventurerPurchaseStatus.AlreadyOwned =>
                    $"{className}은 이미 파티에 합류했습니다.",
                _ => $"{className} 합류 조건을 다시 확인해 주세요."
            };
        }

        private void BuildMissionOverlay(RectTransform safeArea)
        {
            missionOverlay = CreateImage(
                "MissionOverlay",
                safeArea,
                new Color32(18, 31, 46, 220),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            missionOverlay.GetComponent<Image>().raycastTarget = true;
            RectTransform card = CreateImage(
                "MissionCard",
                missionOverlay,
                HeroLogUiTokens.Paper,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            missionCardRoot = card;
            card.sizeDelta = new Vector2(350f, 730f);
            StylePaperCard(card, important: true);

            CreateText(
                "MissionEyebrow",
                card,
                "HERO LOG MISSIONS",
                HeroLogUiTheme.MicroSize,
                Gold,
                TextAnchor.MiddleLeft,
                new Vector2(0.06f, 0.91f),
                new Vector2(0.72f, 0.97f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            CreateText(
                "MissionTitle",
                card,
                "오늘의 모험 기록",
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.06f, 0.845f),
                new Vector2(0.78f, 0.92f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            CreateText(
                "MissionReset",
                card,
                "매일 UTC 00:00에 새 임무로 바뀝니다.",
                HeroLogUiTheme.MicroSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.06f, 0.805f),
                new Vector2(0.82f, 0.85f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            Button close = CreateButton(
                "MissionClose",
                card,
                "×",
                Color.white,
                Navy,
                new Vector2(0.85f, 0.88f),
                new Vector2(0.95f, 0.95f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedButton(close, Color.white);
            close.onClick.AddListener(HideMissionOverlay);

            missionDailyTabButton = CreateButton(
                "MissionDailyTab",
                card,
                "일일 임무",
                Cream,
                Navy,
                new Vector2(0.06f, 0.735f),
                new Vector2(0.5f, 0.8f),
                Vector2.zero,
                new Vector2(-3f, 0f));
            missionAchievementTabButton = CreateButton(
                "MissionAchievementTab",
                card,
                "업적",
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.5f, 0.735f),
                new Vector2(0.94f, 0.8f),
                new Vector2(3f, 0f),
                Vector2.zero);
            StyleSegmentedTab(
                missionDailyTabButton,
                selected: true);
            StyleSegmentedTab(
                missionAchievementTabButton,
                selected: false);
            missionDailyTabButton.onClick.AddListener(
                () => SelectMissionTab(false));
            missionAchievementTabButton.onClick.AddListener(
                () => SelectMissionTab(true));

            missionDailyRoot = CreateImage(
                "MissionDailyRoot",
                card,
                Color.clear,
                new Vector2(0.04f, 0.04f),
                new Vector2(0.96f, 0.72f),
                Vector2.zero,
                Vector2.zero);
            missionAchievementRoot = CreateImage(
                "MissionAchievementRoot",
                card,
                Color.clear,
                new Vector2(0.04f, 0.04f),
                new Vector2(0.96f, 0.72f),
                Vector2.zero,
                Vector2.zero);

            BuildMissionDailyContent();
            BuildMissionAchievementContent();
            missionClaimFeedbackCard = CreateImage(
                "MissionClaimFeedbackCard",
                missionOverlay,
                HeroLogUiTokens.Paper,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            missionClaimFeedbackCard.sizeDelta =
                new Vector2(260f, 128f);
            missionClaimFeedbackCard
                .GetComponent<Image>()
                .raycastTarget = false;
            StylePaperCard(
                missionClaimFeedbackCard,
                important: true);
            RectTransform claimVfx = CreateImage(
                "MissionClaimVfx",
                missionClaimFeedbackCard,
                Color.white,
                new Vector2(0.5f, 0.67f),
                new Vector2(0.5f, 0.67f),
                Vector2.zero,
                Vector2.zero);
            claimVfx.sizeDelta = Vector2.one * 72f;
            missionClaimVfxImage = claimVfx.GetComponent<Image>();
            missionClaimVfxImage.preserveAspect = true;
            missionClaimVfxImage.raycastTarget = false;
            missionClaimFeedbackText = CreateText(
                "MissionClaimFeedbackText",
                missionClaimFeedbackCard,
                HeroLogDungeonMissionVisualSync
                    .MissionClaimFeedback,
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.05f),
                new Vector2(0.95f, 0.35f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            missionClaimFeedbackText.raycastTarget = false;
            missionClaimFeedbackCard.gameObject.SetActive(false);
            missionOverlay.gameObject.SetActive(false);
        }

        private void BuildMissionDailyContent()
        {
            missionLockBanner = CreateImage(
                "MissionLockBanner",
                missionDailyRoot,
                HeroLogDungeonMissionVisualSync
                    .DisabledButtonBackground,
                new Vector2(0.02f, 0.91f),
                new Vector2(0.98f, 0.99f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                missionLockBanner,
                HeroLogDungeonMissionVisualSync
                    .DisabledButtonBackground,
                HeroLogUiTokens.Line,
                addShadow: false);
            missionLockBannerText = CreateText(
                "MissionLockBannerText",
                missionLockBanner,
                HeroLogDungeonMissionVisualSync.MissionLockedCopy,
                HeroLogUiTheme.LabelSize,
                HeroLogDungeonMissionVisualSync.DisabledButtonText,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(8f, 4f),
                new Vector2(-8f, -4f),
                FontStyle.Bold);
            RectTransform activityCard = CreateImage(
                "MissionActivityCard",
                missionDailyRoot,
                new Color32(246, 247, 218, 255),
                new Vector2(0.02f, 0.67f),
                new Vector2(0.98f, 0.90f),
                Vector2.zero,
                Vector2.zero);
            missionActivityCard = activityCard;
            StyleRoundedPanel(
                activityCard,
                new Color32(246, 247, 218, 255),
                new Color32(220, 211, 169, 255),
                addShadow: false);
            missionActivityText = CreateText(
                "ActivityText",
                activityCard,
                "활동 점수 0 / 100",
                HeroLogUiTheme.BodySize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.04f, 0.73f),
                new Vector2(0.58f, 0.96f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            missionClaimableBadgeText = CreateText(
                "MissionClaimableBadge",
                activityCard,
                "0개 수령 가능",
                HeroLogUiTheme.MicroSize,
                Navy,
                TextAnchor.MiddleRight,
                new Vector2(0.56f, 0.73f),
                new Vector2(0.96f, 0.96f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            RectTransform activityTrack = CreateImage(
                "MissionActivityTrack",
                activityCard,
                HeroLogUiTokens.Line,
                new Vector2(0.04f, 0.65f),
                new Vector2(0.96f, 0.65f),
                Vector2.zero,
                Vector2.zero);
            activityTrack.sizeDelta = new Vector2(0f, 8f);
            RectTransform activityFillRoot = CreateImage(
                "MissionActivityFill",
                activityTrack,
                HeroLogUiTokens.Action,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            activityFillRoot.anchorMax = new Vector2(0f, 1f);
            missionActivityFill =
                activityFillRoot.GetComponent<Image>();

            missionMilestones =
                new MissionMilestoneView[
                    missions.Config.activityMilestones.Length];
            for (int index = 0;
                 index < missionMilestones.Length;
                 index++)
            {
                int captured = index;
                float min = 0.04f + index * 0.235f;
                Button button = CreateButton(
                    $"MissionMilestone{index}",
                    activityCard,
                    missions.Config.activityMilestones[index]
                        .requiredPoints.ToString(),
                    Color.white,
                    Navy,
                    new Vector2(min, 0.08f),
                    new Vector2(min + 0.205f, 0.64f),
                    Vector2.zero,
                    Vector2.zero);
                StyleRoundedButton(button, Color.white);
                RectTransform chest = CreateImage(
                    "Chest",
                    button.transform,
                    Color.white,
                    new Vector2(0.12f, 0.34f),
                    new Vector2(0.88f, 0.96f),
                    Vector2.zero,
                    Vector2.zero);
                Image chestImage = chest.GetComponent<Image>();
                chestImage.sprite = missionArtCatalog.GetActivityChest(
                    missions.Config.activityMilestones[index]
                        .requiredPoints);
                chestImage.preserveAspect = true;
                chestImage.raycastTarget = false;
                RectTransform milestoneLabel = button
                    .GetComponentInChildren<TMP_Text>()
                    .rectTransform;
                milestoneLabel.anchorMin = new Vector2(0.04f, 0.02f);
                milestoneLabel.anchorMax = new Vector2(0.96f, 0.42f);
                milestoneLabel.offsetMin = Vector2.zero;
                milestoneLabel.offsetMax = Vector2.zero;
                button.onClick.AddListener(
                    () => TryClaimMissionMilestone(
                        missions.Config.activityMilestones[captured]
                            .milestoneId));
                missionMilestones[index] =
                    new MissionMilestoneView(button, chestImage);
            }

            RectTransform listContent = CreateMissionScrollContent(
                "MissionDailyList",
                missionDailyRoot,
                new Vector2(0.02f, 0.18f),
                new Vector2(0.98f, 0.65f),
                missions.Config.dailyMissions.Length * 68f);
            missionDailyListScroll =
                listContent.parent.GetComponent<ScrollRect>();
            missionDailyRows =
                new MissionDailyRowView[
                    missions.Config.dailyMissions.Length];
            for (int index = 0;
                 index < missionDailyRows.Length;
                 index++)
            {
                int captured = index;
                DailyMissionDefinition definition =
                    missions.Config.dailyMissions[index];
                RectTransform row = CreateImage(
                    $"DailyMissionRow{index}",
                    listContent,
                    Color.white,
                    new Vector2(0f, 1f),
                    new Vector2(1f, 1f),
                    new Vector2(4f, -index * 68f - 64f),
                    new Vector2(-4f, -index * 68f));
                StyleRoundedPanel(
                    row,
                    Color.white,
                    new Color32(218, 211, 193, 255),
                    addShadow: false);
                RectTransform iconRoot = CreateImage(
                    "Icon",
                    row,
                    Color.white,
                    new Vector2(0f, 0.5f),
                    new Vector2(0f, 0.5f),
                    Vector2.zero,
                    Vector2.zero);
                iconRoot.pivot = new Vector2(0f, 0.5f);
                iconRoot.anchoredPosition = new Vector2(8f, 0f);
                iconRoot.sizeDelta = Vector2.one * 40f;
                Image icon = iconRoot.GetComponent<Image>();
                icon.sprite = missionArtCatalog.GetMissionIcon(
                    definition.missionId);
                icon.preserveAspect = true;
                icon.raycastTarget = false;
                TMP_Text name = CreateText(
                    "Name",
                    row,
                    definition.koreanName,
                    HeroLogUiTheme.BodySize,
                    Navy,
                    TextAnchor.MiddleLeft,
                    new Vector2(0.20f, 0.52f),
                    new Vector2(0.68f, 0.92f),
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Bold);
                TMP_Text progress = CreateText(
                    "Progress",
                    row,
                    $"0 / {definition.target}",
                    HeroLogUiTheme.MicroSize,
                    Navy,
                    TextAnchor.MiddleLeft,
                    new Vector2(0.20f, 0.22f),
                    new Vector2(0.7f, 0.52f),
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Normal);
                TMP_Text activity = CreateText(
                    "Activity",
                    row,
                    $"+{definition.activityPoints}점",
                    HeroLogUiTheme.MicroSize,
                    new Color32(169, 123, 40, 255),
                    TextAnchor.MiddleRight,
                    new Vector2(0.70f, 0.78f),
                    new Vector2(0.97f, 0.98f),
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Bold);
                RectTransform progressTrack = CreateImage(
                    "ProgressTrack",
                    row,
                    new Color32(224, 226, 218, 255),
                    new Vector2(0.20f, 0.11f),
                    new Vector2(0.68f, 0.20f),
                    Vector2.zero,
                    Vector2.zero);
                Image progressTrackImage =
                    progressTrack.GetComponent<Image>();
                progressTrackImage.sprite =
                    SkillUiVisualFactory.RoundedRectangle;
                progressTrackImage.type = Image.Type.Sliced;
                RectTransform progressFillRoot = CreateImage(
                    "ProgressFill",
                    progressTrack,
                    Gold,
                    Vector2.zero,
                    Vector2.one,
                    Vector2.zero,
                    Vector2.zero);
                Image progressFill =
                    progressFillRoot.GetComponent<Image>();
                progressFill.sprite =
                    SkillUiVisualFactory.RoundedRectangle;
                progressFill.type = Image.Type.Filled;
                progressFill.fillMethod = Image.FillMethod.Horizontal;
                progressFill.fillOrigin = 0;
                Button claim = CreateButton(
                    "Claim",
                    row,
                    "진행 중",
                    HeroLogUiTheme.SurfaceSubtle,
                    Navy,
                    new Vector2(0.72f, 0.18f),
                    new Vector2(0.97f, 0.82f),
                    Vector2.zero,
                    Vector2.zero);
                StyleRoundedButton(
                    claim,
                    HeroLogUiTheme.SurfaceSubtle);
                claim.onClick.AddListener(
                    () => TryClaimDailyMission(
                        missions.Config.dailyMissions[captured].missionId));
                missionDailyRows[index] =
                    new MissionDailyRowView(
                        row.GetComponent<Image>(),
                        icon,
                        name,
                        progress,
                        activity,
                        progressFill,
                        claim);
            }

            missionClaimAllButton = CreateButton(
                "MissionClaimAll",
                missionDailyRoot,
                "모두 받기",
                Gold,
                Navy,
                new Vector2(0.02f, 0.025f),
                new Vector2(0.98f, 0.115f),
                Vector2.zero,
                Vector2.zero);
            StylePrimaryButton(missionClaimAllButton);
            missionClaimAllButton.onClick.AddListener(
                TryClaimAllDailyMissions);
            missionStatusText = CreateText(
                "MissionStatus",
                missionDailyRoot,
                "완료했지만 받지 않은 일일 보상은 초기화 시 사라집니다.",
                HeroLogUiTheme.MicroSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.02f, 0.132f),
                new Vector2(0.98f, 0.172f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
        }

        private void BuildMissionAchievementContent()
        {
            string[] filterIds =
            {
                "all",
                "combat",
                "growth",
                "equipment",
                "companion"
            };
            string[] filterLabels =
            {
                "전체",
                "전투",
                "성장",
                "장비",
                "동행"
            };
            missionAchievementFilterButtons =
                new Button[filterIds.Length];
            for (int index = 0; index < filterIds.Length; index++)
            {
                int captured = index;
                float min = 0.01f + index * 0.198f;
                Button button = CreateButton(
                    $"MissionFilter{filterIds[index]}",
                    missionAchievementRoot,
                    filterLabels[index],
                    index == 0 ? Navy : HeroLogUiTheme.SurfaceSubtle,
                    index == 0 ? Color.white : Navy,
                    new Vector2(min, 0.88f),
                    new Vector2(min + 0.18f, 0.97f),
                    Vector2.zero,
                    Vector2.zero);
                StyleRoundedButton(
                    button,
                    index == 0
                        ? Navy
                        : HeroLogUiTheme.SurfaceSubtle);
                button.onClick.AddListener(
                    () => SelectMissionAchievementFilter(
                        filterIds[captured]));
                missionAchievementFilterButtons[index] = button;
            }

            RectTransform listContent = CreateMissionScrollContent(
                "MissionAchievementList",
                missionAchievementRoot,
                new Vector2(0.01f, 0.02f),
                new Vector2(0.99f, 0.86f),
                missions.Config.achievementSeries.Length * 70f);
            missionAchievementListScroll =
                listContent.parent.GetComponent<ScrollRect>();
            missionAchievementRows =
                new MissionAchievementRowView[
                    missions.Config.achievementSeries.Length];
            for (int index = 0;
                 index < missionAchievementRows.Length;
                 index++)
            {
                int captured = index;
                AchievementSeriesDefinition definition =
                    missions.Config.achievementSeries[index];
                RectTransform row = CreateImage(
                    $"AchievementRow{index}",
                    listContent,
                    Color.white,
                    new Vector2(0f, 1f),
                    new Vector2(1f, 1f),
                    new Vector2(4f, -index * 70f - 65f),
                    new Vector2(-4f, -index * 70f));
                StyleRoundedPanel(
                    row,
                    Color.white,
                    new Color32(218, 211, 193, 255),
                    addShadow: false);
                RectTransform medalRoot = CreateImage(
                    "Medal",
                    row,
                    Color.white,
                    new Vector2(0f, 0.5f),
                    new Vector2(0f, 0.5f),
                    Vector2.zero,
                    Vector2.zero);
                medalRoot.pivot = new Vector2(0f, 0.5f);
                medalRoot.anchoredPosition = new Vector2(8f, 0f);
                medalRoot.sizeDelta = Vector2.one * 40f;
                Image medal = medalRoot.GetComponent<Image>();
                medal.sprite =
                    missionArtCatalog.GetAchievementMedal(1);
                medal.preserveAspect = true;
                medal.raycastTarget = false;
                TMP_Text name = CreateText(
                    "Name",
                    row,
                    definition.koreanName,
                    HeroLogUiTheme.BodySize,
                    Navy,
                    TextAnchor.MiddleLeft,
                    new Vector2(0.20f, 0.54f),
                    new Vector2(0.68f, 0.92f),
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Bold);
                TMP_Text progress = CreateText(
                    "Progress",
                    row,
                    "0 / 0",
                    HeroLogUiTheme.MicroSize,
                    Navy,
                    TextAnchor.MiddleLeft,
                    new Vector2(0.20f, 0.22f),
                    new Vector2(0.7f, 0.52f),
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Normal);
                RectTransform progressTrack = CreateImage(
                    "ProgressTrack",
                    row,
                    new Color32(224, 226, 218, 255),
                    new Vector2(0.20f, 0.11f),
                    new Vector2(0.68f, 0.20f),
                    Vector2.zero,
                    Vector2.zero);
                Image progressTrackImage =
                    progressTrack.GetComponent<Image>();
                progressTrackImage.sprite =
                    SkillUiVisualFactory.RoundedRectangle;
                progressTrackImage.type = Image.Type.Sliced;
                RectTransform progressFillRoot = CreateImage(
                    "ProgressFill",
                    progressTrack,
                    Gold,
                    Vector2.zero,
                    Vector2.one,
                    Vector2.zero,
                    Vector2.zero);
                Image progressFill =
                    progressFillRoot.GetComponent<Image>();
                progressFill.sprite =
                    SkillUiVisualFactory.RoundedRectangle;
                progressFill.type = Image.Type.Filled;
                progressFill.fillMethod = Image.FillMethod.Horizontal;
                progressFill.fillOrigin = 0;
                Button claim = CreateButton(
                    "Claim",
                    row,
                    "진행 중",
                    HeroLogUiTheme.SurfaceSubtle,
                    Navy,
                    new Vector2(0.72f, 0.18f),
                    new Vector2(0.97f, 0.82f),
                    Vector2.zero,
                    Vector2.zero);
                StyleRoundedButton(
                    claim,
                    HeroLogUiTheme.SurfaceSubtle);
                claim.onClick.AddListener(
                    () => TryClaimCurrentAchievement(captured));
                missionAchievementRows[index] =
                    new MissionAchievementRowView(
                        row,
                        row.GetComponent<Image>(),
                        medal,
                        name,
                        progress,
                        progressFill,
                        claim);
            }
        }

        private RectTransform CreateMissionScrollContent(
            string name,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            float contentHeight)
        {
            RectTransform viewport = CreateImage(
                name + "Viewport",
                parent,
                Color.clear,
                anchorMin,
                anchorMax,
                Vector2.zero,
                Vector2.zero);
            viewport.gameObject.AddComponent<RectMask2D>();
            RectTransform content = CreateImage(
                name + "Content",
                viewport,
                Color.clear,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                Vector2.zero,
                Vector2.zero);
            content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = new Vector2(0f, contentHeight);
            ScrollRect scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 24f;
            return content;
        }

        private void ShowMissionOverlay()
        {
            StopMissionClaimVfx();
            DailyRefreshResult refresh = missions.RefreshDaily(
                DateTimeOffset.UtcNow,
                missions.IsDailyUnlocked(highestClearedStage));
            missionOverlay.gameObject.SetActive(true);
            missionOverlay.SetAsLastSibling();
            if (refresh.Reset)
            {
                SetMissionStatus("새로운 일일 임무가 시작됐어요.");
                SaveEquipmentFlowState();
            }
            else if (refresh.ClockRollbackDetected)
            {
                SetMissionStatus(
                    "기기 시간이 이전 기록보다 느립니다. " +
                    "시간이 정상화될 때까지 초기화를 기다립니다.");
            }
            else if (missions.IsDailyUnlocked(highestClearedStage))
            {
                SetMissionStatus(
                    "완료했지만 받지 않은 일일 보상은 초기화 시 사라집니다.");
            }

            RefreshMissionInterface();
        }

        private void HideMissionOverlay()
        {
            StopMissionClaimVfx();
            missionOverlay.gameObject.SetActive(false);
        }

        private void SelectMissionTab(bool achievement)
        {
            isMissionAchievementTab = achievement;
            RefreshMissionInterface();
        }

        private void SelectMissionAchievementFilter(string filter)
        {
            missionAchievementFilter =
                string.IsNullOrWhiteSpace(filter) ? "all" : filter;
            RefreshMissionInterface();
        }

        private void TryClaimDailyMission(string missionId)
        {
            CommitMissionClaim(
                () => missions.ClaimDailyMission(
                    missionId,
                    highestClearedStage,
                    DateTimeOffset.UtcNow),
                "일일 임무 보상을 받았어요.");
        }

        private void TryClaimMissionMilestone(string milestoneId)
        {
            CommitMissionClaim(
                () => missions.ClaimActivityMilestone(
                    milestoneId,
                    highestClearedStage,
                    DateTimeOffset.UtcNow),
                "활동 보상을 받았어요.");
        }

        private void TryClaimAllDailyMissions()
        {
            CommitMissionClaim(
                () => missions.ClaimAllDaily(
                    highestClearedStage,
                    DateTimeOffset.UtcNow),
                "받을 수 있는 일일 보상을 모두 받았어요.");
        }

        private void TryClaimCurrentAchievement(int seriesIndex)
        {
            if (seriesIndex < 0 ||
                seriesIndex >= missions.Config.achievementSeries.Length)
            {
                return;
            }

            AchievementSeriesDefinition series =
                missions.Config.achievementSeries[seriesIndex];
            AchievementTierDefinition tier =
                GetDisplayedAchievementTier(series);
            if (tier == null)
            {
                SetMissionStatus("모든 단계를 완료했어요.");
                return;
            }

            string tierId = series.GetTierId(tier.tier);
            CommitMissionClaim(
                () => missions.ClaimAchievement(tierId),
                "업적 보상을 받았어요.");
        }

        private bool CommitMissionClaim(
            Func<MissionClaimResult> claim,
            string successMessage)
        {
            MissionSaveData missionBefore = missions.Capture();
            AdventurerPartySaveData partyBefore =
                party.CapturePartyState();
            PetSaveData petsBefore = petCollection.Capture();
            int goldBefore = gold;
            int diamondsBefore = diamonds;

            MissionClaimResult result = claim();
            if (!result.Succeeded)
            {
                SetMissionStatus(MissionClaimFailureMessage(result.Status));
                RefreshMissionInterface();
                return false;
            }

            ApplyMissionRewards(result.Rewards);
            if (!SaveEquipmentFlowState())
            {
                gold = goldBefore;
                diamonds = diamondsBefore;
                party.RestorePartyState(partyBefore);
                petCollection.Restore(petsBefore);
                missions.Restore(
                    missionBefore,
                    DateTimeOffset.UtcNow);
                SynchronizePetPartyBonuses();
                SynchronizePartySurvival();
                SetMissionStatus(
                    "보상 저장에 실패했습니다. 재화는 지급되지 않았어요.");
                RefreshInterface();
                return false;
            }

            string rewardSummary =
                MissionRewardText(result.Rewards);
            string feedbackMessage =
                string.IsNullOrEmpty(rewardSummary)
                    ? successMessage
                    : HeroLogDungeonMissionVisualSync
                        .MissionClaimFeedback +
                        "\n" +
                        rewardSummary;
            SetMissionStatus(feedbackMessage);
            if (missionClaimFeedbackText != null)
            {
                missionClaimFeedbackText.text = feedbackMessage;
            }
            PlayMissionClaimVfx();
            RefreshInterface();
            return true;
        }

        private void PlayMissionClaimVfx()
        {
            if (missionClaimVfxImage == null ||
                missionArtCatalog == null ||
                !missionClaimVfx.TryPlay(
                    rewardTransactionSucceeded: true))
            {
                return;
            }

            missionClaimVfxImage.sprite =
                missionArtCatalog.ClaimFrames[0];
            missionClaimFeedbackCard.gameObject.SetActive(true);
            missionClaimFeedbackCard.SetAsLastSibling();
            missionClaimVfxImage.gameObject.SetActive(true);
            missionClaimFeedbackRemaining = 1.2f;
        }

        private void AdvanceMissionClaimVfx(float deltaTime)
        {
            if (missionClaimFeedbackRemaining > 0f)
            {
                missionClaimFeedbackRemaining -=
                    Mathf.Max(0f, deltaTime);
                if (missionClaimFeedbackRemaining <= 0f &&
                    missionStatusText != null)
                {
                    missionStatusText.text =
                        "완료했지만 받지 않은 일일 보상은 " +
                        "초기화 시 사라집니다.";
                    missionClaimFeedbackCard.gameObject.SetActive(false);
                }
            }

            if (!missionClaimVfx.IsPlaying ||
                missionClaimVfxImage == null ||
                missionArtCatalog == null)
            {
                return;
            }

            missionClaimVfx.Advance(deltaTime);
            missionClaimVfxImage.sprite =
                missionArtCatalog.ClaimFrames[
                    missionClaimVfx.FrameIndex];
            if (!missionClaimVfx.IsPlaying)
            {
                missionClaimVfxImage.gameObject.SetActive(false);
            }
        }

        private void StopMissionClaimVfx()
        {
            missionClaimVfx.Stop();
            missionClaimFeedbackRemaining = 0f;
            if (missionClaimVfxImage != null)
            {
                missionClaimVfxImage.gameObject.SetActive(false);
            }
            if (missionClaimFeedbackCard != null)
            {
                missionClaimFeedbackCard.gameObject.SetActive(false);
            }
        }

        private void ApplyMissionRewards(MissionRewardBundle rewards)
        {
            gold = checked(gold + rewards.Gold);
            diamonds = checked(diamonds + rewards.Diamonds);
            party.GrantForgeDust(rewards.EnhancementDust);
            petCollection.GrantCompanionEssence(
                rewards.CompanionEssence);
        }

        private void SetMissionStatus(string message)
        {
            if (missionStatusText != null)
            {
                missionStatusText.text = message;
            }

            if (saveToastText != null)
            {
                saveToastText.text = message;
            }
        }

        private static string MissionClaimFailureMessage(
            MissionClaimStatus status)
        {
            return status switch
            {
                MissionClaimStatus.Locked =>
                    "스테이지 3을 클리어하면 오늘 할 일이 열립니다.",
                MissionClaimStatus.NotComplete =>
                    "아직 목표를 달성하지 못했어요.",
                MissionClaimStatus.AlreadyClaimed =>
                    "이미 받은 보상입니다.",
                _ => "보상 정보를 확인할 수 없습니다."
            };
        }

        private void RefreshMissionInterface()
        {
            if (missions == null || missionEntryButton == null)
            {
                return;
            }

            bool unlocked =
                missions.IsDailyUnlocked(highestClearedStage);
            int claimable = missions.GetClaimableCount(
                highestClearedStage);
            TMP_Text entryText = missionEntryButton
                .GetComponentInChildren<TMP_Text>();
            entryText.text = unlocked ? "오늘 할 일" : "오늘 할 일 · 잠김";
            missionEntryButton.targetGraphic.color =
                unlocked ? Cream : HeroLogUiTheme.SurfaceSubtle;
            missionEntryBadgeText.transform.parent.gameObject.SetActive(
                unlocked && claimable > 0);
            missionEntryBadgeText.text =
                Mathf.Min(99, claimable).ToString();

            if (missionOverlay == null ||
                !missionOverlay.gameObject.activeSelf)
            {
                return;
            }

            missionDailyRoot.gameObject.SetActive(
                !isMissionAchievementTab);
            missionAchievementRoot.gameObject.SetActive(
                isMissionAchievementTab);
            StyleSegmentedTab(
                missionDailyTabButton,
                selected: !isMissionAchievementTab);
            StyleSegmentedTab(
                missionAchievementTabButton,
                selected: isMissionAchievementTab);

            if (!unlocked)
            {
                SetMissionStatus(
                    "스테이지 3을 클리어하면 오늘 할 일이 열립니다.");
            }

            RefreshDailyMissionRows(unlocked);
            RefreshAchievementRows();
        }

        private void RefreshDailyMissionRows(bool unlocked)
        {
            missionLockBanner.gameObject.SetActive(!unlocked);
            missionActivityCard.anchorMin = unlocked
                ? new Vector2(0.02f, 0.71f)
                : new Vector2(0.02f, 0.67f);
            missionActivityCard.anchorMax = unlocked
                ? new Vector2(0.98f, 0.99f)
                : new Vector2(0.98f, 0.90f);
            missionActivityText.text = unlocked
                ? $"활동 점수  {missions.ActivityPoints} / 100"
                : "활동 점수 0 / 100";
            missionActivityFill.fillAmount = unlocked
                ? HeroLogDungeonMissionVisualSync.GetProgressFill(
                    missions.ActivityPoints,
                    100)
                : 0f;
            missionClaimableBadgeText.gameObject.SetActive(unlocked);
            int claimableCount = 0;
            for (int index = 0;
                 index < missionMilestones.Length;
                 index++)
            {
                DailyActivityMilestoneDefinition definition =
                    missions.Config.activityMilestones[index];
                bool claimed =
                    missions.IsMilestoneClaimed(definition.milestoneId);
                bool canClaim =
                    unlocked &&
                    !claimed &&
                    missions.ActivityPoints >= definition.requiredPoints;
                if (canClaim)
                {
                    claimableCount++;
                }
                Button button = missionMilestones[index].Button;
                button.interactable = canClaim;
                button.targetGraphic.color = claimed
                    ? new Color32(220, 232, 222, 255)
                    : canClaim
                        ? Gold
                        : Color.white;
                button.GetComponentInChildren<TMP_Text>().text =
                    claimed
                        ? $"{definition.requiredPoints}\n받음"
                        : $"{definition.requiredPoints}\n" +
                            RewardText(definition.rewards);
                missionMilestones[index].ChestImage.color =
                    !unlocked || claimed
                        ? new Color(1f, 1f, 1f, 0.38f)
                        : Color.white;
            }

            bool anyClaimable = false;
            for (int index = 0;
                 index < missionDailyRows.Length;
                 index++)
            {
                DailyMissionDefinition definition =
                    missions.Config.dailyMissions[index];
                MissionDailyRowView view = missionDailyRows[index];
                long value = missions.GetDailyProgress(
                    definition.missionId);
                bool claimed = missions.IsDailyMissionClaimed(
                    definition.missionId);
                bool complete = value >= definition.target;
                bool canClaim = unlocked && complete && !claimed;
                MissionCardVisualState visualState =
                    HeroLogDungeonMissionVisualSync.GetMissionState(
                        unlocked,
                        complete,
                        claimed);
                if (canClaim)
                {
                    claimableCount++;
                }
                anyClaimable |= canClaim;
                view.ProgressText.text =
                    $"{Math.Min(value, definition.target)} / " +
                    $"{definition.target} · " +
                    RewardText(definition.rewards);
                view.ProgressFill.fillAmount = definition.target <= 0
                    ? 0f
                    : Mathf.Clamp01(
                        (float)Math.Min(value, definition.target) /
                        definition.target);
                view.ClaimButton.interactable = canClaim;
                view.ClaimButton.targetGraphic.color = claimed
                    ? new Color32(219, 235, 224, 255)
                    : canClaim
                        ? Gold
                        : HeroLogUiTheme.SurfaceSubtle;
                view.ClaimButton.GetComponentInChildren<TMP_Text>().text =
                    visualState switch
                    {
                        MissionCardVisualState.Claimed => "받음",
                        MissionCardVisualState.Claimable => "보상 받기",
                        _ => "진행 중"
                    };
                view.ActivityText.text =
                    $"+{definition.activityPoints}점";
                view.Background.color = claimed
                    ? new Color32(240, 249, 242, 255)
                    : canClaim
                        ? new Color32(255, 248, 218, 255)
                        : unlocked
                            ? Color.white
                            : new Color32(235, 234, 229, 255);
                view.Icon.color = !unlocked || claimed
                    ? new Color(1f, 1f, 1f, 0.38f)
                    : Color.white;
                view.ProgressFill.color = canClaim
                    ? Gold
                    : claimed
                        ? Mint
                        : new Color32(111, 199, 154, 255);
            }

            missionClaimableBadgeText.text =
                HeroLogDungeonMissionVisualSync
                    .GetClaimableBadge(claimableCount);
            missionClaimAllButton.interactable =
                unlocked && (anyClaimable || HasClaimableMilestone());
            missionClaimAllButton.targetGraphic.color =
                missionClaimAllButton.interactable
                    ? Gold
                    : HeroLogDungeonMissionVisualSync
                        .DisabledButtonBackground;
            missionClaimAllButton
                .GetComponentInChildren<TMP_Text>().color =
                    missionClaimAllButton.interactable
                        ? Navy
                        : HeroLogDungeonMissionVisualSync
                            .DisabledButtonText;
        }

        private bool HasClaimableMilestone()
        {
            for (int index = 0;
                 index < missions.Config.activityMilestones.Length;
                 index++)
            {
                DailyActivityMilestoneDefinition milestone =
                    missions.Config.activityMilestones[index];
                if (!missions.IsMilestoneClaimed(
                        milestone.milestoneId) &&
                    missions.ActivityPoints >= milestone.requiredPoints)
                {
                    return true;
                }
            }

            return false;
        }

        private void RefreshAchievementRows()
        {
            string[] filterIds =
            {
                "all",
                "combat",
                "growth",
                "equipment",
                "companion"
            };
            for (int index = 0;
                 index < missionAchievementFilterButtons.Length;
                 index++)
            {
                bool selected =
                    filterIds[index] == missionAchievementFilter;
                missionAchievementFilterButtons[index]
                    .targetGraphic.color = selected
                        ? Navy
                        : HeroLogUiTheme.SurfaceSubtle;
                missionAchievementFilterButtons[index]
                    .GetComponentInChildren<TMP_Text>().color =
                        selected ? Color.white : Navy;
            }

            for (int index = 0;
                 index < missionAchievementRows.Length;
                 index++)
            {
                AchievementSeriesDefinition series =
                    missions.Config.achievementSeries[index];
                MissionAchievementRowView view =
                    missionAchievementRows[index];
                bool visible =
                    missionAchievementFilter == "all" ||
                    missionAchievementFilter == series.category;
                view.Root.gameObject.SetActive(visible);
                AchievementTierDefinition tier =
                    GetDisplayedAchievementTier(series);
                long value = missions.GetAchievementProgress(
                    series.counterId);
                if (tier == null)
                {
                    view.NameText.text = series.koreanName;
                    view.ProgressText.text = "모든 단계 완료";
                    view.Medal.sprite =
                        missionArtCatalog.GetAchievementMedal(3);
                    view.Medal.color =
                        new Color(1f, 1f, 1f, 0.45f);
                    view.ProgressFill.fillAmount = 1f;
                    view.ProgressFill.color = Mint;
                    view.Background.color =
                        new Color32(240, 249, 242, 255);
                    view.ClaimButton.interactable = false;
                    view.ClaimButton.targetGraphic.color =
                        new Color32(219, 235, 224, 255);
                    view.ClaimButton.GetComponentInChildren<TMP_Text>().text =
                        "완료";
                    continue;
                }

                string tierId = series.GetTierId(tier.tier);
                bool canClaim = value >= tier.target &&
                    !missions.IsAchievementClaimed(tierId);
                view.Medal.sprite =
                    missionArtCatalog.GetAchievementMedal(
                        HeroLogDungeonMissionVisualSync
                            .GetAchievementMedalTier(tier.tier));
                view.Medal.color = Color.white;
                view.NameText.text = series.koreanName;
                view.ProgressText.text =
                    $"단계 {tier.tier} · " +
                    $"{value} / {tier.target}" +
                    $" · 다이아 {tier.diamonds}";
                view.ProgressFill.fillAmount = tier.target <= 0
                    ? 0f
                    : HeroLogDungeonMissionVisualSync
                        .GetProgressFill(value, tier.target);
                view.ProgressFill.color =
                    canClaim ? Gold : new Color32(111, 199, 154, 255);
                view.Background.color = canClaim
                    ? new Color32(255, 248, 218, 255)
                    : Color.white;
                view.ClaimButton.interactable = canClaim;
                view.ClaimButton.targetGraphic.color =
                    canClaim ? Gold : HeroLogUiTheme.SurfaceSubtle;
                view.ClaimButton.GetComponentInChildren<TMP_Text>().text =
                    canClaim ? "보상 받기" : "진행 중";
            }
        }

        private AchievementTierDefinition GetDisplayedAchievementTier(
            AchievementSeriesDefinition series)
        {
            for (int index = 0; index < series.tiers.Length; index++)
            {
                AchievementTierDefinition tier = series.tiers[index];
                if (!missions.IsAchievementClaimed(
                        series.GetTierId(tier.tier)))
                {
                    return tier;
                }
            }

            return null;
        }

        private static string RewardText(
            MissionRewardDefinition[] rewards)
        {
            if (rewards == null || rewards.Length == 0)
            {
                return string.Empty;
            }

            string[] values = new string[rewards.Length];
            for (int index = 0; index < rewards.Length; index++)
            {
                MissionRewardDefinition reward = rewards[index];
                string name = reward.currency switch
                {
                    "gold" => "골드",
                    "diamonds" => "다이아",
                    "enhancement_dust" => "강화 가루",
                    "companion_essence" => "동행의 정수",
                    _ => reward.currency
                };
                values[index] = $"{name} {reward.amount:N0}";
            }

            return string.Join(" · ", values);
        }

        private static string MissionRewardText(
            MissionRewardBundle rewards)
        {
            string[] values = new string[4];
            int count = 0;
            if (rewards.Gold > 0)
            {
                values[count++] = $"골드 {rewards.Gold:N0}";
            }
            if (rewards.Diamonds > 0)
            {
                values[count++] = $"다이아 {rewards.Diamonds:N0}";
            }
            if (rewards.EnhancementDust > 0)
            {
                values[count++] =
                    $"강화 가루 {rewards.EnhancementDust:N0}";
            }
            if (rewards.CompanionEssence > 0)
            {
                values[count++] =
                    $"동행의 정수 {rewards.CompanionEssence:N0}";
            }

            return count == 0
                ? string.Empty
                : string.Join(
                    " · ",
                    values,
                    0,
                    count);
        }

        private void BuildSaveStatusInterface(RectTransform safeArea)
        {
            RectTransform saveToast = CreateImage(
                "SaveRecoveryToast",
                safeArea,
                new Color32(35, 79, 84, 240),
                new Vector2(0.12f, 0.86f),
                new Vector2(0.88f, 0.92f),
                Vector2.zero,
                Vector2.zero);
            saveToast.GetComponent<Image>().raycastTarget = false;
            saveToastText = CreateText(
                "Message",
                saveToast,
                "저장 데이터를 복구했습니다.",
                HeroLogUiTheme.BodySize,
                Color.white,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(8f, 4f),
                new Vector2(-8f, -4f),
                FontStyle.Bold);
            saveToast.gameObject.SetActive(false);

            saveStatusPanel = CreateImage(
                "SaveStatusPanel",
                safeArea,
                new Color32(255, 252, 239, 252),
                new Vector2(0.08f, 0.27f),
                new Vector2(0.92f, 0.73f),
                Vector2.zero,
                Vector2.zero);
            saveStatusPanel.GetComponent<Image>().raycastTarget = true;
            saveStatusTitleText = CreateText(
                "SaveStatusTitle",
                saveStatusPanel,
                "저장 데이터를 불러올 수 없습니다",
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.08f, 0.68f),
                new Vector2(0.92f, 0.88f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            saveStatusDescriptionText = CreateText(
                "SaveStatusDescription",
                saveStatusPanel,
                "백업까지 손상되었습니다.\n확인 전에는 새 게임을 만들지 않습니다.",
                HeroLogUiTheme.BodySize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleCenter,
                new Vector2(0.1f, 0.36f),
                new Vector2(0.9f, 0.66f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            saveStatusPrimaryButton = CreateButton(
                "SaveStatusPrimary",
                saveStatusPanel,
                "게임 데이터 초기화",
                Coral,
                Color.white,
                new Vector2(0.16f, 0.12f),
                new Vector2(0.84f, 0.3f),
                Vector2.zero,
                Vector2.zero);
            saveStatusPrimaryButton.onClick.AddListener(
                ConfirmGameDataReset);
            saveStatusPanel.gameObject.SetActive(false);
        }

        private void ShowStartupSaveStatus(SaveLoadResult load)
        {
            if (load.Status == SaveLoadStatus.RecoveredBackup)
            {
                saveToastText.text = "저장 데이터를 복구했습니다.";
                saveToastText.transform.parent.gameObject.SetActive(true);
                return;
            }

            if (load.Status == SaveLoadStatus.UpdateRequired)
            {
                saveStatusTitleText.text = "앱 업데이트가 필요합니다";
                saveStatusDescriptionText.text =
                    "현재 앱보다 새로운 저장 데이터입니다.\n" +
                    "데이터를 보호하기 위해 저장을 중단했습니다.";
                saveStatusPrimaryButton.gameObject.SetActive(false);
                saveStatusPanel.gameObject.SetActive(true);
                saveStatusPanel.SetAsLastSibling();
                return;
            }

            if (load.Status == SaveLoadStatus.AllFilesCorrupt)
            {
                saveStatusTitleText.text =
                    "저장 데이터를 불러올 수 없습니다";
                saveStatusDescriptionText.text =
                    "원본 파일을 격리해 보존했습니다.\n" +
                    "초기화는 두 번 확인한 뒤에만 진행합니다.";
                saveStatusPrimaryButton.gameObject.SetActive(true);
                saveStatusPanel.gameObject.SetActive(true);
                saveStatusPanel.SetAsLastSibling();
            }
        }

        public void RequestGameDataReset()
        {
            resetConfirmationArmed = false;
            saveStatusTitleText.text = "게임 데이터를 초기화할까요?";
            saveStatusDescriptionText.text =
                "모험가·재화·스테이지·장비가 삭제됩니다.\n" +
                "언어와 음량 설정은 유지됩니다.";
            saveStatusPrimaryButton
                .GetComponentInChildren<TMP_Text>().text =
                    "1단계 확인";
            saveStatusPrimaryButton.gameObject.SetActive(true);
            saveStatusPanel.gameObject.SetActive(true);
            saveStatusPanel.SetAsLastSibling();
        }

        private void ConfirmGameDataReset()
        {
            if (!resetConfirmationArmed)
            {
                resetConfirmationArmed = true;
                saveStatusTitleText.text = "정말 초기화할까요?";
                saveStatusDescriptionText.text =
                    "이 작업은 되돌릴 수 없습니다.\n" +
                    "다시 누르면 새 게임으로 시작합니다.";
                saveStatusPrimaryButton
                    .GetComponentInChildren<TMP_Text>().text =
                        "2단계 · 초기화 실행";
                return;
            }

            saveStore.ResetProgressFiles();
            PlayerPrefs.DeleteKey(LegacyEquipmentFlowSaveKey);
            PlayerPrefs.Save();
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                gameObject.scene.name);
        }

        private void BuildTravelBackground(Transform parent)
        {
            CreateImage(
                "SkyBase",
                parent,
                Sky,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);

            backgroundTileA = CreateImage(
                "BackgroundTileA",
                parent,
                Color.white,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            backgroundTileB = CreateImage(
                "BackgroundTileB",
                parent,
                Color.white,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            backgroundTileB.anchoredPosition =
                new Vector2(BackgroundLoopWidth, 0f);

            ApplyBackgroundSprite(backgroundTileA);
            ApplyBackgroundSprite(backgroundTileB);
        }

        private void ApplyBackgroundSprite(RectTransform tile)
        {
            Image image = tile.GetComponent<Image>();
            Sprite selectedBackground = simulation != null &&
                simulation.Stage >= 41 &&
                rogueArtCatalog != null
                    ? rogueArtCatalog.Stage05Background
                    : simulation != null &&
                      simulation.Stage >= 2 &&
                      forestBackgroundSprite != null
                        ? forestBackgroundSprite
                        : backgroundSprite;
            if (selectedBackground == null)
            {
                image.color = Sky;
                return;
            }

            image.sprite = selectedBackground;
            image.color = Color.white;
            image.preserveAspect = false;
        }

        private void AnimateTravel(float deltaTime)
        {
            backgroundScrollOffset = Mathf.Repeat(
                backgroundScrollOffset + deltaTime * BackgroundScrollSpeed,
                BackgroundLoopWidth);
            backgroundTileA.anchoredPosition =
                new Vector2(-backgroundScrollOffset, 0f);
            backgroundTileB.anchoredPosition =
                new Vector2(
                    BackgroundLoopWidth - backgroundScrollOffset,
                    0f);

            groundScrollOffset = Mathf.Repeat(
                groundScrollOffset + deltaTime * GroundScrollSpeed,
                GroundLoopWidth);
            groundTileA.anchoredPosition =
                new Vector2(-groundScrollOffset, -66f);
            groundTileB.anchoredPosition =
                new Vector2(GroundLoopWidth - groundScrollOffset, -66f);
        }

        private void BuildHeader(RectTransform safeArea)
        {
            RectTransform header = CreateImage(
                "TopResourceBar",
                safeArea,
                HeroLogUiTokens.Paper,
                new Vector2(0f, 1f),
                Vector2.one,
                new Vector2(0f, -AppSafeAreaScaffold.TopBarHeight),
                Vector2.zero);
            topResourceBarRoot = header;
            CreateImage(
                "BottomLine",
                header,
                HeroLogUiTokens.Line,
                Vector2.zero,
                new Vector2(1f, 0f),
                Vector2.zero,
                new Vector2(0f, 1f));

            RectTransform badge = CreateImage(
                "BrandBadge",
                header,
                HeroLogUiTokens.Action,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(HeroLogUiTokens.ContentHorizontalPadding, 0f),
                new Vector2(HeroLogUiTokens.ContentHorizontalPadding, 0f));
            badge.sizeDelta = Vector2.one * HeroLogUiTokens.BrandBadgeSize;
            badge.pivot = new Vector2(0f, 0.5f);
            StyleRoundedPanel(
                badge,
                HeroLogUiTokens.Action,
                HeroLogUiTokens.Ink,
                addShadow: false);
            TMP_Text brandText = CreateText(
                "BrandMark",
                badge,
                "H",
                HeroLogUiTheme.SubtitleSize,
                HeroLogUiTokens.Ink,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            HeroLogTypography.Apply(
                brandText,
                HeroLogTypography.Subtitle,
                korean: false);

            partyNameText = CreateText(
                "PartyName",
                header,
                "바람결 원정대",
                HeroLogUiTheme.LabelSize,
                HeroLogUiTokens.Ink,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0.50f),
                new Vector2(0.37f, 0.90f),
                new Vector2(58f, 0f),
                Vector2.zero,
                FontStyle.Bold);
            HeroLogTypography.Apply(
                partyNameText,
                HeroLogTypography.Label);

            stageText = CreateText(
                "PartyMeta",
                header,
                "파티 1명 · 대표 펫 0",
                HeroLogUiTheme.MicroSize,
                HeroLogUiTokens.Secondary,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0.10f),
                new Vector2(0.37f, 0.53f),
                new Vector2(58f, 0f),
                Vector2.zero,
                FontStyle.Normal);
            HeroLogTypography.Apply(
                stageText,
                HeroLogTypography.Caption);

            partyPowerText = CreateText(
                "PartyPower",
                header,
                "파티 전투력\n0",
                HeroLogUiTheme.MicroSize,
                HeroLogUiTokens.Ink,
                TextAnchor.MiddleCenter,
                new Vector2(0.37f, 0.08f),
                new Vector2(0.61f, 0.92f),
                new Vector2(2f, 0f),
                new Vector2(-2f, 0f),
                FontStyle.Bold);
            HeroLogTypography.Apply(
                partyPowerText,
                HeroLogTypography.Caption);

            Button goldButton = CreateButton(
                "GoldResource",
                header,
                "● 0",
                HeroLogUiTokens.Cream,
                HeroLogUiTokens.Ink,
                new Vector2(0.62f, 0.50f),
                new Vector2(0.985f, 0.92f),
                new Vector2(2f, 0f),
                new Vector2(-HeroLogUiTokens.ContentHorizontalPadding, 0f));
            StyleSecondaryButton(goldButton);
            goldText = goldButton.GetComponentInChildren<TMP_Text>();
            HeroLogTypography.Apply(goldText, HeroLogTypography.Label);

            Button diamondButton = CreateButton(
                "DiamondResource",
                header,
                "◆ 0",
                HeroLogUiTokens.Cream,
                HeroLogUiTokens.Ink,
                new Vector2(0.62f, 0.08f),
                new Vector2(0.985f, 0.50f),
                new Vector2(2f, 0f),
                new Vector2(-HeroLogUiTokens.ContentHorizontalPadding, 0f));
            StyleSecondaryButton(diamondButton);
            diamondText =
                diamondButton.GetComponentInChildren<TMP_Text>();
            HeroLogTypography.Apply(
                diamondText,
                HeroLogTypography.Label);
        }

        private void BuildBattlefield(RectTransform safeArea)
        {
            RectTransform field = CreateImage(
                "Battlefield",
                safeArea,
                new Color32(245, 251, 224, 92),
                Vector2.zero,
                Vector2.one,
                new Vector2(
                    AppSafeAreaScaffold.HorizontalPadding,
                    AppSafeAreaScaffold.CombatFieldBottom),
                new Vector2(
                    -AppSafeAreaScaffold.HorizontalPadding,
                    -AppSafeAreaScaffold.TopBarHeight -
                    AppSafeAreaScaffold.SectionGap));
            battlefieldRoot = field;

            BuildGroundTrack(field);

            locationText = CreateText(
                "Location",
                field,
                T(HeroLogTextKey.ChapterMeadow),
                HeroLogUiTheme.SubtitleSize,
                new Color32(67, 121, 98, 255),
                TextAnchor.MiddleCenter,
                new Vector2(0f, 0.88f),
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            progressText = CreateText(
                "Progress",
                field,
                F(HeroLogTextKey.Wave, 1, 5),
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 0.78f),
                new Vector2(1f, 0.9f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            bossTimerText = CreateText(
                "BossTimer",
                field,
                F(HeroLogTextKey.BossTimer, 0, 30),
                HeroLogUiTheme.SubtitleSize,
                Coral,
                TextAnchor.MiddleCenter,
                new Vector2(0.56f, 0.78f),
                new Vector2(0.96f, 0.88f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            bossTimerText.gameObject.SetActive(false);

            BuildBattleStatusHeader(field);

            battlePartyHpGrid = BuildPartyHpGrid(
                "BattlePartyHpGrid",
                field,
                new Vector2(0.03f, 0.59f),
                new Vector2(0.97f, 0.755f),
                battlePartyHpCardViews);
            BindLegacyHealthFields();

            targetMarker = CreateText(
                "TargetMarker",
                field,
                T(HeroLogTextKey.Target),
                HeroLogUiTheme.LabelSize,
                Coral,
                TextAnchor.MiddleCenter,
                new Vector2(0.03f, 0.535f),
                new Vector2(0.97f, 0.575f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            targetMarker.rectTransform.sizeDelta = Vector2.zero;

            RectTransform survivalEffect = CreateImage(
                "SurvivalEffect",
                field,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            survivalEffect.sizeDelta = new Vector2(110f, 110f);
            survivalEffectImage = survivalEffect.GetComponent<Image>();
            survivalEffectImage.preserveAspect = true;
            survivalEffectImage.raycastTarget = false;
            survivalEffectImage.enabled = false;

            firstMonster = CreateMonsterVisual(
                "FrontRightSlime",
                field,
                1,
                "슬라임",
                monsterSprite,
                new Vector2(94f, 122f),
                monsterBounceAnimatorController,
                -1f);
            secondMonster = CreateMonsterVisual(
                "RearRightAcornBandit",
                field,
                2,
                "도토리 도둑",
                acornBanditSprite,
                new Vector2(106f, 130f),
                acornAttackAnimatorController,
                1f);

            heroAvatar = CreateAvatar(
                "Archer",
                field,
                Mint,
                Vector2.zero,
                HeroLogLocalization.ClassName(AdventurerClass.Archer),
                heroSprite,
                new Vector2(122f, 172f),
                heroRunAnimatorController);
            heroAvatarImage = heroAvatar.GetComponent<Image>();
            heroCanvasGroup =
                heroAvatar.gameObject.AddComponent<CanvasGroup>();
            heroAnimator = heroAvatar.GetComponent<Animator>();
            if (heroAnimator != null)
            {
                heroAnimator.speed = 1f;
            }

            warriorAvatar = CreateAvatar(
                "Warrior",
                field,
                Coral,
                new Vector2(-48f, -24f),
                HeroLogLocalization.ClassName(AdventurerClass.Warrior),
                warriorSprite,
                new Vector2(86f, 128f),
                warriorRunAnimatorController);
            warriorAvatarImage = warriorAvatar.GetComponent<Image>();
            warriorAnimator = warriorAvatar.GetComponent<Animator>();
            warriorCanvasGroup =
                warriorAvatar.gameObject.AddComponent<CanvasGroup>();
            warriorCanvasGroup.alpha = 0f;
            warriorAvatar.gameObject.SetActive(false);

            rogueAvatar = CreateAvatar(
                "Rogue",
                field,
                Color.white,
                new Vector2(-18f, -25f),
                HeroLogLocalization.ClassName(AdventurerClass.Rogue),
                rogueArtCatalog.RunFrames[0],
                new Vector2(96f, 128f),
                animatorController: null);
            rogueAvatarImage = rogueAvatar.GetComponent<Image>();
            rogueAvatarImage.preserveAspect = true;
            rogueCanvasGroup =
                rogueAvatar.gameObject.AddComponent<CanvasGroup>();
            rogueCanvasGroup.alpha = 0f;
            rogueAvatar.gameObject.SetActive(false);

            mageAvatar = CreateAvatar(
                "Mage",
                field,
                Color.white,
                new Vector2(56f, -22f),
                HeroLogLocalization.ClassName(AdventurerClass.Mage),
                sprite: mageArtCatalog.RunFrames[0],
                size: new Vector2(104f, 136f),
                animatorController: null);
            mageAvatarImage = mageAvatar.GetComponent<Image>();
            mageAvatarImage.preserveAspect = true;
            mageCanvasGroup =
                mageAvatar.gameObject.AddComponent<CanvasGroup>();
            mageCanvasGroup.alpha = 0f;
            mageAvatar.gameObject.SetActive(false);

            arrow = CreateImage(
                "Arrow",
                field,
                Gold,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            arrow.sizeDelta = new Vector2(32f, 6f);
            arrowImage = arrow.GetComponent<Image>();
            arrowImage.enabled = false;

            mageMagicBolt = CreateImage(
                "MageMagicBolt",
                field,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            mageMagicBolt.sizeDelta = new Vector2(58f, 58f);
            mageMagicBoltImage = mageMagicBolt.GetComponent<Image>();
            mageMagicBoltImage.preserveAspect = true;
            mageMagicBoltImage.raycastTarget = false;
            mageMagicBoltImage.enabled = false;

            mageStarlightBurst = CreateImage(
                "MageStarlightBurst",
                field,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            mageStarlightBurst.sizeDelta = new Vector2(150f, 150f);
            mageStarlightBurstImage =
                mageStarlightBurst.GetComponent<Image>();
            mageStarlightBurstImage.preserveAspect = true;
            mageStarlightBurstImage.raycastTarget = false;
            mageStarlightBurstImage.enabled = false;

            rogueTwinDaggerTrail = CreateImage(
                "RogueTwinDaggerTrail",
                field,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            rogueTwinDaggerTrail.sizeDelta = new Vector2(96f, 96f);
            rogueTwinDaggerTrailImage =
                rogueTwinDaggerTrail.GetComponent<Image>();
            rogueTwinDaggerTrailImage.preserveAspect = true;
            rogueTwinDaggerTrailImage.raycastTarget = false;
            rogueTwinDaggerTrailImage.enabled = false;

            rogueShadowAssault = CreateImage(
                "RogueShadowAssault",
                field,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            rogueShadowAssault.sizeDelta = new Vector2(158f, 158f);
            rogueShadowAssaultImage =
                rogueShadowAssault.GetComponent<Image>();
            rogueShadowAssaultImage.preserveAspect = true;
            rogueShadowAssaultImage.raycastTarget = false;
            rogueShadowAssaultImage.enabled = false;

            rogueSmokeStep = CreateImage(
                "RogueSmokeStep",
                field,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            rogueSmokeStep.sizeDelta = new Vector2(132f, 132f);
            rogueSmokeStepImage =
                rogueSmokeStep.GetComponent<Image>();
            rogueSmokeStepImage.preserveAspect = true;
            rogueSmokeStepImage.raycastTarget = false;
            rogueSmokeStepImage.enabled = false;

            RectTransform healthBar = CreateImage(
                "MonsterHealthBar",
                field,
                new Color32(35, 52, 76, 80),
                new Vector2(0.16f, 0.25f),
                new Vector2(0.84f, 0.3f),
                Vector2.zero,
                Vector2.zero);

            RectTransform healthFill = CreateImage(
                "Fill",
                healthBar,
                Coral,
                Vector2.zero,
                Vector2.one,
                new Vector2(4f, 4f),
                new Vector2(-4f, -4f));
            monsterHealthFill = healthFill.GetComponent<Image>();
            monsterHealthFill.type = Image.Type.Filled;
            monsterHealthFill.fillMethod = Image.FillMethod.Horizontal;

            monsterHealthText = CreateText(
                "HealthText",
                healthBar,
                "오른쪽 적  33/33",
                HeroLogUiTheme.BodySize,
                Cream,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            statusText = CreateText(
                "Status",
                field,
                T(HeroLogTextKey.AutoBattle) +
                    "  ·  " +
                    T(HeroLogTextKey.BossSafeReturn),
                HeroLogUiTheme.CaptionSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.03f, 0.755f),
                new Vector2(0.97f, 0.795f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            warriorPurchaseButton = CreateButton(
                "WarriorPurchase",
                field,
                F(HeroLogTextKey.BuyWarrior, 120),
                Gold,
                Navy,
                new Vector2(0.56f, 0.12f),
                new Vector2(0.96f, 0.22f),
                Vector2.zero,
                Vector2.zero);
            warriorPurchaseText = warriorPurchaseButton
                .GetComponentInChildren<TMP_Text>();
            warriorPurchaseButton.onClick.AddListener(TryPurchaseWarrior);

            Button acquisitionRuleButton = CreateButton(
                "EquipmentAcquisitionRule",
                field,
                $"{T(HeroLogTextKey.NormalDrop)} · " +
                $"{T(HeroLogTextKey.LowChance)} · " +
                $"{T(HeroLogTextKey.Rules)} ›",
                new Color32(255, 255, 255, 220),
                Navy,
                new Vector2(0.02f, 0.015f),
                new Vector2(0.98f, 0.105f),
                Vector2.zero,
                Vector2.zero);
            battleDropLogText =
                acquisitionRuleButton.GetComponentInChildren<TMP_Text>();
            battleDropLogText.alignment = TextAlignmentOptions.Left;
            battleDropLogText.rectTransform.offsetMin =
                new Vector2(56f, 2f);
            RectTransform dropFrame = CreateImage(
                "DropRarityFrame",
                acquisitionRuleButton.transform,
                Color.white,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            dropFrame.sizeDelta = new Vector2(42f, 42f);
            dropFrame.anchoredPosition = new Vector2(29f, 0f);
            battleDropFrame = dropFrame.GetComponent<Image>();
            battleDropFrame.preserveAspect = true;
            battleDropFrame.enabled = false;
            RectTransform dropIcon = CreateImage(
                "DropEquipmentIcon",
                acquisitionRuleButton.transform,
                Color.white,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            dropIcon.sizeDelta = new Vector2(34f, 34f);
            dropIcon.anchoredPosition = new Vector2(29f, 0f);
            battleDropIcon = dropIcon.GetComponent<Image>();
            battleDropIcon.preserveAspect = true;
            battleDropIcon.enabled = false;
            acquisitionRuleButton.onClick.AddListener(
                ShowAcquisitionRuleSummary);
        }

        private void BuildBattleStatusHeader(RectTransform field)
        {
            battleStatusHeaderRoot = CreateImage(
                "BattleStatusHeader",
                field,
                new Color32(255, 253, 247, 238),
                new Vector2(0.025f, 0.765f),
                new Vector2(0.975f, 0.985f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                battleStatusHeaderRoot,
                new Color32(255, 253, 247, 238),
                HeroLogUiTheme.Primary,
                addShadow: true);

            battleStatusEyebrowText = CreateText(
                "Eyebrow",
                battleStatusHeaderRoot,
                "스테이지 10 보스",
                HeroLogUiTheme.CaptionSize,
                HeroLogUiTheme.Danger,
                TextAnchor.MiddleLeft,
                new Vector2(0.04f, 0.70f),
                new Vector2(0.42f, 0.97f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            battleStatusTitleText = CreateText(
                "BossName",
                battleStatusHeaderRoot,
                "숲지기 골렘",
                HeroLogUiTheme.SubtitleSize,
                HeroLogUiTheme.Primary,
                TextAnchor.MiddleLeft,
                new Vector2(0.04f, 0.43f),
                new Vector2(0.55f, 0.74f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            battleStatusTimerText = CreateText(
                "Timer",
                battleStatusHeaderRoot,
                "남은 시간 00:30",
                HeroLogUiTheme.LabelSize,
                HeroLogUiTheme.Primary,
                TextAnchor.MiddleRight,
                new Vector2(0.52f, 0.59f),
                new Vector2(0.96f, 0.92f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            battleStatusInstructionText = CreateText(
                "Instruction",
                battleStatusHeaderRoot,
                "30초 안에 숲의 수호자를 쓰러뜨리세요",
                HeroLogUiTheme.BodySize,
                HeroLogUiTheme.Primary,
                TextAnchor.MiddleLeft,
                new Vector2(0.04f, 0.19f),
                new Vector2(0.96f, 0.46f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            battleStatusRewardText = CreateText(
                "Reward",
                battleStatusHeaderRoot,
                "첫 처치 보상 · 현재 파티 직업 장비 1개 확정",
                HeroLogUiTheme.CaptionSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleLeft,
                new Vector2(0.04f, 0.01f),
                new Vector2(0.96f, 0.23f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            battleStatusHeaderRoot.gameObject.SetActive(false);
        }

        private void BuildCombatResultInterfaces(RectTransform safeArea)
        {
            combatResultOverlayRoot = CreateImage(
                "CombatResultOverlay",
                safeArea,
                BottomSheetModal.Dim,
                Vector2.zero,
                Vector2.one,
                new Vector2(
                    0f,
                    AppSafeAreaScaffold.BottomNavigationHeight),
                new Vector2(
                    0f,
                    -AppSafeAreaScaffold.TopBarHeight));
            combatResultOverlayRoot
                .GetComponent<Image>().raycastTarget = true;

            combatResultCard = CreateImage(
                "BottomSheetModal",
                combatResultOverlayRoot,
                HeroLogUiTheme.Surface,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            combatResultCard.sizeDelta = new Vector2(342f, 296f);
            combatResultCard.anchoredPosition = new Vector2(0f, -36f);
            StyleRoundedPanel(
                combatResultCard,
                HeroLogUiTheme.Surface,
                HeroLogUiTheme.Primary,
                addShadow: true);

            RectTransform resultMark = CreateImage(
                "ResultMark",
                combatResultCard,
                HeroLogUiTheme.Action,
                new Vector2(0.5f, 0.83f),
                new Vector2(0.5f, 0.83f),
                Vector2.zero,
                Vector2.zero);
            resultMark.sizeDelta = new Vector2(44f, 8f);
            StyleRoundedPanel(
                resultMark,
                HeroLogUiTheme.Action,
                Color.clear,
                addShadow: false);

            combatResultTitleText = CreateText(
                "Title",
                combatResultCard,
                "보스 격파!",
                HeroLogUiTheme.TitleSize,
                HeroLogUiTheme.Primary,
                TextAnchor.MiddleCenter,
                new Vector2(0.06f, 0.66f),
                new Vector2(0.94f, 0.82f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            combatResultDescriptionText = CreateText(
                "Description",
                combatResultCard,
                "현재 파티 직업 장비 1개 확정",
                HeroLogUiTheme.BodySize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleCenter,
                new Vector2(0.07f, 0.49f),
                new Vector2(0.93f, 0.66f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            RectTransform rewardCard = CreateImage(
                "RewardCard",
                combatResultCard,
                HeroLogUiTheme.SurfaceSubtle,
                new Vector2(0.06f, 0.25f),
                new Vector2(0.94f, 0.48f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                rewardCard,
                HeroLogUiTheme.SurfaceSubtle,
                HeroLogUiTheme.Border,
                addShadow: false);
            combatResultRewardText = CreateText(
                "Reward",
                rewardCard,
                "첫 처치 확정 보상이 가방에 반영됐어요.",
                HeroLogUiTheme.SubtitleSize,
                HeroLogUiTheme.Primary,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.05f),
                new Vector2(0.95f, 0.95f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            combatResultCtaButton = CreateButton(
                "PrimaryCta",
                combatResultCard,
                "다음 스테이지로",
                HeroLogUiTheme.Action,
                HeroLogUiTheme.Primary,
                new Vector2(0.06f, 0.055f),
                new Vector2(0.94f, 0.215f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedButton(
                combatResultCtaButton,
                HeroLogUiTheme.Action);
            combatResultCtaButton.onClick.AddListener(
                HandleCombatResultCallToAction);
            combatResultOverlayRoot.gameObject.SetActive(false);
        }

        private RectTransform BuildPartyHpGrid(
            string name,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            PartyHpCardView[] views)
        {
            RectTransform root = CreateImage(
                name,
                parent,
                new Color32(255, 255, 255, 0),
                anchorMin,
                anchorMax,
                Vector2.zero,
                Vector2.zero);
            for (int index = 0;
                 index < PartyHpGrid.FixedOrder.Length;
                 index++)
            {
                int column = index % 2;
                int row = index / 2;
                float left = column * 0.5f;
                float right = left + 0.5f;
                float bottom = row == 0 ? 0.5f : 0f;
                float top = row == 0 ? 1f : 0.5f;
                Vector2 offsetMin = new Vector2(
                    column == 0
                        ? 0f
                        : PartyHpGrid.ColumnGap * 0.5f,
                    row == 0
                        ? PartyHpGrid.RowGap * 0.5f
                        : 0f);
                Vector2 offsetMax = new Vector2(
                    column == 0
                        ? -PartyHpGrid.ColumnGap * 0.5f
                        : 0f,
                    row == 0
                        ? 0f
                        : -PartyHpGrid.RowGap * 0.5f);
                views[index] = CreatePartyHpCard(
                    PartyHpGrid.FixedOrder[index],
                    root,
                    new Vector2(left, bottom),
                    new Vector2(right, top),
                    offsetMin,
                    offsetMax);
            }

            return root;
        }

        private PartyHpCardView CreatePartyHpCard(
            AdventurerClass adventurerClass,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            RectTransform card = CreateImage(
                $"{adventurerClass}HpCard",
                parent,
                HeroLogUiTokens.Paper,
                anchorMin,
                anchorMax,
                offsetMin,
                offsetMax);
            StyleRoundedPanel(
                card,
                HeroLogUiTokens.Paper,
                HeroLogUiTokens.Line,
                addShadow: false);
            TMP_Text nameText = CreateText(
                "Name",
                card,
                GetPartyHpDisplayName(adventurerClass),
                HeroLogUiTheme.CaptionSize,
                HeroLogUiTokens.Ink,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0.43f),
                new Vector2(0.57f, 1f),
                new Vector2(8f, 0f),
                Vector2.zero,
                FontStyle.Bold);
            HeroLogTypography.Apply(
                nameText,
                HeroLogTypography.Caption);
            TMP_Text valueText = CreateText(
                "Value",
                card,
                "HP",
                HeroLogUiTheme.LabelSize,
                HeroLogUiTokens.Secondary,
                TextAnchor.MiddleRight,
                new Vector2(0.43f, 0.43f),
                Vector2.one,
                Vector2.zero,
                new Vector2(-8f, 0f),
                FontStyle.Bold);
            valueText.enableAutoSizing = true;
            valueText.fontSizeMin = 7f;
            valueText.fontSizeMax = HeroLogUiTheme.LabelSize;
            valueText.textWrappingMode = TextWrappingModes.NoWrap;
            HeroLogTypography.Apply(
                valueText,
                HeroLogTypography.Label,
                korean: false);
            RectTransform track = CreateImage(
                "Track",
                card,
                HeroLogUiTokens.Cream,
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(8f, 5f),
                new Vector2(-8f, 5f + PartyHpGrid.ProgressHeight));
            StyleRoundedPanel(
                track,
                HeroLogUiTokens.Cream,
                new Color32(0, 0, 0, 0),
                addShadow: false);
            RectTransform fillRoot = CreateImage(
                "Fill",
                track,
                HeroLogUiTokens.Success,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            Image fill = fillRoot.GetComponent<Image>();
            fill.sprite = SkillUiVisualFactory.RoundedRectangle;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 1f;
            return new PartyHpCardView(
                adventurerClass,
                card,
                card.GetComponent<Image>(),
                nameText,
                valueText,
                fill);
        }

        private void BindLegacyHealthFields()
        {
            for (int index = 0;
                 index < battlePartyHpCardViews.Length;
                 index++)
            {
                PartyHpCardView view =
                    battlePartyHpCardViews[index];
                switch (view.AdventurerClass)
                {
                    case AdventurerClass.Warrior:
                        warriorHealthFill = view.Fill;
                        warriorHealthText = view.ValueText;
                        break;
                    case AdventurerClass.Rogue:
                        rogueHealthFill = view.Fill;
                        rogueHealthText = view.ValueText;
                        break;
                    case AdventurerClass.Archer:
                        archerHealthFill = view.Fill;
                        archerHealthText = view.ValueText;
                        break;
                    case AdventurerClass.Mage:
                        mageHealthFill = view.Fill;
                        mageHealthText = view.ValueText;
                        break;
                }
            }
        }

        private string GetPartyHpDisplayName(
            AdventurerClass adventurerClass)
        {
            string row = adventurerClass == AdventurerClass.Warrior ||
                adventurerClass == AdventurerClass.Rogue
                    ? "전열"
                    : "후열";
            return $"{row} {GetClassDisplayName(adventurerClass)}";
        }

        private void TryPurchaseWarrior()
        {
            AdventurerSnapshot warrior =
                party.GetSnapshot(AdventurerClass.Warrior);
            AdventurerPurchaseResult result = party.TryPurchase(
                AdventurerClass.Warrior,
                gold);

            if (result.Status == AdventurerPurchaseStatus.InsufficientGold)
            {
                statusText.text =
                    F(
                        HeroLogTextKey.NeedMoreGold,
                        warrior.PurchaseCost - gold);
                return;
            }

            if (!result.Succeeded)
            {
                return;
            }

            gold = result.RemainingGold;
            SynchronizePartySurvival();
            warriorJoinReveal = 0f;
            warriorAvatar.gameObject.SetActive(true);
            statusText.text = T(HeroLogTextKey.WarriorJoined);
            SaveEquipmentFlowState();
            RefreshInterface();
        }

        private void ShowAcquisitionRuleSummary()
        {
            battleDropLogText.text =
                $"{T(HeroLogTextKey.EquipmentAcquisitionRoute)} · " +
                T(HeroLogTextKey.SmartDropRule);
        }

        private bool HandleAcquisitionResult(
            EquipmentAcquisitionResult result,
            bool isBossReward = false)
        {
            if (!result.HasItem)
            {
                return result.Status ==
                    EquipmentAcquisitionStatus.FirstClearAlreadyClaimed;
            }

            string itemName = GetEquipmentDisplayName(result.Item);
            battleDropIcon.sprite = GetEquipmentSprite(
                result.Item.RequiredClass,
                (int)result.Item.Slot);
            battleDropIcon.enabled = battleDropIcon.sprite != null;
            battleDropFrame.sprite = GetSpriteAt(
                equipmentRarityFrameSprites,
                (int)result.Item.Rarity);
            battleDropFrame.enabled = battleDropFrame.sprite != null;
            if (result.WasDismantled)
            {
                battleDropLogText.text = F(
                    HeroLogTextKey.EquipmentAutoDismantled,
                    itemName,
                    result.GainedForgeDust);
            }
            else if (isBossReward)
            {
                battleDropLogText.text = F(
                    HeroLogTextKey.BossFirstClearReward,
                    itemName);
            }
            else
            {
                battleDropLogText.text = F(
                    HeroLogTextKey.EquipmentAcquired,
                    itemName,
                    HeroLogLocalization.RarityName(
                        result.Item.Rarity));
            }

            SynchronizePartySurvival();
            if (result.Item.Rarity >= EquipmentRarity.Rare)
            {
                RecordMissionEvent(
                    "rare_equipment_obtained",
                    1,
                    $"rare-equipment:{result.Item.Id}",
                    eventWillBeSavedAtomically: true);
            }
            return true;
        }

        private string CurrentStageId()
        {
            return StageIdMappingPolicy.ToContentStageId(
                Mathf.Max(1, simulation.Stage));
        }

        private bool SaveEquipmentFlowState()
        {
            if (equipmentFlow == null ||
                saveCoordinator == null ||
                simulation == null)
            {
                return false;
            }

            equipmentFlow.LastSeenUnixSeconds =
                DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            SaveWriteResult result = saveCoordinator.SaveImmediate(
                CaptureProgressData(),
                DateTimeOffset.UtcNow);
            HandleSaveWriteResult(result);
            if (result.Succeeded &&
                PlayerPrefs.HasKey(LegacyEquipmentFlowSaveKey))
            {
                PlayerPrefs.DeleteKey(LegacyEquipmentFlowSaveKey);
                PlayerPrefs.Save();
            }

            if (result.Succeeded)
            {
                ClearMissionSaveSchedule();
            }

            return result.Succeeded;
        }

        private MissionEventResult RecordMissionEvent(
            string eventType,
            long amount,
            string eventId,
            bool eventWillBeSavedAtomically = false,
            bool useMaximum = false)
        {
            if (missions == null)
            {
                return default;
            }

            MissionEventResult result = missions.RecordEvent(
                eventType,
                amount,
                eventId,
                DateTimeOffset.UtcNow,
                missions.IsDailyUnlocked(highestClearedStage),
                useMaximum);
            if (!result.Applied && !result.DailyReset)
            {
                return result;
            }

            saveCoordinator?.MarkDirty();
            if (!hasUnsavedMissionProgress)
            {
                missionPartialSaveElapsed = 0f;
            }
            hasUnsavedMissionProgress = true;
            if (!eventWillBeSavedAtomically &&
                (result.DailyCompleted ||
                    result.AchievementReached ||
                    result.DailyReset))
            {
                SaveEquipmentFlowState();
            }

            return result;
        }

        private void ClearMissionSaveSchedule()
        {
            hasUnsavedMissionProgress = false;
            missionPartialSaveElapsed = 0f;
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
            {
                FlushLifecycleSave();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                FlushLifecycleSave();
                return;
            }

            if (missions != null)
            {
                DailyRefreshResult refresh = missions.RefreshDaily(
                    DateTimeOffset.UtcNow,
                    missions.IsDailyUnlocked(highestClearedStage));
                if (refresh.Reset)
                {
                    SetMissionStatus(
                        "새로운 일일 임무가 시작됐어요.");
                    SaveEquipmentFlowState();
                }
                else if (refresh.ClockRollbackDetected)
                {
                    SetMissionStatus(
                        "기기 시간이 이전 기록보다 느립니다. " +
                        "시간이 정상화될 때까지 초기화를 기다립니다.");
                }
            }

            if (goldMineRunPolicy != null &&
                goldMineState != null &&
                goldMineRunPolicy.RefreshDailyEntries(
                    goldMineState,
                    DateTimeOffset.UtcNow))
            {
                SaveEquipmentFlowState();
            }
        }

        private void OnApplicationQuit()
        {
            SaveEquipmentFlowState();
        }

        private void FlushLifecycleSave()
        {
            float now = Time.realtimeSinceStartup;
            if (now - lastLifecycleSaveRealtime < 0.5f)
            {
                return;
            }

            lastLifecycleSaveRealtime = now;
            SaveEquipmentFlowState();
        }

        private HeroLogProgressData CaptureProgressData()
        {
            EquipmentFlowSaveData flow = equipmentFlow.CaptureState();
            int safeStage = ParseStageNumber(
                flow.lastSafeStageId,
                fallback: 1);
            dungeonState ??= new DungeonSaveData();
            dungeonState.selectedSlot = (int)flow.selectedDungeonSlot;
            return new HeroLogProgressData
            {
                localPlayerId =
                    saveCoordinator.CurrentData.progress.localPlayerId,
                gold = Mathf.Max(0, gold),
                diamonds = Mathf.Max(0, diamonds),
                currentStage = Mathf.Max(1, simulation.Stage),
                highestClearedStage = Mathf.Max(
                    highestClearedStage,
                    simulation.Stage - 1),
                safeStage = Mathf.Clamp(
                    safeStage,
                    1,
                    Mathf.Max(1, simulation.Stage)),
                clearedStageIds = flow.firstClearStages ??
                    Array.Empty<string>(),
                bossRewardStageIds = flow.firstClearStages ??
                    Array.Empty<string>(),
                party = party.CapturePartyState(),
                equipmentFlow = flow,
                dungeon = dungeonState,
                pets = petCollection.Capture(),
                skills = skillLoadouts.Capture(),
                missions = missions.Capture(),
                selectedGrowthClass = selectedGrowthClass.ToString(),
                selectedEquipmentClass =
                    selectedEquipmentClass.ToString(),
                recentRewardTransactionIds =
                    flow.recentRewardTransactionIds ??
                    Array.Empty<string>(),
                lastLoginAtUtc =
                    saveCoordinator.CurrentData.progress.lastLoginAtUtc,
                lastOfflineSettlementAtUtc =
                    flow.lastOfflineSettlementUnixSeconds > 0
                        ? DateTimeOffset
                            .FromUnixTimeSeconds(
                                flow.lastOfflineSettlementUnixSeconds)
                            .UtcDateTime.ToString("O")
                        : saveCoordinator.CurrentData.progress
                            .lastOfflineSettlementAtUtc
            };
        }

        private void HandleSaveWriteResult(SaveWriteResult result)
        {
            if (result.Status == SaveWriteStatus.IoFailure ||
                result.Status == SaveWriteStatus.ValidationFailed)
            {
                if (saveToastText != null)
                {
                    saveToastText.text =
                        "저장에 실패했습니다. 잠시 후 다시 시도합니다.";
                    saveToastText.transform.parent.gameObject.SetActive(true);
                }
            }
        }

        private static AdventurerClass ParseClass(
            string value,
            AdventurerClass fallback)
        {
            return Enum.TryParse(
                value,
                ignoreCase: false,
                out AdventurerClass parsed)
                    ? parsed
                    : fallback;
        }

        private static int ParseStageNumber(
            string stageId,
            int fallback)
        {
            if (string.IsNullOrWhiteSpace(stageId))
            {
                return fallback;
            }

            return StageIdMappingPolicy.TryToGlobalStage(
                stageId,
                out int parsed)
                    ? Mathf.Max(1, parsed)
                    : fallback;
        }

        private void BuildEquipmentPanel(RectTransform safeArea)
        {
            equipmentPanel = CreateImage(
                "EquipmentPanel",
                safeArea,
                HeroLogUiTheme.Canvas,
                new Vector2(0.04f, 0.14f),
                new Vector2(0.96f, 0.87f),
                Vector2.zero,
                Vector2.zero);

            CreateText(
                "EquipmentEyebrow",
                equipmentPanel,
                T(HeroLogTextKey.EquipmentEyebrow),
                HeroLogUiTheme.BodySize,
                Coral,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.94f),
                new Vector2(0.45f, 1f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            equipmentTitleText = CreateText(
                "EquipmentTitle",
                equipmentPanel,
                F(
                    HeroLogTextKey.EquipmentTitle,
                    HeroLogLocalization.ClassName(
                        AdventurerClass.Archer)),
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.83f),
                new Vector2(0.7f, 0.94f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            equipmentPowerText = CreateText(
                "EquipmentPower",
                equipmentPanel,
                F(HeroLogTextKey.BagCapacity, 9, 60),
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleRight,
                new Vector2(0.68f, 0.84f),
                new Vector2(0.96f, 0.94f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            archerEquipmentButton = CreateButton(
                "ArcherEquipmentSelect",
                equipmentPanel,
                HeroLogLocalization.ClassName(AdventurerClass.Archer),
                Gold,
                Navy,
                new Vector2(0.04f, 0.74f),
                new Vector2(0.265f, 0.83f),
                Vector2.zero,
                Vector2.zero);
            warriorEquipmentButton = CreateButton(
                "WarriorEquipmentSelect",
                equipmentPanel,
                HeroLogLocalization.ClassName(AdventurerClass.Warrior) +
                    "\n" +
                    T(HeroLogTextKey.UnlockRequired),
                Mint,
                Navy,
                new Vector2(0.275f, 0.74f),
                new Vector2(0.495f, 0.83f),
                Vector2.zero,
                Vector2.zero);
            mageEquipmentButton = CreateButton(
                "MageEquipmentSelect",
                equipmentPanel,
                HeroLogLocalization.ClassName(AdventurerClass.Mage) +
                    "\n" +
                    T(HeroLogTextKey.UnlockRequired),
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.505f, 0.74f),
                new Vector2(0.725f, 0.83f),
                Vector2.zero,
                Vector2.zero);
            rogueEquipmentButton = CreateButton(
                "RogueEquipmentSelect",
                equipmentPanel,
                HeroLogLocalization.ClassName(AdventurerClass.Rogue) +
                    "\n" +
                    T(HeroLogTextKey.UnlockRequired),
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.735f, 0.74f),
                new Vector2(0.96f, 0.83f),
                Vector2.zero,
                Vector2.zero);

            archerEquipmentButton.onClick.AddListener(
                () => SelectEquipmentClass(AdventurerClass.Archer));
            warriorEquipmentButton.onClick.AddListener(
                () => SelectEquipmentClass(AdventurerClass.Warrior));
            mageEquipmentButton.onClick.AddListener(
                () => SelectEquipmentClass(AdventurerClass.Mage));
            rogueEquipmentButton.onClick.AddListener(
                () => SelectEquipmentClass(AdventurerClass.Rogue));

            RectTransform loadoutCard = CreateImage(
                "EquipmentLoadoutCard",
                equipmentPanel,
                HeroLogUiTheme.Surface,
                new Vector2(0.04f, 0.38f),
                new Vector2(0.96f, 0.735f),
                Vector2.zero,
                Vector2.zero);

            RectTransform portrait = CreateImage(
                "EquipmentPortrait",
                loadoutCard,
                Color.white,
                new Vector2(0.5f, 0.61f),
                new Vector2(0.5f, 0.61f),
                Vector2.zero,
                Vector2.zero);
            portrait.sizeDelta = Vector2.one * 120f;
            equipmentPortraitImage = portrait.GetComponent<Image>();
            equipmentPortraitImage.preserveAspect = true;

            equipmentClassText = CreateText(
                "EquipmentClass",
                loadoutCard,
                HeroLogLocalization.ClassNickname(
                    AdventurerClass.Archer),
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.30f, 0.87f),
                new Vector2(0.70f, 0.98f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            Vector2[] slotAnchors =
            {
                new Vector2(0.09f, 0.75f),
                new Vector2(0.91f, 0.75f),
                new Vector2(0.09f, 0.47f),
                new Vector2(0.91f, 0.47f),
                new Vector2(0.09f, 0.19f),
                new Vector2(0.91f, 0.19f),
                new Vector2(0.28f, 0.14f),
                new Vector2(0.50f, 0.14f),
                new Vector2(0.72f, 0.14f)
            };

            for (int index = 0;
                 index < AdventurerEquipment.Slots.Count;
                 index++)
            {
                RectTransform slotCard = CreateImage(
                    $"{AdventurerEquipment.Slots[index]}Slot",
                    loadoutCard,
                    HeroLogUiTheme.SurfaceSubtle,
                    slotAnchors[index],
                    slotAnchors[index],
                    Vector2.zero,
                    Vector2.zero);
                slotCard.sizeDelta = Vector2.one * 56f;
                StyleRoundedPanel(
                    slotCard,
                    HeroLogUiTheme.SurfaceSubtle,
                    HeroLogUiTokens.Line,
                    addShadow: false);
                equipmentSlotOutlines[index] =
                    slotCard.GetComponent<Outline>();

                RectTransform frame = CreateImage(
                    "RarityFrame",
                    slotCard,
                    Color.white,
                    Vector2.zero,
                    Vector2.one,
                    Vector2.zero,
                    Vector2.zero);
                equipmentSlotFrames[index] = frame.GetComponent<Image>();
                equipmentSlotFrames[index].preserveAspect = true;

                RectTransform icon = CreateImage(
                    "Icon",
                    slotCard,
                    Color.white,
                    new Vector2(0.5f, 0.5f),
                    new Vector2(0.5f, 0.5f),
                    Vector2.zero,
                    Vector2.zero);
                icon.sizeDelta = new Vector2(42f, 42f);
                equipmentSlotIcons[index] = icon.GetComponent<Image>();
                equipmentSlotIcons[index].sprite =
                    GetSpriteAt(equipmentSlotSprites, index);
                equipmentSlotIcons[index].preserveAspect = true;
                equipmentSlotTexts[index] = CreateText(
                    "Value",
                    slotCard,
                    $"{GetSlotDisplayName(AdventurerEquipment.Slots[index])}" +
                        "\n" +
                        T(HeroLogTextKey.Empty),
                    HeroLogUiTheme.MicroSize,
                    Navy,
                    TextAnchor.LowerCenter,
                    new Vector2(0f, 0f),
                    new Vector2(1f, 0.36f),
                    new Vector2(1f, 1f),
                    new Vector2(-1f, -1f),
                    FontStyle.Bold);
                equipmentSlotTexts[index].enableAutoSizing = true;
                equipmentSlotTexts[index].fontSizeMin =
                    HeroLogUiTheme.MicroSize;
                equipmentSlotTexts[index].fontSizeMax =
                    HeroLogUiTheme.MicroSize;
            }

            RectTransform detailCard = CreateImage(
                "EquipmentDetailCard",
                equipmentPanel,
                Color.white,
                new Vector2(0.04f, 0.23f),
                new Vector2(0.96f, 0.385f),
                Vector2.zero,
                Vector2.zero);
            equipmentDetailTitleText = CreateText(
                "EquipmentDetailTitle",
                detailCard,
                "커먼 · 새싹 활",
                HeroLogUiTheme.SubtitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.03f, 0.68f),
                new Vector2(0.63f, 0.98f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            equipmentDetailStatsText = CreateText(
                "EquipmentDetailStats",
                detailCard,
                "공격력 +2 · 전투력 +200",
                HeroLogUiTheme.CaptionSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.03f, 0.31f),
                new Vector2(0.63f, 0.68f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            equipmentStatusText = CreateText(
                "EquipmentStatus",
                detailCard,
                T(HeroLogTextKey.CompareBeforeEquip),
                HeroLogUiTheme.CaptionSize,
                Coral,
                TextAnchor.MiddleCenter,
                new Vector2(0.03f, 0.02f),
                new Vector2(0.47f, 0.3f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            equipmentStatusText.enableAutoSizing = true;
            equipmentStatusText.fontSizeMin = HeroLogUiTheme.MicroSize;
            equipmentStatusText.fontSizeMax = HeroLogUiTheme.CaptionSize;

            equipmentEquipButton = CreateButton(
                "EquipmentEquipAction",
                detailCard,
                T(HeroLogTextKey.Equip),
                Mint,
                Navy,
                new Vector2(0.64f, 0.51f),
                new Vector2(0.8f, 0.98f),
                Vector2.zero,
                Vector2.zero);
            equipmentEquipButton.onClick.AddListener(
                TryEquipSelectedEquipment);

            equipmentDismantleButton = CreateButton(
                "EquipmentDismantleAction",
                detailCard,
                T(HeroLogTextKey.Dismantle),
                new Color32(255, 199, 191, 255),
                Navy,
                new Vector2(0.81f, 0.51f),
                new Vector2(0.98f, 0.98f),
                Vector2.zero,
                Vector2.zero);
            equipmentDismantleButton.onClick.AddListener(
                TryDismantleSelectedEquipment);

            equipmentBulkDismantleButton = CreateButton(
                "EquipmentBulkDismantle",
                detailCard,
                T(HeroLogTextKey.BulkDismantle),
                new Color32(220, 222, 214, 255),
                Navy,
                new Vector2(0.64f, 0.02f),
                new Vector2(0.98f, 0.49f),
                Vector2.zero,
                Vector2.zero);
            equipmentBulkDismantleButton.onClick.AddListener(
                TryDismantleLowRarityEquipment);

            equipmentForgeOpenButton = CreateButton(
                "EquipmentForgeOpen",
                detailCard,
                T(HeroLogTextKey.ForgeOpen),
                Gold,
                Navy,
                new Vector2(0.48f, 0.02f),
                new Vector2(0.63f, 0.49f),
                Vector2.zero,
                Vector2.zero);
            equipmentForgeOpenButton.onClick.AddListener(
                ShowEquipmentForge);

            for (int index = 0;
                 index < equipmentInventoryButtons.Length;
                 index++)
            {
                int capturedIndex = index;
                float maximumY = 0.225f - index * 0.075f;
                equipmentInventoryButtons[index] = CreateButton(
                    $"EquipmentInventory{index + 1}",
                    equipmentPanel,
                    T(HeroLogTextKey.Empty),
                    HeroLogUiTheme.SurfaceSubtle,
                    Navy,
                    new Vector2(0.04f, maximumY - 0.07f),
                    new Vector2(0.96f, maximumY),
                    Vector2.zero,
                    Vector2.zero);
                equipmentInventoryTexts[index] =
                    equipmentInventoryButtons[index]
                        .GetComponentInChildren<TMP_Text>();
                equipmentInventoryTexts[index].fontSizeMin =
                    HeroLogUiTheme.MicroSize;
                equipmentInventoryTexts[index].fontSizeMax =
                    HeroLogUiTheme.CaptionSize;
                equipmentInventoryButtons[index].onClick.AddListener(
                    () => SelectEquipmentInventoryIndex(capturedIndex));
            }

            equipmentPanel.gameObject.SetActive(false);
        }

        private void BuildEquipmentForgeOverlay(RectTransform safeArea)
        {
            equipmentForgeOverlay = CreateImage(
                "EquipmentForgeOverlay",
                safeArea,
                new Color32(16, 29, 45, 205),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            equipmentForgeOverlay.GetComponent<Image>().raycastTarget = true;

            RectTransform card = CreateImage(
                "EquipmentForgeCard",
                equipmentForgeOverlay,
                new Color32(255, 252, 241, 255),
                new Vector2(0.05f, 0.17f),
                new Vector2(0.95f, 0.8f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                card,
                HeroLogUiTokens.Paper,
                HeroLogUiTokens.Ink,
                addShadow: true);

            equipmentForgeEyebrowText = CreateText(
                "ForgeEyebrow",
                card,
                "FORGE · " +
                    GetClassDisplayName(selectedEquipmentClass),
                HeroLogUiTheme.MicroSize,
                new Color32(169, 123, 40, 255),
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.91f),
                new Vector2(0.7f, 0.97f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            CreateText(
                "ForgeTitle",
                card,
                T(HeroLogTextKey.ForgeTitle),
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.82f),
                new Vector2(0.62f, 0.92f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            equipmentForgeCurrencyText = CreateText(
                "ForgeCurrency",
                card,
                string.Empty,
                HeroLogUiTheme.CaptionSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.76f),
                new Vector2(0.8f, 0.83f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            Button closeButton = CreateButton(
                "ForgeClose",
                card,
                "×",
                Color.white,
                Navy,
                new Vector2(0.86f, 0.86f),
                new Vector2(0.96f, 0.95f),
                Vector2.zero,
                Vector2.zero);
            StyleSecondaryButton(closeButton);
            closeButton.onClick.AddListener(HideEquipmentForge);

            RectTransform itemCard = CreateImage(
                "ForgeItemCard",
                card,
                Color.white,
                new Vector2(0.05f, 0.62f),
                new Vector2(0.95f, 0.75f),
                Vector2.zero,
                Vector2.zero);
            StylePaperCard(itemCard, important: true);
            RectTransform itemIconTile = CreateImage(
                "ForgeItemIconTile",
                itemCard,
                HeroLogUiTokens.Cream,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(12f, 0f),
                new Vector2(12f, 0f));
            itemIconTile.pivot = new Vector2(0f, 0.5f);
            itemIconTile.sizeDelta = Vector2.one * 56f;
            StyleRoundedPanel(
                itemIconTile,
                HeroLogUiTokens.Cream,
                HeroLogUiTokens.Line,
                addShadow: false);
            RectTransform itemIcon = CreateImage(
                "ForgeItemIcon",
                itemIconTile,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            itemIcon.sizeDelta = Vector2.one * 48f;
            equipmentForgeItemIcon = itemIcon.GetComponent<Image>();
            equipmentForgeItemIcon.preserveAspect = true;
            equipmentForgeItemText = CreateText(
                "ForgeItem",
                itemCard,
                string.Empty,
                HeroLogUiTheme.BodySize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.23f, 0.08f),
                new Vector2(0.96f, 0.92f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            equipmentForgeEnhanceTabButton = CreateButton(
                "ForgeEnhanceTab",
                card,
                T(HeroLogTextKey.ForgeEnhanceTab),
                Color.white,
                Navy,
                new Vector2(0.05f, 0.53f),
                new Vector2(0.5f, 0.61f),
                Vector2.zero,
                Vector2.zero);
            equipmentForgePromoteTabButton = CreateButton(
                "ForgePromoteTab",
                card,
                T(HeroLogTextKey.ForgePromoteTab),
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.5f, 0.53f),
                new Vector2(0.95f, 0.61f),
                Vector2.zero,
                Vector2.zero);
            equipmentForgeEnhanceTabButton.onClick.AddListener(
                () => SelectForgeTab(false));
            equipmentForgePromoteTabButton.onClick.AddListener(
                () => SelectForgeTab(true));
            StyleSegmentedTab(
                equipmentForgeEnhanceTabButton,
                selected: true);
            StyleSegmentedTab(
                equipmentForgePromoteTabButton,
                selected: false);

            RectTransform progressCard = CreateImage(
                "ForgeProgressCard",
                card,
                HeroLogUiTheme.SurfaceSubtle,
                new Vector2(0.05f, 0.28f),
                new Vector2(0.95f, 0.51f),
                Vector2.zero,
                Vector2.zero);
            equipmentForgeCurrentFrame = CreateImage(
                "ForgeCurrentFrame",
                progressCard,
                HeroLogUiTokens.Cream,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(12f, 7f),
                new Vector2(12f, 7f));
            equipmentForgeCurrentFrame.pivot =
                new Vector2(0f, 0.5f);
            equipmentForgeCurrentFrame.sizeDelta =
                Vector2.one * 64f;
            StyleRoundedPanel(
                equipmentForgeCurrentFrame,
                HeroLogUiTokens.Cream,
                HeroLogUiTokens.Line,
                addShadow: false);
            RectTransform currentIcon = CreateImage(
                "Icon",
                equipmentForgeCurrentFrame,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            currentIcon.sizeDelta = Vector2.one * 52f;
            equipmentForgeCurrentIcon =
                currentIcon.GetComponent<Image>();
            equipmentForgeCurrentIcon.preserveAspect = true;

            equipmentForgeNextFrame = CreateImage(
                "ForgeNextFrame",
                progressCard,
                HeroLogUiTokens.Cream,
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(-12f, 7f),
                new Vector2(-12f, 7f));
            equipmentForgeNextFrame.pivot =
                new Vector2(1f, 0.5f);
            equipmentForgeNextFrame.sizeDelta =
                Vector2.one * 64f;
            StyleRoundedPanel(
                equipmentForgeNextFrame,
                HeroLogUiTokens.Cream,
                HeroLogUiTokens.Line,
                addShadow: false);
            RectTransform nextIcon = CreateImage(
                "Icon",
                equipmentForgeNextFrame,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            nextIcon.sizeDelta = Vector2.one * 52f;
            equipmentForgeNextIcon =
                nextIcon.GetComponent<Image>();
            equipmentForgeNextIcon.preserveAspect = true;
            equipmentForgeProgressText = CreateText(
                "ForgeProgress",
                progressCard,
                string.Empty,
                HeroLogUiTheme.SubtitleSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.22f, 0.50f),
                new Vector2(0.78f, 0.96f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            equipmentForgeProgressText.enableAutoSizing = true;
            equipmentForgeProgressText.fontSizeMin = 9f;
            equipmentForgeProgressText.fontSizeMax =
                HeroLogUiTheme.SubtitleSize;
            equipmentForgeCostText = CreateText(
                "ForgeCost",
                progressCard,
                string.Empty,
                HeroLogUiTheme.CaptionSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.22f, 0.12f),
                new Vector2(0.78f, 0.52f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            equipmentForgeCostText.enableAutoSizing = true;
            equipmentForgeCostText.fontSizeMin = 7f;
            equipmentForgeCostText.fontSizeMax =
                HeroLogUiTheme.CaptionSize;
            RectTransform pityTrack = CreateImage(
                "ForgePityTrack",
                progressCard,
                HeroLogUiTokens.Line,
                new Vector2(0.05f, 0.05f),
                new Vector2(0.95f, 0.05f),
                Vector2.zero,
                Vector2.zero);
            pityTrack.sizeDelta = new Vector2(0f, 8f);
            RectTransform pityFill = CreateImage(
                "ForgePityFill",
                pityTrack,
                HeroLogUiTokens.Violet,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            pityFill.anchorMax = new Vector2(0f, 1f);
            equipmentForgePityFill =
                pityFill.GetComponent<Image>();
            pityTrack.gameObject.SetActive(false);

            equipmentForgeActionButton = CreateButton(
                "ForgeAction",
                card,
                T(HeroLogTextKey.ForgeEnhanceAction),
                Gold,
                Navy,
                new Vector2(0.05f, 0.13f),
                new Vector2(0.95f, 0.25f),
                Vector2.zero,
                Vector2.zero);
            equipmentForgeActionButton.onClick.AddListener(
                TryForgeSelectedEquipment);
            StylePrimaryButton(equipmentForgeActionButton);

            equipmentForgeStatusText = CreateText(
                "ForgeStatus",
                card,
                T(HeroLogTextKey.ForgeSafeFailure),
                HeroLogUiTheme.CaptionSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.03f),
                new Vector2(0.95f, 0.12f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            equipmentForgeStatusText.enableAutoSizing = true;
            equipmentForgeStatusText.fontSizeMin =
                HeroLogUiTheme.MicroSize;
            equipmentForgeStatusText.fontSizeMax =
                HeroLogUiTheme.CaptionSize;

            RectTransform effect = CreateImage(
                "ForgeEffect",
                card,
                Color.white,
                new Vector2(0.36f, 0.3f),
                new Vector2(0.64f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            equipmentForgeEffectImage = effect.GetComponent<Image>();
            equipmentForgeEffectImage.preserveAspect = true;
            equipmentForgeEffectImage.raycastTarget = false;
            equipmentForgeEffectImage.enabled = false;

            equipmentForgeOverlay.gameObject.SetActive(false);
        }

        private void ShowEquipmentView()
        {
            if (equipmentForgeOverlay != null)
            {
                HideEquipmentForge();
            }

            isGrowthView = false;
            isEquipmentView = true;
            isDungeonView = false;
            if (!party.IsUnlocked(selectedEquipmentClass))
            {
                selectedEquipmentClass = AdventurerClass.Archer;
                selectedEquipmentItemIndex = 0;
            }

            battlefieldRoot.gameObject.SetActive(false);
            battleSkillSection?.gameObject.SetActive(false);
            growthPanel.gameObject.SetActive(false);
            dungeonPanel.gameObject.SetActive(false);
            equipmentPanel.gameObject.SetActive(true);
            equipmentStatusText.text =
                T(HeroLogTextKey.CompareBeforeEquip);
            RefreshInterface();
        }

        private void SelectEquipmentClass(
            AdventurerClass adventurerClass)
        {
            if (!party.IsUnlocked(adventurerClass))
            {
                if (adventurerClass == AdventurerClass.Mage)
                {
                    ShowMageRecruitmentOverlay();
                }
                else if (adventurerClass == AdventurerClass.Rogue)
                {
                    ShowRogueRecruitmentOverlay();
                }
                return;
            }

            selectedEquipmentClass = adventurerClass;
            selectedEquipmentItemIndex = 0;
            equipmentStatusText.text =
                F(
                    HeroLogTextKey.EquipmentTitle,
                    GetClassDisplayName(adventurerClass));
            RefreshEquipmentInterface();
        }

        private void SelectEquipmentInventoryIndex(int itemIndex)
        {
            EquipmentItemSnapshot[] items =
                party.GetOwnedEquipment(selectedEquipmentClass);
            if (itemIndex < 0 || itemIndex >= items.Length)
            {
                return;
            }

            selectedEquipmentItemIndex = itemIndex;
            equipmentStatusText.text =
                $"{GetEquipmentDisplayName(items[itemIndex])} · " +
                T(HeroLogTextKey.Selected);
            RefreshEquipmentInterface();
        }

        private void ShowEquipmentForge()
        {
            EquipmentItemSnapshot[] items =
                party.GetOwnedEquipment(selectedEquipmentClass);
            if (items.Length == 0 ||
                selectedEquipmentItemIndex >= items.Length)
            {
                equipmentStatusText.text =
                    T(HeroLogTextKey.NoEquipment);
                return;
            }

            isForgePromotionTab = false;
            equipmentForgeStatusText.text =
                T(HeroLogTextKey.ForgeSafeFailure);
            equipmentForgeEffectImage.enabled = false;
            equipmentForgeOverlay.gameObject.SetActive(true);
            equipmentForgeOverlay.SetAsLastSibling();
            RefreshEquipmentForge();
        }

        private void HideEquipmentForge()
        {
            equipmentForgeOverlay.gameObject.SetActive(false);
            equipmentForgeEffectImage.enabled = false;
        }

        private void SelectForgeTab(bool promotion)
        {
            isForgePromotionTab = promotion;
            equipmentForgeStatusText.text = promotion
                ? T(HeroLogTextKey.ForgeSafeFailure)
                : "강화 성공률은 항상 100%입니다.";
            equipmentForgeEffectImage.enabled = false;
            RefreshEquipmentForge();
        }

        private void TryForgeSelectedEquipment()
        {
            EquipmentItemSnapshot[] items =
                party.GetOwnedEquipment(selectedEquipmentClass);
            if (items.Length == 0 ||
                selectedEquipmentItemIndex >= items.Length)
            {
                HideEquipmentForge();
                return;
            }

            EquipmentItemSnapshot selectedItem =
                items[selectedEquipmentItemIndex];
            EquipmentForgeResult result = isForgePromotionTab
                ? party.TryPromoteEquipment(
                    selectedEquipmentClass,
                    selectedItem.Id,
                    gold,
                    UnityEngine.Random.value)
                : party.TryEnhanceEquipment(
                    selectedEquipmentClass,
                    selectedItem.Id,
                    gold);

            if (result.Enhanced)
            {
                gold = result.RemainingGold;
                RecordMissionEvent(
                    "equipment_enhanced",
                    1,
                    $"forge-enhance:{Guid.NewGuid():N}",
                    eventWillBeSavedAtomically: true);
                equipmentForgeStatusText.text =
                    T(HeroLogTextKey.ForgeEnhanceSuccess);
                ShowForgeEffect(2);
                SynchronizePartySurvival();
                SaveEquipmentFlowState();
            }
            else if (result.PromotionAttempted)
            {
                gold = result.RemainingGold;
                equipmentForgeStatusText.text =
                    result.PromotionSucceeded
                        ? T(HeroLogTextKey.ForgePromotionSuccess)
                        : T(HeroLogTextKey.ForgePromotionFailure);
                ShowForgeEffect(
                    result.PromotionSucceeded ? 4 : 5);
                SynchronizePartySurvival();
                SaveEquipmentFlowState();
            }
            else
            {
                equipmentForgeStatusText.text =
                    ForgeFailureMessage(result.Status);
            }

            RefreshInterface();
            RefreshEquipmentForge();
        }

        private void ShowForgeEffect(int index)
        {
            equipmentForgeEffectImage.sprite = GetSpriteAt(
                equipmentForgeEffectSprites,
                index);
            equipmentForgeEffectImage.enabled =
                equipmentForgeEffectImage.sprite != null;
        }

        private string ForgeFailureMessage(
            EquipmentForgeStatus status)
        {
            return status switch
            {
                EquipmentForgeStatus.InsufficientGold =>
                    T(HeroLogTextKey.ForgeGoldShortage),
                EquipmentForgeStatus.InsufficientForgeDust =>
                    T(HeroLogTextKey.ForgeDustShortage),
                EquipmentForgeStatus.EnhancementCapReached =>
                    T(HeroLogTextKey.ForgeMaximumEnhancement),
                EquipmentForgeStatus.EnhancementCapRequired =>
                    T(HeroLogTextKey.ForgePromotionLocked),
                EquipmentForgeStatus.MythicMaximumReached =>
                    T(HeroLogTextKey.ForgeMaximumEnhancement),
                EquipmentForgeStatus.LockedAdventurer =>
                    T(HeroLogTextKey.UnlockRequired),
                _ => T(HeroLogTextKey.NoEquipment)
            };
        }

        private void RefreshEquipmentForge()
        {
            if (equipmentForgeOverlay == null ||
                !equipmentForgeOverlay.gameObject.activeSelf)
            {
                return;
            }

            EquipmentItemSnapshot[] items =
                party.GetOwnedEquipment(selectedEquipmentClass);
            if (items.Length == 0)
            {
                HideEquipmentForge();
                return;
            }

            if (selectedEquipmentItemIndex >= items.Length)
            {
                selectedEquipmentItemIndex = 0;
            }

            EquipmentItemSnapshot item =
                items[selectedEquipmentItemIndex];
            ForgeEquipmentIdentity identity =
                HeroLogDungeonMissionVisualSync.GetForgeIdentity(item);
            equipmentForgeEyebrowText.text =
                "FORGE · " +
                GetClassDisplayName(identity.RequiredClass);
            equipmentForgeCurrencyText.text =
                $"● {gold:N0}    ·    " +
                F(HeroLogTextKey.ForgeDust, party.ForgeDust);
            equipmentForgeItemText.text =
                $"{HeroLogLocalization.RarityName(item.Rarity)} · " +
                $"{GetSlotDisplayName(item.Slot)}\n" +
                $"{GetEquipmentDisplayName(item)}  +" +
                $"{item.EnhancementLevel}  ·  " +
                F(HeroLogTextKey.CombatPower, item.CombatPower);
            equipmentForgeItemIcon.sprite =
                GetEquipmentSprite(
                    identity.RequiredClass,
                    (int)item.Slot);
            equipmentForgeItemIcon.color =
                equipmentForgeItemIcon.sprite == null
                    ? HeroLogUiTokens.Secondary
                    : Color.white;
            equipmentForgeCurrentIcon.sprite =
                equipmentForgeItemIcon.sprite;
            equipmentForgeNextIcon.sprite =
                equipmentForgeItemIcon.sprite;
            equipmentForgeCurrentIcon.color =
                equipmentForgeItemIcon.color;
            equipmentForgeNextIcon.color =
                equipmentForgeItemIcon.color;
            equipmentForgeCurrentFrame.GetComponent<Image>().color =
                GetRarityBackground(item.Rarity);
            EquipmentRarity previewNextRarity =
                isForgePromotionTab &&
                item.Rarity != EquipmentRarity.Mythic
                    ? (EquipmentRarity)((int)item.Rarity + 1)
                    : item.Rarity;
            equipmentForgeNextFrame.GetComponent<Image>().color =
                GetRarityBackground(previewNextRarity);

            StyleSegmentedTab(
                equipmentForgeEnhanceTabButton,
                selected: !isForgePromotionTab);
            StyleSegmentedTab(
                equipmentForgePromoteTabButton,
                selected: isForgePromotionTab);

            bool isMythic =
                item.Rarity == EquipmentRarity.Mythic;
            bool atCap =
                item.EnhancementLevel >= item.EnhancementCap;
            bool enoughGold;
            bool enoughDust;
            if (!isForgePromotionTab)
            {
                equipmentForgePityFill.transform.parent.gameObject
                    .SetActive(false);
                equipmentForgeProgressText.text =
                    atCap
                        ? $"강화 레벨 {item.EnhancementLevel} / " +
                            $"{item.EnhancementCap}"
                        : $"현재 +{item.EnhancementLevel}" +
                            $"     →     다음 +" +
                            $"{item.EnhancementLevel + 1}";
                equipmentForgeCostText.text =
                    $"강화 레벨 {item.EnhancementLevel} / " +
                    $"{item.EnhancementCap}  ·  성공 확률 100%\n" +
                    $"골드 {item.NextEnhancementGoldCost:N0}  ·  " +
                    $"강화 가루 {item.NextEnhancementDustCost}  ·  " +
                    "능력치 +4%";
                enoughGold =
                    gold >= item.NextEnhancementGoldCost;
                enoughDust =
                    party.ForgeDust >= item.NextEnhancementDustCost;
                SetButtonLabel(
                    equipmentForgeActionButton,
                    atCap
                        ? T(HeroLogTextKey.ForgeMaximumEnhancement)
                        : T(HeroLogTextKey.ForgeEnhanceAction));
                SetEquipmentActionState(
                    equipmentForgeActionButton,
                    !atCap && enoughGold && enoughDust,
                    Gold);
                if (atCap)
                {
                    equipmentForgeStatusText.text =
                        HeroLogContentVisualSync.ForgeMaximumMessage;
                }
                else if (!enoughGold || !enoughDust)
                {
                    equipmentForgeStatusText.text =
                        HeroLogContentVisualSync.GetForgeShortageMessage(
                            enoughGold,
                            enoughDust);
                }
                else
                {
                    equipmentForgeStatusText.text =
                        "강화 성공률은 항상 100%입니다.";
                }
            }
            else
            {
                equipmentForgePityFill.transform.parent.gameObject
                    .SetActive(true);
                string nextRarity = isMythic
                    ? HeroLogLocalization.RarityName(item.Rarity)
                    : HeroLogLocalization.RarityName(
                        (EquipmentRarity)((int)item.Rarity + 1));
                bool guaranteed =
                    item.EffectivePromotionChance >= 1f;
                equipmentForgeProgressText.text =
                    $"{HeroLogLocalization.RarityName(item.Rarity)} " +
                    $"+{item.EnhancementLevel}   →   " +
                    $"{nextRarity} +" +
                    $"{item.EnhancementLevel}";
                equipmentForgeCostText.text =
                    $"성공 확률 {item.EffectivePromotionChance:P0}  ·  " +
                    $"누적 실패 {item.PromotionFailureCount}회\n" +
                    $"골드 {item.PromotionGoldCost:N0}  ·  " +
                    $"강화 가루 {item.PromotionDustCost}\n" +
                    $"실패할 때마다 성공 확률이 " +
                    $"{item.FailurePity * 100f:0}%p 올라갑니다.";
                float pityFill =
                    HeroLogContentVisualSync.GetPromotionPityFill(
                        item.PromotionFailureCount,
                        item.PromotionChance,
                        item.FailurePity);
                equipmentForgePityFill.rectTransform.anchorMax =
                    new Vector2(pityFill, 1f);
                enoughGold =
                    gold >= item.PromotionGoldCost;
                enoughDust =
                    party.ForgeDust >= item.PromotionDustCost;
                bool canPromote =
                    !isMythic && atCap &&
                    enoughGold && enoughDust;
                SetButtonLabel(
                    equipmentForgeActionButton,
                    isMythic
                        ? T(HeroLogTextKey.ForgeMaximumEnhancement)
                        : T(HeroLogTextKey.ForgePromoteAction));
                SetEquipmentActionState(
                    equipmentForgeActionButton,
                    canPromote,
                    Gold);
                if (isMythic)
                {
                    equipmentForgeStatusText.text =
                        HeroLogContentVisualSync.ForgeMaximumMessage;
                }
                else if (!atCap)
                {
                    equipmentForgeStatusText.text =
                        HeroLogContentVisualSync
                            .ForgePromotionLockedMessage;
                }
                else if (!enoughGold || !enoughDust)
                {
                    equipmentForgeStatusText.text =
                        HeroLogContentVisualSync.GetForgeShortageMessage(
                            enoughGold,
                            enoughDust);
                }
                else
                {
                    equipmentForgeStatusText.text =
                        guaranteed
                            ? T(HeroLogTextKey.ForgePityGuaranteed)
                            : HeroLogContentVisualSync
                                .ForgePromotionLevelPreserved + "\n" +
                              HeroLogContentVisualSync
                                .ForgeFailureIsSafe;
                }
            }
        }

        private static void SetButtonLabel(
            Button button,
            string label)
        {
            TMP_Text text = button.GetComponentInChildren<TMP_Text>();
            if (text != null)
            {
                text.text = label;
            }
        }

        private void TryEquipSelectedEquipment()
        {
            EquipmentItemSnapshot[] items =
                party.GetOwnedEquipment(selectedEquipmentClass);
            if (items.Length == 0 ||
                selectedEquipmentItemIndex >= items.Length)
            {
                return;
            }

            EquipmentItemSnapshot item =
                items[selectedEquipmentItemIndex];
            EquipmentEquipResult result = party.TryEquip(
                selectedEquipmentClass,
                item.Id);

            if (result.Status == EquipmentEquipStatus.AlreadyEquipped)
            {
                equipmentStatusText.text = T(HeroLogTextKey.Equipped);
                RefreshEquipmentInterface();
                return;
            }

            if (!result.Succeeded)
            {
                equipmentStatusText.text = result.Status ==
                    EquipmentEquipStatus.LockedAdventurer
                    ? T(HeroLogTextKey.UnlockRequired)
                    : T(HeroLogTextKey.CannotEquip);
                return;
            }

            SynchronizePartySurvival();
            equipmentStatusText.text =
                string.IsNullOrEmpty(result.ReplacedItemId)
                    ? $"{GetEquipmentDisplayName(item)} · " +
                        T(HeroLogTextKey.Equipped)
                    : $"{GetEquipmentDisplayName(item)} 장비로 교체했습니다.";
            SaveEquipmentFlowState();
            RefreshInterface();
        }

        private void TryDismantleSelectedEquipment()
        {
            EquipmentItemSnapshot[] items =
                party.GetOwnedEquipment(selectedEquipmentClass);
            if (items.Length == 0 ||
                selectedEquipmentItemIndex >= items.Length)
            {
                equipmentStatusText.text =
                    T(HeroLogTextKey.NoEquipment);
                return;
            }

            EquipmentItemSnapshot item =
                items[selectedEquipmentItemIndex];
            EquipmentDismantleResult result =
                party.TryDismantleEquipment(
                    selectedEquipmentClass,
                    item.Id);
            if (result.Status ==
                EquipmentDismantleStatus.EquippedItemProtected)
            {
                equipmentStatusText.text =
                    T(HeroLogTextKey.EquippedProtected);
                return;
            }

            if (result.Status ==
                EquipmentDismantleStatus.TutorialItemProtected)
            {
                equipmentStatusText.text =
                    "튜토리얼 장비는 상위 장비 획득 전까지 보호됩니다.";
                return;
            }

            if (!result.Succeeded)
            {
                equipmentStatusText.text =
                    T(HeroLogTextKey.CannotDismantle);
                return;
            }

            equipmentStatusText.text =
                $"강화 가루 +{result.GainedForgeDust} · 분해 완료";
            SaveEquipmentFlowState();
            RefreshInterface();
        }

        private void TryDismantleLowRarityEquipment()
        {
            EquipmentDismantleResult result =
                party.TryDismantleLowRarityEquipment(
                    selectedEquipmentClass);
            if (result.Status ==
                EquipmentDismantleStatus.NoEligibleItems)
            {
                equipmentStatusText.text =
                    T(HeroLogTextKey.NoLowRarity);
                RefreshEquipmentInterface();
                return;
            }

            if (!result.Succeeded)
            {
                equipmentStatusText.text =
                    T(HeroLogTextKey.CannotDismantle);
                return;
            }

            selectedEquipmentItemIndex = 0;
            equipmentStatusText.text =
                $"{result.DismantledCount}개 분해 · " +
                $"강화 가루 +{result.GainedForgeDust}";
            SaveEquipmentFlowState();
            RefreshInterface();
        }

        private void RefreshEquipmentInterface()
        {
            if (equipmentPanel == null)
            {
                return;
            }

            RefreshEquipmentClassButton(
                archerEquipmentButton,
                AdventurerClass.Archer);
            RefreshEquipmentClassButton(
                warriorEquipmentButton,
                AdventurerClass.Warrior);
            RefreshEquipmentClassButton(
                mageEquipmentButton,
                AdventurerClass.Mage);
            RefreshEquipmentClassButton(
                rogueEquipmentButton,
                AdventurerClass.Rogue);

            AdventurerSnapshot selected =
                party.GetSnapshot(selectedEquipmentClass);
            EquipmentItemSnapshot[] items =
                party.GetOwnedEquipment(selectedEquipmentClass);
            equipmentPortraitImage.sprite =
                selectedEquipmentClass switch
                {
                    AdventurerClass.Warrior => warriorSprite,
                    AdventurerClass.Archer => heroSprite,
                    AdventurerClass.Mage => mageArtCatalog.Portrait,
                    AdventurerClass.Rogue => rogueArtCatalog.Portrait,
                    _ => null
                };
            equipmentPortraitImage.color =
                equipmentPortraitImage.sprite == null
                    ? Mint
                    : Color.white;
            equipmentClassText.text =
                $"{GetClassNickname(selectedEquipmentClass)}" +
                $" · {selected.EquippedItemCount}/9\n" +
                F(HeroLogTextKey.CombatPower, selected.CombatPower);
            equipmentTitleText.text = F(
                HeroLogTextKey.EquipmentTitle,
                GetClassDisplayName(selectedEquipmentClass));
            equipmentPowerText.text =
                F(HeroLogTextKey.BagCapacity, items.Length, 60);

            for (int index = 0;
                 index < AdventurerEquipment.Slots.Count;
                 index++)
            {
                EquipmentSlot slot = AdventurerEquipment.Slots[index];
                EquipmentItemSnapshot? equipped =
                    party.GetEquippedItem(selectedEquipmentClass, slot);
                equipmentSlotIcons[index].sprite =
                    GetEquipmentSprite(selectedEquipmentClass, index);
                equipmentSlotTexts[index].text = equipped.HasValue
                    ? GetSlotDisplayName(slot)
                    : $"{GetSlotDisplayName(slot)}\n" +
                        T(HeroLogTextKey.Empty);
                equipmentSlotTexts[index].color = equipped.HasValue
                    ? HeroLogUiTheme.Primary
                    : HeroLogUiTheme.Secondary;
                equipmentSlotIcons[index].enabled =
                    equipmentSlotIcons[index].sprite != null;
                equipmentSlotIcons[index].color = equipped.HasValue
                    ? Color.white
                    : new Color(1f, 1f, 1f, 0.38f);
                equipmentSlotFrames[index].sprite = equipped.HasValue
                    ? GetSpriteAt(
                        equipmentRarityFrameSprites,
                        (int)equipped.Value.Rarity)
                    : null;
                equipmentSlotFrames[index].enabled =
                    equipmentSlotFrames[index].sprite != null;
                if (equipmentSlotOutlines[index] != null)
                {
                    equipmentSlotOutlines[index].effectColor =
                        equipped.HasValue
                            ? HeroLogUiTokens.Success
                            : HeroLogUiTokens.Line;
                    equipmentSlotOutlines[index].effectDistance =
                        equipped.HasValue
                            ? new Vector2(2f, -2f)
                            : new Vector2(1f, -1f);
                }
            }

            if (selectedEquipmentItemIndex >= items.Length)
            {
                selectedEquipmentItemIndex = 0;
            }

            for (int index = 0;
                 index < equipmentInventoryButtons.Length;
                 index++)
            {
                bool hasItem = index < items.Length;
                equipmentInventoryButtons[index].gameObject.SetActive(hasItem);
                if (!hasItem)
                {
                    continue;
                }

                EquipmentItemSnapshot item = items[index];
                equipmentInventoryButtons[index].targetGraphic.color =
                    item.IsEquipped
                        ? Gold
                        : index == selectedEquipmentItemIndex
                            ? new Color32(255, 218, 198, 255)
                            : GetRarityBackground(item.Rarity);
                equipmentInventoryTexts[index].text =
                    $"{GetShortItemName(GetEquipmentDisplayName(item))}\n" +
                    (item.IsEquipped
                        ? T(HeroLogTextKey.Equipped)
                        : index == selectedEquipmentItemIndex
                            ? T(HeroLogTextKey.Selected)
                            : HeroLogLocalization.RarityName(item.Rarity));
            }

            if (items.Length == 0)
            {
                equipmentDetailTitleText.text =
                    T(HeroLogTextKey.NoEquipment);
                equipmentDetailTitleText.color = Navy;
                equipmentDetailStatsText.text =
                    T(HeroLogTextKey.CompareBeforeEquip);
                SetEquipmentActionState(
                    equipmentEquipButton,
                    false,
                    Mint);
                SetEquipmentActionState(
                    equipmentDismantleButton,
                    false,
                    new Color32(255, 199, 191, 255));
                SetEquipmentActionState(
                    equipmentBulkDismantleButton,
                    false,
                    new Color32(220, 222, 214, 255));
                SetEquipmentActionState(
                    equipmentForgeOpenButton,
                    false,
                    Gold);
                return;
            }

            EquipmentItemSnapshot selectedItem =
                items[selectedEquipmentItemIndex];
            EquipmentItemSnapshot? current = party.GetEquippedItem(
                selectedEquipmentClass,
                selectedItem.Slot);
            int currentPower = current.HasValue
                ? current.Value.CombatPower
                : 0;
            int powerDifference =
                selectedItem.CombatPower - currentPower;
            equipmentDetailTitleText.text =
                $"{HeroLogLocalization.RarityName(selectedItem.Rarity)}" +
                $"  ·  {GetEquipmentDisplayName(selectedItem)}";
            equipmentDetailTitleText.color =
                GetRarityColor(selectedItem.Rarity);
            equipmentDetailStatsText.text =
                $"{FormatEquipmentStats(selectedItem)}" +
                $"  ·  장착 대비 {powerDifference:+#;-#;0}\n" +
                $"획득 스테이지 {selectedItem.DropStage} " +
                $"{selectedItem.DropChance:P1}  ·  " +
                $"분해 {selectedItem.DismantleReward}";

            SetEquipmentActionState(
                equipmentEquipButton,
                !selectedItem.IsEquipped,
                Mint);
            SetEquipmentActionState(
                equipmentDismantleButton,
                !selectedItem.IsEquipped &&
                !selectedItem.IsDismantleProtected,
                new Color32(255, 199, 191, 255));
            SetEquipmentActionState(
                equipmentForgeOpenButton,
                true,
                Gold);

            bool hasLowRarityItem = false;
            for (int index = 0; index < items.Length; index++)
            {
                EquipmentItemSnapshot item = items[index];
                bool isLowRarity =
                    item.Rarity == EquipmentRarity.Common ||
                    item.Rarity == EquipmentRarity.Uncommon;
                if (isLowRarity && !item.IsEquipped)
                {
                    hasLowRarityItem = true;
                    break;
                }
            }

            SetEquipmentActionState(
                equipmentBulkDismantleButton,
                hasLowRarityItem,
                new Color32(220, 222, 214, 255));
        }

        private static void SetEquipmentActionState(
            Button button,
            bool isInteractable,
            Color activeColor)
        {
            button.interactable = isInteractable;
            button.targetGraphic.color = isInteractable
                ? activeColor
                : HeroLogUiTheme.Disabled;
        }

        private void RefreshEquipmentClassButton(
            Button button,
            AdventurerClass adventurerClass)
        {
            AdventurerSnapshot snapshot =
                party.GetSnapshot(adventurerClass);
            bool isSelected =
                adventurerClass == selectedEquipmentClass;
            button.interactable =
                snapshot.IsUnlocked ||
                adventurerClass == AdventurerClass.Mage ||
                adventurerClass == AdventurerClass.Rogue;
            button.targetGraphic.color = !snapshot.IsUnlocked
                ? HeroLogUiTheme.SurfaceSubtle
                : isSelected
                    ? Gold
                    : HeroLogUiTheme.Surface;
            button.GetComponentInChildren<TMP_Text>().text =
                snapshot.IsUnlocked
                    ? $"{GetClassDisplayName(adventurerClass)}" +
                        $"\n{snapshot.EquippedItemCount}/9"
                    : $"{GetClassDisplayName(adventurerClass)}" +
                        "\n" +
                        T(HeroLogTextKey.UnlockRequired);
        }

        private void BuildDungeonPanel(RectTransform safeArea)
        {
            dungeonPanel = CreateImage(
                "EquipmentDungeonPanel",
                safeArea,
                HeroLogUiTokens.Paper,
                new Vector2(0.04f, 0.08f),
                new Vector2(0.96f, 0.86f),
                Vector2.zero,
                Vector2.zero);
            StylePaperCard(dungeonPanel, important: true);

            CreateText(
                "DungeonEyebrow",
                dungeonPanel,
                HeroLogDungeonMissionVisualSync.DungeonEyebrow,
                HeroLogUiTheme.BodySize,
                Coral,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.92f),
                new Vector2(0.45f, 1f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            Button resetEntryButton = CreateButton(
                "GameDataResetEntry",
                dungeonPanel,
                "설정 · 데이터 초기화",
                HeroLogUiTheme.SurfaceSubtle,
                HeroLogUiTheme.Secondary,
                new Vector2(0.58f, 0.915f),
                new Vector2(0.95f, 0.995f),
                Vector2.zero,
                Vector2.zero);
            resetEntryButton.onClick.AddListener(RequestGameDataReset);
            dungeonTitleText = CreateText(
                "DungeonTitle",
                dungeonPanel,
                HeroLogDungeonMissionVisualSync.EquipmentDungeonTitle,
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.84f),
                new Vector2(0.95f, 0.94f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            dungeonSelectionText = CreateText(
                "DungeonSelection",
                dungeonPanel,
                "유적 단계 1",
                HeroLogUiTheme.BodySize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.80f),
                new Vector2(0.95f, 0.85f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            equipmentDungeonModeButton = CreateButton(
                "EquipmentDungeonMode",
                dungeonPanel,
                "장비 유적",
                Gold,
                Navy,
                new Vector2(0.05f, 0.735f),
                new Vector2(0.48f, 0.80f),
                Vector2.zero,
                Vector2.zero);
            equipmentDungeonModeButton.onClick.AddListener(
                () => SelectDungeonMode(false));
            StyleSegmentedTab(
                equipmentDungeonModeButton,
                selected: true);
            goldMineModeButton = CreateButton(
                "GoldMineMode",
                dungeonPanel,
                "골드 광산",
                HeroLogUiTheme.Surface,
                Navy,
                new Vector2(0.52f, 0.735f),
                new Vector2(0.95f, 0.80f),
                Vector2.zero,
                Vector2.zero);
            goldMineModeButton.onClick.AddListener(
                () => SelectDungeonMode(true));
            StyleSegmentedTab(
                goldMineModeButton,
                selected: false);
            RectTransform ticketBanner = CreateImage(
                "DungeonTicketBanner",
                dungeonPanel,
                HeroLogUiTokens.Paper,
                new Vector2(0.05f, 0.635f),
                new Vector2(0.95f, 0.73f),
                Vector2.zero,
                Vector2.zero);
            StylePaperCard(ticketBanner, important: false);
            dungeonTicketText = CreateText(
                "DungeonTicket",
                ticketBanner,
                F(HeroLogTextKey.DungeonTicketRemaining, 3),
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.19f, 0.44f),
                new Vector2(0.67f, 0.92f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            CreateText(
                "DungeonTicketReset",
                ticketBanner,
                HeroLogDungeonMissionVisualSync.DungeonResetCopy,
                HeroLogUiTheme.MicroSize,
                HeroLogUiTokens.Secondary,
                TextAnchor.MiddleLeft,
                new Vector2(0.19f, 0.08f),
                new Vector2(0.76f, 0.48f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            RectTransform ticketIcon = CreateImage(
                "DungeonTicketIcon",
                ticketBanner,
                Color.white,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            ticketIcon.pivot = new Vector2(0f, 0.5f);
            ticketIcon.anchoredPosition = new Vector2(8f, 0f);
            ticketIcon.sizeDelta = Vector2.one * 50f;
            dungeonTicketIcon = ticketIcon.GetComponent<Image>();
            dungeonTicketIcon.sprite = dungeonArtCatalog.TicketIcon;
            dungeonTicketIcon.preserveAspect = true;
            dungeonTicketIcon.raycastTarget = false;
            dungeonTierText = CreateText(
                "DungeonTier",
                ticketBanner,
                F(HeroLogTextKey.DungeonTier, 1),
                HeroLogUiTheme.LabelSize,
                Coral,
                TextAnchor.MiddleRight,
                new Vector2(0.70f, 0.18f),
                new Vector2(0.96f, 0.82f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            for (int index = 0;
                 index < dungeonSlotButtons.Length;
                 index++)
            {
                int capturedIndex = index;
                int row = index / 3;
                int column = index % 3;
                EquipmentSlot slot =
                    AdventurerEquipment.Slots[index];
                dungeonSlotButtons[index] = CreateButton(
                    $"DungeonSlot{slot}",
                    dungeonPanel,
                    GetSlotDisplayName(slot),
                    HeroLogUiTheme.Surface,
                    Navy,
                    new Vector2(0.5f, 0.5f),
                    new Vector2(0.5f, 0.5f),
                    Vector2.zero,
                    Vector2.zero);
                RectTransform slotRect = dungeonSlotButtons[index]
                    .GetComponent<RectTransform>();
                slotRect.sizeDelta = Vector2.one * 72f;
                slotRect.anchoredPosition = new Vector2(
                    (column - 1) * 80f,
                    62f - row * 80f);
                StyleRoundedButton(
                    dungeonSlotButtons[index],
                    HeroLogUiTheme.Surface);
                TMP_Text slotLabel = dungeonSlotButtons[index]
                    .GetComponentInChildren<TMP_Text>();
                slotLabel.alignment = TextAlignmentOptions.Bottom;
                slotLabel.margin = new Vector4(3f, 3f, 3f, 5f);
                RectTransform icon = CreateImage(
                    "SlotIcon",
                    dungeonSlotButtons[index].transform,
                    Color.white,
                    new Vector2(0.5f, 0.62f),
                    new Vector2(0.5f, 0.62f),
                    Vector2.zero,
                    Vector2.zero);
                icon.sizeDelta = Vector2.one * 40f;
                dungeonSlotIcons[index] = icon.GetComponent<Image>();
                dungeonSlotIcons[index].sprite =
                    GetSpriteAt(equipmentSlotSprites, index);
                dungeonSlotIcons[index].preserveAspect = true;
                dungeonSlotIcons[index].raycastTarget = false;
                dungeonSlotButtons[index].onClick.AddListener(
                    () => SelectDungeonSlot(capturedIndex));
            }

            goldMinePreviewCard = CreateImage(
                "GoldMinePreviewCard",
                dungeonPanel,
                new Color32(46, 50, 44, 245),
                new Vector2(0.05f, 0.315f),
                new Vector2(0.95f, 0.64f),
                Vector2.zero,
                Vector2.zero);
            Image minePreviewBackground =
                goldMinePreviewCard.GetComponent<Image>();
            minePreviewBackground.sprite =
                goldMineArtCatalog.BattleBackground;
            minePreviewBackground.preserveAspect = false;
            StyleRoundedPanel(
                goldMinePreviewCard,
                new Color32(46, 50, 44, 245),
                SkillUiTokens.Outline,
                addShadow: true);
            RectTransform mineIcon = CreateImage(
                "GoldMineCart",
                goldMinePreviewCard,
                Color.white,
                new Vector2(0.78f, 0.5f),
                new Vector2(0.78f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            mineIcon.sizeDelta = Vector2.one * 140f;
            goldMinePreviewIcon = mineIcon.GetComponent<Image>();
            goldMinePreviewIcon.sprite =
                goldMineArtCatalog.EntryIcon;
            goldMinePreviewIcon.preserveAspect = true;
            goldMinePreviewIcon.raycastTarget = false;
            goldMinePreviewText = CreateText(
                "GoldMinePreviewText",
                goldMinePreviewCard,
                "GOLD MINE\n황금빛 채굴 원정\n총 12,000 골드",
                HeroLogUiTheme.SubtitleSize,
                Color.white,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.10f),
                new Vector2(0.64f, 0.90f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            goldMinePreviewCard.gameObject.SetActive(false);

            goldMineCheckpointRoot = CreateImage(
                "GoldMineCheckpointRoot",
                dungeonPanel,
                new Color(0f, 0f, 0f, 0f),
                new Vector2(0.05f, 0.215f),
                new Vector2(0.95f, 0.30f),
                Vector2.zero,
                Vector2.zero);
            for (int index = 0;
                 index < goldMineCheckpointTexts.Length;
                 index++)
            {
                float left = index / 3f;
                float right = (index + 1) / 3f;
                RectTransform checkpoint = CreateImage(
                    $"GoldMineCheckpoint{index + 1}",
                    goldMineCheckpointRoot,
                    HeroLogUiTokens.Cream,
                    new Vector2(left, 0f),
                    new Vector2(right, 1f),
                    new Vector2(index == 0 ? 0f : 4f, 0f),
                    new Vector2(index == 2 ? 0f : -4f, 0f));
                StyleRoundedPanel(
                    checkpoint,
                    HeroLogUiTokens.Cream,
                    HeroLogUiTokens.Line,
                    addShadow: false);
                goldMineCheckpointTexts[index] = CreateText(
                    "CheckpointCopy",
                    checkpoint,
                    $"구역 {index + 1}",
                    HeroLogUiTheme.CaptionSize,
                    HeroLogUiTokens.Ink,
                    TextAnchor.MiddleCenter,
                    Vector2.zero,
                    Vector2.one,
                    new Vector2(3f, 3f),
                    new Vector2(-3f, -3f),
                    FontStyle.Bold);
            }
            goldMineCheckpointRoot.gameObject.SetActive(false);

            goldMineSafetyCard = CreateImage(
                "GoldMineSafetyCard",
                dungeonPanel,
                HeroLogUiTokens.Paper,
                new Vector2(0.05f, 0.118f),
                new Vector2(0.95f, 0.205f),
                Vector2.zero,
                Vector2.zero);
            StylePaperCard(goldMineSafetyCard, important: false);
            goldMineSafetyText = CreateText(
                "GoldMineSafetyText",
                goldMineSafetyCard,
                "완료한 구역까지 보상 저장\n" +
                "시간 종료·전멸·중단도 마지막 체크포인트 골드를 정산합니다.",
                HeroLogUiTheme.CaptionSize,
                HeroLogUiTokens.Secondary,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(8f, 4f),
                new Vector2(-8f, -4f),
                FontStyle.Bold);
            goldMineSafetyCard.gameObject.SetActive(false);

            dungeonRuleText = CreateText(
                "DungeonRewardRule",
                dungeonPanel,
                T(HeroLogTextKey.DungeonRewardRule),
                HeroLogUiTheme.CaptionSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.228f),
                new Vector2(0.95f, 0.275f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            RectTransform resultCard = CreateImage(
                "DungeonResultCard",
                dungeonPanel,
                Color.white,
                new Vector2(0.05f, 0.118f),
                new Vector2(0.95f, 0.215f),
                Vector2.zero,
                Vector2.zero);
            dungeonSelectionResultCard = resultCard;
            StyleRoundedPanel(
                resultCard,
                Color.white,
                new Color32(175, 186, 194, 150),
                addShadow: false);
            RectTransform resultIcon = CreateImage(
                "DungeonResultIcon",
                resultCard,
                Color.white,
                new Vector2(0.04f, 0.12f),
                new Vector2(0.24f, 0.88f),
                Vector2.zero,
                Vector2.zero);
            dungeonResultIcon = resultIcon.GetComponent<Image>();
            dungeonResultIcon.preserveAspect = true;
            dungeonResultIcon.raycastTarget = false;
            dungeonResultIcon.gameObject.SetActive(false);
            dungeonResultText = CreateText(
                "DungeonResult",
                resultCard,
                "선택한 슬롯의 보상 결과가 여기에 표시됩니다.",
                HeroLogUiTheme.BodySize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.25f, 0f),
                Vector2.one,
                new Vector2(10f, 6f),
                new Vector2(-10f, -6f),
                FontStyle.Bold);
            dungeonEnterButton = CreateButton(
                "DungeonEnter",
                dungeonPanel,
                T(HeroLogTextKey.StartExpedition),
                Gold,
                Navy,
                new Vector2(0.18f, 0.032f),
                new Vector2(0.82f, 0.105f),
                Vector2.zero,
                Vector2.zero);
            dungeonEnterButton.onClick.AddListener(RunSelectedDungeon);
            StylePrimaryButton(dungeonEnterButton);

            dungeonPanel.gameObject.SetActive(false);
            RefreshDungeonInterface();
        }

        private void BuildDungeonBattlePanel(RectTransform safeArea)
        {
            dungeonBattlePanel = CreateImage(
                "EquipmentDungeonBattlePanel",
                safeArea,
                Color.white,
                new Vector2(0.04f, 0.15f),
                new Vector2(0.96f, 0.82f),
                Vector2.zero,
                Vector2.zero);
            Image dungeonBackground =
                dungeonBattlePanel.GetComponent<Image>();
            dungeonBattleBackgroundImage = dungeonBackground;
            dungeonBackground.sprite =
                dungeonArtCatalog.BattleBackground;
            dungeonBackground.preserveAspect = false;
            dungeonBackground.raycastTarget = true;
            RectTransform dungeonShade = CreateImage(
                "DungeonReadabilityShade",
                dungeonBattlePanel,
                new Color32(240, 245, 224, 55),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            dungeonShade.GetComponent<Image>().raycastTarget = false;

            dungeonBattleHeaderCard = CreateImage(
                "DungeonBattleHeaderCard",
                dungeonBattlePanel,
                new Color32(255, 253, 246, 235),
                new Vector2(0.04f, 0.87f),
                new Vector2(0.96f, 0.98f),
                Vector2.zero,
                Vector2.zero);
            RectTransform headerCard = dungeonBattleHeaderCard;
            StyleRoundedPanel(
                headerCard,
                new Color32(255, 253, 246, 235),
                SkillUiTokens.Outline,
                addShadow: true);
            dungeonBattleEyebrowText = CreateText(
                "DungeonBattleEyebrow",
                headerCard,
                T(HeroLogTextKey.DungeonTitle),
                HeroLogUiTheme.CaptionSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.58f),
                new Vector2(0.95f, 0.92f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            dungeonBattleWaveText = CreateText(
                "DungeonBattleWave",
                headerCard,
                F(HeroLogTextKey.DungeonWave, 1),
                HeroLogUiTheme.SubtitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.08f),
                new Vector2(0.62f, 0.58f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            dungeonBattleTimerText = CreateText(
                "DungeonBattleTimer",
                headerCard,
                F(HeroLogTextKey.DungeonTimer, 1, 0),
                HeroLogUiTheme.SubtitleSize,
                Coral,
                TextAnchor.MiddleRight,
                new Vector2(0.55f, 0.08f),
                new Vector2(0.95f, 0.58f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            dungeonBattleEnemyCard = CreateImage(
                "DungeonEnemyCard",
                dungeonBattlePanel,
                new Color32(255, 255, 255, 42),
                new Vector2(0.04f, 0.48f),
                new Vector2(0.96f, 0.85f),
                Vector2.zero,
                Vector2.zero);
            RectTransform enemyCard = dungeonBattleEnemyCard;
            StyleRoundedPanel(
                enemyCard,
                new Color32(255, 255, 255, 42),
                new Color32(37, 52, 67, 150),
                addShadow: true);
            dungeonBattleActorViewport = CreateImage(
                "DungeonActiveActorViewport",
                enemyCard,
                new Color32(255, 255, 255, 0),
                new Vector2(0.5f, 0.52f),
                new Vector2(0.5f, 0.52f),
                Vector2.zero,
                Vector2.zero);
            dungeonBattleActorViewport.sizeDelta =
                new Vector2(122f, 190f);
            dungeonBattleActorViewport
                .gameObject.AddComponent<RectMask2D>();
            dungeonBattleActorViewport
                .GetComponent<Image>().raycastTarget = false;
            RectTransform monster = CreateImage(
                "DungeonMonster",
                dungeonBattleActorViewport,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            monster.sizeDelta = new Vector2(158f, 172f);
            dungeonBattleMonsterImage = monster.GetComponent<Image>();
            dungeonBattleMonsterImage.preserveAspect = true;
            dungeonBattleMonsterImage.type = Image.Type.Simple;
            dungeonBattleMonsterImage.useSpriteMesh = false;
            dungeonBattleMonsterImage.sprite = monsterSprite;
            dungeonBattleEnemyText = CreateText(
                "DungeonEnemy",
                enemyCard,
                "초록 슬라임 1 / 5",
                HeroLogUiTheme.BodySize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.05f),
                new Vector2(0.95f, 0.18f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            RectTransform enemyHealth = CreateImage(
                "DungeonEnemyHealth",
                enemyCard,
                new Color32(35, 52, 76, 90),
                new Vector2(0.10f, 0.20f),
                new Vector2(0.90f, 0.27f),
                Vector2.zero,
                Vector2.zero);
            RectTransform enemyFill = CreateImage(
                "Fill",
                enemyHealth,
                Coral,
                Vector2.zero,
                Vector2.one,
                new Vector2(3f, 3f),
                new Vector2(-3f, -3f));
            dungeonBattleEnemyFill =
                enemyFill.GetComponent<Image>();
            dungeonBattleEnemyFill.type = Image.Type.Filled;
            dungeonBattleEnemyFill.fillMethod =
                Image.FillMethod.Horizontal;

            dungeonBattlePartyCard = CreateImage(
                "DungeonPartyCard",
                dungeonBattlePanel,
                new Color32(255, 253, 246, 0),
                new Vector2(0.04f, 0.31f),
                new Vector2(0.96f, 0.47f),
                Vector2.zero,
                Vector2.zero);
            RectTransform partyCard = dungeonBattlePartyCard;
            dungeonBattlePartyText = CreateText(
                "DungeonParty",
                partyCard,
                "원정대 준비 중",
                HeroLogUiTheme.BodySize,
                Navy,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(10f, 6f),
                new Vector2(-10f, -6f),
                FontStyle.Bold);
            dungeonBattlePartyText.gameObject.SetActive(false);
            dungeonPartyHpGrid = BuildPartyHpGrid(
                "DungeonPartyHpGrid",
                partyCard,
                Vector2.zero,
                Vector2.one,
                dungeonPartyHpCardViews);

            dungeonBattleResultCard = CreateImage(
                "DungeonBattleResultCard",
                dungeonBattlePanel,
                new Color32(255, 253, 246, 235),
                new Vector2(0.04f, 0.265f),
                new Vector2(0.96f, 0.31f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                dungeonBattleResultCard,
                new Color32(255, 253, 246, 235),
                new Color32(175, 186, 194, 125),
                addShadow: false);
            dungeonBattleResultText = CreateText(
                "DungeonBattleResult",
                dungeonBattleResultCard,
                T(HeroLogTextKey.DungeonEntryConsume),
                HeroLogUiTheme.SubtitleSize,
                Navy,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(8f, 3f),
                new Vector2(-8f, -3f),
                FontStyle.Bold);
            RectTransform clearVfx = CreateImage(
                "DungeonClearVfx",
                dungeonBattlePanel,
                Color.white,
                new Vector2(0.26f, 0.42f),
                new Vector2(0.74f, 0.68f),
                Vector2.zero,
                Vector2.zero);
            dungeonClearVfxImage = clearVfx.GetComponent<Image>();
            dungeonClearVfxImage.preserveAspect = true;
            dungeonClearVfxImage.raycastTarget = false;
            dungeonClearVfxImage.gameObject.SetActive(false);
            dungeonBattleReturnButton = CreateButton(
                "DungeonBattleReturn",
                dungeonBattlePanel,
                T(HeroLogTextKey.DungeonReturn),
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.08f, 0.04f),
                new Vector2(0.48f, 0.13f),
                Vector2.zero,
                Vector2.zero);
            dungeonBattleReturnButton.onClick.AddListener(
                ReturnToDungeonSelection);
            StyleRoundedButton(
                dungeonBattleReturnButton,
                HeroLogUiTheme.SurfaceSubtle);
            dungeonBattleRetryButton = CreateButton(
                "DungeonBattleRetry",
                dungeonBattlePanel,
                T(HeroLogTextKey.DungeonRetry),
                Gold,
                Navy,
                new Vector2(0.52f, 0.04f),
                new Vector2(0.92f, 0.13f),
                Vector2.zero,
                Vector2.zero);
            dungeonBattleRetryButton.onClick.AddListener(
                RetryEquipmentDungeon);
            StyleRoundedButton(dungeonBattleRetryButton, Gold);
            dungeonBattleReturnButton.gameObject.SetActive(false);
            dungeonBattleRetryButton.gameObject.SetActive(false);
            dungeonBattlePanel.gameObject.SetActive(false);
        }

        private void BuildStepBResultInterfaces(RectTransform safeArea)
        {
            dungeonResultOverlay = CreateImage(
                "DungeonResultOverlay",
                dungeonBattlePanel,
                new Color32(24, 34, 48, 179),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            dungeonResultOverlay.GetComponent<Image>().raycastTarget =
                true;
            RectTransform resultCard = CreateImage(
                "DungeonResultCardP0",
                dungeonResultOverlay,
                HeroLogUiTheme.Surface,
                new Vector2(0.03f, 0.18f),
                new Vector2(0.97f, 0.74f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                resultCard,
                HeroLogUiTheme.Surface,
                Navy,
                addShadow: true);
            dungeonResultTitleText = CreateText(
                "DungeonResultTitleP0",
                resultCard,
                "유적 정복!",
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.80f),
                new Vector2(0.95f, 0.95f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            dungeonResultDescriptionText = CreateText(
                "DungeonResultDescriptionP0",
                resultCard,
                "선택한 신발 장비 1개 확정",
                HeroLogUiTheme.BodySize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.69f),
                new Vector2(0.95f, 0.81f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            RectTransform rewardCard = CreateImage(
                "DungeonResultRewardCardP0",
                resultCard,
                HeroLogUiTheme.SurfaceSubtle,
                new Vector2(0.04f, 0.40f),
                new Vector2(0.96f, 0.66f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                rewardCard,
                HeroLogUiTheme.SurfaceSubtle,
                new Color32(35, 49, 73, 90),
                addShadow: false);
            RectTransform rewardIcon = CreateImage(
                "DungeonResultRewardIconP0",
                rewardCard,
                Color.white,
                new Vector2(0.02f, 0.5f),
                new Vector2(0.02f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            rewardIcon.sizeDelta = new Vector2(52f, 52f);
            rewardIcon.anchoredPosition = new Vector2(32f, 0f);
            dungeonResultRewardIcon =
                rewardIcon.GetComponent<Image>();
            dungeonResultRewardIcon.preserveAspect = true;
            dungeonResultRewardText = CreateText(
                "DungeonResultRewardTextP0",
                rewardCard,
                "레어 · 구름 워커\n신발 장비 획득",
                HeroLogUiTheme.BodySize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.22f, 0.08f),
                new Vector2(0.96f, 0.92f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            dungeonResultSecondaryButton = CreateButton(
                "DungeonResultSecondaryP0",
                resultCard,
                "던전 선택으로",
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.04f, 0.08f),
                new Vector2(0.47f, 0.29f),
                Vector2.zero,
                Vector2.zero);
            dungeonResultSecondaryButton.onClick.AddListener(
                ReturnToDungeonSelection);
            StyleRoundedButton(
                dungeonResultSecondaryButton,
                HeroLogUiTheme.SurfaceSubtle);
            dungeonResultPrimaryButton = CreateButton(
                "DungeonResultPrimaryP0",
                resultCard,
                "다시 도전",
                Gold,
                Navy,
                new Vector2(0.51f, 0.08f),
                new Vector2(0.96f, 0.29f),
                Vector2.zero,
                Vector2.zero);
            dungeonResultPrimaryButton.onClick.AddListener(
                RetryEquipmentDungeon);
            StyleRoundedButton(dungeonResultPrimaryButton, Gold);
            dungeonResultOverlay.gameObject.SetActive(false);

            goldMineConfirmOverlay = CreateImage(
                "GoldMineConfirmOverlay",
                safeArea,
                new Color32(24, 34, 48, 179),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            goldMineConfirmOverlay.GetComponent<Image>().raycastTarget =
                true;
            RectTransform confirmCard = CreateImage(
                "GoldMineConfirmCard",
                goldMineConfirmOverlay,
                HeroLogUiTheme.Surface,
                new Vector2(0.05f, 0.31f),
                new Vector2(0.95f, 0.68f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                confirmCard,
                HeroLogUiTheme.Surface,
                Navy,
                addShadow: true);
            RectTransform mineIcon = CreateImage(
                "GoldMineConfirmIcon",
                confirmCard,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            mineIcon.sizeDelta = new Vector2(68f, 68f);
            mineIcon.anchoredPosition = new Vector2(0f, 55f);
            Image mineIconImage = mineIcon.GetComponent<Image>();
            mineIconImage.sprite = goldMineArtCatalog.EntryIcon;
            mineIconImage.preserveAspect = true;
            CreateText(
                "GoldMineConfirmTitle",
                confirmCard,
                "골드 광산에 입장할까요?",
                HeroLogUiTheme.SubtitleSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.43f),
                new Vector2(0.95f, 0.59f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            CreateText(
                "GoldMineConfirmDescription",
                confirmCard,
                "오늘 입장 횟수 1회를 사용합니다.",
                HeroLogUiTheme.BodySize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.31f),
                new Vector2(0.95f, 0.44f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            goldMineConfirmCancelButton = CreateButton(
                "GoldMineConfirmCancel",
                confirmCard,
                "취소",
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.05f, 0.06f),
                new Vector2(0.40f, 0.25f),
                Vector2.zero,
                Vector2.zero);
            goldMineConfirmCancelButton.onClick.AddListener(
                CancelGoldMineEntryConfirmation);
            StyleRoundedButton(
                goldMineConfirmCancelButton,
                HeroLogUiTheme.SurfaceSubtle);
            goldMineConfirmAcceptButton = CreateButton(
                "GoldMineConfirmAccept",
                confirmCard,
                "광산 입장",
                Gold,
                Navy,
                new Vector2(0.43f, 0.06f),
                new Vector2(0.95f, 0.25f),
                Vector2.zero,
                Vector2.zero);
            goldMineConfirmAcceptButton.onClick.AddListener(
                ConfirmGoldMineEntry);
            StyleRoundedButton(goldMineConfirmAcceptButton, Gold);
            goldMineConfirmOverlay.gameObject.SetActive(false);
        }

        private void ApplyDungeonBattleContentLayout(bool goldMine)
        {
            if (dungeonBattlePanel == null)
            {
                return;
            }

            if (!goldMine)
            {
                dungeonBattlePanel.anchorMin =
                    new Vector2(0.04f, 0.15f);
                dungeonBattlePanel.anchorMax =
                    new Vector2(0.96f, 0.82f);
                dungeonBattlePanel.offsetMin = Vector2.zero;
                dungeonBattlePanel.offsetMax = Vector2.zero;
                SetNormalizedRect(
                    dungeonBattleHeaderCard,
                    new Vector2(0.04f, 0.87f),
                    new Vector2(0.96f, 0.98f));
                SetNormalizedRect(
                    dungeonBattleEnemyCard,
                    new Vector2(0.04f, 0.48f),
                    new Vector2(0.96f, 0.85f));
                SetNormalizedRect(
                    dungeonBattlePartyCard,
                    new Vector2(0.04f, 0.31f),
                    new Vector2(0.96f, 0.47f));
                SetNormalizedRect(
                    dungeonBattleResultCard,
                    new Vector2(0.04f, 0.265f),
                    new Vector2(0.96f, 0.31f));
                SetNormalizedRect(
                    dungeonSkillSection,
                    new Vector2(0.02f, 0.04f),
                    new Vector2(0.98f, 0.255f));
                return;
            }

            dungeonBattlePanel.anchorMin = Vector2.zero;
            dungeonBattlePanel.anchorMax = Vector2.one;
            dungeonBattlePanel.offsetMin = new Vector2(
                HeroLogUiTokens.ContentHorizontalPadding,
                AppSafeAreaScaffold.BottomNavigationHeight +
                AppSafeAreaScaffold.SectionGap);
            dungeonBattlePanel.offsetMax = new Vector2(
                -HeroLogUiTokens.ContentHorizontalPadding,
                -AppSafeAreaScaffold.TopBarHeight -
                AppSafeAreaScaffold.SectionGap);
            SetTopAnchoredRect(
                dungeonBattleHeaderCard,
                0f,
                64f,
                0f);
            SetTopAnchoredRect(
                dungeonBattleEnemyCard,
                72f,
                300f,
                0f);
            SetTopAnchoredRect(
                dungeonBattlePartyCard,
                380f,
                86f,
                0f);
            SetTopAnchoredRect(
                dungeonBattleResultCard,
                474f,
                44f,
                0f);
            SetTopAnchoredRect(
                dungeonSkillSection,
                526f,
                AppSafeAreaScaffold.CombatDockHeight,
                0f);
        }

        private static void SetNormalizedRect(
            RectTransform rect,
            Vector2 anchorMin,
            Vector2 anchorMax)
        {
            if (rect == null)
            {
                return;
            }

            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetTopAnchoredRect(
            RectTransform rect,
            float top,
            float height,
            float horizontalInset)
        {
            if (rect == null)
            {
                return;
            }

            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(
                horizontalInset,
                -top - height);
            rect.offsetMax = new Vector2(
                -horizontalInset,
                -top);
        }

        private void BuildSkillInterfaces(RectTransform safeArea)
        {
            battleSkillSection = CreateImage(
                "BattleSkillSection",
                safeArea,
                new Color32(255, 253, 247, 240),
                Vector2.zero,
                new Vector2(1f, 0f),
                new Vector2(
                    AppSafeAreaScaffold.HorizontalPadding,
                    AppSafeAreaScaffold.BottomNavigationHeight +
                    AppSafeAreaScaffold.SectionGap),
                new Vector2(
                    -AppSafeAreaScaffold.HorizontalPadding,
                    AppSafeAreaScaffold.CombatDockHeight +
                    AppSafeAreaScaffold.BottomNavigationHeight +
                    AppSafeAreaScaffold.SectionGap));
            CreateImage(
                "TopLine",
                battleSkillSection,
                HeroLogUiTokens.Line,
                new Vector2(0f, 1f),
                Vector2.one,
                new Vector2(0f, -1f),
                Vector2.zero);
            CreateText(
                "BattleSkillHeader",
                battleSkillSection,
                "모험가 전투 스킬",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.035f, 0.73f),
                new Vector2(0.64f, 0.98f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            CreateText(
                "BattleSkillAuto",
                battleSkillSection,
                "자동 발동",
                HeroLogUiTheme.MicroSize,
                SkillUiTokens.Ready,
                TextAnchor.MiddleRight,
                new Vector2(0.65f, 0.73f),
                new Vector2(0.965f, 0.98f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            for (int index = 0; index < battleSkillButtons.Length; index++)
            {
                int slotIndex = index;
                float left = 0.018f + index * 0.247f;
                SkillCardView card = CreateSkillCardView(
                    $"BattleSkill{index + 1}",
                    battleSkillSection,
                    new Vector2(left, 0.04f),
                    new Vector2(left + 0.229f, 0.72f),
                    compact: false);
                battleSkillCardViews[index] = card;
                battleSkillButtons[index] = card.Button;
                battleSkillTexts[index] = card.NameText;
                card.Button.onClick.AddListener(
                    () => OpenSkillInfo(
                        slotIndex,
                        SkillBattleContext.MainWave));
            }

            dungeonSkillSection = CreateImage(
                "DungeonSkillSection",
                dungeonBattlePanel,
                new Color32(255, 253, 247, 240),
                new Vector2(0.02f, 0.04f),
                new Vector2(0.98f, 0.255f),
                Vector2.zero,
                Vector2.zero);
            CreateImage(
                "TopLine",
                dungeonSkillSection,
                HeroLogUiTokens.Line,
                new Vector2(0f, 1f),
                Vector2.one,
                new Vector2(0f, -1f),
                Vector2.zero);
            CreateText(
                "DungeonSkillHeader",
                dungeonSkillSection,
                "모험가 전투 스킬",
                HeroLogUiTheme.MicroSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.03f, 0.77f),
                new Vector2(0.7f, 0.98f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            CreateText(
                "DungeonSkillAuto",
                dungeonSkillSection,
                "자동 발동",
                HeroLogUiTheme.MicroSize,
                SkillUiTokens.Ready,
                TextAnchor.MiddleRight,
                new Vector2(0.7f, 0.77f),
                new Vector2(0.97f, 0.98f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            for (int index = 0; index < dungeonSkillButtons.Length; index++)
            {
                int slotIndex = index;
                float left = 0.012f + index * 0.253f;
                SkillCardView card = CreateSkillCardView(
                    $"DungeonSkill{index + 1}",
                    dungeonSkillSection,
                    new Vector2(left, 0.04f),
                    new Vector2(left + 0.238f, 0.75f),
                    compact: true);
                dungeonSkillCardViews[index] = card;
                dungeonSkillButtons[index] = card.Button;
                dungeonSkillTexts[index] = card.NameText;
                card.Button.onClick.AddListener(
                    () => OpenSkillInfo(
                        slotIndex,
                        SkillBattleContext.EquipmentDungeon));
            }

            skillInfoOverlay = CreateImage(
                "SkillInfoOverlay",
                safeArea,
                new Color32(24, 34, 48, 179),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            skillInfoOverlay.GetComponent<Image>().raycastTarget = true;
            skillInfoCard = CreateImage(
                "SkillInfoCard",
                skillInfoOverlay,
                Cream,
                new Vector2(0.031f, 0.055f),
                new Vector2(0.969f, 0.63f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                skillInfoCard,
                Cream,
                SkillUiTokens.Outline,
                addShadow: true);

            skillInfoPartyText = CreateText(
                "SkillInfoParty",
                skillInfoCard,
                "파티 1번",
                HeroLogUiTheme.MicroSize,
                Gold,
                TextAnchor.MiddleLeft,
                new Vector2(0.055f, 0.87f),
                new Vector2(0.42f, 0.97f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            skillInfoHeroText = CreateText(
                "SkillInfoHero",
                skillInfoCard,
                "불씨 · 전사",
                HeroLogUiTheme.SubtitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.055f, 0.76f),
                new Vector2(0.78f, 0.88f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            skillInfoLabelText = CreateText(
                "SkillInfoLabel",
                skillInfoCard,
                "장착 전투 스킬",
                HeroLogUiTheme.MicroSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleRight,
                new Vector2(0.58f, 0.87f),
                new Vector2(0.945f, 0.97f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            RectTransform iconTile = CreateImage(
                "SkillInfoIconTile",
                skillInfoCard,
                SkillUiTokens.IconTile,
                new Vector2(0.055f, 0.58f),
                new Vector2(0.23f, 0.76f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                iconTile,
                SkillUiTokens.IconTile,
                SkillUiTokens.Outline,
                addShadow: false);
            RectTransform icon = CreateImage(
                "SkillInfoIcon",
                iconTile,
                Color.white,
                new Vector2(0.12f, 0.12f),
                new Vector2(0.88f, 0.88f),
                Vector2.zero,
                Vector2.zero);
            skillInfoIcon = icon.GetComponent<Image>();
            skillInfoIcon.preserveAspect = true;
            skillInfoRoleText = CreateText(
                "SkillInfoRole",
                skillInfoCard,
                "일반 전투",
                HeroLogUiTheme.MicroSize,
                SkillUiTokens.Ready,
                TextAnchor.MiddleLeft,
                new Vector2(0.27f, 0.67f),
                new Vector2(0.93f, 0.76f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            skillInfoNameText = CreateText(
                "SkillInfoName",
                skillInfoCard,
                "회전 베기 Lv.3",
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.27f, 0.57f),
                new Vector2(0.93f, 0.69f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            RectTransform effectBox = CreateImage(
                "SkillEffectBox",
                skillInfoCard,
                new Color32(239, 234, 214, 255),
                new Vector2(0.055f, 0.43f),
                new Vector2(0.945f, 0.55f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                effectBox,
                new Color32(239, 234, 214, 255),
                new Color32(0, 0, 0, 0),
                addShadow: false);
            skillInfoEffectText = CreateText(
                "SkillInfoEffect",
                effectBox,
                string.Empty,
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                Vector2.zero,
                Vector2.one,
                new Vector2(10f, 3f),
                new Vector2(-10f, -3f),
                FontStyle.Bold);
            skillInfoTargetText = CreateInfoRow(
                "SkillInfoTarget",
                skillInfoCard,
                "대상/조건",
                new Vector2(0.055f, 0.34f),
                new Vector2(0.945f, 0.42f));
            skillInfoCooldownText = CreateInfoRow(
                "SkillInfoCooldown",
                skillInfoCard,
                "재사용 대기시간",
                new Vector2(0.055f, 0.26f),
                new Vector2(0.945f, 0.34f));
            skillInfoStateText = CreateInfoRow(
                "SkillInfoState",
                skillInfoCard,
                "현재 상태",
                new Vector2(0.055f, 0.18f),
                new Vector2(0.945f, 0.26f));
            skillInfoBlockedText = CreateText(
                "SkillInfoBlocked",
                skillInfoCard,
                string.Empty,
                HeroLogUiTheme.MicroSize,
                Coral,
                TextAnchor.MiddleCenter,
                new Vector2(0.055f, 0.12f),
                new Vector2(0.945f, 0.18f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            skillManageButton = CreateButton(
                "SkillManage",
                skillInfoCard,
                "스킬 관리",
                Gold,
                Navy,
                new Vector2(0.52f, 0.02f),
                new Vector2(0.945f, 0.115f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedButton(skillManageButton, Gold);
            skillManageButtonText =
                skillManageButton.GetComponentInChildren<TMP_Text>();
            skillManageButton.onClick.AddListener(
                OpenSelectedSkillManagement);
            Button close = CreateButton(
                "SkillInfoClose",
                skillInfoCard,
                "닫기",
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.055f, 0.02f),
                new Vector2(0.48f, 0.115f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedButton(
                close,
                HeroLogUiTheme.SurfaceSubtle);
            close.onClick.AddListener(
                () => skillInfoOverlay.gameObject.SetActive(false));
            skillInfoOverlay.gameObject.SetActive(false);
        }

        private void OpenSkillInfo(
            int slotIndex,
            SkillBattleContext context)
        {
            PartySurvivalSimulation survival =
                context == SkillBattleContext.EquipmentDungeon
                    ? dungeonPartySurvival
                    : partySurvival;
            SkillBarSlotSnapshot[] slots = skillLoadouts.GetSkillBar(
                party,
                hero => survival != null && survival.IsAlive(hero));
            if (slotIndex < 0 || slotIndex >= slots.Length)
            {
                return;
            }

            SkillBarSlotSnapshot slot = slots[slotIndex];
            selectedSkillInfoClass = slot.AdventurerClass;
            selectedSkillInfoContext =
                context == SkillBattleContext.MainWave &&
                simulation.Stage == bossBattle.StageNumber
                    ? SkillBattleContext.Boss
                    : context;
            string className =
                GetClassDisplayName(slot.AdventurerClass);
            string heroName =
                GetHeroDisplayName(slot.AdventurerClass);
            skillInfoPartyText.text =
                $"파티 {slot.PartySlot}번";
            skillInfoHeroText.text =
                $"{heroName} · {className}";
            skillInfoLabelText.text = "장착 전투 스킬";
            skillInfoBlockedText.text = string.Empty;
            if (!slot.IsJoined || slot.Skill == null)
            {
                skillInfoIcon.sprite =
                    SkillUiVisualFactory.GetFallbackIcon("locked");
                skillInfoIcon.color = SkillUiTokens.Locked;
                skillInfoRoleText.text = "합류 전";
                skillInfoNameText.text = $"{className} 미합류";
                skillInfoEffectText.text =
                    "모험가가 합류하면 대표 전투 스킬을 장착할 수 있습니다.";
                skillInfoTargetText.text = "대상/조건                      합류 필요";
                skillInfoCooldownText.text = "재사용 대기시간               -";
                skillInfoStateText.text = "현재 상태                      모험가 미합류";
                skillManageButton.interactable = false;
                skillManageButton.targetGraphic.color =
                    HeroLogUiTheme.Disabled;
                skillManageButtonText.text =
                    HeroLogContentVisualSync.SkillManageLabel;
                skillInfoBlockedText.text = "모험가 합류가 필요합니다.";
            }
            else
            {
                string state = slot.State switch
                {
                    SkillSlotVisualState.Ready => "사용 가능",
                    SkillSlotVisualState.Cooldown =>
                        $"{slot.CooldownRemaining:0.0}초 후 사용 가능",
                    SkillSlotVisualState.Incapacitated => "전투불능",
                    _ => "잠김"
                };
                skillInfoIcon.sprite =
                    LoadSkillIcon(
                        slot.Skill.iconResourceId);
                skillInfoIcon.color = slot.State ==
                    SkillSlotVisualState.Incapacitated
                        ? SkillUiTokens.Locked
                        : IsFinalSkillIcon(
                            slot.Skill.iconResourceId)
                            ? Color.white
                            : Navy;
                skillInfoRoleText.text = slot.Skill.role;
                skillInfoNameText.text =
                    $"{slot.Skill.koreanName} " +
                    $"<size=11>Lv.{slot.SkillLevel}</size>";
                skillInfoEffectText.text =
                    slot.Skill.effectDescription;
                skillInfoTargetText.text =
                    $"공격 대상                     " +
                    $"{slot.Skill.targetDescription}";
                skillInfoCooldownText.text =
                    $"재사용 대기시간               " +
                    $"{slot.Skill.cooldownSeconds:0.#}초";
                skillInfoStateText.text =
                    $"현재 상태                      {state}";
                bool canManage =
                    selectedSkillInfoContext ==
                    SkillBattleContext.MainWave;
                ApplySkillManageAvailability(canManage);
            }

            skillInfoOverlay.SetAsLastSibling();
            skillInfoOverlay.gameObject.SetActive(true);
        }

        private void ApplySkillManageAvailability(bool canManage)
        {
            skillManageButton.interactable = canManage;
            skillManageButton.targetGraphic.color =
                canManage ? Gold : HeroLogUiTheme.Disabled;
            skillManageButtonText.text =
                HeroLogContentVisualSync.SkillManageLabel;
            skillInfoBlockedText.text = canManage
                ? string.Empty
                : HeroLogContentVisualSync.SkillManageBlocked;
        }

        private void OpenSelectedSkillManagement()
        {
            if (selectedSkillInfoContext !=
                SkillBattleContext.MainWave)
            {
                return;
            }

            skillInfoOverlay.gameObject.SetActive(false);
            selectedGrowthClass = selectedSkillInfoClass;
            isPetGrowthTab = false;
            isGrowthSkillSubtab = true;
            ShowGrowthView();
            SelectGrowthTab(false);
            SelectGrowthSkillSubtab(true);
        }

        private void ShowDungeonView()
        {
            if (equipmentForgeOverlay != null)
            {
                HideEquipmentForge();
            }

            isGrowthView = false;
            isEquipmentView = false;
            isDungeonView = true;
            battlefieldRoot.gameObject.SetActive(false);
            battleSkillSection?.gameObject.SetActive(false);
            growthPanel.gameObject.SetActive(false);
            equipmentPanel.gameObject.SetActive(false);
            dungeonBattlePanel.gameObject.SetActive(false);
            dungeonPanel.gameObject.SetActive(true);
            RefreshDungeonInterface();
            RefreshInterface();
        }

        private void SelectDungeonMode(bool goldMine)
        {
            isGoldMineSelected = goldMine;
            dungeonResultText.text = goldMine
                ? "3개 채굴 구역을 돌파하고 골드를 확보하세요."
                : "원하는 장비 슬롯을 선택해 집중 파밍하세요.";
            RefreshDungeonInterface();
        }

        private void SelectDungeonSlot(int slotIndex)
        {
            if (slotIndex < 0 ||
                slotIndex >= AdventurerEquipment.Slots.Count)
            {
                return;
            }

            equipmentFlow.SelectedDungeonSlot =
                AdventurerEquipment.Slots[slotIndex];
            dungeonState.selectedSlot =
                (int)equipmentFlow.SelectedDungeonSlot;
            dungeonResultText.text =
                $"{GetSlotDisplayName(equipmentFlow.SelectedDungeonSlot)} " +
                "슬롯을 집중 파밍합니다.";
            SaveEquipmentFlowState();
            RefreshDungeonInterface();
        }

        private void RunSelectedDungeon()
        {
            if (isGoldMineSelected)
            {
                ShowGoldMineEntryConfirmation();
                return;
            }

            RefreshDailyDungeonState();
            string transactionId =
                $"dungeon:{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}:" +
                Guid.NewGuid().ToString("N");
            EquipmentDungeonEntryResult entry =
                dungeonRunPolicy.TryBegin(
                    dungeonState,
                    highestClearedStage,
                    equipmentFlow.SelectedDungeonSlot,
                    DateTimeOffset.UtcNow,
                    transactionId);
            if (!entry.Started)
            {
                dungeonResultText.text = entry.Status switch
                {
                    EquipmentDungeonEntryStatus.Locked =>
                        T(HeroLogTextKey.DungeonLocked),
                    EquipmentDungeonEntryStatus.NoTickets =>
                        T(HeroLogTextKey.DungeonTicketEmpty),
                    EquipmentDungeonEntryStatus.PendingRun =>
                        "이미 진행 중인 원정이 있습니다.",
                    _ => "원정을 시작할 수 없습니다."
                };
                RefreshDungeonInterface();
                return;
            }

            if (!SaveEquipmentFlowState())
            {
                dungeonResultText.text =
                    "입장권 저장에 실패해 원정을 시작하지 않았습니다.";
                dungeonState.entryTickets++;
                dungeonState.dailyUseCount =
                    Mathf.Max(0, dungeonState.dailyUseCount - 1);
                dungeonState.hasPendingRun = false;
                dungeonState.entryConsumed = false;
                dungeonState.resultCommitted = false;
                dungeonState.pendingTransactionId = string.Empty;
                dungeonState.pendingTier = 0;
                dungeonState.pendingStartedAtUtc = string.Empty;
                RefreshDungeonInterface();
                return;
            }

            dungeonPartySurvival =
                new PartySurvivalSimulation(
                    PartySurvivalConfigData.Load(),
                    GetDeployedAdventurerSnapshots());
            dungeonBattle.Start(entry.Tier);
            isGoldMineBattleActive = false;
            ApplyDungeonBattleContentLayout(goldMine: false);
            dungeonBattleBackgroundImage.sprite =
                dungeonArtCatalog.BattleBackground;
            dungeonBattleEyebrowText.text =
                T(HeroLogTextKey.DungeonTitle);
            skillLoadouts.ResetRuntime();
            HideDungeonClearVfx();
            HideStepBResultOverlay();
            dungeonSkillSection?.gameObject.SetActive(true);
            SetDungeonResultCardExpanded(false);
            dungeonBattleResultText.text =
                T(HeroLogTextKey.DungeonEntryConsume);
            dungeonBattleReturnButton.gameObject.SetActive(false);
            dungeonBattleRetryButton.gameObject.SetActive(false);
            dungeonPanel.gameObject.SetActive(false);
            dungeonBattlePanel.gameObject.SetActive(true);
            battleSkillSection?.gameObject.SetActive(false);
            dungeonBattlePanel.SetAsLastSibling();
            bottomNavigationRoot?.gameObject.SetActive(true);
            BringShellToFront();
            RefreshNavigation();
            RefreshDungeonBattleInterface();
        }

        private void ShowGoldMineEntryConfirmation()
        {
            if (goldMineConfirmOverlay == null ||
                goldMineEntryConfirmation.IsOpen)
            {
                return;
            }

            string runId =
                $"gold-mine:{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}:" +
                Guid.NewGuid().ToString("N");
            if (!goldMineEntryConfirmation.Open(runId))
            {
                return;
            }

            goldMineConfirmAcceptButton.interactable = true;
            goldMineConfirmOverlay.gameObject.SetActive(true);
            goldMineConfirmOverlay.SetAsLastSibling();
        }

        private void CancelGoldMineEntryConfirmation()
        {
            goldMineEntryConfirmation.Cancel();
            goldMineConfirmOverlay?.gameObject.SetActive(false);
        }

        private void ConfirmGoldMineEntry()
        {
            if (goldMineConfirmAcceptButton != null)
            {
                goldMineConfirmAcceptButton.interactable = false;
            }

            bool started =
                goldMineEntryConfirmation.TryConfirm(TryRunGoldMine);
            goldMineConfirmOverlay?.gameObject.SetActive(false);
            if (!started && goldMineConfirmAcceptButton != null)
            {
                goldMineConfirmAcceptButton.interactable = true;
            }
        }

        private bool TryRunGoldMine(string runId)
        {
            GoldMineEntryResult entry =
                goldMineRunPolicy.TryBeginAtomic(
                    goldMineState,
                    highestClearedStage,
                    DateTimeOffset.UtcNow,
                    runId,
                    SaveEquipmentFlowState);
            if (!entry.Started)
            {
                dungeonResultText.text = entry.Status switch
                {
                    GoldMineEntryStatus.Locked =>
                        "메인 스테이지 15를 클리어하면 골드 광산이 열립니다.",
                    GoldMineEntryStatus.NoEntries =>
                        "오늘 입장 횟수를 모두 사용했어요. UTC 00:00에 초기화됩니다.",
                    GoldMineEntryStatus.PendingRun =>
                        "이미 진행 중인 채굴 기록이 있습니다.",
                    GoldMineEntryStatus.PersistFailed =>
                        "입장 저장에 실패해 횟수를 차감하지 않았습니다.",
                    _ => "골드 광산에 입장할 수 없습니다."
                };
                RefreshDungeonInterface();
                return false;
            }

            dungeonPartySurvival =
                new PartySurvivalSimulation(
                    PartySurvivalConfigData.Load(),
                    GetDeployedAdventurerSnapshots());
            goldMineBattle.Start(entry.Tier);
            skillLoadouts.ResetRuntime();
            isGoldMineBattleActive = true;
            ApplyDungeonBattleContentLayout(goldMine: true);
            dungeonBattleBackgroundImage.sprite =
                goldMineArtCatalog.BattleBackground;
            dungeonBattleEyebrowText.text = "골드 광산 · DAILY DUNGEON";
            pendingGoldMineResultCode = string.Empty;
            goldMineSettlementRetryRemaining = 0f;
            HideDungeonClearVfx();
            HideStepBResultOverlay();
            dungeonSkillSection?.gameObject.SetActive(true);
            SetDungeonResultCardExpanded(false);
            dungeonBattleResultText.text =
                "입장 횟수 1회를 사용했습니다. · 확보한 골드 0";
            dungeonBattleReturnButton.gameObject.SetActive(false);
            dungeonBattleRetryButton.gameObject.SetActive(false);
            dungeonPanel.gameObject.SetActive(false);
            dungeonBattlePanel.gameObject.SetActive(true);
            battleSkillSection?.gameObject.SetActive(false);
            dungeonBattlePanel.SetAsLastSibling();
            bottomNavigationRoot?.gameObject.SetActive(true);
            BringShellToFront();
            RefreshNavigation();
            RefreshDungeonBattleInterface();
            return true;
        }

        private void AdvanceGoldMineBattle(float deltaTime)
        {
            if (AdvanceRepresentativeSkills(
                    deltaTime,
                    SkillBattleContext.EquipmentDungeon,
                    dungeonPartySurvival,
                    goldMineBattle.Outcome ==
                        GoldMineBattleOutcome.Active))
            {
                return;
            }

            GoldMineBattleStepResult step =
                goldMineBattle.Advance(
                    deltaTime,
                    GetAliveDungeonPartyDamage());
            if (step.BattleStep.EnemiesDefeated > 0)
            {
                RecordMissionEvent(
                    "monster_killed",
                    step.BattleStep.EnemiesDefeated,
                    $"gold-mine-kill:{Guid.NewGuid():N}");
            }

            RecordGoldMineCheckpoint(step.CompletedWave);
            dungeonBattleMonsterImage.rectTransform.localScale =
                step.BattleStep.PartyAttackCount > 0
                    ? new Vector3(0.96f, 0.96f, 1f)
                    : Vector3.one;

            PartySurvivalStepResult survival = default;
            if (step.BattleStep.MonsterAttackCount > 0)
            {
                survival = dungeonPartySurvival.ApplyAttacks(
                    step.BattleStep.MonsterAttackCount,
                    step.BattleStep.MonsterAttackDamage,
                    skillLoadouts.GetForcedTarget(),
                    skillLoadouts.GetIncomingDamageMultiplier);
            }

            if (survival.PartyDefeated)
            {
                goldMineBattle.ReportPartyDefeated();
            }

            if (goldMineBattle.Outcome ==
                GoldMineBattleOutcome.Cleared)
            {
                CompleteGoldMine(GoldMineRunPolicy.ClearResult);
            }
            else if (goldMineBattle.Outcome ==
                GoldMineBattleOutcome.PartyDefeated)
            {
                CompleteGoldMine(
                    GoldMineRunPolicy.PartyDefeatedResult);
            }
            else if (goldMineBattle.Outcome ==
                GoldMineBattleOutcome.TimedOut)
            {
                CompleteGoldMine(GoldMineRunPolicy.TimeoutResult);
            }
        }

        private void RecordGoldMineCheckpoint(int completedWave)
        {
            if (completedWave <= 0)
            {
                return;
            }

            bool saved =
                goldMineRunPolicy.TryRecordCheckpointAtomic(
                    goldMineState,
                    completedWave,
                    SaveEquipmentFlowState);
            if (saved)
            {
                dungeonBattleResultText.text =
                    $"채굴 구역 {completedWave}/3 확보 · " +
                    $"확보한 골드 {goldMineState.pendingCheckpointGold:N0}";
                PlayGoldMineRewardVfx(
                    GoldMineRewardVfx.Checkpoint);
            }
            else
            {
                dungeonBattleResultText.text =
                    "채굴 구역 저장에 실패했습니다. " +
                    $"마지막 확보 골드 " +
                    $"{goldMineState.pendingCheckpointGold:N0}";
            }
        }

        private void CompleteGoldMine(string resultCode)
        {
            pendingGoldMineResultCode = resultCode;
            string runId = goldMineState.pendingRunId;
            GoldMineSettlementResult settlement =
                goldMineRunPolicy.TrySettleAtomic(
                    goldMineState,
                    runId,
                    resultCode,
                    ref gold,
                    SaveEquipmentFlowState);
            if (!settlement.Committed)
            {
                if (settlement.Status ==
                    GoldMineSettlementStatus.Duplicate)
                {
                    pendingGoldMineResultCode = string.Empty;
                    goldMineSettlementRetryRemaining = 0f;
                    dungeonBattleResultText.text =
                        "이미 정산된 채굴 기록입니다.";
                    dungeonBattleReturnButton.gameObject.SetActive(
                        true);
                    return;
                }
                else
                {
                    dungeonBattleResultText.text =
                        "광산 결과 저장에 실패했습니다. 다시 정산합니다.";
                    goldMineSettlementRetryRemaining = 1f;
                }
                return;
            }

            pendingGoldMineResultCode = string.Empty;
            goldMineSettlementRetryRemaining = 0f;
            if (goldMineRunPolicy.RefreshDailyEntries(
                    goldMineState,
                    DateTimeOffset.UtcNow))
            {
                SaveEquipmentFlowState();
            }
            bool cleared =
                resultCode == GoldMineRunPolicy.ClearResult;
            if (cleared)
            {
                HoldGoldMineMonsterDeathFrame();
                dungeonBattleResultText.text =
                    "광맥 확보 완료\n" +
                    $"골드 {settlement.AwardedGold:N0}을 획득했어요.";
            }
            else
            {
                HideDungeonClearVfx();
                string title = resultCode ==
                    GoldMineRunPolicy.PartyDefeatedResult
                        ? "파티 전멸"
                        : "제한 시간 종료";
                dungeonBattleResultText.text =
                    settlement.AwardedGold > 0
                        ? $"{title}\n완료한 구역 보상으로 골드 " +
                            $"{settlement.AwardedGold:N0}을 획득했어요."
                        : $"{title}\n완료한 채굴 구역이 없어 " +
                            "보상을 획득하지 못했어요.";
            }

            dungeonResultText.text =
                dungeonBattleResultText.text;
            dungeonBattleReturnButton.gameObject.SetActive(true);
            dungeonBattleRetryButton.gameObject.SetActive(true);
            dungeonSkillSection?.gameObject.SetActive(false);
            SetDungeonResultCardExpanded(true);
            dungeonBattleRetryButton.interactable =
                goldMineState.remainingEntries > 0;
            dungeonBattleRetryButton.targetGraphic.color =
                dungeonBattleRetryButton.interactable
                    ? Gold
                    : HeroLogUiTheme.Disabled;
            goldText.text = F(HeroLogTextKey.Gold, gold);

            activeGoldMineResultSnapshot =
                new GoldMineResultSnapshot(
                    resultCode,
                    3,
                    settlement.ClearedWave,
                    settlement.AwardedGold,
                    goldMineBattle.TimeRemainingSeconds,
                    CaptureDungeonPartyHpSnapshot(),
                    cleared,
                    runId,
                    saveCoordinator.CurrentData.revision);
            ShowGoldMineResultOverlay(
                activeGoldMineResultSnapshot.Value);
            if (cleared &&
                goldMineResultVfxGate.TryPlay(
                    runId,
                    transactionCommitted: true,
                    duplicate: false,
                    recovered: false))
            {
                PlayGoldMineRewardVfx(GoldMineRewardVfx.Clear);
            }
        }

        private void RefreshDailyDungeonState()
        {
            if (dungeonRunPolicy == null || dungeonState == null)
            {
                return;
            }

            if (dungeonRunPolicy.RefreshDailyTickets(
                    dungeonState,
                    DateTimeOffset.UtcNow))
            {
                SaveEquipmentFlowState();
            }
        }

        private void RefreshDungeonInterface()
        {
            if (dungeonPanel == null)
            {
                return;
            }

            RefreshDailyDungeonState();
            if (goldMineRunPolicy.RefreshDailyEntries(
                    goldMineState,
                    DateTimeOffset.UtcNow))
            {
                SaveEquipmentFlowState();
            }
            bool isUnlocked =
                dungeonRunPolicy.IsUnlocked(
                    highestClearedStage);
            int tier = dungeonBattleConfig.CalculateTier(
                highestClearedStage);
            bool isGoldMineUnlocked =
                goldMineRunPolicy.IsUnlocked(
                    highestClearedStage);
            int goldMineTier =
                goldMineBattleConfig.CalculateTier(
                    highestClearedStage);
            StyleSegmentedTab(
                equipmentDungeonModeButton,
                selected: !isGoldMineSelected);
            StyleSegmentedTab(
                goldMineModeButton,
                selected: isGoldMineSelected);
            for (int index = 0;
                 index < dungeonSlotButtons.Length;
                 index++)
            {
                EquipmentSlot slot =
                    AdventurerEquipment.Slots[index];
                bool isSelected =
                    slot == equipmentFlow.SelectedDungeonSlot;
                dungeonSlotButtons[index].gameObject.SetActive(
                    !isGoldMineSelected);
                dungeonSlotButtons[index].interactable =
                    isUnlocked && !dungeonState.hasPendingRun;
                Color slotBackground = !isUnlocked
                    ? HeroLogUiTheme.Disabled
                    : isSelected
                        ? new Color32(255, 244, 206, 255)
                        : HeroLogUiTokens.Paper;
                StyleRoundedButton(
                    dungeonSlotButtons[index],
                    slotBackground);
                Outline slotOutline =
                    dungeonSlotButtons[index].GetComponent<Outline>();
                slotOutline.effectColor = isSelected
                    ? HeroLogUiTokens.Action
                    : HeroLogUiTokens.Line;
                float outlineWidth = isSelected
                    ? HeroLogUiTokens.StrongBorderWidth
                    : HeroLogUiTokens.StandardBorderWidth;
                slotOutline.effectDistance =
                    new Vector2(outlineWidth, -outlineWidth);
                dungeonSlotButtons[index]
                    .GetComponentInChildren<TMP_Text>().text =
                        isSelected
                            ? $"{GetSlotDisplayName(slot)}\n선택됨"
                            : GetSlotDisplayName(slot);
            }

            dungeonTicketIcon.gameObject.SetActive(true);
            dungeonTicketIcon.sprite = isGoldMineSelected
                ? goldMineArtCatalog.EntryIcon
                : dungeonArtCatalog.TicketIcon;
            dungeonResultIcon.sprite = isGoldMineSelected
                ? goldMineArtCatalog.RewardIcon
                : null;
            dungeonResultIcon.gameObject.SetActive(
                isGoldMineSelected);
            goldMinePreviewCard.gameObject.SetActive(
                isGoldMineSelected);
            goldMineCheckpointRoot?.gameObject.SetActive(
                isGoldMineSelected);
            goldMineSafetyCard?.gameObject.SetActive(
                isGoldMineSelected);
            dungeonRuleText?.gameObject.SetActive(
                !isGoldMineSelected);
            dungeonSelectionResultCard?.gameObject.SetActive(
                !isGoldMineSelected);
            dungeonTitleText.text = isGoldMineSelected
                ? "골드 광산"
                : HeroLogDungeonMissionVisualSync
                    .EquipmentDungeonTitle;
            dungeonSelectionText.text = isGoldMineSelected
                ? "SCHEMA v7"
                : $"유적 단계 {tier}";
            if (isGoldMineSelected)
            {
                GoldMineSelectionPresentation presentation =
                    HeroLogMainOfflineGoldMineVisualSync
                        .GetGoldMineSelection(
                            goldMineBattleConfig,
                            goldMineTier,
                            goldMineState.remainingEntries);
                goldMinePreviewText.text =
                    $"GOLD MINE · TIER {presentation.Tier}\n" +
                    "황금빛 채굴 원정\n" +
                    $"광산 단계 {presentation.Tier} · 권장 전투력 " +
                    $"{presentation.RecommendedPower:N0}\n" +
                    $"총 {presentation.TotalGold:N0} 골드";
                for (int index = 0;
                     index < goldMineCheckpointTexts.Length;
                     index++)
                {
                    goldMineCheckpointTexts[index].text =
                        presentation.Checkpoints[index];
                }
                goldMineSafetyText.text = isGoldMineUnlocked
                    ? "완료한 구역까지 보상 저장\n" +
                        "시간 종료·전멸·중단도 마지막 체크포인트 " +
                        "골드를 정산합니다."
                    : "메인 스테이지 15를 클리어하면 " +
                        "골드 광산이 열립니다.";
                dungeonTicketText.text =
                    $"오늘 남은 횟수 {presentation.RemainingEntries} / " +
                    $"{presentation.EntryMaximum}";
                dungeonTierText.text =
                    $"광산 단계 {presentation.Tier}";
                dungeonEnterButton
                    .GetComponentInChildren<TMP_Text>().text =
                    "광산 입장";
                dungeonEnterButton.interactable =
                    isGoldMineUnlocked &&
                    goldMineState.remainingEntries > 0 &&
                    !goldMineState.HasPendingRun;
            }
            else
            {
                string selectedSlotName =
                    GetSlotDisplayName(
                        equipmentFlow.SelectedDungeonSlot);
                dungeonRuleText.text =
                    isUnlocked
                        ? "60초 · 10마리 · 웨이브 간 HP·" +
                            "전투불능·쿨타임 유지\n" +
                            "전멸·시간 종료·중단 시 보상과 " +
                            "입장권 환불 없음"
                        : T(HeroLogTextKey.DungeonLocked);
                dungeonResultText.text = isUnlocked
                    ? HeroLogDungeonMissionVisualSync
                        .GetDungeonSelectionTitle(selectedSlotName) +
                        "\n" +
                        HeroLogDungeonMissionVisualSync
                            .GetDungeonSelectionRule(
                                selectedSlotName)
                    : T(HeroLogTextKey.DungeonLocked);
                dungeonTicketText.text = F(
                    HeroLogTextKey.DungeonTicketRemaining,
                    dungeonState.entryTickets);
                dungeonTierText.text = F(
                    HeroLogTextKey.DungeonTier,
                    tier);
                dungeonEnterButton
                    .GetComponentInChildren<TMP_Text>().text =
                    T(HeroLogTextKey.StartExpedition);
                dungeonEnterButton.interactable =
                    isUnlocked &&
                    dungeonState.entryTickets > 0 &&
                    !dungeonState.hasPendingRun;
            }
            dungeonEnterButton.targetGraphic.color =
                dungeonEnterButton.interactable
                    ? Gold
                    : HeroLogUiTheme.Disabled;
        }

        private void AdvanceEquipmentDungeonBattle(float deltaTime)
        {
            if (AdvanceRepresentativeSkills(
                    deltaTime,
                    SkillBattleContext.EquipmentDungeon,
                    dungeonPartySurvival,
                    dungeonBattle.Outcome ==
                        EquipmentDungeonBattleOutcome.Active))
            {
                return;
            }

            EquipmentDungeonBattleStepResult step =
                dungeonBattle.Advance(
                    deltaTime,
                    GetAliveDungeonPartyDamage());
            if (step.EnemiesDefeated > 0)
            {
                RecordMissionEvent(
                    "monster_killed",
                    step.EnemiesDefeated,
                    $"dungeon-kill:{Guid.NewGuid():N}");
            }
            if (step.PartyAttackCount > 0)
            {
                dungeonBattleMonsterImage.rectTransform.localScale =
                    new Vector3(0.96f, 0.96f, 1f);
            }
            else
            {
                dungeonBattleMonsterImage.rectTransform.localScale =
                    Vector3.one;
            }

            PartySurvivalStepResult survival = default;
            if (step.MonsterAttackCount > 0)
            {
                survival = dungeonPartySurvival.ApplyAttacks(
                    step.MonsterAttackCount,
                    step.MonsterAttackDamage,
                    skillLoadouts.GetForcedTarget(),
                    skillLoadouts.GetIncomingDamageMultiplier);
            }

            if (survival.PartyDefeated)
            {
                dungeonBattle.ReportPartyDefeated();
            }

            if (dungeonBattle.Outcome ==
                EquipmentDungeonBattleOutcome.Cleared)
            {
                CompleteEquipmentDungeon(
                    EquipmentDungeonRunPolicy.ClearResult);
            }
            else if (dungeonBattle.Outcome ==
                EquipmentDungeonBattleOutcome.PartyDefeated)
            {
                CompleteEquipmentDungeon(
                    EquipmentDungeonRunPolicy.PartyDefeatedResult);
            }
            else if (dungeonBattle.Outcome ==
                EquipmentDungeonBattleOutcome.TimedOut)
            {
                CompleteEquipmentDungeon(
                    EquipmentDungeonRunPolicy.TimeoutResult);
            }
        }

        private int GetAliveDungeonPartyDamage()
        {
            int damage = 0;
            AdventurerClass[] deployed =
                party.GetDeployedClasses();
            for (int index = 0; index < deployed.Length; index++)
            {
                AdventurerClass adventurerClass = deployed[index];
                if (dungeonPartySurvival.IsAlive(adventurerClass))
                {
                    damage += party.GetSnapshot(
                        adventurerClass).AttackDamage;
                }
            }

            if (damage > 0)
            {
                PetSnapshot? pet = petCollection?.GetEquippedPet();
                if (pet.HasValue)
                {
                    damage += pet.Value.Attack;
                }
            }

            return Mathf.Max(0, damage);
        }

        private void CompleteEquipmentDungeon(string resultCode)
        {
            string transactionId =
                dungeonState.pendingTransactionId;
            EquipmentAcquisitionResult reward = default;
            bool rewardGranted = false;
            if (resultCode == EquipmentDungeonRunPolicy.ClearResult)
            {
                rewardGranted =
                    equipmentFlow.TryClaimEquipmentDungeonReward(
                        equipmentFlow.SelectedDungeonSlot,
                        dungeonState.pendingTier,
                        transactionId,
                        out reward);
            }
            else
            {
                equipmentFlow.TryRecordRewardTransaction(
                    transactionId);
            }

            if (!dungeonRunPolicy.CommitResult(
                    dungeonState,
                    resultCode))
            {
                return;
            }

            dungeonRunPolicy.RefreshDailyTickets(
                dungeonState,
                DateTimeOffset.UtcNow);
            if (resultCode == EquipmentDungeonRunPolicy.ClearResult)
            {
                RecordMissionEvent(
                    "equipment_dungeon_cleared",
                    1,
                    $"dungeon-clear:{transactionId}",
                    eventWillBeSavedAtomically: true);
                if (rewardGranted)
                {
                    string itemName =
                        GetEquipmentDisplayName(reward.Item);
                    string rewardText = reward.WasDismantled
                        ? F(
                            HeroLogTextKey.EquipmentAutoDismantled,
                            itemName,
                            reward.GainedForgeDust)
                        : $"{HeroLogLocalization.RarityName(reward.Item.Rarity)} " +
                            $"{GetSlotDisplayName(reward.Item.Slot)} · " +
                            itemName;
                    dungeonBattleResultText.text =
                        T(HeroLogTextKey.DungeonClear) +
                        "\n" +
                        rewardText;
                    dungeonResultText.text = rewardText;
                    battleDropLogText.text = rewardText;
                }
                else
                {
                    dungeonBattleResultText.text =
                        T(HeroLogTextKey.DungeonClear) +
                        "\n현재 보유 직업의 보상을 만들 수 없습니다.";
                }
            }
            else
            {
                HideDungeonClearVfx();
                dungeonBattleResultText.text =
                    resultCode ==
                    EquipmentDungeonRunPolicy.PartyDefeatedResult
                        ? T(HeroLogTextKey.DungeonPartyDefeated)
                        : T(HeroLogTextKey.DungeonTimeout);
                dungeonResultText.text =
                    dungeonBattleResultText.text;
            }

            dungeonBattleReturnButton.gameObject.SetActive(true);
            dungeonBattleRetryButton.gameObject.SetActive(true);
            dungeonSkillSection?.gameObject.SetActive(false);
            SetDungeonResultCardExpanded(true);
            dungeonBattleRetryButton.interactable =
                dungeonState.entryTickets > 0;
            dungeonBattleRetryButton.targetGraphic.color =
                dungeonBattleRetryButton.interactable
                    ? Gold
                    : HeroLogUiTheme.Disabled;
            bool saveSucceeded = SaveEquipmentFlowState();
            if (saveSucceeded &&
                resultCode ==
                    EquipmentDungeonRunPolicy.ClearResult &&
                rewardGranted)
            {
                EquipmentItemSnapshot item = reward.Item;
                activeDungeonResultSnapshot =
                    new DungeonResultSnapshot(
                        resultCode,
                        3,
                        dungeonBattle.TimeRemainingSeconds,
                        GetSlotDisplayName(item.Slot),
                        $"{transactionId}:{item.Id}",
                        item.Id,
                        GetEquipmentDisplayName(item),
                        HeroLogLocalization.RarityName(item.Rarity),
                        item.Id,
                        CaptureDungeonPartyHpSnapshot(),
                        bossDead: true,
                        transactionId,
                        saveCoordinator.CurrentData.revision);
                ShowEquipmentDungeonResultOverlay(
                    activeDungeonResultSnapshot.Value,
                    GetEquipmentSprite(
                        item.RequiredClass,
                        (int)item.Slot));
                if (dungeonResultVfxGate.TryPlay(
                        transactionId,
                        transactionCommitted: true,
                        duplicate: false,
                        recovered: false))
                {
                    PlayDungeonClearVfx();
                }
            }
            else if (!saveSucceeded)
            {
                HideDungeonClearVfx();
                HideStepBResultOverlay();
                dungeonBattleResultText.text =
                    "보상 저장에 실패했습니다. 저장 상태를 확인해 주세요.";
            }

            RefreshEquipmentInterface();
        }

        private void PlayDungeonClearVfx()
        {
            if (dungeonClearVfxImage == null ||
                dungeonArtCatalog == null)
            {
                return;
            }

            dungeonClearVfxElapsed = 0f;
            isDungeonClearVfxPlaying = true;
            activeDungeonVfxFrames =
                dungeonArtCatalog.ClearFrames;
            dungeonClearVfxImage.sprite =
                activeDungeonVfxFrames[0];
            dungeonClearVfxImage.gameObject.SetActive(true);
            dungeonClearVfxImage.transform.SetAsLastSibling();
            dungeonBattleReturnButton.transform.SetAsLastSibling();
            dungeonBattleRetryButton.transform.SetAsLastSibling();
        }

        private void HideDungeonClearVfx()
        {
            isDungeonClearVfxPlaying = false;
            dungeonClearVfxElapsed = 0f;
            activeDungeonVfxFrames = Array.Empty<Sprite>();
            if (dungeonClearVfxImage != null)
            {
                dungeonClearVfxImage.gameObject.SetActive(false);
            }
        }

        private void AdvanceDungeonClearVfx(float deltaTime)
        {
            if (!isDungeonClearVfxPlaying ||
                dungeonClearVfxImage == null ||
                activeDungeonVfxFrames.Length == 0)
            {
                return;
            }

            dungeonClearVfxElapsed += Mathf.Max(0f, deltaTime);
            int frameIndex = Mathf.Min(
                activeDungeonVfxFrames.Length - 1,
                Mathf.FloorToInt(dungeonClearVfxElapsed * 12f));
            dungeonClearVfxImage.sprite =
                activeDungeonVfxFrames[frameIndex];
            if (frameIndex ==
                activeDungeonVfxFrames.Length - 1)
            {
                isDungeonClearVfxPlaying = false;
            }
        }

        private void PlayGoldMineRewardVfx(
            GoldMineRewardVfx feedback)
        {
            Sprite[] frames = feedback switch
            {
                GoldMineRewardVfx.Checkpoint =>
                    goldMineArtCatalog.CheckpointFrames,
                GoldMineRewardVfx.Clear =>
                    goldMineArtCatalog.ClearFrames,
                _ => Array.Empty<Sprite>()
            };
            if (frames.Length == 0 || dungeonClearVfxImage == null)
            {
                return;
            }

            activeDungeonVfxFrames = frames;
            dungeonClearVfxElapsed = 0f;
            isDungeonClearVfxPlaying = true;
            dungeonClearVfxImage.sprite = frames[0];
            dungeonClearVfxImage.gameObject.SetActive(true);
            dungeonClearVfxImage.transform.SetAsLastSibling();
            dungeonBattleReturnButton.transform.SetAsLastSibling();
            dungeonBattleRetryButton.transform.SetAsLastSibling();
        }

        private void HoldGoldMineMonsterDeathFrame()
        {
            Sprite[] deathFrames =
                goldMineArtCatalog.GildedGolemDeath;
            if (dungeonBattleMonsterImage != null &&
                deathFrames.Length > 0)
            {
                dungeonBattleMonsterImage.sprite =
                    deathFrames[deathFrames.Length - 1];
            }
        }

        private void SetDungeonResultCardExpanded(bool expanded)
        {
            if (dungeonBattleResultCard == null)
            {
                return;
            }

            if (isGoldMineBattleActive && !expanded)
            {
                SetTopAnchoredRect(
                    dungeonBattleResultCard,
                    474f,
                    44f,
                    0f);
                return;
            }

            dungeonBattleResultCard.anchorMin = new Vector2(
                0.04f,
                expanded ? 0.15f : 0.265f);
            dungeonBattleResultCard.anchorMax = new Vector2(
                0.96f,
                expanded ? 0.305f : 0.31f);
            dungeonBattleResultCard.offsetMin = Vector2.zero;
            dungeonBattleResultCard.offsetMax = Vector2.zero;
        }

        private void RefreshDungeonBattleInterface()
        {
            if (dungeonBattlePanel == null ||
                dungeonBattle == null)
            {
                return;
            }

            float remainingTime = isGoldMineBattleActive
                ? goldMineBattle.TimeRemainingSeconds
                : dungeonBattle.TimeRemainingSeconds;
            int waveNumber = isGoldMineBattleActive
                ? goldMineBattle.WaveNumber
                : dungeonBattle.WaveNumber;
            int enemiesRemaining = isGoldMineBattleActive
                ? goldMineBattle.EnemiesRemaining
                : dungeonBattle.EnemiesRemaining;
            int currentHealth = isGoldMineBattleActive
                ? goldMineBattle.CurrentEnemyHealth
                : dungeonBattle.CurrentEnemyHealth;
            int maximumHealth = isGoldMineBattleActive
                ? goldMineBattle.CurrentEnemyMaxHealth
                : dungeonBattle.CurrentEnemyMaxHealth;
            int waveIndex = isGoldMineBattleActive
                ? goldMineBattle.WaveIndex
                : dungeonBattle.WaveIndex;
            if (isGoldMineBattleActive)
            {
                activeGoldMineActorSnapshot =
                    GoldMineBattleActorSnapshot.Create(
                        goldMineState.pendingRunId,
                        waveNumber,
                        enemiesRemaining);
            }
            EquipmentDungeonWaveConfig wave =
                isGoldMineBattleActive
                    ? goldMineBattle.CurrentWave
                    : dungeonBattle.CurrentWave;
            int seconds = Mathf.CeilToInt(remainingTime);
            GoldMineBattlePresentation goldMinePresentation =
                isGoldMineBattleActive
                    ? HeroLogMainOfflineGoldMineVisualSync
                        .GetGoldMineBattle(
                            waveNumber,
                            goldMineState.pendingClearedWave,
                            goldMineState.pendingCheckpointGold,
                            remainingTime,
                            wave,
                            enemiesRemaining,
                            currentHealth,
                            maximumHealth)
                    : default;
            dungeonBattleTimerText.text = isGoldMineBattleActive
                ? goldMinePresentation.Timer
                : F(
                    HeroLogTextKey.DungeonTimer,
                    seconds / 60,
                    seconds % 60);
            dungeonBattleTimerText.color =
                seconds <= 10 ? Coral : Navy;
            dungeonBattleEyebrowText.text =
                isGoldMineBattleActive
                    ? "골드 광산"
                    : HeroLogDungeonMissionVisualSync
                        .EquipmentDungeonTitle;
            dungeonBattleWaveText.text =
                isGoldMineBattleActive
                    ? goldMinePresentation.Header
                    : waveNumber == 3
                    ? T(HeroLogTextKey.DungeonBossWave) +
                        " · " +
                        F(
                            HeroLogTextKey.DungeonWave,
                            waveNumber)
                    : F(
                        HeroLogTextKey.DungeonWave,
                        waveNumber);

            bool equipmentBoss =
                !isGoldMineBattleActive && waveNumber == 3;
            dungeonBattleEnemyText.text = isGoldMineBattleActive
                ? goldMinePresentation.Actor
                : equipmentBoss
                    ? $"마지막 수호자\n" +
                        $"HP {currentHealth:N0} / {maximumHealth:N0}"
                    : $"{wave.monsterName} · 남은 적 " +
                        $"{enemiesRemaining}/{wave.count}\n" +
                        $"HP {currentHealth:N0}/" +
                        $"{maximumHealth:N0}";
            dungeonBattleEnemyFill.fillAmount =
                maximumHealth <= 0
                    ? 0f
                    : (float)currentHealth /
                        maximumHealth;
            if (isGoldMineBattleActive && waveIndex == 0)
            {
                dungeonBattleMonsterImage.sprite =
                    goldMineArtCatalog.GetFrame(
                        goldMineArtCatalog.GoldSlimeMove,
                        Time.time,
                        GoldMineArtCatalog.GoldSlimeMoveFps,
                        loop: true);
            }
            else if (isGoldMineBattleActive && waveIndex >= 2)
            {
                dungeonBattleMonsterImage.sprite =
                    goldMineArtCatalog.GetFrame(
                        goldMineArtCatalog.GildedGolemMove,
                        Time.time,
                        GoldMineArtCatalog.GildedGolemMoveFps,
                        loop: true);
            }
            else
            {
                dungeonBattleMonsterImage.sprite =
                    waveIndex switch
                    {
                        0 => monsterSprite,
                        1 => acornBanditSprite,
                        _ => forestWardenGolemSprite
                    };
            }
            dungeonBattleMonsterImage.enabled =
                dungeonBattleMonsterImage.sprite != null &&
                (!isGoldMineBattleActive ||
                 activeGoldMineActorSnapshot.ActiveActorCount == 1);
            dungeonBattleActorViewport?.gameObject.SetActive(
                dungeonBattleMonsterImage.enabled);

            RefreshPartyHpGrid(
                dungeonPartyHpCardViews,
                dungeonPartySurvival);
            RefreshSkillBar(
                dungeonSkillButtons,
                dungeonSkillTexts,
                dungeonPartySurvival);
            if (!isGoldMineBattleActive)
            {
                dungeonBattleResultText.text =
                    HeroLogDungeonMissionVisualSync
                        .GetDungeonBattleReward(
                            GetSlotDisplayName(
                                equipmentFlow.SelectedDungeonSlot));
            }
            else
            {
                dungeonBattleResultText.text =
                    goldMinePresentation.Checkpoint;
            }
        }

        private void ReturnToDungeonSelection()
        {
            HideDungeonClearVfx();
            HideStepBResultOverlay();
            isGoldMineBattleActive = false;
            dungeonBattlePanel.gameObject.SetActive(false);
            dungeonPanel.gameObject.SetActive(true);
            RefreshNavigation();
            RefreshDungeonInterface();
        }

        private void RetryEquipmentDungeon()
        {
            HideDungeonClearVfx();
            HideStepBResultOverlay();
            isGoldMineBattleActive = false;
            dungeonBattlePanel.gameObject.SetActive(false);
            dungeonPanel.gameObject.SetActive(true);
            RefreshNavigation();
            RunSelectedDungeon();
        }

        private string[] CaptureDungeonPartyHpSnapshot()
        {
            if (dungeonPartySurvival == null || party == null)
            {
                return Array.Empty<string>();
            }

            AdventurerClass[] deployed = party.GetDeployedClasses();
            string[] snapshot = new string[deployed.Length];
            for (int index = 0; index < deployed.Length; index++)
            {
                AdventurerBattleSnapshot member =
                    dungeonPartySurvival.GetSnapshot(deployed[index]);
                snapshot[index] =
                    $"{GetClassDisplayName(deployed[index])} " +
                    $"{member.CurrentHealth}/{member.MaxHealth}";
            }

            return snapshot;
        }

        private void ShowEquipmentDungeonResultOverlay(
            DungeonResultSnapshot snapshot,
            Sprite rewardSprite)
        {
            dungeonResultTitleText.text = "유적 정복!";
            dungeonResultDescriptionText.text =
                $"선택한 {snapshot.SelectedSlot} 장비 1개 확정";
            dungeonResultRewardText.text =
                $"{snapshot.Rarity} · {snapshot.ItemName}\n" +
                $"{snapshot.SelectedSlot} 장비 획득";
            dungeonResultRewardIcon.sprite = rewardSprite;
            dungeonResultRewardIcon.enabled = rewardSprite != null;
            dungeonResultSecondaryButton
                .GetComponentInChildren<TMP_Text>().text =
                "던전 선택으로";
            dungeonResultPrimaryButton
                .GetComponentInChildren<TMP_Text>().text =
                "다시 도전";
            dungeonResultPrimaryButton.interactable =
                dungeonState.entryTickets > 0;
            ShowStepBResultOverlay();
        }

        private void ShowGoldMineResultOverlay(
            GoldMineResultSnapshot snapshot)
        {
            bool cleared =
                snapshot.ResultCode == GoldMineRunPolicy.ClearResult;
            dungeonResultTitleText.text = cleared
                ? "광맥 확보 완료"
                : snapshot.ResultCode ==
                    GoldMineRunPolicy.PartyDefeatedResult
                    ? "파티 전멸"
                    : "제한 시간 종료";
            dungeonResultDescriptionText.text = snapshot.SecuredGold > 0
                ? cleared
                    ? $"골드 {snapshot.SecuredGold:N0}을 획득했어요."
                    : "완료한 구역 보상으로 골드 " +
                        $"{snapshot.SecuredGold:N0}을 획득했어요."
                : "완료한 채굴 구역이 없어 보상을 획득하지 못했어요.";
            dungeonResultRewardText.text =
                $"채굴 구역 {snapshot.CurrentWave}/3\n" +
                $"확보한 골드 {snapshot.SecuredGold:N0}";
            dungeonResultRewardIcon.sprite =
                goldMineArtCatalog.RewardIcon;
            dungeonResultRewardIcon.enabled =
                dungeonResultRewardIcon.sprite != null;
            dungeonResultSecondaryButton
                .GetComponentInChildren<TMP_Text>().text =
                "던전 선택으로";
            dungeonResultPrimaryButton
                .GetComponentInChildren<TMP_Text>().text =
                "다시 도전";
            dungeonResultPrimaryButton.interactable =
                goldMineState.remainingEntries > 0;
            ShowStepBResultOverlay();
        }

        private void ShowStepBResultOverlay()
        {
            StopLiveCombatVfxForResult();
            dungeonBattleHeaderCard?.gameObject.SetActive(false);
            dungeonBattleEnemyCard?.gameObject.SetActive(false);
            dungeonBattlePartyCard?.gameObject.SetActive(false);
            dungeonBattleResultCard?.gameObject.SetActive(false);
            dungeonSkillSection?.gameObject.SetActive(false);
            dungeonBattleReturnButton?.gameObject.SetActive(false);
            dungeonBattleRetryButton?.gameObject.SetActive(false);
            PositionDungeonVfxForResult(true);
            dungeonResultOverlay?.gameObject.SetActive(true);
            dungeonResultOverlay?.SetAsLastSibling();
        }

        private void StopLiveCombatVfxForResult()
        {
            projectileProgress = 1f;
            mageAttackTimeRemaining = 0f;
            mageStarlightBurstTimeRemaining = 0f;
            rogueAttackTimeRemaining = 0f;
            rogueTwinDaggerTrailTimeRemaining = 0f;
            rogueShadowAssaultTimeRemaining = 0f;
            rogueSmokeStepTimeRemaining = 0f;
            if (arrowImage != null) arrowImage.enabled = false;
            if (mageMagicBoltImage != null)
                mageMagicBoltImage.enabled = false;
            if (mageStarlightBurstImage != null)
                mageStarlightBurstImage.enabled = false;
            if (rogueTwinDaggerTrailImage != null)
                rogueTwinDaggerTrailImage.enabled = false;
            if (rogueShadowAssaultImage != null)
                rogueShadowAssaultImage.enabled = false;
            if (rogueSmokeStepImage != null)
                rogueSmokeStepImage.enabled = false;
        }

        private void HideStepBResultOverlay()
        {
            dungeonResultOverlay?.gameObject.SetActive(false);
            PositionDungeonVfxForResult(false);
            dungeonBattleHeaderCard?.gameObject.SetActive(true);
            dungeonBattleEnemyCard?.gameObject.SetActive(true);
            dungeonBattlePartyCard?.gameObject.SetActive(true);
            dungeonBattleResultCard?.gameObject.SetActive(true);
            activeDungeonResultSnapshot = null;
            activeGoldMineResultSnapshot = null;
        }

        private void PositionDungeonVfxForResult(bool resultLayout)
        {
            if (dungeonClearVfxImage == null)
            {
                return;
            }

            RectTransform rect = dungeonClearVfxImage.rectTransform;
            rect.anchorMin = resultLayout
                ? new Vector2(0.32f, 0.72f)
                : new Vector2(0.26f, 0.42f);
            rect.anchorMax = resultLayout
                ? new Vector2(0.68f, 0.94f)
                : new Vector2(0.74f, 0.68f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private void BuildOfflinePanel(RectTransform safeArea)
        {
            offlineOverlay = CreateImage(
                "OfflineRewardOverlay",
                safeArea,
                new Color32(24, 34, 48, 179),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            offlineOverlay.GetComponent<Image>().raycastTarget = true;
            offlinePanel = CreateImage(
                "OfflineRewardPanel",
                offlineOverlay,
                HeroLogUiTokens.Paper,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            offlinePanel.sizeDelta = new Vector2(
                HeroLogMainOfflineGoldMineVisualSync.OfflineModalWidth,
                576f);
            offlinePanel.GetComponent<Image>().raycastTarget = true;
            StyleRoundedPanel(
                offlinePanel,
                HeroLogUiTokens.Paper,
                HeroLogUiTokens.Ink,
                addShadow: true);

            CreateText(
                "OfflineEyebrow",
                offlinePanel,
                "WELCOME BACK",
                HeroLogUiTheme.CaptionSize,
                Coral,
                TextAnchor.MiddleLeft,
                new Vector2(0.06f, 0.91f),
                new Vector2(0.70f, 0.97f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            Button closeButton = CreateButton(
                "OfflineClose",
                offlinePanel,
                "×",
                HeroLogUiTokens.Paper,
                HeroLogUiTokens.Ink,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-56f, -56f),
                new Vector2(-12f, -12f));
            StyleSecondaryButton(closeButton);
            closeButton.onClick.AddListener(HideOfflineReward);
            CreateText(
                "OfflineTitle",
                offlinePanel,
                T(HeroLogTextKey.OfflineTitle),
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.06f, 0.81f),
                new Vector2(0.90f, 0.90f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            offlineDescriptionText = CreateText(
                "OfflineDescription",
                offlinePanel,
                F(HeroLogTextKey.OfflineDescription, 0, 0),
                HeroLogUiTheme.BodySize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleLeft,
                new Vector2(0.06f, 0.73f),
                new Vector2(0.94f, 0.81f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);

            offlineGoldText = CreateOfflineRewardCard(
                "OfflineGold",
                offlinePanel,
                "G",
                HeroLogUiTokens.Action,
                "골드 0",
                new Vector2(0.06f, 0.56f),
                new Vector2(0.49f, 0.71f));
            offlineExperienceText = CreateOfflineRewardCard(
                "OfflineExperience",
                offlinePanel,
                "XP",
                HeroLogUiTokens.Sky,
                "경험치 0",
                new Vector2(0.51f, 0.56f),
                new Vector2(0.94f, 0.71f));
            offlineEquipmentText = CreateOfflineRewardCard(
                "OfflineEquipment",
                offlinePanel,
                "EQ",
                HeroLogUiTokens.Violet,
                "장비 0개",
                new Vector2(0.06f, 0.39f),
                new Vector2(0.49f, 0.54f));
            offlineDismantleText = CreateOfflineRewardCard(
                "OfflineDismantle",
                offlinePanel,
                "FX",
                HeroLogUiTokens.Success,
                "자동 분해 0개",
                new Vector2(0.51f, 0.39f),
                new Vector2(0.94f, 0.54f));

            offlineSmartDropText = CreateText(
                "OfflineSmartDrop",
                offlinePanel,
                "스마트 드롭 적용\n출전 직업 장비 0개 · 다른 보유 직업 장비 0개",
                HeroLogUiTheme.CaptionSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleCenter,
                new Vector2(0.06f, 0.26f),
                new Vector2(0.94f, 0.37f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            offlineClaimButton = CreateButton(
                "OfflineClaim",
                offlinePanel,
                T(HeroLogTextKey.ClaimOfflineRecord),
                Gold,
                Navy,
                new Vector2(0.06f, 0.115f),
                new Vector2(0.94f, 0.205f),
                Vector2.zero,
                Vector2.zero);
            StylePrimaryButton(offlineClaimButton);
            offlineClaimButton.onClick.AddListener(HideOfflineReward);
            CreateText(
                "OfflineCapNote",
                offlinePanel,
                "최대 12시간까지 자동 사냥 보상이 쌓입니다.",
                HeroLogUiTheme.CaptionSize,
                HeroLogUiTokens.Secondary,
                TextAnchor.MiddleCenter,
                new Vector2(0.06f, 0.04f),
                new Vector2(0.94f, 0.10f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            offlineOverlay.gameObject.SetActive(false);
        }

        private TMP_Text CreateOfflineRewardCard(
            string name,
            Transform parent,
            string iconLabel,
            Color iconColor,
            string value,
            Vector2 anchorMin,
            Vector2 anchorMax)
        {
            RectTransform card = CreateImage(
                name,
                parent,
                Color.white,
                anchorMin,
                anchorMax,
                Vector2.zero,
                Vector2.zero);
            StylePaperCard(card, important: false);
            RectTransform iconTile = CreateImage(
                "Icon",
                card,
                iconColor,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            iconTile.sizeDelta = Vector2.one * 40f;
            iconTile.anchoredPosition = new Vector2(26f, 0f);
            StyleRoundedPanel(
                iconTile,
                iconColor,
                HeroLogUiTokens.Ink,
                addShadow: false);
            CreateText(
                "IconLabel",
                iconTile,
                iconLabel,
                HeroLogUiTheme.LabelSize,
                HeroLogUiTokens.Ink,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            return CreateText(
                "Value",
                card,
                value,
                HeroLogUiTheme.BodySize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.36f, 0f),
                Vector2.one,
                new Vector2(3f, 4f),
                new Vector2(-6f, -4f),
                FontStyle.Bold);
        }

        private void ShowOfflineReward(
            OfflineEquipmentReward reward)
        {
            OfflineRewardPresentation presentation =
                HeroLogMainOfflineGoldMineVisualSync.GetOfflineReward(
                    reward,
                    party.GetDeployedClasses());
            offlineDescriptionText.text =
                $"꺼져 있는 동안 {presentation.Duration}의 기록이 쌓였습니다.";
            offlineGoldText.text = presentation.Gold;
            offlineExperienceText.text = presentation.Experience;
            offlineEquipmentText.text = presentation.Equipment;
            offlineDismantleText.text = presentation.Dismantle;
            offlineSmartDropText.text = presentation.SmartDrop;
            offlineOverlay.gameObject.SetActive(true);
            offlineOverlay.SetAsLastSibling();
        }

        private void HideOfflineReward()
        {
            offlineOverlay.gameObject.SetActive(false);
            SaveEquipmentFlowState();
        }

        public void ShowBattleDropPreviewForCapture()
        {
            ShowAdventureView();
            battleDropLogText.text =
                "레어 구름 워커 획득 · 스마트 드롭 적용";
            battleDropIcon.sprite = GetSpriteAt(
                equipmentSlotSprites,
                (int)EquipmentSlot.Boots);
            battleDropIcon.enabled = battleDropIcon.sprite != null;
            battleDropFrame.sprite = GetSpriteAt(
                equipmentRarityFrameSprites,
                (int)EquipmentRarity.Rare);
            battleDropFrame.enabled = battleDropFrame.sprite != null;
        }

        public string ShowMainShellPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            highestClearedStage = 41;
            simulation.RestoreStage(41);
            gold = 53172;
            diamonds = 320;
            ShowBattleDropPreviewForCapture();
            RefreshInterface();
            AnimateBattle();
            return "screen=01,tab=adventure,party=4,shell=c1";
        }

        public string ShowPetGrowthShellPreviewForCapture()
        {
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            gold = 53172;
            diamonds = 320;
            string state = ShowPetGrowthPreviewForCapture();
            RefreshInterface();
            return $"screen=11,{state},shell=c1";
        }

        public string ShowEquipmentDungeonShellPreviewForCapture()
        {
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            gold = 53172;
            diamonds = 320;
            ShowDungeonPreviewForCapture();
            SelectDungeonMode(false);
            RefreshInterface();
            return "screen=16,mode=equipment,tab=dungeon,shell=c1";
        }

        public string ShowMissionShellPreviewForCapture()
        {
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            gold = 53172;
            diamonds = 320;
            ShowAdventureView();
            string state = ShowMissionDailyPreviewForCapture();
            RefreshInterface();
            return $"screen=20,{state},tab=adventure,shell=c1";
        }

        public string ShowMageGrowthShellPreviewForCapture()
        {
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            gold = 53172;
            diamonds = 320;
            string state = ShowMageGrowthPreviewForCapture();
            RefreshInterface();
            return $"screen=24,{state},tab=growth,shell=c1";
        }

        public string ShowGoldMineShellPreviewForCapture()
        {
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            gold = 53172;
            diamonds = 320;
            string state = ShowGoldMineSelectionPreviewForCapture();
            RefreshInterface();
            return $"screen=33,{state},tab=dungeon,shell=c1";
        }

        public void ShowDungeonPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            ShowDungeonView();
            highestClearedStage = Mathf.Max(
                highestClearedStage,
                10);
            equipmentFlow.SelectedDungeonSlot =
                EquipmentSlot.Boots;
            dungeonState.selectedSlot =
                (int)EquipmentSlot.Boots;
            dungeonResultText.text =
                "신발 슬롯 선택됨 · 레어 이상";
            RefreshDungeonInterface();
        }

        public string ShowEquipmentDungeonBattlePreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            highestClearedStage = Mathf.Max(
                highestClearedStage,
                10);
            isGrowthView = false;
            isEquipmentView = false;
            isDungeonView = true;
            isGoldMineBattleActive = false;
            ApplyDungeonBattleContentLayout(goldMine: false);
            dungeonPartySurvival =
                new PartySurvivalSimulation(
                    PartySurvivalConfigData.Load(),
                    GetDeployedAdventurerSnapshots());
            dungeonBattle.Start(
                dungeonBattleConfig.CalculateTier(
                    highestClearedStage));
            while (dungeonBattle.WaveIndex == 0 &&
                dungeonBattle.IsRunning)
            {
                dungeonBattle.Advance(0.55f, int.MaxValue);
            }
            dungeonBattle.Advance(0.8f, 0);
            while (dungeonBattle.WaveIndex == 1 &&
                dungeonBattle.IsRunning)
            {
                dungeonBattle.Advance(0.55f, int.MaxValue);
            }
            dungeonBattle.Advance(0.8f, 0);
            dungeonBattleBackgroundImage.sprite =
                dungeonArtCatalog.BattleBackground;
            dungeonBattleEyebrowText.text =
                T(HeroLogTextKey.DungeonTitle);
            dungeonBattleResultText.text =
                F(
                    HeroLogTextKey.DungeonReward,
                    GetSlotDisplayName(
                        equipmentFlow.SelectedDungeonSlot));
            HideDungeonClearVfx();
            dungeonSkillSection?.gameObject.SetActive(true);
            SetDungeonResultCardExpanded(false);
            dungeonBattleReturnButton.gameObject.SetActive(false);
            dungeonBattleRetryButton.gameObject.SetActive(false);
            battlefieldRoot.gameObject.SetActive(false);
            battleSkillSection?.gameObject.SetActive(false);
            growthPanel.gameObject.SetActive(false);
            equipmentPanel.gameObject.SetActive(false);
            dungeonPanel.gameObject.SetActive(false);
            dungeonBattlePanel.gameObject.SetActive(true);
            dungeonBattlePanel.SetAsLastSibling();
            bottomNavigationRoot?.gameObject.SetActive(true);
            BringShellToFront();
            RefreshNavigation();
            RefreshDungeonBattleInterface();
            return
                $"dungeon=tier{dungeonBattle.Tier}," +
                $"wave={dungeonBattle.WaveNumber}/3," +
                $"time={dungeonBattle.TimeRemainingSeconds:0.0}";
        }

        public string ShowEquipmentDungeonResultPreviewForCapture()
        {
            ShowEquipmentDungeonBattlePreviewForCapture();
            activeDungeonResultSnapshot =
                new DungeonResultSnapshot(
                    EquipmentDungeonRunPolicy.ClearResult,
                    3,
                    11.4f,
                    "신발",
                    "capture:dungeon:eq_boots_cloud",
                    "eq_boots_cloud",
                    "구름 워커",
                    "레어",
                    "eq_boots_cloud",
                    CaptureDungeonPartyHpSnapshot(),
                    true,
                    "capture:dungeon",
                    saveCoordinator.CurrentData.revision);
            ShowEquipmentDungeonResultOverlay(
                activeDungeonResultSnapshot.Value,
                GetEquipmentSprite(
                    AdventurerClass.Archer,
                    (int)EquipmentSlot.Boots));
            dungeonClearVfxImage.sprite =
                dungeonArtCatalog.ClearFrames[
                    EquipmentDungeonArtCatalog.ClearFrameCount - 1];
            dungeonClearVfxImage.gameObject.SetActive(true);
            dungeonClearVfxImage.transform.SetAsLastSibling();
            return "dungeon=result-clear,reward=rare-boots";
        }

        public string ShowGoldMineSelectionPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            highestClearedStage = Mathf.Max(
                highestClearedStage,
                35);
            goldMineState.lastResetUtcDay =
                DateTimeOffset.UtcNow.UtcDateTime.ToString(
                    "yyyy-MM-dd");
            goldMineState.remainingEntries = 2;
            goldMineState.pendingRunId = string.Empty;
            isGoldMineSelected = true;
            isGoldMineBattleActive = false;
            ShowDungeonView();
            dungeonResultText.text =
                "광산 단계 3 · 총 12,000 골드 · 입장 가능";
            RefreshDungeonInterface();
            return "gold-mine=selection,tier=3,entries=2";
        }

        public string ShowGoldMineEntryPreviewForCapture()
        {
            ShowGoldMineSelectionPreviewForCapture();
            ShowGoldMineEntryConfirmation();
            return "gold-mine=entry-confirm,tier=3";
        }

        public string ShowGoldMineBattlePreviewForCapture()
        {
            ShowGoldMineSelectionPreviewForCapture();
            dungeonPartySurvival =
                new PartySurvivalSimulation(
                    PartySurvivalConfigData.Load(),
                    GetDeployedAdventurerSnapshots());
            goldMineBattle.Start(3);
            skillLoadouts.ResetRuntime();
            while (goldMineBattle.WaveIndex == 0 &&
                goldMineBattle.IsRunning)
            {
                goldMineBattle.Advance(
                    0.55f,
                    int.MaxValue);
            }
            goldMineBattle.Advance(0.8f, 0);
            while (goldMineBattle.WaveIndex == 1 &&
                goldMineBattle.IsRunning)
            {
                goldMineBattle.Advance(
                    0.55f,
                    int.MaxValue);
            }
            goldMineBattle.Advance(0.8f, 0);
            goldMineState.pendingRunId =
                "capture:gold-mine";
            goldMineState.pendingTier = 3;
            goldMineState.pendingStartedAtUtc =
                DateTimeOffset.UtcNow.UtcDateTime.ToString("O");
            goldMineState.pendingClearedWave = 2;
            goldMineState.pendingCheckpointGold =
                goldMineBattleConfig.GetCheckpointGold(3, 2);
            isGoldMineBattleActive = true;
            ApplyDungeonBattleContentLayout(goldMine: true);
            dungeonBattleBackgroundImage.sprite =
                goldMineArtCatalog.BattleBackground;
            dungeonBattleEyebrowText.text = "골드 광산 · DAILY DUNGEON";
            dungeonBattleResultText.text =
                "채굴 구역 2/3 완료 · 확보한 골드 6,600";
            HideDungeonClearVfx();
            dungeonSkillSection?.gameObject.SetActive(true);
            SetDungeonResultCardExpanded(false);
            dungeonBattleReturnButton.gameObject.SetActive(false);
            dungeonBattleRetryButton.gameObject.SetActive(false);
            battlefieldRoot.gameObject.SetActive(false);
            battleSkillSection?.gameObject.SetActive(false);
            growthPanel.gameObject.SetActive(false);
            equipmentPanel.gameObject.SetActive(false);
            dungeonPanel.gameObject.SetActive(false);
            dungeonBattlePanel.gameObject.SetActive(true);
            dungeonBattlePanel.SetAsLastSibling();
            bottomNavigationRoot?.gameObject.SetActive(true);
            BringShellToFront();
            RefreshNavigation();
            RefreshDungeonBattleInterface();
            return "gold-mine=battle,tier=3,wave=3,secured=6600";
        }

        public string ShowGoldMinePartialResultPreviewForCapture()
        {
            ShowGoldMineBattlePreviewForCapture();
            goldMineState.pendingClearedWave = 2;
            goldMineState.pendingCheckpointGold =
                goldMineBattleConfig.GetCheckpointGold(3, 2);
            activeGoldMineResultSnapshot =
                new GoldMineResultSnapshot(
                    GoldMineRunPolicy.TimeoutResult,
                    3,
                    2,
                    6600,
                    0f,
                    CaptureDungeonPartyHpSnapshot(),
                    false,
                    "capture:gold-mine:partial",
                    saveCoordinator.CurrentData.revision);
            ShowGoldMineResultOverlay(
                activeGoldMineResultSnapshot.Value);
            return "gold-mine=result-timeout,wave=2,reward=6600";
        }

        public string ShowGoldMineClearPreviewForCapture()
        {
            ShowGoldMineBattlePreviewForCapture();
            goldMineState.pendingClearedWave = 3;
            goldMineState.pendingCheckpointGold =
                goldMineBattleConfig.GetCheckpointGold(3, 3);
            activeGoldMineResultSnapshot =
                new GoldMineResultSnapshot(
                    GoldMineRunPolicy.ClearResult,
                    3,
                    3,
                    12000,
                    0f,
                    CaptureDungeonPartyHpSnapshot(),
                    true,
                    "capture:gold-mine:clear",
                    saveCoordinator.CurrentData.revision);
            ShowGoldMineResultOverlay(
                activeGoldMineResultSnapshot.Value);
            dungeonClearVfxImage.sprite =
                goldMineArtCatalog.ClearFrames[
                    GoldMineArtCatalog.ClearFrameCount - 1];
            dungeonClearVfxImage.gameObject.SetActive(true);
            HoldGoldMineMonsterDeathFrame();
            dungeonClearVfxImage.transform.SetAsLastSibling();
            return "gold-mine=result-clear,wave=3,reward=12000";
        }

        private void HideTransientPanelsForCapture()
        {
            isBossVictoryTransition = false;
            bossBattle.Reset();
            ClearCombatResult();
            saveStatusPanel?.gameObject.SetActive(false);
            offlineOverlay?.gameObject.SetActive(false);
            petGachaResultOverlay?.gameObject.SetActive(false);
            missionOverlay?.gameObject.SetActive(false);
            skillInfoOverlay?.gameObject.SetActive(false);
            mageRecruitmentOverlay?.gameObject.SetActive(false);
            combatResultOverlayRoot?.gameObject.SetActive(false);
            goldMineConfirmOverlay?.gameObject.SetActive(false);
            HideStepBResultOverlay();
            dungeonBattlePanel?.gameObject.SetActive(false);
        }

        public string ShowMageRecruitmentPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetMageCaptureState(
                isUnlocked: false,
                level: 1);
            highestClearedStage = 20;
            gold = Mathf.Max(gold, 10000);
            ShowGrowthView();
            ShowMageRecruitmentOverlay();
            return "mage=recruitment,stage=20,warrior=true,gold=10000";
        }

        public string ShowMageGrowthPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetMageCaptureState(
                isUnlocked: true,
                level: 15);
            selectedGrowthClass = AdventurerClass.Mage;
            ShowGrowthView();
            SelectGrowthTab(false);
            SelectGrowthSkillSubtab(false);
            RefreshGrowthInterface();
            return "mage=growth,level=15,party-slot=3";
        }

        public string ShowMageEquipmentPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetMageCaptureState(
                isUnlocked: true,
                level: 15);
            string[] mageEquipmentIds =
            {
                "eqp.mage.starter.weapon",
                "eqp.mage.starter.offhand",
                "eqp.mage.starter.hat",
                "eqp.mage.starter.top",
                "eqp.mage.starter.bottom",
                "eqp.mage.starter.gloves",
                "eqp.mage.starter.shoes",
                "eqp.mage.starter.necklace",
                "eqp.mage.starter.ring"
            };
            for (int index = 0;
                 index < mageEquipmentIds.Length;
                 index++)
            {
                party.GrantEquipment(
                    mageEquipmentIds[index],
                    EquipmentRarity.Rare);
                party.TryEquip(
                    AdventurerClass.Mage,
                    mageEquipmentIds[index]);
            }
            selectedEquipmentClass = AdventurerClass.Mage;
            ShowEquipmentView();
            RefreshEquipmentInterface();
            return "mage=equipment,owned=9,equipped=all";
        }

        public string ShowMageSkillPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetMageCaptureState(
                isUnlocked: true,
                level: 15);
            selectedGrowthClass = AdventurerClass.Mage;
            ShowGrowthView();
            SelectGrowthTab(false);
            SelectGrowthSkillSubtab(true);
            RefreshGrowthInterface();
            RefreshGrowthSkillPanel();
            SelectGrowthSkill(1);
            return "mage=skills,level=15,comet-focus=compare";
        }

        public string ShowMageBattlePreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetMageCaptureState(
                isUnlocked: true,
                level: 15);
            highestClearedStage = 20;
            simulation.RestoreStage(21);
            ShowAdventureView();
            RefreshInterface();
            AnimateBattle();
            return "mage=battle,stage=3-1,deployed=true,skill=starlight-burst";
        }

        public string PrepareMageAttackMotionPreviewForCapture()
        {
            string state = ShowMageBattlePreviewForCapture();
            projectileTargetId = firstMonster.Id;
            projectileProgress = 1f;
            mageAttackTimeRemaining =
                MageArtCatalog.AttackFrameCount /
                MageArtCatalog.AttackFramesPerSecond;
            mageAttackVisualTimeline.Begin();
            mageCaptureImpactVfxStarted = false;
            AnimateBattle();
            return state + ",motion=attack-bolt-hit";
        }

        public void AdvanceMageAttackMotionPreviewForCapture(
            float combatDeltaTime)
        {
            mageAttackTimeRemaining = Mathf.Max(
                0f,
                mageAttackTimeRemaining - combatDeltaTime);
            mageAttackVisualTimeline.Advance(combatDeltaTime);
            if (mageAttackVisualTimeline.ImpactRaised &&
                !mageCaptureImpactVfxStarted)
            {
                mageCaptureImpactVfxStarted = true;
                firstMonster.HitPulse = 1f;
                mageStarlightBurstTimeRemaining =
                    MageArtCatalog.StarlightBurstFrameCount /
                    MageArtCatalog.VfxFramesPerSecond;
            }
            else
            {
                mageStarlightBurstTimeRemaining = Mathf.Max(
                    0f,
                    mageStarlightBurstTimeRemaining -
                    combatDeltaTime);
            }
            AnimateBattle();
        }

        private void SetMageCaptureState(
            bool isUnlocked,
            int level)
        {
            AdventurerPartySaveData data =
                party.CapturePartyState();
            for (int index = 0;
                 index < data.adventurers.Length;
                 index++)
            {
                AdventurerProgressSaveRecord record =
                    data.adventurers[index];
                if (record.adventurerClass ==
                    AdventurerClass.Warrior.ToString())
                {
                    record.isUnlocked = true;
                    record.isDeployed = true;
                }
                else if (record.adventurerClass ==
                         AdventurerClass.Mage.ToString())
                {
                    record.isUnlocked = isUnlocked;
                    record.isDeployed = isUnlocked;
                    record.level = Mathf.Clamp(
                        level,
                        1,
                        AdventurerParty.MaximumLevel);
                    record.formationPosition =
                        PartyFormationPosition.Back.ToString();
                }
            }

            party.RestorePartyState(data);
            skillLoadouts.Restore(
                skillLoadouts.Capture(),
                party);
            SynchronizePartySurvival();
            mageJoinReveal = 1f;
        }

        public string ShowRogueRecruitmentPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetRogueCaptureState(
                isUnlocked: false,
                level: 1);
            highestClearedStage = 40;
            gold = Mathf.Max(gold, 30000);
            ShowGrowthView();
            ShowRogueRecruitmentOverlay();
            return "rogue=recruitment,stage=40,mage=true,gold=30000";
        }

        public string ShowRogueGrowthPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            selectedGrowthClass = AdventurerClass.Rogue;
            ShowGrowthView();
            SelectGrowthTab(false);
            SelectGrowthSkillSubtab(false);
            RefreshGrowthInterface();
            return "rogue=growth,level=15,party-slot=4";
        }

        public string ShowRogueEquipmentPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            string[] rogueEquipmentIds =
            {
                "eqp.rogue.starter.weapon",
                "eqp.rogue.starter.offhand",
                "eqp.rogue.starter.hat",
                "eqp.rogue.starter.top",
                "eqp.rogue.starter.bottom",
                "eqp.rogue.starter.gloves",
                "eqp.rogue.starter.shoes",
                "eqp.rogue.starter.necklace",
                "eqp.rogue.starter.ring"
            };
            for (int index = 0;
                 index < rogueEquipmentIds.Length;
                 index++)
            {
                party.GrantEquipment(
                    rogueEquipmentIds[index],
                    EquipmentRarity.Rare);
                party.TryEquip(
                    AdventurerClass.Rogue,
                    rogueEquipmentIds[index]);
            }
            selectedEquipmentClass = AdventurerClass.Rogue;
            ShowEquipmentView();
            RefreshEquipmentInterface();
            return "rogue=equipment,owned=9,equipped=all";
        }

        public string ShowRogueSkillPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            selectedGrowthClass = AdventurerClass.Rogue;
            ShowGrowthView();
            SelectGrowthTab(false);
            SelectGrowthSkillSubtab(true);
            RefreshGrowthInterface();
            RefreshGrowthSkillPanel();
            SelectGrowthSkill(1);
            return "rogue=skills,level=15,smoke-step=compare";
        }

        public string ShowRogueBattlePreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            highestClearedStage = 40;
            simulation.RestoreStage(41);
            ShowAdventureView();
            RefreshInterface();
            AnimateBattle();
            return "rogue=battle,stage=5-1,deployed=true,skill=shadow-assault";
        }

        public string PrepareRogueAttackMotionPreviewForCapture()
        {
            string state = ShowRogueBattlePreviewForCapture();
            StartRogueAttackVisual(firstMonster.Id);
            AnimateBattle();
            return state + ",motion=attack-two-hit";
        }

        public void AdvanceRogueAttackMotionPreviewForCapture(
            float combatDeltaTime)
        {
            AdvanceRogueVisualTimers(combatDeltaTime);
            AnimateBattle();
        }

        private void SetRogueCaptureState(
            bool isUnlocked,
            int level)
        {
            AdventurerPartySaveData data =
                party.CapturePartyState();
            for (int index = 0;
                 index < data.adventurers.Length;
                 index++)
            {
                AdventurerProgressSaveRecord record =
                    data.adventurers[index];
                if (record.adventurerClass ==
                    AdventurerClass.Warrior.ToString())
                {
                    record.isUnlocked = true;
                    record.isDeployed = true;
                    record.formationPosition =
                        PartyFormationPosition.Front.ToString();
                }
                else if (record.adventurerClass ==
                         AdventurerClass.Mage.ToString())
                {
                    record.isUnlocked = true;
                    record.isDeployed = true;
                    record.formationPosition =
                        PartyFormationPosition.Back.ToString();
                }
                else if (record.adventurerClass ==
                         AdventurerClass.Rogue.ToString())
                {
                    record.isUnlocked = isUnlocked;
                    record.isDeployed = isUnlocked;
                    record.level = Mathf.Clamp(
                        level,
                        1,
                        AdventurerParty.MaximumLevel);
                    record.formationPosition =
                        PartyFormationPosition.Front.ToString();
                }
            }

            party.RestorePartyState(data);
            skillLoadouts.Restore(
                skillLoadouts.Capture(),
                party);
            SynchronizePartySurvival();
            warriorJoinReveal = 1f;
            mageJoinReveal = 1f;
            rogueJoinReveal = 1f;
        }

        public string ShowMissionLockedPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            highestClearedStage = 2;
            missions.Restore(
                new MissionSaveData(),
                DateTimeOffset.UtcNow);
            isMissionAchievementTab = false;
            ShowMissionOverlay();
            NormalizeMissionOverlayForCapture();
            return "missions=locked,stage=2";
        }

        public string ShowMissionDailyPreviewForCapture()
        {
            PrepareMissionCaptureProgress();
            isMissionAchievementTab = false;
            ShowMissionOverlay();
            NormalizeMissionOverlayForCapture();
            return
                $"missions=daily,activity={missions.ActivityPoints}," +
                $"claimable={missions.GetClaimableCount(highestClearedStage)}";
        }

        public string ShowMissionDailyScrolledPreviewForCapture()
        {
            string state = ShowMissionDailyPreviewForCapture();
            if (missionDailyListScroll != null)
            {
                missionDailyListScroll.StopMovement();
                missionDailyListScroll.enabled = false;
                missionDailyListScroll.content.anchoredPosition =
                    new Vector2(0f, 220f);
            }
            RestoreMissionFixedChrome();
            Canvas.ForceUpdateCanvases();
            return state + ",scroll=list-bottom,chrome=fixed";
        }

        public string ShowMissionAchievementPreviewForCapture()
        {
            PrepareMissionCaptureProgress();
            isMissionAchievementTab = true;
            missionAchievementFilter = "all";
            ShowMissionOverlay();
            NormalizeMissionOverlayForCapture();
            return
                $"missions=achievement,claimable=" +
                $"{missions.GetClaimableCount(highestClearedStage)}";
        }

        public string ShowMissionClaimFeedbackPreviewForCapture()
        {
            PrepareMissionCaptureProgress();
            isMissionAchievementTab = false;
            ShowMissionOverlay();
            NormalizeMissionOverlayForCapture();
            missionClaimFeedbackText.text =
                HeroLogDungeonMissionVisualSync
                    .MissionClaimFeedback +
                "\n골드 1,000";
            PlayMissionClaimVfx();
            missionStatusText.text = string.Empty;
            missionClaimAllButton?.transform.SetAsLastSibling();
            AdvanceMissionClaimVfx(
                3f / MissionArtCatalog.ClaimFramesPerSecond);
            return "missions=claim-feedback,frame=3,instances=1";
        }

        private void NormalizeMissionOverlayForCapture()
        {
            RestoreMissionFixedChrome();

            ScrollRect[] listScrolls =
            {
                missionDailyListScroll,
                missionAchievementListScroll
            };
            for (int index = 0; index < listScrolls.Length; index++)
            {
                if (listScrolls[index] == null)
                {
                    continue;
                }
                listScrolls[index].StopMovement();
                listScrolls[index].verticalNormalizedPosition = 1f;
            }

            Canvas.ForceUpdateCanvases();
        }

        private void RestoreMissionFixedChrome()
        {
            if (missionCardRoot != null)
            {
                missionCardRoot.anchorMin =
                    new Vector2(0.5f, 0.5f);
                missionCardRoot.anchorMax =
                    new Vector2(0.5f, 0.5f);
                missionCardRoot.pivot =
                    new Vector2(0.5f, 0.5f);
                missionCardRoot.anchoredPosition = Vector2.zero;
                missionCardRoot.sizeDelta =
                    new Vector2(350f, 730f);
            }

            if (missionDailyRoot != null)
            {
                missionDailyRoot.anchorMin =
                    new Vector2(0.04f, 0.04f);
                missionDailyRoot.anchorMax =
                    new Vector2(0.96f, 0.72f);
                missionDailyRoot.offsetMin = Vector2.zero;
                missionDailyRoot.offsetMax = Vector2.zero;
            }

            if (missionAchievementRoot != null)
            {
                missionAchievementRoot.anchorMin =
                    new Vector2(0.04f, 0.04f);
                missionAchievementRoot.anchorMax =
                    new Vector2(0.96f, 0.72f);
                missionAchievementRoot.offsetMin = Vector2.zero;
                missionAchievementRoot.offsetMax = Vector2.zero;
            }
        }

        private void PrepareMissionCaptureProgress()
        {
            HideTransientPanelsForCapture();
            highestClearedStage = 10;
            DateTimeOffset now = DateTimeOffset.UtcNow;
            missions.Restore(new MissionSaveData(), now);
            RecordMissionCaptureEvent(
                "monster_killed",
                850,
                "capture:monster");
            RecordMissionCaptureEvent(
                "main_stage_cleared",
                9,
                "capture:stage");
            RecordMissionCaptureEvent(
                "boss_defeated",
                1,
                "capture:boss");
            RecordMissionCaptureEvent(
                "equipment_dungeon_cleared",
                7,
                "capture:dungeon");
            RecordMissionCaptureEvent(
                "equipment_enhanced",
                18,
                "capture:enhance");
            RecordMissionCaptureEvent(
                "rare_equipment_obtained",
                12,
                "capture:rare");
            RecordMissionCaptureEvent(
                "unique_pets_owned",
                6,
                "capture:pets",
                useMaximum: true);
            RecordMissionCaptureEvent(
                "growth_level_up",
                18,
                "capture:growth");
            RecordMissionCaptureEvent(
                "offline_reward_claimed",
                1,
                "capture:offline");
            missions.ClaimDailyMission(
                "daily_main_stage_clear_5",
                highestClearedStage,
                now);
            missions.ClaimDailyMission(
                "daily_offline_claim_1",
                highestClearedStage,
                now);
        }

        private void RecordMissionCaptureEvent(
            string eventType,
            long amount,
            string eventId,
            bool useMaximum = false)
        {
            missions.RecordEvent(
                eventType,
                amount,
                eventId,
                DateTimeOffset.UtcNow,
                dailyUnlocked: true,
                useMaximum);
        }

        public string ShowOfflinePreviewForCapture()
        {
            HideTransientPanelsForCapture();
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            gold = 53172;
            diamonds = 320;
            simulation.RestoreStage(41);
            ShowAdventureView();
            OfflineEquipmentReward reward =
                equipmentFlow.CalculateOfflineReward(
                    "5-1",
                    TimeSpan.FromHours(4.3d));
            ShowOfflineReward(reward);
            return
                $"offline=4h18m,gold={reward.Gold}," +
                $"equipment={reward.KeptEquipmentCount}," +
                $"dismantled={reward.AutoDismantledCount}";
        }

        public string ShowEquipmentForgeEnhancementPreviewForCapture()
        {
            PrepareEquipmentForgePreview(
                enhancementLevel: 19,
                promotionFailureCount: 0,
                showPromotion: false);
            return
                $"forge=enhance, gold={gold}, dust={party.ForgeDust}";
        }

        public string ShowEquipmentForgePromotionPreviewForCapture()
        {
            PrepareEquipmentForgePreview(
                enhancementLevel: 20,
                promotionFailureCount: 0,
                showPromotion: true);
            return
                $"forge=promote, gold={gold}, dust={party.ForgeDust}";
        }

        public string ShowPetGrowthPreviewForCapture()
        {
            if (saveStatusPanel != null)
            {
                saveStatusPanel.gameObject.SetActive(false);
            }
            if (offlineOverlay != null)
            {
                offlineOverlay.gameObject.SetActive(false);
            }
            highestClearedStage = 10;
            RestorePetCaptureState(levelTwo: false);
            ShowGrowthView();
            SelectGrowthTab(true);
            return
                $"petTab={isPetGrowthTab}, " +
                $"owned={petCollection.OwnedCount}, " +
                $"tutorial={petCollection.HasCompletedTutorialSummon}";
        }

        public string ShowPetLockedPreviewForCapture()
        {
            if (saveStatusPanel != null)
            {
                saveStatusPanel.gameObject.SetActive(false);
            }
            if (offlineOverlay != null)
            {
                offlineOverlay.gameObject.SetActive(false);
            }
            highestClearedStage = 4;
            selectedPetId = string.Empty;
            petCollection.Restore(new PetSaveData());
            SynchronizePetPartyBonuses();
            ShowGrowthView();
            SelectGrowthTab(true);
            return "petTab=locked, owned=0, stage=4";
        }

        public string ShowPetGachaResultPreviewForCapture()
        {
            ShowPetGrowthPreviewForCapture();
            string[] ids =
            {
                "pet_moss_slime",
                "pet_acorn_squirrel",
                "pet_lantern_owl",
                "pet_moss_slime",
                "pet_shell_turtle",
                "pet_ember_fox",
                "pet_acorn_squirrel",
                "pet_moon_cat",
                "pet_moss_slime",
                "pet_lantern_owl"
            };
            bool[] duplicates =
            {
                false, false, false, true, false,
                false, true, false, true, true
            };
            int[] essence =
            {
                0, 0, 0, 10, 0, 0, 20, 0, 10, 50
            };
            ShowPetGachaResult(
                new PetGachaCommitResult(
                    true,
                    "capture",
                    ids,
                    duplicates,
                    essence,
                    90),
                recovered: false);
            AdvancePetGachaReveal(2f);
            return "petGachaResult=10, essence=90";
        }

        public string PreparePetGachaMotionPreviewForCapture()
        {
            string state = ShowPetGachaResultPreviewForCapture();
            petGachaRevealTimeline.Begin(10);
            for (int index = 0;
                 index < petGachaResultCardViews.Length;
                 index++)
            {
                PetGachaResultCardView view =
                    petGachaResultCardViews[index];
                view.AnimationGroup.alpha = 0f;
                view.Root.localScale = Vector3.one * 0.82f;
            }
            return state + ",motion=stagger";
        }

        public void AdvancePetGachaMotionPreviewForCapture(
            float unscaledDeltaTime)
        {
            AdvancePetGachaReveal(unscaledDeltaTime);
        }

        public string ShowPetLevelTwoPreviewForCapture()
        {
            highestClearedStage = 10;
            RestorePetCaptureState(levelTwo: true);
            petGachaResultOverlay?.gameObject.SetActive(false);
            PetSnapshot pet =
                petCollection.GetPet("pet_ember_fox");
            activePetViewSnapshot = CapturePetViewSnapshot(pet);
            ShowGrowthView();
            SelectGrowthTab(true);
            offlineOverlay?.gameObject.SetActive(false);
            combatResultOverlayRoot?.gameObject.SetActive(false);
            petGachaResultOverlay?.gameObject.SetActive(false);
            petStatusText.text = "레벨업 완료";
            return "petTab=growth, selected=pet_ember_fox, level=2";
        }

        private void RestorePetCaptureState(bool levelTwo)
        {
            string now = DateTimeOffset.UtcNow.ToString("O");
            petCollection.Restore(
                new PetSaveData
                {
                    ownedPets = new[]
                    {
                        new OwnedPetSaveRecord
                        {
                            petId = "pet_moss_slime",
                            level = 1,
                            acquiredAtUtc = now
                        },
                        new OwnedPetSaveRecord
                        {
                            petId = "pet_acorn_squirrel",
                            level = 1,
                            acquiredAtUtc = now
                        },
                        new OwnedPetSaveRecord
                        {
                            petId = "pet_lantern_owl",
                            level = 1,
                            acquiredAtUtc = now
                        },
                        new OwnedPetSaveRecord
                        {
                            petId = "pet_shell_turtle",
                            level = 1,
                            acquiredAtUtc = now
                        },
                        new OwnedPetSaveRecord
                        {
                            petId = "pet_ember_fox",
                            level = levelTwo ? 2 : 1,
                            acquiredAtUtc = now
                        },
                        new OwnedPetSaveRecord
                        {
                            petId = "pet_moon_cat",
                            level = 1,
                            acquiredAtUtc = now
                        }
                    },
                    equippedPetId = "pet_ember_fox",
                    companionEssence = levelTwo ? 75 : 90,
                    hasCompletedTutorialSummon = true,
                    pullsSinceEpicOrHigher = 0,
                    pullsSinceLegendaryOrHigher = 10,
                    recentGachaTransactionIds =
                        Array.Empty<string>()
                });
            selectedPetId = "pet_ember_fox";
            SynchronizePetPartyBonuses();
        }

        public string ShowSkillBarPreviewForCapture()
        {
            HideTransientPanelsForCapture();
            if (saveStatusPanel != null)
            {
                saveStatusPanel.gameObject.SetActive(false);
            }
            if (offlineOverlay != null)
            {
                offlineOverlay.gameObject.SetActive(false);
            }
            ShowAdventureView();
            skillLoadouts.ResetRuntime();
            RefreshSkillBar(
                battleSkillButtons,
                battleSkillTexts,
                partySurvival);
            return
                $"skillBar=main, deployed={party.GetDeployedClasses().Length}";
        }

        public string ShowSkillVisualStatesPreviewForCapture()
        {
            ShowSkillBarPreviewForCapture();
            AdventurerSkillSnapshot[] warriorSkills =
                skillLoadouts.GetSkills(
                    AdventurerClass.Warrior,
                    party);
            AdventurerSkillSnapshot[] archerSkills =
                skillLoadouts.GetSkills(
                    AdventurerClass.Archer,
                    party);
            AdventurerSkillSnapshot[] mageSkills =
                skillLoadouts.GetSkills(
                    AdventurerClass.Mage,
                    party);
            if (warriorSkills.Length == 0 ||
                archerSkills.Length == 0 ||
                mageSkills.Length == 0)
            {
                return "skillVisualStates=missing-config";
            }

            ApplySkillCardVisual(
                battleSkillCardViews[0],
                new SkillBarSlotSnapshot(
                    1,
                    AdventurerClass.Warrior,
                    true,
                    warriorSkills[0].Definition,
                    warriorSkills[0].Level,
                    SkillSlotVisualState.Ready,
                    0f));
            ApplySkillCardVisual(
                battleSkillCardViews[1],
                new SkillBarSlotSnapshot(
                    2,
                    AdventurerClass.Archer,
                    true,
                    archerSkills[0].Definition,
                    archerSkills[0].Level,
                    SkillSlotVisualState.Cooldown,
                    2.4f));
            ApplySkillCardVisual(
                battleSkillCardViews[2],
                new SkillBarSlotSnapshot(
                    3,
                    AdventurerClass.Mage,
                    true,
                    mageSkills[0].Definition,
                    mageSkills[0].Level,
                    SkillSlotVisualState.Incapacitated,
                    0f));
            ApplySkillCardVisual(
                battleSkillCardViews[3],
                new SkillBarSlotSnapshot(
                    4,
                    AdventurerClass.Rogue,
                    false,
                    null,
                    1,
                    SkillSlotVisualState.Locked,
                    0f));
            return "skillVisualStates=ready,cooldown-2.4," +
                "incapacitated,locked";
        }

        public string PrepareSkillCooldownMotionPreviewForCapture()
        {
            ShowSkillVisualStatesPreviewForCapture();
            return "skillMotion=cooldown-to-ready";
        }

        public void AdvanceSkillCooldownMotionPreviewForCapture(
            float elapsedSeconds)
        {
            AdventurerSkillSnapshot[] warriorSkills =
                skillLoadouts.GetSkills(
                    AdventurerClass.Warrior,
                    party);
            float remaining = Mathf.Max(
                0f,
                2.4f - elapsedSeconds);
            ApplySkillCardVisual(
                battleSkillCardViews[0],
                new SkillBarSlotSnapshot(
                    1,
                    AdventurerClass.Warrior,
                    true,
                    warriorSkills[0].Definition,
                    warriorSkills[0].Level,
                    remaining > 0f
                        ? SkillSlotVisualState.Cooldown
                        : SkillSlotVisualState.Ready,
                    remaining));
            battleSkillCardViews[0].CanvasGroup.alpha = 1f;
        }

        public string ShowSkillInfoPreviewForCapture()
        {
            simulation.RestoreStage(8);
            bossBattle.Reset();
            ClearCombatResult();
            isBossVictoryTransition = false;
            isBossTimeoutReturn = false;
            ShowSkillBarPreviewForCapture();
            EnsureWarriorSkillCaptureState();
            OpenSkillInfo(
                0,
                SkillBattleContext.MainWave);
            selectedSkillInfoContext = SkillBattleContext.MainWave;
            ApplySkillManageAvailability(canManage: true);
            return "skillInfo=party1, context=main";
        }

        public string ShowRestrictedSkillInfoPreviewForCapture()
        {
            ShowStage10BossPreviewForCapture();
            EnsureWarriorSkillCaptureState();
            OpenSkillInfo(
                0,
                SkillBattleContext.Boss);
            return "skillInfo=party1, context=boss, manage=disabled";
        }

        public string ShowSkillGrowthPreviewForCapture()
        {
            if (skillInfoOverlay != null)
            {
                skillInfoOverlay.gameObject.SetActive(false);
            }
            if (offlineOverlay != null)
            {
                offlineOverlay.gameObject.SetActive(false);
            }
            ShowGrowthView();
            SelectGrowthTab(false);
            EnsureWarriorSkillCaptureState();
            selectedGrowthClass = AdventurerClass.Warrior;
            RefreshGrowthInterface();
            isGrowthSkillSubtab = true;
            SelectGrowthSkillSubtab(true);
            SelectGrowthSkill(1);
            return
                $"skillGrowth={selectedGrowthClass}," +
                $"skills={skillLoadouts.GetSkills(selectedGrowthClass, party).Length}";
        }

        private void EnsureWarriorSkillCaptureState()
        {
            AdventurerPartySaveData data = party.CapturePartyState();
            for (int index = 0;
                 index < data.adventurers.Length;
                 index++)
            {
                AdventurerProgressSaveRecord record =
                    data.adventurers[index];
                if (record.adventurerClass !=
                    AdventurerClass.Warrior.ToString())
                {
                    continue;
                }

                record.isUnlocked = true;
                record.isDeployed = true;
                record.level = Mathf.Max(10, record.level);
            }

            party.RestorePartyState(data);
            skillLoadouts.Restore(
                skillLoadouts.Capture(),
                party);
            SynchronizePartySurvival();
            RefreshInterface();
        }

        private void PrepareEquipmentForgePreview(
            int enhancementLevel,
            int promotionFailureCount,
            bool showPromotion)
        {
            party.RestoreEquipmentState(
                new EquipmentInventorySaveData
                {
                    forgeDust = 1250,
                    ownedItems = new[]
                    {
                        new EquipmentOwnedSaveRecord
                        {
                            itemId = "eqp.archer.starter.weapon",
                            requiredClass =
                                AdventurerClass.Archer.ToString(),
                            rarity =
                                EquipmentRarity.Epic.ToString(),
                            enhancementLevel = enhancementLevel,
                            promotionFailureCount =
                                promotionFailureCount,
                            isEquipped = true,
                            equippedSlot =
                                EquipmentSlot.Weapon.ToString(),
                            acquiredAtUtc =
                                DateTimeOffset.UtcNow.ToString("O")
                        }
                    }
                });
            gold = 50000;
            selectedEquipmentClass = AdventurerClass.Archer;
            selectedEquipmentItemIndex = 0;
            ShowEquipmentView();
            ShowEquipmentForge();
            SelectForgeTab(showPromotion);
            RefreshInterface();
            RefreshEquipmentForge();
        }

        public string ShowPartyDefeatPreviewForCapture()
        {
            PrepareCombatPreviewForCapture();
            ClearCombatResult();
            bossBattle.Reset();
            isBossVictoryTransition = false;
            isReturningToSafeStage = false;
            isBossTimeoutReturn = false;
            simulation.RestoreStage(8);
            partySurvival.RestoreFullHealth();
            PartySurvivalStepResult result =
                partySurvival.AdvanceWithDamage(
                    120f,
                    999999,
                    canMonsterAttack: true);
            HandlePartySurvivalResult(result);
            RefreshInterface();
            return
                $"defeated={result.PartyDefeated}, " +
                $"stage={simulation.Stage}, " +
                $"alive={partySurvival.AliveCount}";
        }

        public string CompleteSafeReturnForCapture()
        {
            AdvanceSafeReturn(
                partySurvival.SafeReturnDelaySeconds);
            RefreshInterface();
            return
                $"returning={isReturningToSafeStage}, " +
                $"stage={simulation.Stage}, " +
                $"alive={partySurvival.AliveCount}";
        }

        public string ShowStage10BossPreviewForCapture()
        {
            SetRogueCaptureState(
                isUnlocked: true,
                level: 15);
            ShowAdventureView();
            PrepareCombatPreviewForCapture();
            ClearCombatResult();
            simulation.RestoreStage(bossBattle.StageNumber);
            partySurvival.RestoreFullHealth();
            bossBattle.Start();
            skillLoadouts.ResetRuntime();
            isReturningToSafeStage = false;
            isBossTimeoutReturn = false;
            isBossVictoryTransition = false;
            RefreshActivePartyDamage();
            AnimateBattle();
            RefreshInterface();
            statusText.text = T(HeroLogTextKey.BossIntro);
            return
                $"stage={simulation.Stage}, " +
                $"boss={bossBattle.BossName}, " +
                $"hp={bossBattle.CurrentHealth}/{bossBattle.MaxHealth}, " +
                $"time={bossBattle.TimeRemainingSeconds:0.0}";
        }

        public string ShowBossTimeoutPreviewForCapture()
        {
            ShowStage10BossPreviewForCapture();
            bossBattle.Advance(
                bossBattle.DurationSeconds,
                partyDamagePerAttack: 0);
            BeginBossTimeoutReturn();
            AnimateBattle();
            RefreshInterface();
            return
                $"timeout={isReturningToSafeStage}, " +
                $"stage={simulation.Stage}, " +
                $"failed={lastFailedStage}";
        }

        public string ShowBossVictoryPreviewForCapture()
        {
            ShowStage10BossPreviewForCapture();
            bossBattle.Advance(
                0.55f,
                bossBattle.MaxHealth);
            HandleBossVictory();
            bossRewardWasFirstClear = true;
            AnimateBattle();
            RefreshInterface();
            bool rewarded =
                equipmentFlow.HasProcessedRewardTransaction(
                    $"boss-first:{bossBattle.StageId}");
            return
                $"victory={isBossVictoryTransition}, " +
                $"stage={simulation.Stage}, " +
                $"rewarded={rewarded}";
        }

        private void PrepareCombatPreviewForCapture()
        {
            offlineOverlay?.gameObject.SetActive(false);
            saveStatusPanel?.gameObject.SetActive(false);
            missionOverlay?.gameObject.SetActive(false);
            petGachaResultOverlay?.gameObject.SetActive(false);
            skillInfoOverlay?.gameObject.SetActive(false);
            equipmentForgeOverlay?.gameObject.SetActive(false);
            mageRecruitmentOverlay?.gameObject.SetActive(false);
            dungeonBattlePanel?.gameObject.SetActive(false);
            growthPanel?.gameObject.SetActive(false);
            equipmentPanel?.gameObject.SetActive(false);
            dungeonPanel?.gameObject.SetActive(false);
            battlefieldRoot?.gameObject.SetActive(true);
            battleSkillSection?.gameObject.SetActive(true);
        }

        private void BuildGrowthPanel(RectTransform safeArea)
        {
            growthPanel = CreateImage(
                "GrowthPanel",
                safeArea,
                HeroLogUiTokens.Cream,
                new Vector2(0.04f, 0.14f),
                new Vector2(0.96f, 0.87f),
                Vector2.zero,
                Vector2.zero);

            CreateText(
                "GrowthEyebrow",
                growthPanel,
                T(HeroLogTextKey.GrowthEyebrow),
                HeroLogUiTheme.BodySize,
                Coral,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.92f),
                new Vector2(0.45f, 1f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            CreateText(
                "GrowthTitle",
                growthPanel,
                T(HeroLogTextKey.GrowthTitle),
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.84f),
                new Vector2(0.95f, 0.95f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            growthRosterText = CreateText(
                "GrowthRosterSummary",
                growthPanel,
                F(
                    HeroLogTextKey.OwnedLocked,
                    party.UnlockedCount,
                    AdventurerParty.MaximumPartySize -
                        party.UnlockedCount),
                HeroLogUiTheme.LabelSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleRight,
                new Vector2(0.55f, 0.84f),
                new Vector2(0.96f, 0.95f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            adventurerGrowthTabButton = CreateButton(
                "AdventurerGrowthTab",
                growthPanel,
                "모험가",
                Gold,
                Navy,
                new Vector2(0.04f, 0.765f),
                new Vector2(0.49f, 0.838f),
                Vector2.zero,
                Vector2.zero);
            petGrowthTabButton = CreateButton(
                "PetGrowthTab",
                growthPanel,
                "펫",
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.51f, 0.765f),
                new Vector2(0.96f, 0.838f),
                Vector2.zero,
                Vector2.zero);
            adventurerGrowthTabButton.onClick.AddListener(
                () => SelectGrowthTab(false));
            petGrowthTabButton.onClick.AddListener(
                () => SelectGrowthTab(true));
            StyleSegmentedTab(
                adventurerGrowthTabButton,
                selected: true);
            StyleSegmentedTab(
                petGrowthTabButton,
                selected: false);

            archerGrowthButton = CreateButton(
                "ArcherGrowthSelect",
                growthPanel,
                HeroLogLocalization.ClassName(AdventurerClass.Archer) +
                    "\n" +
                    F(HeroLogTextKey.Level, 1),
                Gold,
                Navy,
                new Vector2(0.04f, 0.645f),
                new Vector2(0.265f, 0.75f),
                Vector2.zero,
                Vector2.zero);
            warriorGrowthButton = CreateButton(
                "WarriorGrowthSelect",
                growthPanel,
                HeroLogLocalization.ClassName(AdventurerClass.Warrior) +
                    "\n" +
                    T(HeroLogTextKey.UnlockRequired),
                Mint,
                Navy,
                new Vector2(0.275f, 0.645f),
                new Vector2(0.495f, 0.75f),
                Vector2.zero,
                Vector2.zero);
            mageGrowthButton = CreateButton(
                "MageGrowthSelect",
                growthPanel,
                HeroLogLocalization.ClassName(AdventurerClass.Mage) +
                    "\n" +
                    T(HeroLogTextKey.UnlockRequired),
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.505f, 0.645f),
                new Vector2(0.725f, 0.75f),
                Vector2.zero,
                Vector2.zero);
            rogueGrowthButton = CreateButton(
                "RogueGrowthSelect",
                growthPanel,
                HeroLogLocalization.ClassName(AdventurerClass.Rogue) +
                    "\n" +
                    T(HeroLogTextKey.UnlockRequired),
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.735f, 0.645f),
                new Vector2(0.96f, 0.75f),
                Vector2.zero,
                Vector2.zero);

            archerGrowthButton.onClick.AddListener(
                () => SelectGrowthClass(AdventurerClass.Archer));
            warriorGrowthButton.onClick.AddListener(
                () => SelectGrowthClass(AdventurerClass.Warrior));
            mageGrowthButton.onClick.AddListener(
                () => SelectGrowthClass(AdventurerClass.Mage));
            rogueGrowthButton.onClick.AddListener(
                () => SelectGrowthClass(AdventurerClass.Rogue));
            StyleRoundedButton(archerGrowthButton, Gold);
            StyleRoundedButton(warriorGrowthButton, Mint);
            StyleRoundedButton(
                mageGrowthButton,
                HeroLogUiTheme.SurfaceSubtle);
            StyleRoundedButton(
                rogueGrowthButton,
                HeroLogUiTheme.SurfaceSubtle);

            growthStatsTabButton = CreateButton(
                "GrowthStatsSubtab",
                growthPanel,
                "능력치",
                Gold,
                Navy,
                new Vector2(0.04f, 0.56f),
                new Vector2(0.49f, 0.632f),
                Vector2.zero,
                Vector2.zero);
            growthSkillsTabButton = CreateButton(
                "GrowthSkillsSubtab",
                growthPanel,
                "스킬",
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0.51f, 0.56f),
                new Vector2(0.96f, 0.632f),
                Vector2.zero,
                Vector2.zero);
            growthStatsTabButton.onClick.AddListener(
                () => SelectGrowthSkillSubtab(false));
            growthSkillsTabButton.onClick.AddListener(
                () => SelectGrowthSkillSubtab(true));
            StyleSegmentedTab(
                growthStatsTabButton,
                selected: true);
            StyleSegmentedTab(
                growthSkillsTabButton,
                selected: false);

            RectTransform heroCard = CreateImage(
                "GrowthHeroCard",
                growthPanel,
                HeroLogUiTheme.Surface,
                new Vector2(0.04f, 0.305f),
                new Vector2(0.96f, 0.545f),
                Vector2.zero,
                Vector2.zero);
            StylePaperCard(heroCard, important: false);

            RectTransform portrait = CreateImage(
                "GrowthPortrait",
                heroCard,
                Color.white,
                new Vector2(0.21f, 0.5f),
                new Vector2(0.21f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            portrait.sizeDelta = Vector2.one * 128f;
            growthPortraitImage = portrait.GetComponent<Image>();
            growthPortraitImage.preserveAspect = true;

            growthClassText = CreateText(
                "GrowthClass",
                heroCard,
                HeroLogLocalization.ClassName(AdventurerClass.Archer),
                HeroLogUiTheme.SubtitleSize,
                Coral,
                TextAnchor.MiddleLeft,
                new Vector2(0.43f, 0.65f),
                new Vector2(0.96f, 0.9f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            growthLevelText = CreateText(
                "GrowthLevel",
                heroCard,
                HeroLogLocalization.ClassNickname(
                    AdventurerClass.Archer) +
                    "  ·  " +
                    F(HeroLogTextKey.Level, 1),
                HeroLogUiTheme.TitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.43f, 0.38f),
                new Vector2(0.96f, 0.7f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            growthPowerText = CreateText(
                "GrowthPower",
                heroCard,
                F(HeroLogTextKey.CombatPower, 1100),
                HeroLogUiTheme.BodySize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.43f, 0.1f),
                new Vector2(0.96f, 0.42f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            growthAttackText = CreateGrowthStatCard(
                "GrowthAttack",
                growthPanel,
                "공격력\n11",
                new Vector2(0.04f, 0.135f),
                new Vector2(0.335f, 0.29f));
            growthHealthText = CreateGrowthStatCard(
                "GrowthHealth",
                growthPanel,
                "최대 HP\n90",
                new Vector2(0.352f, 0.135f),
                new Vector2(0.648f, 0.29f));
            growthCriticalText = CreateGrowthStatCard(
                "GrowthCritical",
                growthPanel,
                "치명타\n8.0%",
                new Vector2(0.665f, 0.135f),
                new Vector2(0.96f, 0.29f));

            growthStatusText = CreateText(
                "GrowthStatus",
                growthPanel,
                F(
                    HeroLogTextKey.GrowthAppliedToSelected,
                    HeroLogLocalization.ClassName(
                        AdventurerClass.Archer)),
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.04f, 0.025f),
                new Vector2(0.52f, 0.115f),
                new Vector2(4f, 0f),
                Vector2.zero,
                FontStyle.Bold);
            growthStatusText.enableAutoSizing = true;
            growthStatusText.fontSizeMin = HeroLogUiTheme.MicroSize;
            growthStatusText.fontSizeMax = HeroLogUiTheme.LabelSize;

            growthLevelUpButton = CreateButton(
                "GrowthLevelUp",
                growthPanel,
                F(HeroLogTextKey.Grow, 40),
                Gold,
                Navy,
                new Vector2(0.54f, 0.025f),
                new Vector2(0.96f, 0.115f),
                Vector2.zero,
                Vector2.zero);
            growthLevelUpText = growthLevelUpButton
                .GetComponentInChildren<TMP_Text>();
            growthLevelUpButton.onClick.AddListener(TryLevelUpSelected);
            StylePrimaryButton(growthLevelUpButton);

            adventurerGrowthObjects[0] =
                archerGrowthButton.gameObject;
            adventurerGrowthObjects[1] =
                warriorGrowthButton.gameObject;
            adventurerGrowthObjects[2] =
                mageGrowthButton.gameObject;
            adventurerGrowthObjects[3] =
                rogueGrowthButton.gameObject;
            adventurerGrowthObjects[4] = heroCard.gameObject;
            adventurerGrowthObjects[5] =
                growthAttackText.transform.parent.gameObject;
            adventurerGrowthObjects[6] =
                growthHealthText.transform.parent.gameObject;
            adventurerGrowthObjects[7] =
                growthCriticalText.transform.parent.gameObject;
            adventurerGrowthObjects[8] =
                growthStatusText.gameObject;
            adventurerGrowthObjects[9] =
                growthLevelUpButton.gameObject;

            BuildGrowthSkillPanel();
            BuildPetGrowthPanel();
            BuildPetGachaResultOverlay();

            growthPanel.gameObject.SetActive(false);
        }

        private void BuildGrowthSkillPanel()
        {
            growthSkillRoot = CreateImage(
                "GrowthSkillRoot",
                growthPanel,
                new Color(0f, 0f, 0f, 0f),
                new Vector2(0.04f, 0.025f),
                new Vector2(0.96f, 0.60f),
                Vector2.zero,
                Vector2.zero);
            growthSkillEquippedText = CreateText(
                "EquippedSkillHeader",
                growthSkillRoot,
                "현재 장착한 전투 스킬",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0.94f),
                new Vector2(1f, 1f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            RectTransform equippedCard = CreateImage(
                "GrowthEquippedSkillCard",
                growthSkillRoot,
                SkillUiTokens.Card,
                new Vector2(0f, 0.76f),
                new Vector2(1f, 1f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                equippedCard,
                SkillUiTokens.Card,
                SkillUiTokens.Outline,
                addShadow: true);
            growthSkillEquippedText.transform.SetParent(
                equippedCard,
                worldPositionStays: false);
            growthSkillEquippedText.rectTransform.anchorMin =
                new Vector2(0.24f, 0.76f);
            growthSkillEquippedText.rectTransform.anchorMax =
                new Vector2(0.74f, 0.96f);
            growthSkillEquippedText.rectTransform.offsetMin =
                Vector2.zero;
            growthSkillEquippedText.rectTransform.offsetMax =
                Vector2.zero;
            growthSkillEquippedText.fontSize =
                HeroLogUiTheme.MicroSize;
            growthSkillEquippedText.enableAutoSizing = true;
            growthSkillEquippedText.fontSizeMin = 7f;
            growthSkillEquippedText.fontSizeMax =
                HeroLogUiTheme.MicroSize;
            RectTransform equippedIconTile = CreateImage(
                "EquippedIconTile",
                equippedCard,
                SkillUiTokens.IconTile,
                new Vector2(0.025f, 0.13f),
                new Vector2(0.205f, 0.87f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                equippedIconTile,
                SkillUiTokens.IconTile,
                new Color32(37, 52, 67, 80),
                addShadow: false);
            RectTransform equippedIcon = CreateImage(
                "EquippedIcon",
                equippedIconTile,
                Color.white,
                new Vector2(0.12f, 0.12f),
                new Vector2(0.88f, 0.88f),
                Vector2.zero,
                Vector2.zero);
            growthEquippedSkillIcon =
                equippedIcon.GetComponent<Image>();
            growthEquippedSkillIcon.preserveAspect = true;
            growthEquippedSkillRoleText = CreateText(
                "EquippedRole",
                equippedCard,
                "일반 전투",
                HeroLogUiTheme.MicroSize,
                SkillUiTokens.Ready,
                TextAnchor.MiddleLeft,
                new Vector2(0.24f, 0.54f),
                new Vector2(0.77f, 0.73f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            TMP_Text equippedBadge = CreateText(
                "EquippedBadge",
                equippedCard,
                "장착 중",
                HeroLogUiTheme.MicroSize,
                SkillUiTokens.Ready,
                TextAnchor.MiddleRight,
                new Vector2(0.76f, 0.66f),
                new Vector2(0.96f, 0.90f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            growthEquippedSkillNameText = CreateText(
                "EquippedName",
                equippedCard,
                "대표 스킬 없음",
                HeroLogUiTheme.SubtitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.24f, 0.28f),
                new Vector2(0.96f, 0.55f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            growthEquippedSkillEffectText = CreateText(
                "EquippedEffect",
                equippedCard,
                string.Empty,
                HeroLogUiTheme.MicroSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleLeft,
                new Vector2(0.24f, 0.04f),
                new Vector2(0.96f, 0.30f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            growthEquippedSkillEffectText.enableAutoSizing = true;
            growthEquippedSkillEffectText.fontSizeMin = 7;
            growthEquippedSkillEffectText.fontSizeMax =
                HeroLogUiTheme.MicroSize;
            equippedBadge.raycastTarget = false;

            CreateText(
                "OwnedSkillHeader",
                growthSkillRoot,
                "보유 스킬",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0.705f),
                new Vector2(0.72f, 0.76f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            CreateText(
                "OwnedSkillHint",
                growthSkillRoot,
                "대표 스킬 1개를 선택",
                HeroLogUiTheme.MicroSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleRight,
                new Vector2(0.60f, 0.705f),
                new Vector2(1f, 0.76f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);

            for (int index = 0; index < growthSkillButtons.Length; index++)
            {
                int skillIndex = index;
                float top = 0.705f - index * 0.155f;
                GrowthSkillCardView card = CreateGrowthSkillCard(
                    $"GrowthSkill{index + 1}",
                    growthSkillRoot,
                    new Vector2(0f, top - 0.14f),
                    new Vector2(1f, top),
                    index);
                growthSkillCardViews[index] = card;
                growthSkillButtons[index] = card.Button;
                growthSkillButtons[index].onClick.AddListener(
                    () => SelectGrowthSkill(skillIndex));
            }

            growthSkillComparePanel = CreateImage(
                "SkillComparePanel",
                growthSkillRoot,
                new Color32(239, 234, 214, 255),
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                Vector2.zero,
                new Vector2(
                    0f,
                    HeroLogMainOfflineGoldMineVisualSync
                        .SkillComparePanelHeight));
            StyleRoundedPanel(
                growthSkillComparePanel,
                new Color32(239, 234, 214, 255),
                Gold,
                addShadow: false);
            growthSkillCompareText = CreateText(
                "SkillCompare",
                growthSkillComparePanel,
                "현재 스킬과 비교",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                Vector2.zero,
                new Vector2(1f, 0f),
                new Vector2(12f, 58f),
                new Vector2(-12f, 86f),
                FontStyle.Bold);
            growthSkillCompareText.enableAutoSizing = true;
            growthSkillCompareText.fontSizeMin = 7;
            growthSkillCompareText.fontSizeMax =
                HeroLogUiTheme.LabelSize;
            growthSkillEquipButton = CreateButton(
                "EquipSelectedGrowthSkill",
                growthSkillComparePanel,
                "전투 스킬로 장착",
                Gold,
                Navy,
                Vector2.zero,
                new Vector2(1f, 0f),
                new Vector2(12f, 8f),
                new Vector2(-12f, 52f));
            StyleRoundedButton(growthSkillEquipButton, Gold);
            growthSkillEquipButton.onClick.AddListener(
                TryEquipSelectedGrowthSkill);
            growthSkillStatusText = CreateText(
                "SkillStatus",
                growthSkillRoot,
                "장착할 스킬을 선택하세요.",
                HeroLogUiTheme.MicroSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 0f),
                new Vector2(1f, 0.15f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            growthSkillComparePanel.gameObject.SetActive(false);
            growthSkillRoot.gameObject.SetActive(false);
        }

        private void SelectGrowthSkillSubtab(bool skillTab)
        {
            isGrowthSkillSubtab = skillTab;
            if (isPetGrowthTab)
            {
                return;
            }

            for (int index = 4;
                 index < adventurerGrowthObjects.Length;
                 index++)
            {
                if (adventurerGrowthObjects[index] != null)
                {
                    adventurerGrowthObjects[index].SetActive(!skillTab);
                }
            }

            growthSkillRoot.gameObject.SetActive(skillTab);
            StyleSegmentedTab(
                growthStatsTabButton,
                selected: !skillTab);
            StyleSegmentedTab(
                growthSkillsTabButton,
                selected: skillTab);
            selectedGrowthSkillId = string.Empty;
            if (skillTab)
            {
                RefreshGrowthSkillPanel();
            }
        }

        private void SelectGrowthSkill(int skillIndex)
        {
            AdventurerSkillSnapshot[] skills =
                skillLoadouts.GetSkills(selectedGrowthClass, party);
            if (skillIndex < 0 || skillIndex >= skills.Length)
            {
                return;
            }

            AdventurerSkillSnapshot selected = skills[skillIndex];
            if (!selected.IsUnlocked)
            {
                selectedGrowthSkillId = string.Empty;
                growthSkillComparePanel.gameObject.SetActive(false);
                growthSkillStatusText.gameObject.SetActive(true);
                growthSkillStatusText.text =
                    $"Lv.{selected.Definition.unlockHeroLevel}에 해금됩니다.";
                return;
            }

            if (selected.IsEquipped)
            {
                selectedGrowthSkillId = string.Empty;
                growthSkillComparePanel.gameObject.SetActive(false);
                growthSkillStatusText.gameObject.SetActive(true);
                growthSkillCompareText.text = string.Empty;
                growthSkillStatusText.text = "현재 장착 중인 스킬입니다.";
                RefreshGrowthSkillPanel();
                return;
            }

            AdventurerSkillDefinition equipped =
                skillLoadouts.GetEquippedSkill(selectedGrowthClass);
            selectedGrowthSkillId = selected.Definition.skillId;
            growthSkillCompareText.text =
                $"현재 스킬과 비교  ·  " +
                $"{equipped?.koreanName ?? "없음"} → " +
                $"{selected.Definition.koreanName}\n" +
                $"쿨타임  {equipped?.cooldownSeconds ?? 0:0.#}초  →  " +
                $"{selected.Definition.cooldownSeconds:0.#}초";
            growthSkillComparePanel.gameObject.SetActive(true);
            growthSkillStatusText.gameObject.SetActive(false);
            RefreshGrowthSkillPanel();
        }

        private void TryEquipSelectedGrowthSkill()
        {
            if (string.IsNullOrWhiteSpace(selectedGrowthSkillId))
            {
                return;
            }

            SkillBattleContext context =
                simulation.Stage == bossBattle.StageNumber
                    ? SkillBattleContext.Boss
                    : SkillBattleContext.MainWave;
            SkillEquipResult result = skillLoadouts.TryEquip(
                selectedGrowthClass,
                selectedGrowthSkillId,
                context,
                party);
            if (!result.Succeeded)
            {
                growthSkillComparePanel.gameObject.SetActive(false);
                growthSkillStatusText.gameObject.SetActive(true);
                growthSkillStatusText.text =
                    result.Status == SkillEquipStatus.ContextBlocked
                        ? T(HeroLogTextKey.SkillChangeBlocked)
                        : "스킬을 장착할 수 없습니다.";
                return;
            }

            AdventurerSkillDefinition equipped =
                skillLoadouts.GetEquippedSkill(selectedGrowthClass);
            growthSkillStatusText.text =
                $"{equipped?.koreanName ?? "스킬"} 장착 완료";
            SaveEquipmentFlowState();
            selectedGrowthSkillId = string.Empty;
            growthSkillComparePanel.gameObject.SetActive(false);
            growthSkillStatusText.gameObject.SetActive(true);
            RefreshGrowthSkillPanel();
            growthSkillCompareText.text = string.Empty;
        }

        private void RefreshGrowthSkillPanel()
        {
            if (growthSkillRoot == null ||
                !growthSkillRoot.gameObject.activeSelf)
            {
                return;
            }

            AdventurerSkillSnapshot[] skills =
                skillLoadouts.GetSkills(selectedGrowthClass, party);
            AdventurerSkillDefinition equipped =
                skillLoadouts.GetEquippedSkill(selectedGrowthClass);
            growthSkillEquippedText.text =
                "현재 장착한 전투 스킬";
            growthEquippedSkillIcon.sprite =
                LoadSkillIcon(
                    equipped?.iconResourceId);
            growthEquippedSkillIcon.color =
                equipped == null
                    ? SkillUiTokens.Locked
                    : IsFinalSkillIcon(
                        equipped.iconResourceId)
                        ? Color.white
                        : Navy;
            growthEquippedSkillRoleText.text =
                equipped?.role ?? "대표 스킬 없음";
            growthEquippedSkillNameText.text = equipped == null
                ? "장착된 스킬이 없습니다."
                : $"{equipped.koreanName}  " +
                  $"<size=9>Lv.{equipped.level}</size>";
            growthEquippedSkillEffectText.text =
                equipped?.effectDescription ?? string.Empty;
            for (int index = 0;
                 index < growthSkillButtons.Length;
                 index++)
            {
                Button button = growthSkillButtons[index];
                GrowthSkillCardView view =
                    growthSkillCardViews[index];
                if (index >= skills.Length)
                {
                    button.gameObject.SetActive(false);
                    continue;
                }

                button.gameObject.SetActive(true);
                AdventurerSkillSnapshot skill = skills[index];
                view.Icon.sprite =
                    LoadSkillIcon(
                        skill.Definition.iconResourceId);
                view.Icon.color =
                    skill.IsUnlocked
                        ? IsFinalSkillIcon(
                            skill.Definition.iconResourceId)
                            ? Color.white
                            : Navy
                        : SkillUiTokens.Locked;
                view.RoleText.text = skill.Definition.role;
                view.NameText.text =
                    $"{skill.Definition.koreanName} · Lv.{skill.Level}";
                view.EffectText.text =
                    skill.Definition.effectDescription;
                view.StatusText.text = skill.IsEquipped
                    ? "장착 중"
                    : skill.IsUnlocked
                        ? selectedGrowthSkillId ==
                          skill.Definition.skillId
                            ? "선택"
                            : "장착"
                        : $"Lv.{skill.Definition.unlockHeroLevel} 잠김";
                view.CardImage.color = skill.IsUnlocked
                    ? SkillUiTokens.Card
                    : SkillUiTokens.CardMuted;
                view.Border.effectColor = skill.IsEquipped
                    ? SkillUiTokens.Ready
                    : selectedGrowthSkillId ==
                      skill.Definition.skillId
                        ? Gold
                        : skill.IsUnlocked
                            ? new Color32(37, 52, 67, 70)
                            : new Color32(160, 163, 160, 110);
            }
        }

        private void BuildPetGrowthPanel()
        {
            petGrowthRoot = CreateImage(
                "PetGrowthRoot",
                growthPanel,
                new Color(0f, 0f, 0f, 0f),
                new Vector2(0.04f, 0.01f),
                new Vector2(0.96f, 0.71f),
                Vector2.zero,
                Vector2.zero);

            petSummaryText = CreateText(
                "PetSummary",
                petGrowthRoot,
                "펫 관리",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0.94f),
                new Vector2(1f, 1f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            petSummaryText.enableAutoSizing = true;
            petSummaryText.fontSizeMin = 9f;
            petSummaryText.fontSizeMax = HeroLogUiTheme.LabelSize;

            petLockCard = CreateImage(
                "PetUnlockCard",
                petGrowthRoot,
                PetUiTokens.SummonHeader,
                new Vector2(0f, 0.80f),
                new Vector2(1f, 0.93f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                petLockCard,
                PetUiTokens.SummonHeader,
                new Color32(100, 139, 148, 90),
                addShadow: false);
            petUnlockEyebrowText = CreateText(
                "PetUnlockEyebrow",
                petLockCard,
                "펫 소환 열림",
                8,
                SkillUiTokens.Ready,
                TextAnchor.MiddleLeft,
                new Vector2(0.035f, 0.58f),
                new Vector2(0.52f, 0.92f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            petUnlockText = CreateText(
                "PetUnlockText",
                petLockCard,
                "숲의 동행 소환\n스테이지 5를 클리어하면 펫 소환이 열립니다.",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.035f, 0.08f),
                new Vector2(0.44f, 0.68f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            petUnlockText.enableAutoSizing = true;
            petUnlockText.fontSizeMin = 10;
            petUnlockText.fontSizeMax = HeroLogUiTheme.LabelSize;
            RectTransform pityRoot = CreateImage(
                "PetPityPill",
                petLockCard,
                Navy,
                new Vector2(0.45f, 0.18f),
                new Vector2(0.965f, 0.82f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                pityRoot,
                Navy,
                new Color(0f, 0f, 0f, 0f),
                addShadow: false);
            petPityText = CreateText(
                "PetPity",
                pityRoot,
                "에픽 이상 확정까지 50회\n" +
                "레전더리 이상 확정까지 200회",
                HeroLogUiTheme.CaptionSize,
                Color.white,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            petPityText.enableAutoSizing = true;
            petPityText.fontSizeMin = 10f;
            petPityText.fontSizeMax =
                HeroLogUiTheme.CaptionSize;

            petRepresentativeCard = CreateImage(
                "PetRepresentativeCard",
                petGrowthRoot,
                PetUiTokens.Card,
                new Vector2(0f, 0.54f),
                new Vector2(1f, 0.79f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                petRepresentativeCard,
                PetUiTokens.Card,
                PetUiTokens.Selected,
                addShadow: true);
            RectTransform representativeImageRoot = CreateImage(
                "PetRepresentativeFrame",
                petRepresentativeCard,
                PetUiTokens.CardMuted,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            representativeImageRoot.pivot = new Vector2(0f, 0.5f);
            representativeImageRoot.anchoredPosition =
                new Vector2(8f, 0f);
            representativeImageRoot.sizeDelta =
                new Vector2(104f, 104f);
            StyleRoundedPanel(
                representativeImageRoot,
                PetUiTokens.CardMuted,
                PetUiTokens.Selected,
                addShadow: false);
            RectTransform representativeArt = CreateImage(
                "PetRepresentativeImage",
                representativeImageRoot,
                Color.white,
                new Vector2(-0.08f, -0.08f),
                new Vector2(1.08f, 1.08f),
                Vector2.zero,
                Vector2.zero);
            petRepresentativeImage =
                representativeArt.GetComponent<Image>();
            petRepresentativeImage.preserveAspect = true;
            petRepresentativeImage.color =
                PetUiVisualFactory.MutedSpriteColor;
            for (int index = 0; index < petSelectionButtons.Length; index++)
            {
                int row = index / 4;
                int column = index % 4;
                float left = column * 0.25f;
                float right = left + 0.235f;
                float top = 0.48f - row * 0.13f;
                float bottom = top - 0.115f;
                int selectedIndex = index;
                RectTransform cardRoot = CreateImage(
                    $"PetSelect{index}",
                    petGrowthRoot,
                    PetUiTokens.Card,
                    new Vector2(left, bottom),
                    new Vector2(right, top),
                    Vector2.zero,
                    Vector2.zero);
                StyleRoundedPanel(
                    cardRoot,
                    PetUiTokens.Card,
                    new Color32(37, 52, 67, 90),
                    addShadow: false);
                Image cardImage = cardRoot.GetComponent<Image>();
                cardImage.raycastTarget = true;
                Button button = cardRoot.gameObject.AddComponent<Button>();
                button.targetGraphic = cardImage;
                petSelectionButtons[index] = button;
                petSelectionButtons[index].onClick.AddListener(
                    () => SelectPetAt(selectedIndex));
                RectTransform iconRoot = CreateImage(
                    "Icon",
                    cardRoot,
                    Color.white,
                    new Vector2(0.08f, 0.26f),
                    new Vector2(0.92f, 0.96f),
                    Vector2.zero,
                    Vector2.zero);
                Image icon = iconRoot.GetComponent<Image>();
                icon.preserveAspect = true;
                TMP_Text label = CreateText(
                    "Name",
                    cardRoot,
                    "???\n미보유",
                    8,
                    Navy,
                    TextAnchor.MiddleCenter,
                    new Vector2(0.02f, 0.02f),
                    new Vector2(0.98f, 0.30f),
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Bold);
                label.enableAutoSizing = true;
                label.fontSizeMin = 6;
                label.fontSizeMax = 8;
                TMP_Text badge = CreateText(
                    "Badge",
                    cardRoot,
                    string.Empty,
                    7,
                    PetUiTokens.Equipped,
                    TextAnchor.MiddleRight,
                    new Vector2(0.48f, 0.72f),
                    new Vector2(0.94f, 0.96f),
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Bold);
                petCollectionCardViews[index] =
                    new PetCollectionCardView(
                        button,
                        cardImage,
                        cardRoot.GetComponent<Outline>(),
                        icon,
                        label,
                        badge);
            }

            petDetailText = CreateText(
                "PetDetail",
                petRepresentativeCard,
                "숲의 동행을 소환해 보세요",
                HeroLogUiTheme.SubtitleSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.39f, 0.54f),
                new Vector2(0.97f, 0.93f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            petDetailText.enableAutoSizing = true;
            petDetailText.fontSizeMin = 10;
            petDetailText.fontSizeMax = HeroLogUiTheme.SubtitleSize;
            petStatsText = CreateText(
                "PetStats",
                petRepresentativeCard,
                "공격 0 · HP 0 · 치명타 0.0% · 전투력 0",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.39f, 0.27f),
                new Vector2(0.97f, 0.58f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            petStatsText.enableAutoSizing = true;
            petStatsText.fontSizeMin = 10;
            petStatsText.fontSizeMax = HeroLogUiTheme.LabelSize;
            petEffectText = CreateText(
                "PetEffect",
                petRepresentativeCard,
                "대표 펫의 능력치를 파티에 나눠요.",
                HeroLogUiTheme.MicroSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleLeft,
                new Vector2(0.39f, 0.06f),
                new Vector2(0.97f, 0.30f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            petEffectText.enableAutoSizing = true;
            petEffectText.fontSizeMin = 10;
            petEffectText.fontSizeMax = HeroLogUiTheme.MicroSize;

            CreateText(
                "PetCollectionHeader",
                petGrowthRoot,
                "펫 도감",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0.48f),
                new Vector2(0.62f, 0.54f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            petEquipButton = CreateButton(
                "PetEquip",
                petGrowthRoot,
                "대표 펫으로 장착",
                HeroLogUiTheme.SurfaceSubtle,
                Navy,
                new Vector2(0f, 0.10f),
                new Vector2(0.48f, 0.195f),
                Vector2.zero,
                Vector2.zero);
            petLevelUpButton = CreateButton(
                "PetLevelUp",
                petGrowthRoot,
                "레벨업",
                Gold,
                Navy,
                new Vector2(0.52f, 0.10f),
                new Vector2(1f, 0.195f),
                Vector2.zero,
                Vector2.zero);
            StyleSecondaryButton(petEquipButton);
            StylePrimaryButton(petLevelUpButton);
            petEquipButton.onClick.AddListener(ToggleSelectedPetEquip);
            petLevelUpButton.onClick.AddListener(
                TryLevelUpSelectedPet);
            petLevelCostText = CreateText(
                "PetLevelCost",
                petGrowthRoot,
                "레벨업 비용",
                HeroLogUiTheme.MicroSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleRight,
                new Vector2(0.35f, 0.195f),
                new Vector2(1f, 0.235f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            RectTransform summonCard = CreateImage(
                "PetSummonCard",
                petGrowthRoot,
                PetUiTokens.Card,
                new Vector2(0f, 0f),
                new Vector2(1f, 0.095f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                summonCard,
                PetUiTokens.Card,
                new Color32(37, 52, 67, 50),
                addShadow: false);
            petStatusText = CreateText(
                "PetStatus",
                summonCard,
                "새로운 펫을 만나고 중복 펫은 동행의 정수로 바꿔요",
                HeroLogUiTheme.MicroSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.03f, 0.56f),
                new Vector2(0.50f, 0.94f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            petStatusText.enableAutoSizing = true;
            petStatusText.fontSizeMin = 10f;
            petStatusText.fontSizeMax = HeroLogUiTheme.LabelSize;

            petSummonSingleButton = CreateButton(
                "PetSummonSingle",
                summonCard,
                "1회 소환\n다이아 100",
                Sky,
                Navy,
                new Vector2(0.51f, 0.09f),
                new Vector2(0.72f, 0.91f),
                Vector2.zero,
                Vector2.zero);
            petSummonTenButton = CreateButton(
                "PetSummonTen",
                summonCard,
                "10회 소환\n다이아 900",
                Gold,
                Navy,
                new Vector2(0.745f, 0.09f),
                new Vector2(0.97f, 0.91f),
                Vector2.zero,
                Vector2.zero);
            petSummonTutorialButton = CreateButton(
                "PetSummonTutorial",
                summonCard,
                "첫 10회 무료",
                Coral,
                Color.white,
                new Vector2(0.51f, 0.09f),
                new Vector2(0.97f, 0.91f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedButton(petSummonSingleButton, Sky);
            StyleRoundedButton(petSummonTenButton, Gold);
            StyleRoundedButton(petSummonTutorialButton, Coral);
            petSummonSingleButton.onClick.AddListener(
                () => TrySummonPet(PetSummonType.Single));
            petSummonTenButton.onClick.AddListener(
                () => TrySummonPet(PetSummonType.Ten));
            petSummonTutorialButton.onClick.AddListener(
                () => TrySummonPet(PetSummonType.TutorialTen));
            petGrowthRoot.gameObject.SetActive(false);
        }

        private void BuildPetGachaResultOverlay()
        {
            petGachaResultOverlay = CreateImage(
                "PetGachaResultOverlay",
                growthPanel.parent,
                new Color32(20, 34, 50, 210),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            petGachaResultOverlay.GetComponent<Image>().raycastTarget = true;
            RectTransform resultCard = CreateImage(
                "PetGachaResultCard",
                petGachaResultOverlay,
                new Color32(255, 251, 231, 255),
                new Vector2(0.055f, 0.24f),
                new Vector2(0.945f, 0.73f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                resultCard,
                new Color32(255, 251, 231, 255),
                new Color32(37, 52, 67, 50),
                addShadow: true);
            CreateText(
                "PetGachaEyebrow",
                resultCard,
                "SUMMON RESULT",
                8,
                SkillUiTokens.Ready,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.88f),
                new Vector2(0.95f, 0.96f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            CreateText(
                "PetGachaTitle",
                resultCard,
                "숲의 동행을 만났어요!",
                HeroLogUiTheme.SubtitleSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.80f),
                new Vector2(0.95f, 0.90f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            petGachaRecoveryText = CreateText(
                "PetGachaRecovery",
                resultCard,
                string.Empty,
                HeroLogUiTheme.MicroSize,
                PetUiTokens.Equipped,
                TextAnchor.MiddleCenter,
                new Vector2(0.06f, 0.73f),
                new Vector2(0.94f, 0.81f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            for (int index = 0;
                 index < petGachaResultCardViews.Length;
                 index++)
            {
                int row = index / 5;
                int column = index % 5;
                float left = 0.035f + column * 0.193f;
                float right = left + 0.178f;
                float top = 0.75f - row * 0.235f;
                float bottom = top - 0.215f;
                RectTransform item = CreateImage(
                    $"PetGachaItem{index + 1}",
                    resultCard,
                    PetUiTokens.Card,
                    new Vector2(left, bottom),
                    new Vector2(right, top),
                    Vector2.zero,
                    Vector2.zero);
                StyleRoundedPanel(
                    item,
                    PetUiTokens.Card,
                    new Color32(37, 52, 67, 75),
                    addShadow: false);
                CanvasGroup animationGroup =
                    item.gameObject.AddComponent<CanvasGroup>();
                TMP_Text order = CreateText(
                    "Order",
                    item,
                    $"{index + 1}",
                    7,
                    HeroLogUiTheme.Secondary,
                    TextAnchor.MiddleLeft,
                    new Vector2(0.07f, 0.77f),
                    new Vector2(0.36f, 0.98f),
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Bold);
                RectTransform summonArt = CreateImage(
                    "SummonArt",
                    item,
                    Color.white,
                    new Vector2(0.05f, 0.30f),
                    new Vector2(0.95f, 0.90f),
                    Vector2.zero,
                    Vector2.zero);
                Image summonImage = summonArt.GetComponent<Image>();
                summonImage.preserveAspect = true;
                TMP_Text name = CreateText(
                    "Name",
                    item,
                    "펫",
                    7,
                    Navy,
                    TextAnchor.MiddleCenter,
                    new Vector2(0.02f, 0.14f),
                    new Vector2(0.98f, 0.34f),
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Bold);
                name.enableAutoSizing = true;
                name.fontSizeMin = 5;
                name.fontSizeMax = 7;
                TMP_Text status = CreateText(
                    "Status",
                    item,
                    "신규",
                    6,
                    SkillUiTokens.Ready,
                    TextAnchor.MiddleCenter,
                    new Vector2(0.02f, 0.01f),
                    new Vector2(0.98f, 0.17f),
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Bold);
                petGachaResultCardViews[index] =
                    new PetGachaResultCardView(
                        item,
                        animationGroup,
                        item.GetComponent<Outline>(),
                        summonImage,
                        order,
                        name,
                        status);
            }

            petGachaResultText = CreateText(
                "PetGachaResult",
                resultCard,
                "새 펫 0 · 중복 0 · 동행의 정수 +0",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.18f),
                new Vector2(0.95f, 0.29f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            petGachaResultText.enableAutoSizing = true;
            petGachaResultText.fontSizeMin = 9f;
            petGachaResultText.fontSizeMax = 13f;
            petGachaCloseButton = CreateButton(
                "PetGachaClose",
                resultCard,
                "확인",
                Gold,
                Navy,
                new Vector2(0.05f, 0.04f),
                new Vector2(0.95f, 0.16f),
                Vector2.zero,
                Vector2.zero);
            StyleRoundedButton(petGachaCloseButton, Gold);
            petGachaCloseButton.onClick.AddListener(
                ClosePetGachaResult);
            petGachaResultOverlay.gameObject.SetActive(false);
        }

        private void AdvancePetGachaReveal(float unscaledDeltaTime)
        {
            if (petGachaResultOverlay == null ||
                !petGachaResultOverlay.gameObject.activeSelf)
            {
                return;
            }

            petGachaRevealTimeline.Advance(unscaledDeltaTime);
            for (int index = 0;
                 index < petGachaResultCardViews.Length;
                 index++)
            {
                PetGachaResultCardView view =
                    petGachaResultCardViews[index];
                if (view == null ||
                    !view.Root.gameObject.activeSelf)
                {
                    continue;
                }

                float progress =
                    petGachaRevealTimeline.GetCardProgress(index);
                view.AnimationGroup.alpha = progress;
                float eased = 1f -
                    Mathf.Pow(1f - progress, 3f);
                view.Root.localScale =
                    Vector3.one * Mathf.Lerp(0.82f, 1f, eased);
                view.Border.effectDistance =
                    petGachaRevealTimeline.IsRareGlowActive(
                        index,
                        view.RareOrHigher)
                        ? new Vector2(3f, -3f)
                        : view.DefaultBorderDistance;
            }
            if (petGachaCloseButton != null)
            {
                petGachaCloseButton.interactable =
                    petGachaRevealTimeline.ResultCount == 0 ||
                    petGachaRevealTimeline.GetCardProgress(
                        petGachaRevealTimeline.ResultCount - 1) >= 1f;
            }
        }

        private void SelectGrowthTab(bool petTab)
        {
            isPetGrowthTab = petTab;
            for (int index = 0;
                 index < adventurerGrowthObjects.Length;
                 index++)
            {
                if (adventurerGrowthObjects[index] != null)
                {
                    adventurerGrowthObjects[index].SetActive(!petTab);
                }
            }

            petGrowthRoot.gameObject.SetActive(petTab);
            growthRosterText.gameObject.SetActive(!petTab);
            growthStatsTabButton.gameObject.SetActive(!petTab);
            growthSkillsTabButton.gameObject.SetActive(!petTab);
            if (petTab)
            {
                growthSkillRoot.gameObject.SetActive(false);
            }
            StyleSegmentedTab(
                adventurerGrowthTabButton,
                selected: !petTab);
            StyleSegmentedTab(
                petGrowthTabButton,
                selected: petTab);
            if (petTab)
            {
                RefreshPetInterface();
            }
            else
            {
                RefreshGrowthInterface();
                SelectGrowthSkillSubtab(isGrowthSkillSubtab);
            }
        }

        private void SelectPetAt(int index)
        {
            if (index < 0 || index >= petConfig.pets.Length)
            {
                return;
            }

            string petId = petConfig.pets[index].petId;
            PetSnapshot[] pets = petCollection.GetOwnedPets();
            if (!TryFindPet(pets, petId, out _))
            {
                return;
            }

            selectedPetId = petId;
            RefreshPetInterface();
        }

        private void RefreshPetInterface()
        {
            if (petGrowthRoot == null || petCollection == null)
            {
                return;
            }

            bool unlocked = petCollection.IsFeatureUnlocked(
                highestClearedStage);
            PetSnapshot[] pets = petCollection.GetOwnedPets();
            if (!string.IsNullOrEmpty(selectedPetId) &&
                !TryFindPet(pets, selectedPetId, out _))
            {
                selectedPetId = string.Empty;
            }
            if (string.IsNullOrEmpty(selectedPetId) &&
                pets.Length > 0)
            {
                selectedPetId = !string.IsNullOrEmpty(
                    petCollection.EquippedPetId)
                        ? petCollection.EquippedPetId
                        : pets[0].PetId;
            }

            petSummaryText.text =
                $"펫 관리    <color=#56626D>동행의 정수 " +
                $"{petCollection.CompanionEssence:N0}</color>";
            petUnlockText.text = unlocked
                ? "숲의 동행 소환\n새로운 펫을 만나고 중복 펫은 정수로 바꿔요."
                : HeroLogContentVisualSync.PetLockedMessage;
            petUnlockEyebrowText.text = unlocked
                ? "펫 소환 열림"
                : "잠금";
            int epicRemaining = Mathf.Max(
                0,
                petConfig.epicPity -
                petCollection.PullsSinceEpicOrHigher);
            int legendaryRemaining = Mathf.Max(
                0,
                petConfig.legendaryPity -
                petCollection.PullsSinceLegendaryOrHigher);
            petPityText.text =
                HeroLogContentVisualSync.GetPetPityText(
                    epicRemaining,
                    legendaryRemaining);
            petPityText.transform.parent.gameObject.SetActive(unlocked);
            for (int index = 0;
                 index < petSelectionButtons.Length;
                 index++)
            {
                PetCollectionCardView view =
                    petCollectionCardViews[index];
                PetCatalogEntry definition = petConfig.pets[index];
                bool hasPet = TryFindPet(
                    pets,
                    definition.petId,
                    out PetSnapshot pet);
                view.Icon.sprite =
                    petSpriteCatalog.GetIcon(definition.petId);
                view.Icon.color = hasPet
                    ? Color.white
                    : PetUiVisualFactory.MutedSpriteColor;
                view.NameText.text = hasPet
                    ? $"Lv.{pet.Level}\n{pet.KoreanName}"
                    : "???\n미보유";
                view.BadgeText.text = hasPet && pet.IsEquipped
                    ? "대표"
                    : string.Empty;
                view.Button.interactable = hasPet;
                view.CardImage.color = hasPet
                    ? PetUiTokens.Card
                    : PetUiTokens.CardMuted;
                Color outlineColor = !hasPet
                    ? new Color32(142, 147, 145, 110)
                    : pet.PetId == selectedPetId
                        ? PetUiTokens.Selected
                        : pet.IsEquipped
                            ? PetUiTokens.Equipped
                            : PetUiVisualFactory.RarityColor(pet.Rarity);
                view.Border.effectColor = outlineColor;
            }

            PetSnapshot? selected = FindSelectedPet(pets);
            bool hasSelection = selected.HasValue;
            if (hasSelection)
            {
                PetSnapshot pet = selected.Value;
                bool useCommittedSnapshot =
                    activePetViewSnapshot.HasValue &&
                    activePetViewSnapshot.Value.PetId == pet.PetId &&
                    activePetViewSnapshot.Value.SaveRevision ==
                        saveCoordinator.CurrentData.revision;
                PetViewSnapshot committed =
                    useCommittedSnapshot
                        ? activePetViewSnapshot.Value
                        : default;
                int displayLevel = useCommittedSnapshot
                    ? committed.Level
                    : pet.Level;
                int displayAttack = useCommittedSnapshot
                    ? committed.Attack
                    : pet.Attack;
                int displayHp = useCommittedSnapshot
                    ? committed.Hp
                    : pet.MaxHealth;
                float displayCrit = useCommittedSnapshot
                    ? committed.CriticalChance
                    : pet.CriticalChance;
                int displayPower = useCommittedSnapshot
                    ? committed.CombatPowerContribution
                    : pet.CombatPower;
                bool displayEquipped = useCommittedSnapshot
                    ? committed.Equipped
                    : pet.IsEquipped;
                petRepresentativeImage.sprite =
                    petSpriteCatalog.GetSummon(pet.PetId);
                petRepresentativeImage.color = Color.white;
                Outline detailOutline =
                    petRepresentativeCard.GetComponent<Outline>();
                detailOutline.effectColor =
                    PetUiVisualFactory.RarityColor(pet.Rarity);
                petDetailText.text =
                    $"<color=#{ColorUtility.ToHtmlStringRGB(PetUiVisualFactory.RarityColor(pet.Rarity))}>" +
                    $"{GetPetRarityName(pet.Rarity)}</color> · " +
                    $"{(displayEquipped ? "대표 펫" : "보유 펫")}\n" +
                    $"{pet.KoreanName}\n" +
                    $"Lv.{displayLevel} / {petCollection.MaximumLevel}";
                petStatsText.text =
                    $"전투력 {displayPower:N0}\n" +
                    $"공격력 {displayAttack:N0}   HP {displayHp:N0}\n" +
                    $"치명타 {displayCrit * 100f:0.0}%   " +
                    $"파티 기여 +{displayPower:N0}";
                petEffectText.text =
                    PetUiVisualFactory.RepresentativeEffect(pet);
                petEquipButton.GetComponentInChildren<TMP_Text>().text =
                    displayEquipped
                        ? "대표 펫 해제"
                        : "대표 펫으로 장착";
                petEquipButton.interactable = true;
                petLevelUpButton.interactable =
                    displayLevel < petCollection.MaximumLevel;
                petLevelUpButton.GetComponentInChildren<TMP_Text>().text =
                    displayLevel >= petCollection.MaximumLevel
                        ? "최대 레벨"
                        : "레벨업";
                petLevelCostText.text =
                    displayLevel >= petCollection.MaximumLevel
                        ? "최대 레벨에 도달했습니다."
                        : $"레벨업 비용 · 골드 " +
                            $"{(useCommittedSnapshot ? committed.NextGoldCost : PetCollectionService.GetLevelUpGoldCost(displayLevel)):N0} " +
                            $"· 동행의 정수 " +
                            $"{(useCommittedSnapshot ? committed.NextEssenceCost : PetCollectionService.GetLevelUpEssenceCost(displayLevel)):N0}";
            }
            else
            {
                petRepresentativeImage.sprite =
                    petSpriteCatalog.GetIcon("pet_moss_slime");
                petRepresentativeImage.color =
                    PetUiVisualFactory.MutedSpriteColor;
                petRepresentativeCard.GetComponent<Outline>()
                    .effectColor = new Color32(142, 147, 145, 110);
                petDetailText.text = unlocked
                    ? HeroLogContentVisualSync.PetEmptyTitle
                    : "대표 펫 슬롯 잠김";
                petStatsText.text =
                    "공격 0 · HP 0 · 치명타 0.0% · 전투력 0";
                petEffectText.text = unlocked
                    ? HeroLogContentVisualSync.PetEmptyDescription
                    : string.Empty;
                petEquipButton.interactable = false;
                petLevelUpButton.interactable = false;
                petEquipButton.GetComponentInChildren<TMP_Text>().text =
                    "대표 펫으로 장착";
                petLevelUpButton.GetComponentInChildren<TMP_Text>().text =
                    "레벨업";
                petLevelCostText.text = unlocked
                    ? "대표 펫을 선택하면 레벨업 비용을 확인할 수 있어요."
                    : string.Empty;
            }

            petSummonSingleButton.interactable = unlocked;
            petSummonTenButton.interactable = unlocked;
            bool showTutorial =
                !petCollection.HasCompletedTutorialSummon;
            petSummonSingleButton.gameObject.SetActive(!showTutorial);
            petSummonTenButton.gameObject.SetActive(!showTutorial);
            petSummonTutorialButton.interactable =
                unlocked &&
                showTutorial;
            petSummonTutorialButton.gameObject.SetActive(showTutorial);
            petSummonTutorialButton
                .GetComponentInChildren<TMP_Text>().text = unlocked
                    ? HeroLogContentVisualSync.PetTutorialAction
                    : "무료 10회 소환";
            petSummonTutorialButton.targetGraphic.color = unlocked
                ? Coral
                : HeroLogDungeonMissionVisualSync
                    .DisabledButtonBackground;
            ColorBlock tutorialColors =
                petSummonTutorialButton.colors;
            tutorialColors.disabledColor =
                HeroLogDungeonMissionVisualSync
                    .DisabledButtonBackground;
            petSummonTutorialButton.colors = tutorialColors;
            petSummonTutorialButton
                .GetComponentInChildren<TMP_Text>().color = unlocked
                    ? Color.white
                    : HeroLogDungeonMissionVisualSync
                        .DisabledButtonText;
            if (!unlocked)
            {
                petStatusText.text = string.Empty;
            }
        }

        private static bool TryFindPet(
            PetSnapshot[] pets,
            string petId,
            out PetSnapshot pet)
        {
            for (int index = 0; index < pets.Length; index++)
            {
                if (string.Equals(
                    pets[index].PetId,
                    petId,
                    StringComparison.Ordinal))
                {
                    pet = pets[index];
                    return true;
                }
            }

            pet = default;
            return false;
        }

        private PetSnapshot? FindSelectedPet(PetSnapshot[] pets)
        {
            for (int index = 0; index < pets.Length; index++)
            {
                if (pets[index].PetId == selectedPetId)
                {
                    return pets[index];
                }
            }

            return null;
        }

        private void ToggleSelectedPetEquip()
        {
            if (string.IsNullOrEmpty(selectedPetId))
            {
                return;
            }

            PetSnapshot selected =
                petCollection.GetPet(selectedPetId);
            if (selected.IsEquipped)
            {
                petCollection.Unequip();
                petStatusText.text = "대표 펫을 해제했어요";
            }
            else
            {
                PetEquipStatus status =
                    petCollection.TryEquip(selectedPetId);
                if (status != PetEquipStatus.Success)
                {
                    return;
                }

                petStatusText.text =
                    $"{selected.KoreanName}이(가) 파티와 함께해요";
            }

            SynchronizePetPartyBonuses();
            SaveEquipmentFlowState();
            RefreshInterface();
        }

        private void TryLevelUpSelectedPet()
        {
            if (string.IsNullOrEmpty(selectedPetId))
            {
                return;
            }

            PetGrowthResult result =
                petCollection.TryLevelUp(selectedPetId, gold);
            if (!result.Succeeded)
            {
                petStatusText.text = result.Status switch
                {
                    PetGrowthStatus.InsufficientGold =>
                        "골드가 부족해요",
                    PetGrowthStatus.InsufficientEssence =>
                        "동행의 정수가 부족해요",
                    PetGrowthStatus.MaximumLevel =>
                        "최대 레벨이에요",
                    _ => "펫 성장 상태를 확인해 주세요"
                };
                return;
            }

            gold = result.RemainingGold;
            PetSnapshot pet =
                petCollection.GetPet(selectedPetId);
            RecordMissionEvent(
                "growth_level_up",
                1,
                $"pet-level:{selectedPetId}:{pet.Level}:{Guid.NewGuid():N}",
                eventWillBeSavedAtomically: true);
            SynchronizePetPartyBonuses();
            if (petGachaResultOverlay != null)
            {
                petGachaResultOverlay.gameObject.SetActive(false);
            }

            bool saveSucceeded = SaveEquipmentFlowState();
            if (saveSucceeded)
            {
                activePetViewSnapshot =
                    CapturePetViewSnapshot(pet);
                petStatusText.text = "레벨업 완료";
            }
            else
            {
                activePetViewSnapshot = null;
                petStatusText.text =
                    "레벨업 저장에 실패했습니다. 저장 상태를 확인해 주세요.";
            }
            RefreshInterface();
        }

        private PetViewSnapshot CapturePetViewSnapshot(
            PetSnapshot pet)
        {
            int nextEssence = pet.Level >= petCollection.MaximumLevel
                ? 0
                : PetCollectionService.GetLevelUpEssenceCost(
                    pet.Level);
            int nextGold = pet.Level >= petCollection.MaximumLevel
                ? 0
                : PetCollectionService.GetLevelUpGoldCost(pet.Level);
            return new PetViewSnapshot(
                pet.PetId,
                pet.KoreanName,
                pet.Level,
                pet.Attack,
                pet.MaxHealth,
                pet.CriticalChance,
                pet.CombatPower,
                party.TotalCombatPower,
                nextEssence,
                nextGold,
                petCollection.CompanionEssence,
                gold,
                pet.IsEquipped,
                saveCoordinator.CurrentData.revision);
        }

        private void TrySummonPet(PetSummonType summonType)
        {
            string transactionId =
                $"pet:{Guid.NewGuid():N}";
            PetSummonBeginResult begin =
                petCollection.TryBeginSummon(
                    summonType,
                    diamonds,
                    highestClearedStage,
                    saveCoordinator.CurrentData.progress.localPlayerId,
                    transactionId,
                    DateTimeOffset.UtcNow);
            if (!begin.Succeeded)
            {
                petStatusText.text = begin.Status switch
                {
                    PetSummonStatus.Locked =>
                        "스테이지 5를 클리어하면 펫 소환이 열립니다.",
                    PetSummonStatus.InsufficientDiamonds =>
                        "다이아가 부족해요",
                    PetSummonStatus.TutorialAlreadyCompleted =>
                        "첫 무료 10회 소환을 이미 완료했어요",
                    _ => "소환 상태를 확인해 주세요"
                };
                return;
            }

            diamonds = begin.RemainingDiamonds;
            if (!SaveEquipmentFlowState())
            {
                petStatusText.text =
                    "소환 준비를 저장하지 못했어요. 다시 시도해 주세요.";
                return;
            }

            PetGachaCommitResult commit =
                petCollection.CommitPending();
            if (!commit.Succeeded)
            {
                petStatusText.text = "소환 결과를 확인하지 못했어요.";
                return;
            }

            SynchronizePetPartyBonuses();
            RecordMissionEvent(
                "pet_summon_committed",
                1,
                transactionId,
                eventWillBeSavedAtomically: true);
            RecordMissionEvent(
                "unique_pets_owned",
                petCollection.OwnedCount,
                $"unique-pets:{transactionId}",
                eventWillBeSavedAtomically: true,
                useMaximum: true);
            SaveEquipmentFlowState();
            ShowPetGachaResult(commit, recovered: false);
            RefreshInterface();
        }

        private void ShowPetGachaResult(
            PetGachaCommitResult result,
            bool recovered)
        {
            if (petGachaResultOverlay == null ||
                result.PetIds == null)
            {
                return;
            }

            int newCount = 0;
            int duplicateCount = 0;
            int essence = 0;
            PetRarity highestRarity = PetRarity.Common;
            for (int index = 0; index < result.PetIds.Length; index++)
            {
                PetRarity rarity = PetGachaGrowthConfig.ParseRarity(
                    petConfig.GetPet(result.PetIds[index]).rarity);
                if (rarity > highestRarity)
                {
                    highestRarity = rarity;
                }
            }

            for (int index = 0;
                 index < petGachaResultCardViews.Length;
                 index++)
            {
                PetGachaResultCardView view =
                    petGachaResultCardViews[index];
                bool visible = index < result.PetIds.Length;
                view.Root.gameObject.SetActive(visible);
                if (!visible)
                {
                    continue;
                }

                string petId = result.PetIds[index];
                PetCatalogEntry entry = petConfig.GetPet(petId);
                PetRarity rarity =
                    PetGachaGrowthConfig.ParseRarity(entry.rarity);
                bool duplicate = result.WasDuplicate[index];
                if (duplicate)
                {
                    duplicateCount++;
                    essence += result.Essence[index];
                }
                else
                {
                    newCount++;
                }

                view.SummonImage.sprite =
                    petSpriteCatalog.GetSummon(petId);
                view.SummonImage.color = Color.white;
                view.OrderText.text = $"{index + 1}";
                view.NameText.text = entry.koreanName;
                view.StatusText.text = duplicate
                    ? $"중복 · 정수 +{result.Essence[index]}"
                    : "새로운 동행!";
                view.StatusText.color = duplicate
                    ? HeroLogUiTheme.Secondary
                    : SkillUiTokens.Ready;
                Color rarityColor =
                    PetUiVisualFactory.RarityColor(rarity);
                bool highlighted =
                    rarity == highestRarity ||
                    string.Equals(
                        petCollection.EquippedPetId,
                        petId,
                        StringComparison.Ordinal);
                view.Border.effectColor = highlighted
                    ? rarityColor
                    : new Color(
                        rarityColor.r,
                        rarityColor.g,
                        rarityColor.b,
                        0.58f);
                view.Border.effectDistance = highlighted
                    ? new Vector2(2.5f, -2.5f)
                    : new Vector2(1.5f, -1.5f);
            }

            petGachaRecoveryText.text = recovered
                ? "중단된 소환 결과를 복구했어요. · 동일 결과 1회"
                : "결과 순서 저장 · 중단 시 동일 결과 1회 복구";
            petGachaResultText.text =
                $"새 펫 {newCount} · 중복 {duplicateCount} · " +
                $"동행의 정수 +{essence}";
            petGachaRevealTimeline.Begin(result.PetIds.Length);
            bool reduceMotion =
                deviceSettings != null &&
                deviceSettings.reduceMotion;
            if (reduceMotion)
            {
                petGachaRevealTimeline.Advance(10f);
            }
            for (int index = 0;
                 index < petGachaResultCardViews.Length;
                 index++)
            {
                PetGachaResultCardView view =
                    petGachaResultCardViews[index];
                if (view == null)
                {
                    continue;
                }

                view.RareOrHigher =
                    index < result.PetIds.Length &&
                    PetGachaGrowthConfig.ParseRarity(
                        petConfig.GetPet(result.PetIds[index]).rarity) >=
                    PetRarity.Rare;
                view.DefaultBorderDistance =
                    view.Border.effectDistance;
                view.AnimationGroup.alpha =
                    reduceMotion ? 1f : 0f;
                view.Root.localScale = Vector3.one *
                    (reduceMotion ? 1f : 0.82f);
            }
            if (petGachaCloseButton != null)
            {
                petGachaCloseButton.interactable = reduceMotion;
            }
            petGachaResultOverlay.gameObject.SetActive(true);
            petGachaResultOverlay.SetAsLastSibling();
        }

        private void ClosePetGachaResult()
        {
            petGachaResultOverlay.gameObject.SetActive(false);
            petCollection.ClearCommittedResult();
            SaveEquipmentFlowState();
            RefreshPetInterface();
        }

        private void ShowStartupPetRecovery()
        {
            if (startupPetRecoveryStatus ==
                PetRecoveryStatus.Committed)
            {
                isPetGrowthTab = true;
                ShowPetGachaResult(
                    startupPetCommitResult,
                    recovered: true);
                return;
            }

            if (startupPetRecoveryStatus ==
                PetRecoveryStatus.Refunded &&
                saveToastText != null)
            {
                saveToastText.text =
                    "소환을 완료하지 못해 사용한 다이아를 돌려드렸어요.";
                saveToastText.transform.parent.gameObject.SetActive(true);
            }
        }

        private void SynchronizePetPartyBonuses()
        {
            PetSnapshot? equipped =
                petCollection?.GetEquippedPet();
            if (equipped.HasValue)
            {
                PetSnapshot pet = equipped.Value;
                party.SetEquippedPetBonuses(
                    pet.CombatPower,
                    pet.Attack,
                    pet.MaxHealth,
                    pet.CriticalChance);
            }
            else
            {
                party.SetEquippedPetBonuses(0, 0, 0, 0f);
            }

            if (partySurvival != null)
            {
                SynchronizePartySurvival();
            }
        }

        private static string GetPetRarityName(PetRarity rarity)
        {
            return rarity switch
            {
                PetRarity.Common => "커먼",
                PetRarity.Uncommon => "언커먼",
                PetRarity.Rare => "레어",
                PetRarity.Epic => "에픽",
                PetRarity.Legendary => "레전더리",
                PetRarity.Mythic => "신화",
                _ => rarity.ToString()
            };
        }

        private TMP_Text CreateGrowthStatCard(
            string name,
            Transform parent,
            string value,
            Vector2 anchorMin,
            Vector2 anchorMax)
        {
            RectTransform card = CreateImage(
                name,
                parent,
                new Color32(255, 255, 255, 190),
                anchorMin,
                anchorMax,
                Vector2.zero,
                Vector2.zero);
            return CreateText(
                "Value",
                card,
                value,
                14,
                Navy,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(4f, 4f),
                new Vector2(-4f, -4f),
                FontStyle.Bold);
        }

        private void ShowGrowthView()
        {
            if (equipmentForgeOverlay != null)
            {
                HideEquipmentForge();
            }

            isGrowthView = true;
            isEquipmentView = false;
            isDungeonView = false;
            if (!party.IsUnlocked(selectedGrowthClass))
            {
                selectedGrowthClass = AdventurerClass.Archer;
            }

            battlefieldRoot.gameObject.SetActive(false);
            battleSkillSection?.gameObject.SetActive(false);
            equipmentPanel.gameObject.SetActive(false);
            dungeonPanel.gameObject.SetActive(false);
            growthPanel.gameObject.SetActive(true);
            growthStatusText.text = F(
                HeroLogTextKey.GrowthAppliedToSelected,
                GetClassDisplayName(selectedGrowthClass));
            SelectGrowthTab(isPetGrowthTab);
            RefreshInterface();
        }

        private void ShowAdventureView()
        {
            if (equipmentForgeOverlay != null)
            {
                HideEquipmentForge();
            }

            isGrowthView = false;
            isEquipmentView = false;
            isDungeonView = false;
            growthPanel.gameObject.SetActive(false);
            equipmentPanel.gameObject.SetActive(false);
            dungeonPanel.gameObject.SetActive(false);
            battlefieldRoot.gameObject.SetActive(true);
            battleSkillSection?.gameObject.SetActive(true);
            BringShellToFront();
            RefreshInterface();
        }

        private void SelectGrowthClass(AdventurerClass adventurerClass)
        {
            if (!party.IsUnlocked(adventurerClass))
            {
                if (adventurerClass == AdventurerClass.Mage)
                {
                    ShowMageRecruitmentOverlay();
                }
                else if (adventurerClass == AdventurerClass.Rogue)
                {
                    ShowRogueRecruitmentOverlay();
                }
                return;
            }

            selectedGrowthClass = adventurerClass;
            selectedGrowthSkillId = string.Empty;
            if (growthSkillComparePanel != null)
            {
                growthSkillComparePanel.gameObject.SetActive(false);
            }
            growthStatusText.text =
                F(
                    HeroLogTextKey.GrowthAppliedToSelected,
                    GetClassDisplayName(adventurerClass));
            RefreshGrowthInterface();
        }

        private void TryLevelUpSelected()
        {
            AdventurerSnapshot before =
                party.GetSnapshot(selectedGrowthClass);
            AdventurerGrowthResult result = party.TryLevelUp(
                selectedGrowthClass,
                gold);

            if (result.Status == AdventurerGrowthStatus.InsufficientGold)
            {
                growthStatusText.text =
                    F(
                        HeroLogTextKey.NeedMoreGold,
                        before.LevelUpCost - gold);
                return;
            }

            if (!result.Succeeded)
            {
                growthStatusText.text = result.Status ==
                    AdventurerGrowthStatus.MaximumLevel
                    ? T(HeroLogTextKey.MaximumLevel)
                    : T(HeroLogTextKey.UnlockRequired);
                return;
            }

            gold = result.RemainingGold;
            AdventurerSnapshot after =
                party.GetSnapshot(selectedGrowthClass);
            RecordMissionEvent(
                "growth_level_up",
                1,
                $"adventurer-level:{selectedGrowthClass}:{after.Level}:" +
                $"{Guid.NewGuid():N}",
                eventWillBeSavedAtomically: true);
            SynchronizePartySurvival();
            growthStatusText.text =
                $"{GetClassDisplayName(selectedGrowthClass)} " +
                F(HeroLogTextKey.Level, after.Level) +
                $" · 전투력 +{after.CombatPower - before.CombatPower:N0}";
            SaveEquipmentFlowState();
            RefreshInterface();
        }

        private void RefreshGrowthInterface()
        {
            if (growthPanel == null)
            {
                return;
            }

            RefreshGrowthClassButton(
                archerGrowthButton,
                AdventurerClass.Archer);
            RefreshGrowthClassButton(
                warriorGrowthButton,
                AdventurerClass.Warrior);
            RefreshGrowthClassButton(
                mageGrowthButton,
                AdventurerClass.Mage);
            RefreshGrowthClassButton(
                rogueGrowthButton,
                AdventurerClass.Rogue);

            AdventurerSnapshot selected =
                party.GetSnapshot(selectedGrowthClass);
            growthRosterText.text = F(
                HeroLogTextKey.OwnedLocked,
                party.UnlockedCount,
                AdventurerParty.MaximumPartySize - party.UnlockedCount);
            growthPortraitImage.sprite =
                selectedGrowthClass switch
                {
                    AdventurerClass.Warrior => warriorSprite,
                    AdventurerClass.Archer => heroSprite,
                    AdventurerClass.Mage => mageArtCatalog.Portrait,
                    AdventurerClass.Rogue => rogueArtCatalog.Portrait,
                    _ => null
                };
            growthPortraitImage.color = growthPortraitImage.sprite == null
                ? Mint
                : Color.white;
            growthClassText.text =
                GetClassDisplayName(selectedGrowthClass);
            growthClassText.color = selectedGrowthClass switch
            {
                AdventurerClass.Mage => HeroLogUiTokens.Violet,
                AdventurerClass.Rogue =>
                    new Color32(85, 201, 154, 255),
                _ => Coral
            };
            growthLevelText.text =
                $"{GetClassNickname(selectedGrowthClass)}  ·  " +
                F(HeroLogTextKey.Level, selected.Level);
            growthPowerText.text =
                F(HeroLogTextKey.CombatPower, selected.CombatPower);
            growthAttackText.text =
                $"공격력\n{selected.AttackDamage:N0}";
            growthHealthText.text =
                $"최대 HP\n{selected.MaxHealth:N0}";
            growthCriticalText.text =
                $"치명타\n{selected.CriticalChance * 100f:0.0}%";

            growthLevelUpButton.interactable =
                selected.IsUnlocked &&
                selected.Level < AdventurerParty.MaximumLevel;
            growthLevelUpButton.targetGraphic.color =
                growthLevelUpButton.interactable
                    ? Gold
                    : HeroLogUiTheme.Disabled;
            growthLevelUpText.text =
                selected.Level >= AdventurerParty.MaximumLevel
                    ? T(HeroLogTextKey.MaximumLevel)
                    : F(HeroLogTextKey.Grow, selected.LevelUpCost);
            RefreshGrowthSkillPanel();
        }

        private void RefreshGrowthClassButton(
            Button button,
            AdventurerClass adventurerClass)
        {
            AdventurerSnapshot snapshot = party.GetSnapshot(adventurerClass);
            bool isSelected = adventurerClass == selectedGrowthClass;
            button.interactable =
                snapshot.IsUnlocked ||
                adventurerClass == AdventurerClass.Mage ||
                adventurerClass == AdventurerClass.Rogue;
            button.targetGraphic.color = !snapshot.IsUnlocked
                ? HeroLogUiTheme.SurfaceSubtle
                : isSelected
                    ? Gold
                    : HeroLogUiTheme.Surface;
            Outline outline = button.GetComponent<Outline>();
            if (outline != null)
            {
                outline.effectColor = isSelected
                    ? SkillUiTokens.Outline
                    : new Color32(37, 52, 67, 45);
                outline.effectDistance = isSelected
                    ? new Vector2(2f, -2f)
                    : new Vector2(1f, -1f);
            }

            TMP_Text label = button.GetComponentInChildren<TMP_Text>();
            label.text = snapshot.IsUnlocked
                ? $"{GetClassDisplayName(adventurerClass)}" +
                    "\n" +
                    F(HeroLogTextKey.Level, snapshot.Level)
                : $"{GetClassDisplayName(adventurerClass)}" +
                    "\n" +
                    T(HeroLogTextKey.UnlockRequired);
        }

        private void RefreshNavigation()
        {
            if (growNavigationText == null ||
                gearNavigationText == null ||
                adventureNavigationText == null ||
                dungeonNavigationText == null ||
                shopNavigationText == null)
            {
                return;
            }

            bool navigationEnabled =
                dungeonBattlePanel == null ||
                !dungeonBattlePanel.gameObject.activeSelf;
            growNavigationButton.interactable = navigationEnabled;
            gearNavigationButton.interactable = navigationEnabled;
            adventureNavigationButton.interactable =
                navigationEnabled;
            dungeonNavigationButton.interactable =
                navigationEnabled;
            shopNavigationButton.interactable = false;

            HeroLogNavigationTab activeTab = isGrowthView
                ? HeroLogNavigationTab.Growth
                : isEquipmentView
                    ? HeroLogNavigationTab.Equipment
                    : isDungeonView
                        ? HeroLogNavigationTab.Dungeon
                        : HeroLogNavigationTab.Adventure;
            HeroLogNavigationState navigation =
                new HeroLogNavigationState(activeTab);
            ApplyNavigationState(
                growNavigationButton,
                growNavigationText,
                navigation.IsActive(HeroLogNavigationTab.Growth));
            ApplyNavigationState(
                gearNavigationButton,
                gearNavigationText,
                navigation.IsActive(HeroLogNavigationTab.Equipment));
            ApplyNavigationState(
                adventureNavigationButton,
                adventureNavigationText,
                navigation.IsActive(HeroLogNavigationTab.Adventure));
            ApplyNavigationState(
                dungeonNavigationButton,
                dungeonNavigationText,
                navigation.IsActive(HeroLogNavigationTab.Dungeon));
            ApplyNavigationState(
                shopNavigationButton,
                shopNavigationText,
                active: false);

            if (adventureNavigationIcon != null)
            {
                adventureNavigationIcon.GetComponent<Image>().color =
                    navigation.IsActive(HeroLogNavigationTab.Adventure)
                        ? HeroLogUiTokens.Action
                        : HeroLogUiTokens.Cream;
            }
        }

        private void BringShellToFront()
        {
            topResourceBarRoot?.SetAsLastSibling();
            bottomNavigationRoot?.SetAsLastSibling();
        }

        private static void ApplyNavigationState(
            Button button,
            TMP_Text label,
            bool active)
        {
            button.targetGraphic.color = active
                ? new Color32(255, 199, 72, 32)
                : new Color32(255, 255, 255, 0);
            label.color = active
                ? HeroLogUiTokens.Ink
                : HeroLogUiTokens.Secondary;
        }

        private static string GetClassDisplayName(
            AdventurerClass adventurerClass)
        {
            return HeroLogLocalization.ClassName(adventurerClass);
        }

        private static string GetClassNickname(
            AdventurerClass adventurerClass)
        {
            return HeroLogLocalization.ClassNickname(adventurerClass);
        }

        private static string GetHeroDisplayName(
            AdventurerClass adventurerClass)
        {
            return adventurerClass switch
            {
                AdventurerClass.Warrior => "불씨",
                AdventurerClass.Archer => "바람",
                AdventurerClass.Mage => "별빛",
                AdventurerClass.Rogue => "그림자",
                _ => GetClassDisplayName(adventurerClass)
            };
        }

        private static string GetSlotDisplayName(EquipmentSlot slot)
        {
            return HeroLogLocalization.SlotName(slot);
        }

        private static string GetShortItemName(string displayName)
        {
            return displayName.Length <= 13
                ? displayName
                : displayName.Substring(0, 12) + "…";
        }

        private static string GetEquipmentDisplayName(
            EquipmentItemSnapshot item)
        {
            return HeroLogLocalization.EquipmentName(
                item.Id,
                item.DisplayName);
        }

        private static string FormatEquipmentStats(
            EquipmentItemSnapshot item)
        {
            string value = $"전투력 +{item.CombatPower:N0}";
            if (item.AttackDamage > 0)
            {
                value = $"공격력 +{item.AttackDamage} · " + value;
            }

            if (item.MaxHealth > 0)
            {
                value = $"HP +{item.MaxHealth}  ·  " + value;
            }

            if (item.CriticalChance > 0f)
            {
                value =
                    $"치명타 +{item.CriticalChance * 100f:0.0}% · " +
                    value;
            }

            return value;
        }

        private static Color GetRarityColor(EquipmentRarity rarity)
        {
            return rarity switch
            {
                EquipmentRarity.Common => Navy,
                EquipmentRarity.Uncommon => new Color32(37, 143, 95, 255),
                EquipmentRarity.Rare => new Color32(45, 116, 190, 255),
                EquipmentRarity.Epic => new Color32(126, 76, 176, 255),
                EquipmentRarity.Legendary => new Color32(201, 137, 24, 255),
                EquipmentRarity.Mythic => Coral,
                _ => Navy
            };
        }

        private static Sprite GetSpriteAt(Sprite[] sprites, int index)
        {
            return sprites != null &&
                index >= 0 &&
                index < sprites.Length
                    ? sprites[index]
                    : null;
        }

        private Sprite LoadSkillIcon(string iconResourceId)
        {
            if (rogueArtCatalog != null &&
                rogueArtCatalog.TryGetSkillIcon(
                    iconResourceId,
                    out Sprite rogueIcon))
            {
                return rogueIcon;
            }

            if (mageArtCatalog != null &&
                mageArtCatalog.TryGetSkillIcon(
                    iconResourceId,
                    out Sprite mageIcon))
            {
                return mageIcon;
            }

            return SkillUiVisualFactory.LoadSkillIcon(iconResourceId);
        }

        private bool IsFinalSkillIcon(string iconResourceId)
        {
            return rogueArtCatalog != null &&
                    rogueArtCatalog.TryGetSkillIcon(
                        iconResourceId,
                        out _) ||
                mageArtCatalog != null &&
                    mageArtCatalog.TryGetSkillIcon(
                        iconResourceId,
                        out _);
        }

        private Sprite GetEquipmentSprite(
            AdventurerClass adventurerClass,
            int slotIndex)
        {
            if (adventurerClass == AdventurerClass.Rogue &&
                rogueArtCatalog != null)
            {
                return rogueArtCatalog.GetEquipmentSlot(slotIndex);
            }

            return adventurerClass == AdventurerClass.Mage &&
                   mageArtCatalog != null
                ? mageArtCatalog.GetEquipmentSlot(slotIndex)
                : GetSpriteAt(equipmentSlotSprites, slotIndex);
        }

        private static string T(HeroLogTextKey key)
        {
            return HeroLogLocalization.Get(key);
        }

        private static string F(HeroLogTextKey key, params object[] args)
        {
            return HeroLogLocalization.Format(key, args);
        }

        private static Color GetRarityBackground(
            EquipmentRarity rarity)
        {
            return rarity switch
            {
                EquipmentRarity.Common =>
                    new Color32(238, 239, 234, 255),
                EquipmentRarity.Uncommon =>
                    new Color32(203, 238, 211, 255),
                EquipmentRarity.Rare =>
                    new Color32(199, 228, 247, 255),
                EquipmentRarity.Epic =>
                    new Color32(222, 207, 243, 255),
                EquipmentRarity.Legendary =>
                    new Color32(255, 224, 142, 255),
                EquipmentRarity.Mythic =>
                    new Color32(255, 199, 191, 255),
                _ => Color.white
            };
        }

        private void BuildGroundTrack(RectTransform field)
        {
            groundTileA = CreateGroundTile("GroundTileA", field);
            groundTileB = CreateGroundTile("GroundTileB", field);
            groundTileA.anchoredPosition = new Vector2(0f, -66f);
            groundTileB.anchoredPosition =
                new Vector2(GroundLoopWidth, -66f);
        }

        private RectTransform CreateGroundTile(string name, Transform parent)
        {
            RectTransform tile = CreateImage(
                name,
                parent,
                new Color32(144, 196, 94, 92),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            tile.sizeDelta = new Vector2(GroundLoopWidth, 30f);

            for (int index = 0; index < 6; index++)
            {
                RectTransform mark = CreateImage(
                    $"GrassMark{index + 1}",
                    tile,
                    index % 2 == 0
                        ? new Color32(67, 121, 98, 180)
                        : new Color32(174, 220, 95, 190),
                    new Vector2(0.5f, 0.5f),
                    new Vector2(0.5f, 0.5f),
                    Vector2.zero,
                    Vector2.zero);
                mark.sizeDelta = new Vector2(24f, 5f);
                mark.anchoredPosition = new Vector2(
                    -150f + index * 60f,
                    index % 2 == 0 ? 4f : -5f);
                mark.localRotation = Quaternion.Euler(
                    0f,
                    0f,
                    index % 2 == 0 ? 12f : -9f);
            }

            return tile;
        }

        private MonsterVisual CreateMonsterVisual(
            string name,
            Transform parent,
            int id,
            string label,
            Sprite sprite,
            Vector2 size,
            RuntimeAnimatorController animatorController,
            float facingScaleX)
        {
            RectTransform root = CreateAvatar(
                name,
                parent,
                Lime,
                Vector2.zero,
                label,
                sprite,
                size,
                animatorController);

            CanvasGroup canvasGroup = root.gameObject.AddComponent<CanvasGroup>();
            return new MonsterVisual(
                id,
                root,
                root.GetComponent<Image>(),
                root.GetComponent<Animator>(),
                canvasGroup,
                facingScaleX);
        }

        private void BuildBottomNavigation(RectTransform safeArea)
        {
            RectTransform navigation = CreateImage(
                "BottomNavigation",
                safeArea,
                HeroLogUiTokens.Paper,
                Vector2.zero,
                new Vector2(1f, 0f),
                Vector2.zero,
                new Vector2(
                    0f,
                    AppSafeAreaScaffold.BottomNavigationHeight));
            bottomNavigationRoot = navigation;
            CreateImage(
                "TopLine",
                navigation,
                HeroLogUiTokens.Line,
                new Vector2(0f, 1f),
                Vector2.one,
                new Vector2(0f, -1f),
                Vector2.zero);

            HeroLogTextKey[] labelKeys =
            {
                HeroLogTextKey.Growth,
                HeroLogTextKey.Equipment,
                HeroLogTextKey.Adventure,
                HeroLogTextKey.Dungeon,
                HeroLogTextKey.Shop
            };
            string[] labels =
            {
                T(labelKeys[0]),
                T(labelKeys[1]),
                T(labelKeys[2]),
                T(labelKeys[3]),
                T(labelKeys[4])
            };
            for (int index = 0; index < labels.Length; index++)
            {
                float min = index / (float)labels.Length;
                float max = (index + 1) / (float)labels.Length;
                Button navigationButton = CreateButton(
                    $"{labels[index]}Navigation",
                    navigation,
                    labels[index],
                    new Color32(255, 255, 255, 0),
                    index == 2 ? Gold : Navy,
                    new Vector2(min, 0f),
                    new Vector2(max, 1f),
                    new Vector2(2f, 0f),
                    new Vector2(-2f, 0f));
                TMP_Text navigationText =
                    navigationButton.GetComponentInChildren<TMP_Text>();
                navigationText.enableAutoSizing = true;
                navigationText.fontSizeMin = HeroLogUiTheme.MicroSize;
                navigationText.fontSizeMax = 11;
                navigationText.rectTransform.anchorMin =
                    new Vector2(0f, 0.03f);
                navigationText.rectTransform.anchorMax =
                    new Vector2(1f, 0.48f);
                HeroLogTypography.Apply(
                    navigationText,
                    HeroLogTypography.Label);
                HeroLogNavigationTab navigationTab =
                    (HeroLogNavigationTab)index;
                if (navigationTab != HeroLogNavigationTab.Adventure)
                {
                    RectTransform iconRoot = CreateImage(
                        "Icon",
                        navigationButton.transform,
                        Color.white,
                        new Vector2(0.5f, 0.70f),
                        new Vector2(0.5f, 0.70f),
                        Vector2.zero,
                        Vector2.zero);
                    iconRoot.sizeDelta =
                        Vector2.one *
                        BottomNavigationIconCatalog.GetSize(
                            navigationTab);
                    Image iconImage = iconRoot.GetComponent<Image>();
                    iconImage.sprite =
                        SkillUiVisualFactory.GetFallbackIcon(
                            BottomNavigationIconCatalog.GetSpriteKey(
                                navigationTab));
                    iconImage.preserveAspect = true;
                }

                if (labelKeys[index] == HeroLogTextKey.Growth)
                {
                    growNavigationButton = navigationButton;
                    growNavigationText = navigationText;
                    growNavigationButton.onClick.AddListener(ShowGrowthView);
                }
                else if (labelKeys[index] == HeroLogTextKey.Equipment)
                {
                    gearNavigationButton = navigationButton;
                    gearNavigationText = navigationText;
                    gearNavigationButton.onClick.AddListener(
                        ShowEquipmentView);
                }
                else if (labelKeys[index] == HeroLogTextKey.Adventure)
                {
                    adventureNavigationButton = navigationButton;
                    adventureNavigationText = navigationText;
                    adventureNavigationButton.onClick.AddListener(
                        ShowAdventureView);
                    adventureNavigationIcon = CreateImage(
                        "AdventureIcon",
                        navigationButton.transform,
                        HeroLogUiTokens.Action,
                        new Vector2(0.5f, 1f),
                        new Vector2(0.5f, 1f),
                        Vector2.zero,
                        Vector2.zero);
                    adventureNavigationIcon.sizeDelta =
                        Vector2.one * HeroLogUiTokens.AdventureIconSize;
                    adventureNavigationIcon.anchoredPosition =
                        new Vector2(
                            0f,
                            -HeroLogUiTokens.AdventureIconSize * 0.5f +
                            HeroLogUiTokens.AdventureIconLift);
                    Image adventureIconImage =
                        adventureNavigationIcon.GetComponent<Image>();
                    adventureIconImage.sprite =
                        SkillUiVisualFactory.Circle;
                    adventureIconImage.preserveAspect = true;
                    Outline adventureOutline =
                        adventureNavigationIcon.gameObject
                            .AddComponent<Outline>();
                    adventureOutline.effectColor =
                        HeroLogUiTokens.Ink;
                    adventureOutline.effectDistance =
                        new Vector2(
                            HeroLogUiTokens.StrongBorderWidth,
                            -HeroLogUiTokens.StrongBorderWidth);
                    RectTransform iconRoot = CreateImage(
                        "Icon",
                        adventureNavigationIcon,
                        Color.white,
                        Vector2.zero,
                        Vector2.one,
                        Vector2.zero,
                        Vector2.zero);
                    Image iconImage = iconRoot.GetComponent<Image>();
                    iconImage.sprite =
                        SkillUiVisualFactory.GetFallbackIcon(
                            BottomNavigationIconCatalog.GetSpriteKey(
                                HeroLogNavigationTab.Adventure));
                    iconImage.preserveAspect = true;
                    iconRoot.anchorMin = Vector2.one * 0.5f;
                    iconRoot.anchorMax = Vector2.one * 0.5f;
                    iconRoot.sizeDelta =
                        Vector2.one *
                        BottomNavigationIconCatalog.GetSize(
                            HeroLogNavigationTab.Adventure);
                    iconRoot.anchoredPosition = Vector2.zero;
                }
                else if (labelKeys[index] == HeroLogTextKey.Dungeon)
                {
                    dungeonNavigationButton = navigationButton;
                    dungeonNavigationText = navigationText;
                    dungeonNavigationButton.onClick.AddListener(
                        ShowDungeonView);
                }
                else
                {
                    shopNavigationButton = navigationButton;
                    shopNavigationText = navigationText;
                }
            }
        }

        private RectTransform CreateAvatar(
            string name,
            Transform parent,
            Color color,
            Vector2 anchoredPosition,
            string label,
            Sprite sprite,
            Vector2 size,
            RuntimeAnimatorController animatorController)
        {
            RectTransform avatar = CreateImage(
                name,
                parent,
                color,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                anchoredPosition,
                anchoredPosition);
            avatar.sizeDelta = size;

            Image image = avatar.GetComponent<Image>();
            if (sprite != null)
            {
                image.sprite = sprite;
                image.color = Color.white;
                image.preserveAspect = true;
            }
            else
            {
                CreateText(
                    "Label",
                    avatar,
                    label,
                    14,
                    Navy,
                    TextAnchor.MiddleCenter,
                    Vector2.zero,
                    Vector2.one,
                    Vector2.zero,
                    Vector2.zero,
                    FontStyle.Bold);
            }

            if (animatorController != null)
            {
                Animator animator = avatar.gameObject.AddComponent<Animator>();
                animator.runtimeAnimatorController = animatorController;
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            }

            return avatar;
        }

        private RectTransform CreateImage(
            string name,
            Transform parent,
            Color color,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            GameObject gameObject = CreateObject(name, parent);
            RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.offsetMin = offsetMin;
            rectTransform.offsetMax = offsetMax;

            Image image = gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return rectTransform;
        }

        private TMP_Text CreateText(
            string name,
            Transform parent,
            string value,
            int fontSize,
            Color color,
            TextAnchor alignment,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax,
            FontStyle fontStyle)
        {
            GameObject gameObject = CreateObject(name, parent);
            RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.offsetMin = offsetMin;
            rectTransform.offsetMax = offsetMax;

            TextMeshProUGUI text = gameObject.AddComponent<TextMeshProUGUI>();
            text.font = fontAsset;
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = fontStyle == FontStyle.Bold
                ? FontStyles.Bold
                : FontStyles.Normal;
            text.color = color;
            text.alignment = ToTmpAlignment(alignment);
            text.enableAutoSizing = false;
            text.raycastTarget = false;
            return text;
        }

        private Button CreateButton(
            string name,
            Transform parent,
            string label,
            Color backgroundColor,
            Color textColor,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            RectTransform root = CreateImage(
                name,
                parent,
                backgroundColor,
                anchorMin,
                anchorMax,
                offsetMin,
                offsetMax);
            Image background = root.GetComponent<Image>();
            background.raycastTarget = true;

            Button button = root.gameObject.AddComponent<Button>();
            button.targetGraphic = background;

            TMP_Text labelText = CreateText(
                "Label",
                root,
                label,
                12,
                textColor,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(4f, 2f),
                new Vector2(-4f, -2f),
                FontStyle.Bold);
            labelText.enableAutoSizing = true;
            labelText.fontSizeMin = HeroLogUiTheme.MicroSize;
            labelText.fontSizeMax = 12;
            return button;
        }

        private void StyleRoundedPanel(
            RectTransform root,
            Color fill,
            Color outlineColor,
            bool addShadow)
        {
            Image image = root.GetComponent<Image>();
            image.sprite = SkillUiVisualFactory.RoundedRectangle;
            image.type = Image.Type.Sliced;
            image.color = fill;

            if (addShadow)
            {
                Shadow shadow = root.GetComponent<Shadow>() ??
                    root.gameObject.AddComponent<Shadow>();
                shadow.effectColor = SkillUiTokens.Shadow;
                shadow.effectDistance = new Vector2(0f, -3f);
                shadow.useGraphicAlpha = true;
            }

            if (outlineColor.a > 0f)
            {
                Outline outline = root.GetComponent<Outline>() ??
                    root.gameObject.AddComponent<Outline>();
                outline.effectColor = outlineColor;
                outline.effectDistance = new Vector2(
                    SkillUiTokens.BorderWidth,
                    -SkillUiTokens.BorderWidth);
                outline.useGraphicAlpha = true;
            }
        }

        private void StyleRoundedButton(
            Button button,
            Color backgroundColor)
        {
            Image image = button.targetGraphic as Image;
            if (image == null)
            {
                return;
            }

            image.sprite = SkillUiVisualFactory.RoundedRectangle;
            image.type = Image.Type.Sliced;
            image.color = backgroundColor;
            Outline outline = button.GetComponent<Outline>() ??
                button.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color32(37, 52, 67, 90);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = true;
        }

        private void StylePrimaryButton(Button button)
        {
            StyleRoundedButton(button, HeroLogUiTokens.Action);
            Outline outline = button.GetComponent<Outline>();
            outline.effectColor = HeroLogUiTokens.Ink;
            outline.effectDistance = new Vector2(
                HeroLogUiTokens.StrongBorderWidth,
                -HeroLogUiTokens.StrongBorderWidth);
            Shadow shadow = button.GetComponent<Shadow>() ??
                button.gameObject.AddComponent<Shadow>();
            shadow.effectColor = HeroLogUiTokens.CardShadow;
            shadow.effectDistance = new Vector2(
                HeroLogUiTokens.CardShadowX,
                HeroLogUiTokens.CardShadowY);
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color32(235, 235, 235, 255);
            colors.disabledColor = HeroLogUiTokens.Disabled;
            button.colors = colors;
        }

        private void StyleSecondaryButton(Button button)
        {
            StyleRoundedButton(button, HeroLogUiTokens.Cream);
            Outline outline = button.GetComponent<Outline>();
            outline.effectColor = HeroLogUiTokens.Line;
            outline.effectDistance = new Vector2(
                HeroLogUiTokens.StandardBorderWidth,
                -HeroLogUiTokens.StandardBorderWidth);
        }

        private void StyleSegmentedTab(Button button, bool selected)
        {
            StyleRoundedButton(
                button,
                selected
                    ? HeroLogUiTokens.Action
                    : HeroLogUiTokens.Cream);
            Outline outline = button.GetComponent<Outline>();
            outline.effectColor = selected
                ? HeroLogUiTokens.Ink
                : HeroLogUiTokens.Line;
            outline.effectDistance = new Vector2(
                HeroLogUiTokens.StandardBorderWidth,
                -HeroLogUiTokens.StandardBorderWidth);
        }

        private void StylePaperCard(
            RectTransform card,
            bool important)
        {
            StyleRoundedPanel(
                card,
                HeroLogUiTokens.Paper,
                important
                    ? HeroLogUiTokens.Ink
                    : HeroLogUiTokens.Line,
                addShadow: important);
            if (important)
            {
                Shadow shadow = card.GetComponent<Shadow>();
                shadow.effectColor = HeroLogUiTokens.CardShadow;
                shadow.effectDistance = new Vector2(
                    HeroLogUiTokens.CardShadowX,
                    HeroLogUiTokens.CardShadowY);
            }
        }

        private SkillCardView CreateSkillCardView(
            string name,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            bool compact)
        {
            RectTransform root = CreateImage(
                name,
                parent,
                SkillUiTokens.Card,
                anchorMin,
                anchorMax,
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                root,
                SkillUiTokens.Card,
                SkillUiTokens.Outline,
                addShadow: false);
            Image cardImage = root.GetComponent<Image>();
            cardImage.raycastTarget = true;
            root.gameObject.AddComponent<CanvasGroup>();
            Button button = root.gameObject.AddComponent<Button>();
            button.targetGraphic = cardImage;
            Shadow readyGlow = root.gameObject.AddComponent<Shadow>();
            readyGlow.effectColor =
                new Color32(98, 201, 151, 0);
            readyGlow.effectDistance = Vector2.zero;
            readyGlow.useGraphicAlpha = true;

            RectTransform partyBadge = CreateImage(
                "PartyNumberBadge",
                root,
                Navy,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                Vector2.zero,
                Vector2.zero);
            partyBadge.sizeDelta =
                Vector2.one * PartySkillDock.SlotNumberSize;
            partyBadge.anchoredPosition = new Vector2(9f, -9f);
            Image partyBadgeImage = partyBadge.GetComponent<Image>();
            partyBadgeImage.sprite = SkillUiVisualFactory.Circle;
            partyBadgeImage.preserveAspect = true;
            TMP_Text partyNumberText = CreateText(
                "PartyNumber",
                partyBadge,
                "1",
                8,
                Color.white,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            RectTransform iconTileRoot = CreateImage(
                "IconTile",
                root,
                SkillUiTokens.IconTile,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            iconTileRoot.sizeDelta = Vector2.one * 43f;
            iconTileRoot.anchoredPosition = new Vector2(0f, 8f);
            StyleRoundedPanel(
                iconTileRoot,
                SkillUiTokens.IconTile,
                new Color32(37, 52, 67, 75),
                addShadow: false);
            Image iconTile = iconTileRoot.GetComponent<Image>();

            RectTransform iconRoot = CreateImage(
                "SkillIcon",
                iconTileRoot,
                Color.white,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            iconRoot.sizeDelta =
                Vector2.one * PartySkillDock.IconSize;
            Image icon = iconRoot.GetComponent<Image>();
            icon.sprite =
                SkillUiVisualFactory.GetFallbackIcon("locked");
            icon.preserveAspect = true;

            RectTransform cooldownMaskRoot = CreateImage(
                "CooldownRadial",
                iconTileRoot,
                SkillUiTokens.Cooldown,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            cooldownMaskRoot.sizeDelta =
                Vector2.one * PartySkillDock.IconSize;
            Image cooldownMask =
                cooldownMaskRoot.GetComponent<Image>();
            cooldownMask.sprite = SkillUiVisualFactory.Circle;
            cooldownMask.type = Image.Type.Filled;
            cooldownMask.fillMethod = Image.FillMethod.Radial360;
            cooldownMask.fillOrigin = 2;
            cooldownMask.fillClockwise = false;
            cooldownMask.fillAmount = 0.3f;
            cooldownMask.preserveAspect = true;

            TMP_Text cooldownText = CreateText(
                "CooldownSeconds",
                iconTileRoot,
                "2.4",
                18,
                Color.white,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            RectTransform incapableBackground = CreateImage(
                "IncapacitatedShade",
                iconTileRoot,
                new Color32(34, 43, 50, 150),
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            TMP_Text incapacitatedText = CreateText(
                "Incapacitated",
                incapableBackground,
                "전투불능",
                compact ? 7 : 8,
                Color.white,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            TMP_Text nameText = CreateText(
                "SkillName",
                root,
                "스킬명",
                HeroLogUiTheme.CaptionSize,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.02f, 0.13f),
                new Vector2(0.98f, 0.29f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            nameText.enableAutoSizing = true;
            nameText.fontSizeMin = 7;
            nameText.fontSizeMax = HeroLogUiTheme.CaptionSize;
            TMP_Text stateText = CreateText(
                "SkillState",
                root,
                "직업",
                HeroLogUiTheme.MicroSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleCenter,
                new Vector2(0.02f, 0.005f),
                new Vector2(0.98f, 0.14f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            cooldownMaskRoot.gameObject.SetActive(false);
            cooldownText.gameObject.SetActive(false);
            incapableBackground.gameObject.SetActive(false);
            return new SkillCardView(
                button,
                cardImage,
                root.GetComponent<Outline>(),
                readyGlow,
                iconTile,
                icon,
                partyNumberText,
                nameText,
                stateText,
                cooldownMask,
                cooldownText,
                incapacitatedText);
        }

        private GrowthSkillCardView CreateGrowthSkillCard(
            string name,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            int index)
        {
            RectTransform root = CreateImage(
                name,
                parent,
                SkillUiTokens.Card,
                anchorMin,
                anchorMax,
                Vector2.zero,
                Vector2.zero);
            StyleRoundedPanel(
                root,
                SkillUiTokens.Card,
                new Color32(37, 52, 67, 70),
                addShadow: false);
            Image cardImage = root.GetComponent<Image>();
            cardImage.raycastTarget = true;
            Button button = root.gameObject.AddComponent<Button>();
            button.targetGraphic = cardImage;

            RectTransform iconTile = CreateImage(
                "IconTile",
                root,
                SkillUiTokens.IconTile,
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            iconTile.pivot = new Vector2(0f, 0.5f);
            iconTile.anchoredPosition = new Vector2(8f, 0f);
            iconTile.sizeDelta = Vector2.one * 54f;
            StyleRoundedPanel(
                iconTile,
                SkillUiTokens.IconTile,
                new Color32(37, 52, 67, 75),
                addShadow: false);
            RectTransform iconRoot = CreateImage(
                "Icon",
                iconTile,
                Color.white,
                new Vector2(0.13f, 0.13f),
                new Vector2(0.87f, 0.87f),
                Vector2.zero,
                Vector2.zero);
            Image icon = iconRoot.GetComponent<Image>();
            icon.preserveAspect = true;
            icon.sprite =
                SkillUiVisualFactory.GetFallbackIcon("locked");

            TMP_Text roleText = CreateText(
                "Role",
                root,
                "역할",
                HeroLogUiTheme.MicroSize,
                SkillUiTokens.Ready,
                TextAnchor.MiddleLeft,
                new Vector2(0.205f, 0.62f),
                new Vector2(0.73f, 0.93f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            TMP_Text statusText = CreateText(
                "Status",
                root,
                index == 0 ? "장착 중" : "장착",
                HeroLogUiTheme.MicroSize,
                index == 0 ? SkillUiTokens.Ready : Navy,
                TextAnchor.MiddleRight,
                new Vector2(0.72f, 0.62f),
                new Vector2(0.965f, 0.93f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            TMP_Text nameText = CreateText(
                "Name",
                root,
                "스킬 이름 · Lv.1",
                HeroLogUiTheme.LabelSize,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.205f, 0.32f),
                new Vector2(0.965f, 0.66f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            TMP_Text effectText = CreateText(
                "Effect",
                root,
                "한 줄 효과 설명",
                HeroLogUiTheme.MicroSize,
                HeroLogUiTheme.Secondary,
                TextAnchor.MiddleLeft,
                new Vector2(0.205f, 0.04f),
                new Vector2(0.965f, 0.34f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            effectText.enableAutoSizing = true;
            effectText.fontSizeMin = 10;
            effectText.fontSizeMax = 10;
            return new GrowthSkillCardView(
                button,
                cardImage,
                root.GetComponent<Outline>(),
                icon,
                roleText,
                nameText,
                effectText,
                statusText);
        }

        private TMP_Text CreateInfoRow(
            string name,
            Transform parent,
            string label,
            Vector2 anchorMin,
            Vector2 anchorMax)
        {
            RectTransform row = CreateImage(
                name + "Row",
                parent,
                new Color32(255, 255, 255, 0),
                anchorMin,
                anchorMax,
                Vector2.zero,
                Vector2.zero);
            CreateImage(
                "Divider",
                row,
                new Color32(37, 52, 67, 35),
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                Vector2.zero,
                new Vector2(0f, 1f));
            TMP_Text text = CreateText(
                name,
                row,
                label,
                HeroLogUiTheme.MicroSize,
                Navy,
                TextAnchor.MiddleLeft,
                Vector2.zero,
                Vector2.one,
                new Vector2(4f, 0f),
                new Vector2(-4f, 0f),
                FontStyle.Bold);
            text.enableAutoSizing = true;
            text.fontSizeMin = 8;
            text.fontSizeMax = HeroLogUiTheme.MicroSize;
            return text;
        }

        private static TextAlignmentOptions ToTmpAlignment(
            TextAnchor alignment)
        {
            return alignment switch
            {
                TextAnchor.UpperLeft => TextAlignmentOptions.TopLeft,
                TextAnchor.UpperCenter => TextAlignmentOptions.Top,
                TextAnchor.UpperRight => TextAlignmentOptions.TopRight,
                TextAnchor.MiddleLeft => TextAlignmentOptions.Left,
                TextAnchor.MiddleCenter => TextAlignmentOptions.Center,
                TextAnchor.MiddleRight => TextAlignmentOptions.Right,
                TextAnchor.LowerLeft => TextAlignmentOptions.BottomLeft,
                TextAnchor.LowerCenter => TextAlignmentOptions.Bottom,
                TextAnchor.LowerRight => TextAlignmentOptions.BottomRight,
                _ => TextAlignmentOptions.Center
            };
        }

        private MonsterVisual GetMonsterVisual(int id)
        {
            return firstMonster.Id == id ? firstMonster : secondMonster;
        }

        private static GameObject CreateObject(string name, Transform parent)
        {
            GameObject gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, false);
            return gameObject;
        }

        private static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<InputSystemUIInputModule>();
        }

        private sealed class MissionDailyRowView
        {
            public MissionDailyRowView(
                Image background,
                Image icon,
                TMP_Text nameText,
                TMP_Text progressText,
                TMP_Text activityText,
                Image progressFill,
                Button claimButton)
            {
                Background = background;
                Icon = icon;
                NameText = nameText;
                ProgressText = progressText;
                ActivityText = activityText;
                ProgressFill = progressFill;
                ClaimButton = claimButton;
            }

            public Image Background { get; }
            public Image Icon { get; }
            public TMP_Text NameText { get; }
            public TMP_Text ProgressText { get; }
            public TMP_Text ActivityText { get; }
            public Image ProgressFill { get; }
            public Button ClaimButton { get; }
        }

        private sealed class MissionMilestoneView
        {
            public MissionMilestoneView(Button button, Image chestImage)
            {
                Button = button;
                ChestImage = chestImage;
            }

            public Button Button { get; }
            public Image ChestImage { get; }
        }

        private sealed class MissionAchievementRowView
        {
            public MissionAchievementRowView(
                RectTransform root,
                Image background,
                Image medal,
                TMP_Text nameText,
                TMP_Text progressText,
                Image progressFill,
                Button claimButton)
            {
                Root = root;
                Background = background;
                Medal = medal;
                NameText = nameText;
                ProgressText = progressText;
                ProgressFill = progressFill;
                ClaimButton = claimButton;
            }

            public RectTransform Root { get; }
            public Image Background { get; }
            public Image Medal { get; }
            public TMP_Text NameText { get; }
            public TMP_Text ProgressText { get; }
            public Image ProgressFill { get; }
            public Button ClaimButton { get; }
        }

        private sealed class PetCollectionCardView
        {
            public PetCollectionCardView(
                Button button,
                Image cardImage,
                Outline border,
                Image icon,
                TMP_Text nameText,
                TMP_Text badgeText)
            {
                Button = button;
                CardImage = cardImage;
                Border = border;
                Icon = icon;
                NameText = nameText;
                BadgeText = badgeText;
            }

            public Button Button { get; }
            public Image CardImage { get; }
            public Outline Border { get; }
            public Image Icon { get; }
            public TMP_Text NameText { get; }
            public TMP_Text BadgeText { get; }
        }

        private sealed class PetGachaResultCardView
        {
            public PetGachaResultCardView(
                RectTransform root,
                CanvasGroup animationGroup,
                Outline border,
                Image summonImage,
                TMP_Text orderText,
                TMP_Text nameText,
                TMP_Text statusText)
            {
                Root = root;
                AnimationGroup = animationGroup;
                Border = border;
                SummonImage = summonImage;
                OrderText = orderText;
                NameText = nameText;
                StatusText = statusText;
            }

            public RectTransform Root { get; }
            public CanvasGroup AnimationGroup { get; }
            public Outline Border { get; }
            public Image SummonImage { get; }
            public TMP_Text OrderText { get; }
            public TMP_Text NameText { get; }
            public TMP_Text StatusText { get; }
            public bool RareOrHigher { get; set; }
            public Vector2 DefaultBorderDistance { get; set; }
        }

        private sealed class PartyHpCardView
        {
            public PartyHpCardView(
                AdventurerClass adventurerClass,
                RectTransform root,
                Image cardImage,
                TMP_Text nameText,
                TMP_Text valueText,
                Image fill)
            {
                AdventurerClass = adventurerClass;
                Root = root;
                CardImage = cardImage;
                NameText = nameText;
                ValueText = valueText;
                Fill = fill;
            }

            public AdventurerClass AdventurerClass { get; }
            public RectTransform Root { get; }
            public Image CardImage { get; }
            public TMP_Text NameText { get; }
            public TMP_Text ValueText { get; }
            public Image Fill { get; }
        }

        private sealed class SkillCardView
        {
            public SkillCardView(
                Button button,
                Image cardImage,
                Outline border,
                Shadow readyGlow,
                Image iconTile,
                Image icon,
                TMP_Text partyNumberText,
                TMP_Text nameText,
                TMP_Text stateText,
                Image cooldownMask,
                TMP_Text cooldownText,
                TMP_Text incapacitatedText)
            {
                Button = button;
                CardImage = cardImage;
                Border = border;
                ReadyGlow = readyGlow;
                IconTile = iconTile;
                Icon = icon;
                PartyNumberText = partyNumberText;
                NameText = nameText;
                StateText = stateText;
                CooldownMask = cooldownMask;
                CooldownText = cooldownText;
                IncapacitatedText = incapacitatedText;
            }

            public Button Button { get; }
            public Image CardImage { get; }
            public Outline Border { get; }
            public Shadow ReadyGlow { get; }
            public SkillReadyPulseTracker ReadyPulse { get; } =
                new SkillReadyPulseTracker();
            public SkillStateCrossfadeTracker Crossfade { get; } =
                new SkillStateCrossfadeTracker();
            public CanvasGroup CanvasGroup =>
                Button.GetComponent<CanvasGroup>();
            public Image IconTile { get; }
            public Image Icon { get; }
            public TMP_Text PartyNumberText { get; }
            public TMP_Text NameText { get; }
            public TMP_Text StateText { get; }
            public Image CooldownMask { get; }
            public TMP_Text CooldownText { get; }
            public TMP_Text IncapacitatedText { get; }
        }

        private sealed class GrowthSkillCardView
        {
            public GrowthSkillCardView(
                Button button,
                Image cardImage,
                Outline border,
                Image icon,
                TMP_Text roleText,
                TMP_Text nameText,
                TMP_Text effectText,
                TMP_Text statusText)
            {
                Button = button;
                CardImage = cardImage;
                Border = border;
                Icon = icon;
                RoleText = roleText;
                NameText = nameText;
                EffectText = effectText;
                StatusText = statusText;
            }

            public Button Button { get; }
            public Image CardImage { get; }
            public Outline Border { get; }
            public Image Icon { get; }
            public TMP_Text RoleText { get; }
            public TMP_Text NameText { get; }
            public TMP_Text EffectText { get; }
            public TMP_Text StatusText { get; }
        }

        private sealed class MonsterVisual
        {
            public MonsterVisual(
                int id,
                RectTransform root,
                Image image,
                Animator animator,
                CanvasGroup canvasGroup,
                float facingScaleX)
            {
                Id = id;
                Root = root;
                Image = image;
                Animator = animator;
                CanvasGroup = canvasGroup;
                FacingScaleX = facingScaleX;
                RespawnReveal = 1f;
            }

            public int Id { get; }

            public RectTransform Root { get; }

            public Image Image { get; }

            public Animator Animator { get; }

            public CanvasGroup CanvasGroup { get; }

            public float FacingScaleX { get; }

            public float HitPulse { get; set; }

            public float RespawnReveal { get; set; }

            public void BeginRespawnReveal()
            {
                RespawnReveal = 0f;
                if (Animator == null || !Root.gameObject.activeInHierarchy)
                {
                    return;
                }

                Animator.enabled = true;
                Animator.Rebind();
                Animator.Update(0f);
            }
        }
    }
}
