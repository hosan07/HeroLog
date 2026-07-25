using HeroLog.Combat;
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
        private Sprite heroSprite;

        [SerializeField]
        private Sprite monsterSprite;

        [SerializeField]
        private RuntimeAnimatorController heroAttackAnimatorController;

        [SerializeField]
        private RuntimeAnimatorController monsterBounceAnimatorController;

        private static readonly Color Navy = new Color32(35, 52, 76, 255);
        private static readonly Color Sky = new Color32(208, 239, 245, 255);
        private static readonly Color Cream = new Color32(255, 248, 224, 255);
        private static readonly Color Mint = new Color32(105, 207, 167, 255);
        private static readonly Color Lime = new Color32(174, 220, 95, 255);
        private static readonly Color Coral = new Color32(244, 116, 105, 255);
        private static readonly Color Gold = new Color32(246, 190, 65, 255);

        private DualLaneBattleSimulation simulation;
        private Font font;
        private Text stageText;
        private Text progressText;
        private Text monsterHealthText;
        private Text goldText;
        private Text statusText;
        private Text targetMarker;
        private Image monsterHealthFill;
        private RectTransform heroAvatar;
        private MonsterVisual leftMonster;
        private MonsterVisual rightMonster;
        private RectTransform arrow;
        private Image arrowImage;
        private int gold;
        private float attackPulse;
        private float projectileProgress = 1f;
        private int projectileTargetId;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            simulation = new DualLaneBattleSimulation(
                new BattleConfig(
                    heroDamage: 11,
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
            DualLaneBattleStepResult result = simulation.Advance(Time.deltaTime);
            if (result.AttackCount > 0)
            {
                attackPulse = 1f;
                projectileProgress = 0f;
                projectileTargetId = result.LastTargetId;
                arrowImage.enabled = true;
            }

            if (result.DefeatedMonsters > 0)
            {
                gold += result.DefeatedMonsters * (5 + simulation.Stage * 2);
                statusText.text = result.StageAdvanced
                    ? $"STAGE {simulation.Stage} OPEN!"
                    : $"+{result.DefeatedMonsters} SLIME  +GOLD";
            }

            attackPulse = Mathf.MoveTowards(attackPulse, 0f, Time.deltaTime * 5f);
            projectileProgress = Mathf.MoveTowards(
                projectileProgress,
                1f,
                Time.deltaTime / 0.2f);
            AnimateBattle();
            RefreshInterface();
        }

        private void AnimateBattle()
        {
            BattleMonsterSnapshot leftSnapshot = simulation.LeftMonster;
            BattleMonsterSnapshot rightSnapshot = simulation.RightMonster;
            BattleMonsterSnapshot target = simulation.CurrentTarget;

            UpdateMonsterVisual(leftMonster, leftSnapshot);
            UpdateMonsterVisual(rightMonster, rightSnapshot);

            float facing = target.Side == MonsterSide.Left ? -1f : 1f;
            float heroScale = 1f + attackPulse * 0.05f;
            heroAvatar.localScale = new Vector3(
                facing * heroScale,
                heroScale,
                1f);
            heroAvatar.anchoredPosition = new Vector2(
                0f,
                -20f + Mathf.Sin(Time.time * 2.4f) * 2f);

            MonsterVisual targetVisual = GetMonsterVisual(target.Id);
            targetMarker.rectTransform.anchoredPosition = new Vector2(
                targetVisual.Root.anchoredPosition.x,
                76f);
            targetMarker.text = target.Side == MonsterSide.Left
                ? "◀ TARGET"
                : "TARGET ▶";

            if (projectileProgress >= 1f)
            {
                arrowImage.enabled = false;
                return;
            }

            MonsterVisual projectileTarget = GetMonsterVisual(projectileTargetId);
            float direction = projectileTarget.Side == MonsterSide.Left ? -1f : 1f;
            Vector2 origin = new Vector2(direction * 22f, -8f);
            Vector2 destination = projectileTarget.Root.anchoredPosition +
                new Vector2(-direction * 25f, 10f);
            float easedProgress = 1f - Mathf.Pow(1f - projectileProgress, 2f);
            arrow.anchoredPosition = Vector2.Lerp(origin, destination, easedProgress);
            arrow.localScale = new Vector3(direction, 1f, 1f);
        }

        private static void UpdateMonsterVisual(
            MonsterVisual visual,
            BattleMonsterSnapshot snapshot)
        {
            float direction = snapshot.Side == MonsterSide.Left ? -1f : 1f;
            float x = direction * (48f + snapshot.NormalizedDistance * 82f);
            visual.Root.anchoredPosition = new Vector2(x, -18f);
            visual.Root.localScale = new Vector3(
                snapshot.Side == MonsterSide.Left ? 1f : -1f,
                1f,
                1f);
        }

        private void RefreshInterface()
        {
            BattleMonsterSnapshot target = simulation.CurrentTarget;
            string sideLabel = target.Side == MonsterSide.Left ? "LEFT" : "RIGHT";

            stageText.text = $"MEADOW  ·  STAGE {simulation.Stage}";
            progressText.text =
                $"WAVE {simulation.KillsInStage + 1}/{simulation.KillsRequiredForStage}" +
                $"     TOTAL {simulation.TotalKills}";
            monsterHealthText.text =
                $"{sideLabel} TARGET  {target.Health}/{target.MaxHealth}";
            goldText.text = $"GOLD  {gold:N0}";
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

            RectTransform background = CreateImage(
                "Background",
                canvasObject.transform,
                Sky,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero);
            if (backgroundSprite != null)
            {
                Image backgroundImage = background.GetComponent<Image>();
                backgroundImage.sprite = backgroundSprite;
                backgroundImage.color = Color.white;
                backgroundImage.preserveAspect = false;
            }

            GameObject safeAreaObject = CreateObject("SafeArea", canvasObject.transform);
            RectTransform safeArea = safeAreaObject.AddComponent<RectTransform>();
            safeArea.anchorMin = Vector2.zero;
            safeArea.anchorMax = Vector2.one;
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            safeAreaObject.AddComponent<SafeAreaFitter>();

            BuildHeader(safeArea);
            BuildBattlefield(safeArea);
            BuildBottomNavigation(safeArea);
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
                TextAnchor.MiddleCenter,
                Vector2.zero,
                new Vector2(1f, 0.45f),
                new Vector2(12f, 0f),
                new Vector2(-12f, 0f),
                FontStyle.Bold);
        }

        private void BuildBattlefield(RectTransform safeArea)
        {
            RectTransform field = CreateImage(
                "Battlefield",
                safeArea,
                new Color32(245, 251, 224, 185),
                new Vector2(0.04f, 0.2f),
                new Vector2(0.96f, 0.82f),
                Vector2.zero,
                Vector2.zero);

            CreateText(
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
                "◀ TARGET",
                11,
                Coral,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
            targetMarker.rectTransform.sizeDelta = new Vector2(92f, 24f);

            leftMonster = CreateMonsterVisual(
                "LeftSlime",
                field,
                MonsterSide.Left);
            rightMonster = CreateMonsterVisual(
                "RightSlime",
                field,
                MonsterSide.Right);

            heroAvatar = CreateAvatar(
                "Archer",
                field,
                Mint,
                Vector2.zero,
                "ARCHER",
                heroSprite,
                new Vector2(122f, 172f),
                heroAttackAnimatorController);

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
                "LEFT TARGET  33/33",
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
                "AUTO BATTLE  ·  NEAREST TARGET",
                13,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 0.12f),
                new Vector2(1f, 0.22f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
        }

        private MonsterVisual CreateMonsterVisual(
            string name,
            Transform parent,
            MonsterSide side)
        {
            RectTransform root = CreateAvatar(
                name,
                parent,
                Lime,
                Vector2.zero,
                "SLIME",
                monsterSprite,
                new Vector2(94f, 122f),
                monsterBounceAnimatorController);

            return new MonsterVisual(side, root);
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
                Color color = index == 2 ? Gold : Navy;
                Text navigationText = CreateText(
                    labels[index],
                    navigation,
                    labels[index],
                    index == 2 ? 13 : 12,
                    color,
                    TextAnchor.MiddleCenter,
                    new Vector2(min, 0f),
                    new Vector2(max, 1f),
                    new Vector2(2f, 0f),
                    new Vector2(-2f, 0f),
                    FontStyle.Bold);
                navigationText.resizeTextForBestFit = true;
                navigationText.resizeTextMinSize = 8;
                navigationText.resizeTextMaxSize = index == 2 ? 12 : 11;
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

        private MonsterVisual GetMonsterVisual(int id)
        {
            return leftMonster.Id == id ? leftMonster : rightMonster;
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
            public MonsterVisual(MonsterSide side, RectTransform root)
            {
                Side = side;
                Root = root;
            }

            public int Id => Side == MonsterSide.Left ? 1 : 2;

            public MonsterSide Side { get; }

            public RectTransform Root { get; }
        }
    }
}
