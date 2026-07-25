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

        private static readonly Color Navy = new Color32(35, 52, 76, 255);
        private static readonly Color Sky = new Color32(208, 239, 245, 255);
        private static readonly Color Cream = new Color32(255, 248, 224, 255);
        private static readonly Color Mint = new Color32(105, 207, 167, 255);
        private static readonly Color Lime = new Color32(174, 220, 95, 255);
        private static readonly Color Coral = new Color32(244, 116, 105, 255);
        private static readonly Color Gold = new Color32(246, 190, 65, 255);

        private AutoBattleSimulation simulation;
        private Font font;
        private Text stageText;
        private Text progressText;
        private Text monsterHealthText;
        private Text goldText;
        private Text statusText;
        private Image monsterHealthFill;
        private RectTransform heroAvatar;
        private RectTransform monsterAvatar;
        private RectTransform arrow;
        private int gold;
        private float attackPulse;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            simulation = new AutoBattleSimulation(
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
            BattleStepResult result = simulation.Advance(Time.deltaTime);
            if (result.AttackCount > 0)
            {
                attackPulse = 1f;
            }

            if (result.DefeatedMonsters > 0)
            {
                gold += result.DefeatedMonsters * (5 + simulation.Stage * 2);
                statusText.text = result.StageAdvanced
                    ? $"STAGE {simulation.Stage} OPEN!"
                    : $"+{result.DefeatedMonsters} SLIME  +GOLD";
            }

            attackPulse = Mathf.MoveTowards(attackPulse, 0f, Time.deltaTime * 4f);
            AnimateBattle();
            RefreshInterface();
        }

        private void AnimateBattle()
        {
            float heroScale = 1f + attackPulse * 0.08f;
            float monsterScale = 1f - attackPulse * 0.1f;
            heroAvatar.localScale = Vector3.one * heroScale;
            monsterAvatar.localScale = Vector3.one * Mathf.Max(0.82f, monsterScale);
            monsterAvatar.anchoredPosition = new Vector2(
                95f - attackPulse * 10f,
                0f + Mathf.Sin(Time.time * 3f) * 4f);
            arrow.anchoredPosition = Vector2.Lerp(
                new Vector2(-45f, 12f),
                new Vector2(62f, 12f),
                1f - attackPulse);
            arrow.localScale = new Vector3(
                0.75f + attackPulse * 0.25f,
                1f,
                1f);
        }

        private void RefreshInterface()
        {
            stageText.text = $"MEADOW  ·  STAGE {simulation.Stage}";
            progressText.text =
                $"WAVE {simulation.KillsInStage + 1}/{simulation.KillsRequiredForStage}" +
                $"     TOTAL {simulation.TotalKills}";
            monsterHealthText.text = $"SLIME  {simulation.MonsterHealth}/{simulation.MonsterMaxHealth}";
            goldText.text = $"GOLD  {gold:N0}";
            monsterHealthFill.fillAmount =
                simulation.MonsterHealth / (float)simulation.MonsterMaxHealth;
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
                new Vector2(0f, 0f),
                new Vector2(-18f, 0f),
                FontStyle.Bold);

            stageText = CreateText(
                "Stage",
                header,
                "MEADOW  ·  STAGE 1",
                17,
                Navy,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 0f),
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

            heroAvatar = CreateAvatar(
                "Archer",
                field,
                Mint,
                new Vector2(-95f, 0f),
                "ARCHER",
                heroSprite,
                new Vector2(160f, 150f));
            monsterAvatar = CreateAvatar(
                "Slime",
                field,
                Lime,
                new Vector2(95f, 0f),
                "SLIME",
                monsterSprite,
                new Vector2(112f, 112f));
            arrow = CreateImage(
                "Arrow",
                field,
                Gold,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(-45f, 12f),
                new Vector2(-45f, 12f));
            arrow.sizeDelta = new Vector2(34f, 6f);

            RectTransform healthBar = CreateImage(
                "MonsterHealthBar",
                field,
                new Color32(255, 255, 255, 180),
                new Vector2(0.18f, 0.23f),
                new Vector2(0.82f, 0.29f),
                Vector2.zero,
                Vector2.zero);

            monsterHealthFill = CreateImage(
                    "Fill",
                    healthBar,
                    Coral,
                    Vector2.zero,
                    Vector2.one,
                    new Vector2(3f, 3f),
                    new Vector2(-3f, -3f))
                .GetComponent<Image>();
            monsterHealthFill.type = Image.Type.Filled;
            monsterHealthFill.fillMethod = Image.FillMethod.Horizontal;
            monsterHealthFill.fillOrigin = 0;

            monsterHealthText = CreateText(
                "HealthText",
                healthBar,
                "SLIME",
                12,
                Navy,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);

            statusText = CreateText(
                "Status",
                field,
                "AUTO BATTLE",
                17,
                Coral,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 0.07f),
                new Vector2(1f, 0.18f),
                Vector2.zero,
                Vector2.zero,
                FontStyle.Bold);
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
            Vector2 size)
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

            if (sprite != null)
            {
                Image image = avatar.GetComponent<Image>();
                image.sprite = sprite;
                image.color = Color.white;
                image.preserveAspect = true;
                return avatar;
            }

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
    }
}
