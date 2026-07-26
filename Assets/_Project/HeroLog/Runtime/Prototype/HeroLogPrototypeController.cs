using HeroLog.Combat;
using HeroLog.Party;
using HeroLog.UI;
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

        private static readonly Color Navy = new Color32(35, 52, 76, 255);
        private static readonly Color Sky = new Color32(208, 239, 245, 255);
        private static readonly Color Cream = new Color32(255, 248, 224, 255);
        private static readonly Color Mint = new Color32(105, 207, 167, 255);
        private static readonly Color Lime = new Color32(174, 220, 95, 255);
        private static readonly Color Coral = new Color32(244, 116, 105, 255);
        private static readonly Color Gold = new Color32(246, 190, 65, 255);
        private const float BackgroundLoopWidth = 390f;
        private const float BackgroundScrollSpeed = 13f;
        private const float GroundLoopWidth = 360f;
        private const float GroundScrollSpeed = 46f;

        private ForwardBattleSimulation simulation;
        private AdventurerParty party;
        private Font font;
        private Text stageText;
        private Text locationText;
        private Text progressText;
        private Text monsterHealthText;
        private Text goldText;
        private Text partyPowerText;
        private Text statusText;
        private Text targetMarker;
        private Text warriorPurchaseText;
        private Text growNavigationText;
        private Text gearNavigationText;
        private Text adventureNavigationText;
        private Text growthClassText;
        private Text growthLevelText;
        private Text growthPowerText;
        private Text growthAttackText;
        private Text growthHealthText;
        private Text growthCriticalText;
        private Text growthStatusText;
        private Text growthLevelUpText;
        private Text equipmentClassText;
        private Text equipmentPowerText;
        private Text equipmentDetailTitleText;
        private Text equipmentDetailStatsText;
        private Text equipmentStatusText;
        private Image monsterHealthFill;
        private Image growthPortraitImage;
        private Image equipmentPortraitImage;
        private Button warriorPurchaseButton;
        private Button growNavigationButton;
        private Button gearNavigationButton;
        private Button adventureNavigationButton;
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
        private RectTransform battlefieldRoot;
        private RectTransform growthPanel;
        private RectTransform equipmentPanel;
        private RectTransform heroAvatar;
        private RectTransform warriorAvatar;
        private CanvasGroup warriorCanvasGroup;
        private Animator heroAnimator;
        private MonsterVisual firstMonster;
        private MonsterVisual secondMonster;
        private RectTransform backgroundTileA;
        private RectTransform backgroundTileB;
        private RectTransform groundTileA;
        private RectTransform groundTileB;
        private RectTransform arrow;
        private Image arrowImage;
        private int gold;
        private float attackPulse;
        private float projectileProgress = 1f;
        private int projectileTargetId;
        private float backgroundScrollOffset;
        private float groundScrollOffset;
        private float warriorJoinReveal;
        private bool isGrowthView;
        private bool isEquipmentView;
        private AdventurerClass selectedGrowthClass = AdventurerClass.Archer;
        private AdventurerClass selectedEquipmentClass =
            AdventurerClass.Archer;
        private int selectedEquipmentItemIndex;
        private readonly Text[] equipmentSlotTexts = new Text[9];
        private readonly Button[] equipmentInventoryButtons = new Button[9];
        private readonly Text[] equipmentInventoryTexts = new Text[9];

        private void Awake()
        {
            Application.targetFrameRate = 60;
            party = new AdventurerParty();
            simulation = new ForwardBattleSimulation(
                new BattleConfig(
                    heroDamage: party.TotalAttackDamage,
                    attackIntervalSeconds: 0.55f,
                    baseMonsterHealth: 33,
                    monsterHealthPerStage: 9,
                    killsPerStage: 5));

            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildInterface();
            RefreshInterface();
        }

        private void Update()
        {
            if (simulation == null)
            {
                return;
            }

            ForwardBattleStepResult result = simulation.Advance(Time.deltaTime);
            if (result.AttackCount > 0)
            {
                attackPulse = 1f;
                projectileProgress = 0f;
                projectileTargetId = result.LastTargetId;
                arrowImage.enabled = true;
            }

            if (result.LastHitMonsterId > 0)
            {
                GetMonsterVisual(result.LastHitMonsterId).HitPulse = 1f;
            }

            if (result.DefeatedMonsters > 0)
            {
                gold += result.DefeatedMonsters * (5 + simulation.Stage * 2);
                statusText.text = result.StageAdvanced
                    ? $"STAGE {simulation.Stage} OPEN!"
                    : $"SLIME DOWN!  +{result.DefeatedMonsters}  +GOLD";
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
                statusText.text = "NEW SLIME APPROACHING!";
            }

            attackPulse = Mathf.MoveTowards(attackPulse, 0f, Time.deltaTime * 5f);
            projectileProgress = Mathf.MoveTowards(
                projectileProgress,
                1f,
                Time.deltaTime / 0.2f);
            AnimateTravel(Time.deltaTime);
            AnimateBattle();
            RefreshInterface();
        }

        private void AnimateBattle()
        {
            BattleMonsterSnapshot firstSnapshot = simulation.FirstMonster;
            BattleMonsterSnapshot secondSnapshot = simulation.SecondMonster;

            UpdateMonsterVisual(firstMonster, firstSnapshot, Time.deltaTime);
            UpdateMonsterVisual(secondMonster, secondSnapshot, Time.deltaTime);

            if (simulation.HasCurrentTarget)
            {
                BattleMonsterSnapshot target = simulation.CurrentTarget;
                MonsterVisual targetVisual = GetMonsterVisual(target.Id);
                targetMarker.gameObject.SetActive(true);
                targetMarker.rectTransform.anchoredPosition = new Vector2(
                    targetVisual.Root.anchoredPosition.x,
                    76f);
                targetMarker.text = "TARGET ▶";
            }
            else
            {
                targetMarker.gameObject.SetActive(false);
                arrowImage.enabled = false;
                statusText.text = "NEXT ENCOUNTER APPROACHING...";
            }

            float heroScale = 1f + attackPulse * 0.05f;
            heroAvatar.localScale = new Vector3(
                heroScale,
                heroScale,
                1f);
            heroAvatar.anchoredPosition = new Vector2(
                party.IsUnlocked(AdventurerClass.Warrior) ? 18f : 0f,
                -20f + Mathf.Sin(Time.time * 2.4f) * 2f);
            AnimateWarrior();

            if (projectileProgress >= 1f)
            {
                arrowImage.enabled = false;
                return;
            }

            MonsterVisual projectileTarget = GetMonsterVisual(projectileTargetId);
            const float direction = 1f;
            Vector2 origin = new Vector2(direction * 22f, -8f);
            Vector2 destination = projectileTarget.Root.anchoredPosition +
                new Vector2(-direction * 25f, 10f);
            float easedProgress = 1f - Mathf.Pow(1f - projectileProgress, 2f);
            arrow.anchoredPosition = Vector2.Lerp(origin, destination, easedProgress);
            arrow.localScale = new Vector3(direction, 1f, 1f);
        }

        private void AnimateWarrior()
        {
            bool isUnlocked = party.IsUnlocked(AdventurerClass.Warrior);
            if (!isUnlocked)
            {
                warriorAvatar.gameObject.SetActive(false);
                return;
            }

            warriorAvatar.gameObject.SetActive(true);
            warriorJoinReveal = Mathf.MoveTowards(
                warriorJoinReveal,
                1f,
                Time.deltaTime * 3.5f);
            warriorCanvasGroup.alpha = warriorJoinReveal;

            float joinScale = Mathf.Lerp(
                0.55f,
                1f,
                1f - Mathf.Pow(1f - warriorJoinReveal, 2f));
            float runPulse = 1f + Mathf.Sin(Time.time * 7f) * 0.015f;
            warriorAvatar.localScale = new Vector3(
                joinScale * runPulse,
                joinScale * runPulse,
                1f);
            warriorAvatar.anchoredPosition = new Vector2(
                -48f,
                -24f + Mathf.Sin(Time.time * 2.4f + 0.8f) * 2f);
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

        private void RefreshInterface()
        {
            bool isForestStage = simulation.Stage >= 2;
            stageText.text = isEquipmentView
                ? "ADVENTURE GEAR"
                : isGrowthView
                    ? "HERO GROWTH"
                    : $"{(isForestStage ? "FOREST" : "MEADOW")}" +
                        $"  ·  STAGE {simulation.Stage}";
            if (locationText != null)
            {
                locationText.text = isForestStage
                    ? "WHISPERING FOREST"
                    : "SUNNY MEADOW";
            }

            ApplyBackgroundSprite(backgroundTileA);
            ApplyBackgroundSprite(backgroundTileB);
            progressText.text =
                $"WAVE {simulation.KillsInStage + 1}/{simulation.KillsRequiredForStage}" +
                $"     TOTAL {simulation.TotalKills}";
            goldText.text = $"GOLD  {gold:N0}";
            partyPowerText.text =
                $"PARTY {party.UnlockedCount}/{AdventurerParty.MaximumPartySize}" +
                $"  ·  POWER {party.TotalCombatPower:N0}";

            AdventurerSnapshot warrior =
                party.GetSnapshot(AdventurerClass.Warrior);
            warriorPurchaseButton.interactable = !warrior.IsUnlocked;
            warriorPurchaseButton.targetGraphic.color = warrior.IsUnlocked
                ? new Color32(166, 205, 171, 255)
                : Gold;
            warriorPurchaseText.text = warrior.IsUnlocked
                ? "WARRIOR JOINED"
                : $"BUY WARRIOR  {warrior.PurchaseCost}";
            RefreshGrowthInterface();
            RefreshEquipmentInterface();
            RefreshNavigation();

            if (!simulation.HasCurrentTarget)
            {
                monsterHealthText.text = "WAITING FOR RESPAWN";
                monsterHealthFill.fillAmount = 0f;
                return;
            }

            BattleMonsterSnapshot target = simulation.CurrentTarget;
            monsterHealthText.text =
                $"RIGHT TARGET  {target.Health}/{target.MaxHealth}";
            monsterHealthFill.fillAmount = target.HealthRatio;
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
            BuildBattlefield(safeArea);
            BuildGrowthPanel(safeArea);
            BuildEquipmentPanel(safeArea);
            BuildBottomNavigation(safeArea);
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
            Sprite selectedBackground =
                simulation != null &&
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
                "Header",
                safeArea,
                Cream,
                new Vector2(0f, 0.83f),
                Vector2.one,
                Vector2.zero,
                Vector2.zero);

            CreateText(
                "Title",
                header,
                "HERO LOG",
                28,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0.5f),
                new Vector2(0.6f, 1f),
                new Vector2(20f, 0f),
                new Vector2(-8f, 0f),
                FontStyle.Bold);

            goldText = CreateText(
                "Gold",
                header,
                "GOLD  0",
                18,
                Navy,
                TextAnchor.MiddleRight,
                new Vector2(0.55f, 0.5f),
                Vector2.one,
                Vector2.zero,
                new Vector2(-18f, 0f),
                FontStyle.Bold);

            stageText = CreateText(
                "Stage",
                header,
                "MEADOW  ·  STAGE 1",
                17,
                Navy,
                TextAnchor.MiddleLeft,
                Vector2.zero,
                new Vector2(0.5f, 0.45f),
                new Vector2(18f, 0f),
                Vector2.zero,
                FontStyle.Bold);

            partyPowerText = CreateText(
                "PartyPower",
                header,
                "PARTY 1/4  ·  POWER 1,100",
                14,
                Navy,
                TextAnchor.MiddleRight,
                new Vector2(0.44f, 0f),
                new Vector2(1f, 0.45f),
                Vector2.zero,
                new Vector2(-18f, 0f),
                FontStyle.Bold);
        }

        private void BuildBattlefield(RectTransform safeArea)
        {
            RectTransform field = CreateImage(
                "Battlefield",
                safeArea,
                new Color32(245, 251, 224, 92),
                new Vector2(0.04f, 0.2f),
                new Vector2(0.96f, 0.82f),
                Vector2.zero,
                Vector2.zero);
            battlefieldRoot = field;

            BuildGroundTrack(field);

            locationText = CreateText(
                "Location",
                field,
                "SUNNY MEADOW",
                14,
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
                "WAVE 1/5",
                14,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 0.78f),
                new Vector2(1f, 0.9f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            targetMarker = CreateText(
                "TargetMarker",
                field,
                "TARGET ▶",
                11,
                Coral,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            targetMarker.rectTransform.sizeDelta = new Vector2(92f, 24f);

            firstMonster = CreateMonsterVisual(
                "FrontRightSlime",
                field,
                1,
                "SLIME",
                monsterSprite,
                new Vector2(94f, 122f),
                monsterBounceAnimatorController,
                -1f);
            secondMonster = CreateMonsterVisual(
                "RearRightAcornBandit",
                field,
                2,
                "ACORN",
                acornBanditSprite,
                new Vector2(106f, 130f),
                acornAttackAnimatorController,
                1f);

            heroAvatar = CreateAvatar(
                "Archer",
                field,
                Mint,
                Vector2.zero,
                "ARCHER",
                heroSprite,
                new Vector2(122f, 172f),
                heroRunAnimatorController);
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
                "WARRIOR",
                warriorSprite,
                new Vector2(86f, 128f),
                warriorRunAnimatorController);
            warriorCanvasGroup =
                warriorAvatar.gameObject.AddComponent<CanvasGroup>();
            warriorCanvasGroup.alpha = 0f;
            warriorAvatar.gameObject.SetActive(false);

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
                "RIGHT TARGET  33/33",
                12,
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
                "AUTO RUN  ·  RIGHT-SIDE ENCOUNTERS",
                12,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0.12f),
                new Vector2(0.54f, 0.22f),
                new Vector2(12f, 0f),
                Vector2.zero,
                FontStyle.Bold);

            warriorPurchaseButton = CreateButton(
                "WarriorPurchase",
                field,
                "BUY WARRIOR  120",
                Gold,
                Navy,
                new Vector2(0.56f, 0.12f),
                new Vector2(0.96f, 0.22f),
                Vector2.zero,
                Vector2.zero);
            warriorPurchaseText = warriorPurchaseButton
                .GetComponentInChildren<Text>();
            warriorPurchaseButton.onClick.AddListener(TryPurchaseWarrior);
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
                    $"NEED {warrior.PurchaseCost - gold:N0} MORE GOLD";
                return;
            }

            if (!result.Succeeded)
            {
                return;
            }

            gold = result.RemainingGold;
            simulation.SetHeroDamage(party.TotalAttackDamage);
            warriorJoinReveal = 0f;
            warriorAvatar.gameObject.SetActive(true);
            statusText.text = "WARRIOR JOINED THE PARTY!";
            RefreshInterface();
        }

        private void BuildEquipmentPanel(RectTransform safeArea)
        {
            equipmentPanel = CreateImage(
                "EquipmentPanel",
                safeArea,
                new Color32(255, 248, 224, 250),
                new Vector2(0.04f, 0.2f),
                new Vector2(0.96f, 0.82f),
                Vector2.zero,
                Vector2.zero);

            CreateText(
                "EquipmentEyebrow",
                equipmentPanel,
                "ADVENTURE GEAR",
                12,
                Coral,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.92f),
                new Vector2(0.45f, 1f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            CreateText(
                "EquipmentTitle",
                equipmentPanel,
                "GEAR BAG  ·  9 SLOTS",
                21,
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
                "POWER  1,100",
                12,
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
                "ARCHER",
                Gold,
                Navy,
                new Vector2(0.04f, 0.74f),
                new Vector2(0.265f, 0.83f),
                Vector2.zero,
                Vector2.zero);
            warriorEquipmentButton = CreateButton(
                "WarriorEquipmentSelect",
                equipmentPanel,
                "WARRIOR\nLOCKED",
                Mint,
                Navy,
                new Vector2(0.275f, 0.74f),
                new Vector2(0.495f, 0.83f),
                Vector2.zero,
                Vector2.zero);
            mageEquipmentButton = CreateButton(
                "MageEquipmentSelect",
                equipmentPanel,
                "MAGE\nLOCKED",
                new Color32(220, 222, 214, 255),
                Navy,
                new Vector2(0.505f, 0.74f),
                new Vector2(0.725f, 0.83f),
                Vector2.zero,
                Vector2.zero);
            rogueEquipmentButton = CreateButton(
                "RogueEquipmentSelect",
                equipmentPanel,
                "ROGUE\nLOCKED",
                new Color32(220, 222, 214, 255),
                Navy,
                new Vector2(0.735f, 0.74f),
                new Vector2(0.96f, 0.83f),
                Vector2.zero,
                Vector2.zero);

            archerEquipmentButton.onClick.AddListener(
                () => SelectEquipmentClass(AdventurerClass.Archer));
            warriorEquipmentButton.onClick.AddListener(
                () => SelectEquipmentClass(AdventurerClass.Warrior));

            RectTransform loadoutCard = CreateImage(
                "EquipmentLoadoutCard",
                equipmentPanel,
                new Color32(208, 239, 245, 255),
                new Vector2(0.04f, 0.37f),
                new Vector2(0.96f, 0.72f),
                Vector2.zero,
                Vector2.zero);

            RectTransform portrait = CreateImage(
                "EquipmentPortrait",
                loadoutCard,
                Color.white,
                new Vector2(0.31f, 0.23f),
                new Vector2(0.69f, 0.9f),
                Vector2.zero,
                Vector2.zero);
            equipmentPortraitImage = portrait.GetComponent<Image>();
            equipmentPortraitImage.preserveAspect = true;

            equipmentClassText = CreateText(
                "EquipmentClass",
                loadoutCard,
                "WINDTRACE",
                12,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0.27f, 0.23f),
                new Vector2(0.73f, 0.35f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            Vector2[] slotMins =
            {
                new Vector2(0.02f, 0.68f),
                new Vector2(0.78f, 0.68f),
                new Vector2(0.02f, 0.44f),
                new Vector2(0.78f, 0.44f),
                new Vector2(0.02f, 0.2f),
                new Vector2(0.78f, 0.2f),
                new Vector2(0.18f, 0.02f),
                new Vector2(0.4f, 0.02f),
                new Vector2(0.62f, 0.02f)
            };
            Vector2[] slotMaxs =
            {
                new Vector2(0.22f, 0.96f),
                new Vector2(0.98f, 0.96f),
                new Vector2(0.22f, 0.72f),
                new Vector2(0.98f, 0.72f),
                new Vector2(0.22f, 0.48f),
                new Vector2(0.98f, 0.48f),
                new Vector2(0.38f, 0.25f),
                new Vector2(0.6f, 0.25f),
                new Vector2(0.82f, 0.25f)
            };

            for (int index = 0;
                 index < AdventurerEquipment.Slots.Count;
                 index++)
            {
                RectTransform slotCard = CreateImage(
                    $"{AdventurerEquipment.Slots[index]}Slot",
                    loadoutCard,
                    new Color32(255, 255, 255, 220),
                    slotMins[index],
                    slotMaxs[index],
                    new Vector2(2f, 2f),
                    new Vector2(-2f, -2f));
                equipmentSlotTexts[index] = CreateText(
                    "Value",
                    slotCard,
                    $"{GetSlotDisplayName(AdventurerEquipment.Slots[index])}" +
                        "\nEMPTY",
                    9,
                    Navy,
                    TextAnchor.MiddleCenter,
                    Vector2.zero,
                    Vector2.one,
                    new Vector2(2f, 2f),
                    new Vector2(-2f, -2f),
                    FontStyle.Bold);
                equipmentSlotTexts[index].resizeTextForBestFit = true;
                equipmentSlotTexts[index].resizeTextMinSize = 6;
                equipmentSlotTexts[index].resizeTextMaxSize = 9;
            }

            RectTransform detailCard = CreateImage(
                "EquipmentDetailCard",
                equipmentPanel,
                Color.white,
                new Vector2(0.04f, 0.19f),
                new Vector2(0.96f, 0.35f),
                Vector2.zero,
                Vector2.zero);
            equipmentDetailTitleText = CreateText(
                "EquipmentDetailTitle",
                detailCard,
                "COMMON  ·  SPROUT BOW",
                13,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.03f, 0.45f),
                new Vector2(0.63f, 0.95f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            equipmentDetailStatsText = CreateText(
                "EquipmentDetailStats",
                detailCard,
                "ATTACK +2  ·  POWER +200",
                10,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.03f, 0.05f),
                new Vector2(0.63f, 0.52f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Normal);
            equipmentStatusText = CreateText(
                "EquipmentStatus",
                detailCard,
                "TAP AN ITEM TO EQUIP",
                10,
                Coral,
                TextAnchor.MiddleCenter,
                new Vector2(0.64f, 0.72f),
                new Vector2(0.98f, 0.98f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            equipmentStatusText.resizeTextForBestFit = true;
            equipmentStatusText.resizeTextMinSize = 7;
            equipmentStatusText.resizeTextMaxSize = 10;

            equipmentEquipButton = CreateButton(
                "EquipmentEquipAction",
                detailCard,
                "EQUIP",
                Mint,
                Navy,
                new Vector2(0.64f, 0.39f),
                new Vector2(0.8f, 0.69f),
                Vector2.zero,
                Vector2.zero);
            equipmentEquipButton.onClick.AddListener(
                TryEquipSelectedEquipment);

            equipmentDismantleButton = CreateButton(
                "EquipmentDismantleAction",
                detailCard,
                "RECYCLE",
                new Color32(255, 199, 191, 255),
                Navy,
                new Vector2(0.81f, 0.39f),
                new Vector2(0.98f, 0.69f),
                Vector2.zero,
                Vector2.zero);
            equipmentDismantleButton.onClick.AddListener(
                TryDismantleSelectedEquipment);

            equipmentBulkDismantleButton = CreateButton(
                "EquipmentBulkDismantle",
                detailCard,
                "RECYCLE LOW",
                new Color32(220, 222, 214, 255),
                Navy,
                new Vector2(0.64f, 0.05f),
                new Vector2(0.98f, 0.35f),
                Vector2.zero,
                Vector2.zero);
            equipmentBulkDismantleButton.onClick.AddListener(
                TryDismantleLowRarityEquipment);

            for (int index = 0;
                 index < equipmentInventoryButtons.Length;
                 index++)
            {
                int capturedIndex = index;
                int column = index % 3;
                int row = index / 3;
                float minimumX = 0.04f + column * 0.31f;
                float maximumY = 0.185f - row * 0.054f;
                equipmentInventoryButtons[index] = CreateButton(
                    $"EquipmentInventory{index + 1}",
                    equipmentPanel,
                    "EMPTY",
                    new Color32(220, 222, 214, 255),
                    Navy,
                    new Vector2(minimumX, maximumY - 0.049f),
                    new Vector2(minimumX + 0.3f, maximumY),
                    Vector2.zero,
                    Vector2.zero);
                equipmentInventoryTexts[index] =
                    equipmentInventoryButtons[index]
                        .GetComponentInChildren<Text>();
                equipmentInventoryTexts[index].resizeTextMinSize = 5;
                equipmentInventoryTexts[index].resizeTextMaxSize = 7;
                equipmentInventoryButtons[index].onClick.AddListener(
                    () => SelectEquipmentInventoryIndex(capturedIndex));
            }

            equipmentPanel.gameObject.SetActive(false);
        }

        private void ShowEquipmentView()
        {
            isGrowthView = false;
            isEquipmentView = true;
            if (!party.IsUnlocked(selectedEquipmentClass))
            {
                selectedEquipmentClass = AdventurerClass.Archer;
                selectedEquipmentItemIndex = 0;
            }

            battlefieldRoot.gameObject.SetActive(false);
            growthPanel.gameObject.SetActive(false);
            equipmentPanel.gameObject.SetActive(true);
            equipmentStatusText.text = "TAP AN ITEM TO EQUIP";
            RefreshInterface();
        }

        private void SelectEquipmentClass(
            AdventurerClass adventurerClass)
        {
            if (!party.IsUnlocked(adventurerClass))
            {
                return;
            }

            selectedEquipmentClass = adventurerClass;
            selectedEquipmentItemIndex = 0;
            equipmentStatusText.text =
                $"{GetClassDisplayName(adventurerClass).ToUpperInvariant()}" +
                " LOADOUT";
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
                $"{items[itemIndex].DisplayName} SELECTED";
            RefreshEquipmentInterface();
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
                equipmentStatusText.text = "ALREADY EQUIPPED";
                RefreshEquipmentInterface();
                return;
            }

            if (!result.Succeeded)
            {
                equipmentStatusText.text = result.Status ==
                    EquipmentEquipStatus.LockedAdventurer
                    ? "ADVENTURER LOCKED"
                    : "CANNOT EQUIP";
                return;
            }

            simulation.SetHeroDamage(party.TotalAttackDamage);
            equipmentStatusText.text =
                string.IsNullOrEmpty(result.ReplacedItemId)
                    ? $"{item.DisplayName} EQUIPPED"
                    : $"{item.DisplayName} REPLACED SLOT";
            RefreshInterface();
        }

        private void TryDismantleSelectedEquipment()
        {
            EquipmentItemSnapshot[] items =
                party.GetOwnedEquipment(selectedEquipmentClass);
            if (items.Length == 0 ||
                selectedEquipmentItemIndex >= items.Length)
            {
                equipmentStatusText.text = "NO ITEM TO RECYCLE";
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
                equipmentStatusText.text = "EQUIPPED ITEM PROTECTED";
                return;
            }

            if (!result.Succeeded)
            {
                equipmentStatusText.text = "CANNOT RECYCLE";
                return;
            }

            equipmentStatusText.text =
                $"+{result.GainedForgeDust} DUST  ·  ITEM RECYCLED";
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
                equipmentStatusText.text = "NO LOW GEAR TO RECYCLE";
                RefreshEquipmentInterface();
                return;
            }

            if (!result.Succeeded)
            {
                equipmentStatusText.text = "CANNOT RECYCLE";
                return;
            }

            selectedEquipmentItemIndex = 0;
            equipmentStatusText.text =
                $"{result.DismantledCount} ITEMS  ·  " +
                $"+{result.GainedForgeDust} DUST";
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
            equipmentPortraitImage.sprite = selectedEquipmentClass ==
                AdventurerClass.Warrior
                ? warriorSprite
                : heroSprite;
            equipmentPortraitImage.color =
                equipmentPortraitImage.sprite == null
                    ? Mint
                    : Color.white;
            equipmentClassText.text =
                $"{GetClassNickname(selectedEquipmentClass)}" +
                $"  ·  {selected.EquippedItemCount}/9";
            equipmentPowerText.text =
                $"POWER  {selected.CombatPower:N0}\n" +
                $"DUST  {party.ForgeDust:N0}";

            for (int index = 0;
                 index < AdventurerEquipment.Slots.Count;
                 index++)
            {
                EquipmentSlot slot = AdventurerEquipment.Slots[index];
                EquipmentItemSnapshot? equipped =
                    party.GetEquippedItem(selectedEquipmentClass, slot);
                equipmentSlotTexts[index].text = equipped.HasValue
                    ? $"{GetSlotDisplayName(slot)}\n" +
                        $"{GetShortItemName(equipped.Value.DisplayName)}"
                    : $"{GetSlotDisplayName(slot)}\nEMPTY";
                equipmentSlotTexts[index].color = equipped.HasValue
                    ? GetRarityColor(equipped.Value.Rarity)
                    : Navy;
            }

            EquipmentItemSnapshot[] items =
                party.GetOwnedEquipment(selectedEquipmentClass);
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
                    $"{GetShortItemName(item.DisplayName)}\n" +
                    (item.IsEquipped
                        ? "EQUIPPED"
                        : index == selectedEquipmentItemIndex
                            ? "SELECTED"
                            : item.Rarity.ToString().ToUpperInvariant());
            }

            if (items.Length == 0)
            {
                equipmentDetailTitleText.text = "NO EQUIPMENT";
                equipmentDetailTitleText.color = Navy;
                equipmentDetailStatsText.text =
                    "UNLOCK OR EARN CLASS EQUIPMENT";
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
                $"{selectedItem.Rarity.ToString().ToUpperInvariant()}" +
                $"  ·  {selectedItem.DisplayName}";
            equipmentDetailTitleText.color =
                GetRarityColor(selectedItem.Rarity);
            equipmentDetailStatsText.text =
                $"{FormatEquipmentStats(selectedItem)}" +
                $"  ·  VS SLOT {powerDifference:+#;-#;0}\n" +
                $"DROP {selectedItem.DropStage} " +
                $"{selectedItem.DropChance:P1}  ·  " +
                $"RECYCLE {selectedItem.DismantleReward}";

            SetEquipmentActionState(
                equipmentEquipButton,
                !selectedItem.IsEquipped,
                Mint);
            SetEquipmentActionState(
                equipmentDismantleButton,
                !selectedItem.IsEquipped,
                new Color32(255, 199, 191, 255));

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
                : new Color32(205, 207, 202, 255);
        }

        private void RefreshEquipmentClassButton(
            Button button,
            AdventurerClass adventurerClass)
        {
            AdventurerSnapshot snapshot =
                party.GetSnapshot(adventurerClass);
            bool isSelected =
                adventurerClass == selectedEquipmentClass;
            button.interactable = snapshot.IsUnlocked;
            button.targetGraphic.color = !snapshot.IsUnlocked
                ? new Color32(220, 222, 214, 255)
                : isSelected
                    ? Gold
                    : Mint;
            button.GetComponentInChildren<Text>().text =
                snapshot.IsUnlocked
                    ? $"{GetClassDisplayName(adventurerClass).ToUpperInvariant()}" +
                        $"\n{snapshot.EquippedItemCount}/9"
                    : $"{GetClassDisplayName(adventurerClass).ToUpperInvariant()}" +
                        "\nLOCKED";
        }

        private void BuildGrowthPanel(RectTransform safeArea)
        {
            growthPanel = CreateImage(
                "GrowthPanel",
                safeArea,
                new Color32(255, 248, 224, 250),
                new Vector2(0.04f, 0.2f),
                new Vector2(0.96f, 0.82f),
                Vector2.zero,
                Vector2.zero);

            CreateText(
                "GrowthEyebrow",
                growthPanel,
                "HERO GROWTH",
                12,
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
                "MANAGE YOUR ADVENTURERS",
                21,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.05f, 0.82f),
                new Vector2(0.95f, 0.94f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            archerGrowthButton = CreateButton(
                "ArcherGrowthSelect",
                growthPanel,
                "ARCHER\nLv.1",
                Gold,
                Navy,
                new Vector2(0.04f, 0.68f),
                new Vector2(0.265f, 0.81f),
                Vector2.zero,
                Vector2.zero);
            warriorGrowthButton = CreateButton(
                "WarriorGrowthSelect",
                growthPanel,
                "WARRIOR\nLOCKED",
                Mint,
                Navy,
                new Vector2(0.275f, 0.68f),
                new Vector2(0.495f, 0.81f),
                Vector2.zero,
                Vector2.zero);
            mageGrowthButton = CreateButton(
                "MageGrowthSelect",
                growthPanel,
                "MAGE\nLOCKED",
                new Color32(220, 222, 214, 255),
                Navy,
                new Vector2(0.505f, 0.68f),
                new Vector2(0.725f, 0.81f),
                Vector2.zero,
                Vector2.zero);
            rogueGrowthButton = CreateButton(
                "RogueGrowthSelect",
                growthPanel,
                "ROGUE\nLOCKED",
                new Color32(220, 222, 214, 255),
                Navy,
                new Vector2(0.735f, 0.68f),
                new Vector2(0.96f, 0.81f),
                Vector2.zero,
                Vector2.zero);

            archerGrowthButton.onClick.AddListener(
                () => SelectGrowthClass(AdventurerClass.Archer));
            warriorGrowthButton.onClick.AddListener(
                () => SelectGrowthClass(AdventurerClass.Warrior));

            RectTransform heroCard = CreateImage(
                "GrowthHeroCard",
                growthPanel,
                new Color32(208, 239, 245, 255),
                new Vector2(0.04f, 0.39f),
                new Vector2(0.96f, 0.65f),
                Vector2.zero,
                Vector2.zero);

            RectTransform portrait = CreateImage(
                "GrowthPortrait",
                heroCard,
                Color.white,
                new Vector2(0.03f, 0.08f),
                new Vector2(0.38f, 0.92f),
                Vector2.zero,
                Vector2.zero);
            growthPortraitImage = portrait.GetComponent<Image>();
            growthPortraitImage.preserveAspect = true;

            growthClassText = CreateText(
                "GrowthClass",
                heroCard,
                "ARCHER",
                13,
                Coral,
                TextAnchor.MiddleLeft,
                new Vector2(0.42f, 0.65f),
                new Vector2(0.96f, 0.9f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            growthLevelText = CreateText(
                "GrowthLevel",
                heroCard,
                "WINDTRACE  ·  Lv.1",
                20,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.42f, 0.38f),
                new Vector2(0.96f, 0.7f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            growthPowerText = CreateText(
                "GrowthPower",
                heroCard,
                "INDIVIDUAL POWER  1,100",
                13,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.42f, 0.1f),
                new Vector2(0.96f, 0.42f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            growthAttackText = CreateGrowthStatCard(
                "GrowthAttack",
                growthPanel,
                "ATTACK\n11",
                new Vector2(0.04f, 0.18f),
                new Vector2(0.335f, 0.36f));
            growthHealthText = CreateGrowthStatCard(
                "GrowthHealth",
                growthPanel,
                "MAX HP\n90",
                new Vector2(0.352f, 0.18f),
                new Vector2(0.648f, 0.36f));
            growthCriticalText = CreateGrowthStatCard(
                "GrowthCritical",
                growthPanel,
                "CRITICAL\n8.0%",
                new Vector2(0.665f, 0.18f),
                new Vector2(0.96f, 0.36f));

            growthStatusText = CreateText(
                "GrowthStatus",
                growthPanel,
                "SELECT AN ADVENTURER TO MANAGE",
                11,
                Navy,
                TextAnchor.MiddleLeft,
                new Vector2(0.04f, 0.05f),
                new Vector2(0.52f, 0.16f),
                new Vector2(4f, 0f),
                Vector2.zero,
                FontStyle.Bold);
            growthStatusText.resizeTextForBestFit = true;
            growthStatusText.resizeTextMinSize = 8;
            growthStatusText.resizeTextMaxSize = 11;

            growthLevelUpButton = CreateButton(
                "GrowthLevelUp",
                growthPanel,
                "LEVEL UP  40 GOLD",
                Gold,
                Navy,
                new Vector2(0.54f, 0.05f),
                new Vector2(0.96f, 0.16f),
                Vector2.zero,
                Vector2.zero);
            growthLevelUpText = growthLevelUpButton
                .GetComponentInChildren<Text>();
            growthLevelUpButton.onClick.AddListener(TryLevelUpSelected);

            growthPanel.gameObject.SetActive(false);
        }

        private Text CreateGrowthStatCard(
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
            isGrowthView = true;
            isEquipmentView = false;
            if (!party.IsUnlocked(selectedGrowthClass))
            {
                selectedGrowthClass = AdventurerClass.Archer;
            }

            battlefieldRoot.gameObject.SetActive(false);
            equipmentPanel.gameObject.SetActive(false);
            growthPanel.gameObject.SetActive(true);
            growthStatusText.text = "SELECT AN ADVENTURER TO MANAGE";
            RefreshInterface();
        }

        private void ShowAdventureView()
        {
            isGrowthView = false;
            isEquipmentView = false;
            growthPanel.gameObject.SetActive(false);
            equipmentPanel.gameObject.SetActive(false);
            battlefieldRoot.gameObject.SetActive(true);
            RefreshInterface();
        }

        private void SelectGrowthClass(AdventurerClass adventurerClass)
        {
            if (!party.IsUnlocked(adventurerClass))
            {
                return;
            }

            selectedGrowthClass = adventurerClass;
            growthStatusText.text =
                $"{GetClassDisplayName(adventurerClass)} READY FOR GROWTH";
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
                    $"NEED {before.LevelUpCost - gold:N0} MORE GOLD";
                return;
            }

            if (!result.Succeeded)
            {
                growthStatusText.text = result.Status ==
                    AdventurerGrowthStatus.MaximumLevel
                    ? "MAXIMUM LEVEL REACHED"
                    : "THIS ADVENTURER IS LOCKED";
                return;
            }

            gold = result.RemainingGold;
            AdventurerSnapshot after =
                party.GetSnapshot(selectedGrowthClass);
            simulation.SetHeroDamage(party.TotalAttackDamage);
            growthStatusText.text =
                $"{GetClassDisplayName(selectedGrowthClass)} Lv.{after.Level}" +
                $"  ·  POWER +{after.CombatPower - before.CombatPower:N0}";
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
            growthPortraitImage.sprite = selectedGrowthClass ==
                AdventurerClass.Warrior
                ? warriorSprite
                : heroSprite;
            growthPortraitImage.color = growthPortraitImage.sprite == null
                ? Mint
                : Color.white;
            growthClassText.text =
                GetClassDisplayName(selectedGrowthClass).ToUpperInvariant();
            growthLevelText.text =
                $"{GetClassNickname(selectedGrowthClass)}  ·  Lv.{selected.Level}";
            growthPowerText.text =
                $"INDIVIDUAL POWER  {selected.CombatPower:N0}";
            growthAttackText.text = $"ATTACK\n{selected.AttackDamage:N0}";
            growthHealthText.text = $"MAX HP\n{selected.MaxHealth:N0}";
            growthCriticalText.text =
                $"CRITICAL\n{selected.CriticalChance * 100f:0.0}%";

            growthLevelUpButton.interactable =
                selected.IsUnlocked &&
                selected.Level < AdventurerParty.MaximumLevel;
            growthLevelUpButton.targetGraphic.color =
                growthLevelUpButton.interactable
                    ? Gold
                    : new Color32(220, 222, 214, 255);
            growthLevelUpText.text =
                selected.Level >= AdventurerParty.MaximumLevel
                    ? "MAX LEVEL"
                    : $"LEVEL UP  {selected.LevelUpCost:N0} GOLD";
        }

        private void RefreshGrowthClassButton(
            Button button,
            AdventurerClass adventurerClass)
        {
            AdventurerSnapshot snapshot = party.GetSnapshot(adventurerClass);
            bool isSelected = adventurerClass == selectedGrowthClass;
            button.interactable = snapshot.IsUnlocked;
            button.targetGraphic.color = !snapshot.IsUnlocked
                ? new Color32(220, 222, 214, 255)
                : isSelected
                    ? Gold
                    : Mint;

            Text label = button.GetComponentInChildren<Text>();
            label.text = snapshot.IsUnlocked
                ? $"{GetClassDisplayName(adventurerClass).ToUpperInvariant()}" +
                    $"\nLv.{snapshot.Level}"
                : $"{GetClassDisplayName(adventurerClass).ToUpperInvariant()}" +
                    "\nLOCKED";
        }

        private void RefreshNavigation()
        {
            if (growNavigationText == null ||
                gearNavigationText == null ||
                adventureNavigationText == null)
            {
                return;
            }

            growNavigationText.color = isGrowthView ? Gold : Navy;
            gearNavigationText.color = isEquipmentView ? Gold : Navy;
            adventureNavigationText.color =
                !isGrowthView && !isEquipmentView
                    ? Gold
                    : Navy;
            growNavigationButton.targetGraphic.color = isGrowthView
                ? new Color32(246, 190, 65, 34)
                : new Color32(255, 255, 255, 0);
            gearNavigationButton.targetGraphic.color = isEquipmentView
                ? new Color32(246, 190, 65, 34)
                : new Color32(255, 255, 255, 0);
            adventureNavigationButton.targetGraphic.color =
                !isGrowthView && !isEquipmentView
                    ? new Color32(246, 190, 65, 34)
                    : new Color32(255, 255, 255, 0);
        }

        private static string GetClassDisplayName(
            AdventurerClass adventurerClass)
        {
            return adventurerClass switch
            {
                AdventurerClass.Archer => "Archer",
                AdventurerClass.Warrior => "Warrior",
                AdventurerClass.Mage => "Mage",
                AdventurerClass.Rogue => "Rogue",
                _ => "Unknown"
            };
        }

        private static string GetClassNickname(
            AdventurerClass adventurerClass)
        {
            return adventurerClass switch
            {
                AdventurerClass.Archer => "WINDTRACE",
                AdventurerClass.Warrior => "IRONHEART",
                AdventurerClass.Mage => "STARWEAVER",
                AdventurerClass.Rogue => "NIGHTSTEP",
                _ => "UNKNOWN"
            };
        }

        private static string GetSlotDisplayName(EquipmentSlot slot)
        {
            return slot switch
            {
                EquipmentSlot.Weapon => "WEAPON",
                EquipmentSlot.Offhand => "OFFHAND",
                EquipmentSlot.Head => "HEAD",
                EquipmentSlot.Chest => "CHEST",
                EquipmentSlot.Legs => "LEGS",
                EquipmentSlot.Gloves => "GLOVES",
                EquipmentSlot.Boots => "BOOTS",
                EquipmentSlot.Necklace => "NECKLACE",
                EquipmentSlot.Ring => "RING",
                _ => "SLOT"
            };
        }

        private static string GetShortItemName(string displayName)
        {
            return displayName.Length <= 13
                ? displayName
                : displayName.Substring(0, 12) + "…";
        }

        private static string FormatEquipmentStats(
            EquipmentItemSnapshot item)
        {
            string value = $"POWER +{item.CombatPower:N0}";
            if (item.AttackDamage > 0)
            {
                value = $"ATT +{item.AttackDamage}  ·  " + value;
            }

            if (item.MaxHealth > 0)
            {
                value = $"HP +{item.MaxHealth}  ·  " + value;
            }

            if (item.CriticalChance > 0f)
            {
                value =
                    $"CRIT +{item.CriticalChance * 100f:0.0}%  ·  " +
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
                Cream,
                Vector2.zero,
                new Vector2(1f, 0.18f),
                Vector2.zero,
                Vector2.zero);

            string[] labels = { "GROW", "GEAR", "ADVENTURE", "DUNGEON", "SHOP" };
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
                Text navigationText =
                    navigationButton.GetComponentInChildren<Text>();
                navigationText.resizeTextForBestFit = true;
                navigationText.resizeTextMinSize = 8;
                navigationText.resizeTextMaxSize = index == 2 ? 12 : 11;

                if (labels[index] == "GROW")
                {
                    growNavigationButton = navigationButton;
                    growNavigationText = navigationText;
                    growNavigationButton.onClick.AddListener(ShowGrowthView);
                }
                else if (labels[index] == "GEAR")
                {
                    gearNavigationButton = navigationButton;
                    gearNavigationText = navigationText;
                    gearNavigationButton.onClick.AddListener(
                        ShowEquipmentView);
                }
                else if (labels[index] == "ADVENTURE")
                {
                    adventureNavigationButton = navigationButton;
                    adventureNavigationText = navigationText;
                    adventureNavigationButton.onClick.AddListener(
                        ShowAdventureView);
                }
                else
                {
                    navigationButton.interactable = false;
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

        private Text CreateText(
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

            Text text = gameObject.AddComponent<Text>();
            text.font = font;
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.color = color;
            text.alignment = alignment;
            text.resizeTextForBestFit = false;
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

            Text labelText = CreateText(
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
            labelText.resizeTextForBestFit = true;
            labelText.resizeTextMinSize = 9;
            labelText.resizeTextMaxSize = 12;
            return button;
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
