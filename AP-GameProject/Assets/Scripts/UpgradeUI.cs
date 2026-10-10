using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// مدیریت رابط کاربری (UI) نمایش تعداد سکه‌ها در HUD و پنجره لول‌آپ و ارتقای ویژگی‌ها (استامینا، هلث، دمیج).
/// با فشردن کلید U یا دکمه روی صفحه باز می‌شود.
/// </summary>
public class UpgradeUI : MonoBehaviour
{
    public static UpgradeUI Instance { get; private set; }

    [Header("Shortcut Settings")]
    public KeyCode toggleKey = KeyCode.U;
    public bool pauseGameWhileOpen = true;

    [Header("Selected Hero")]
    public PlayerStateMachine.PlayerType selectedPlayerType = PlayerStateMachine.PlayerType.Knight;

    [Header("HUD Coin Elements")]
    public GameObject hudCoinContainer;
    public Image hudCoinIcon;
    public TMP_Text hudCoinText;
    public Button hudUpgradeButton;

    [Header("Upgrade Menu Panel")]
    public GameObject upgradePanel;
    public TMP_Text menuCoinBalanceText;
    public Button knightTabButton;
    public Button archerTabButton;
    public TMP_Text knightTabText;
    public TMP_Text archerTabText;
    public Button closeButton;

    [Header("Stamina Recovery Card UI")]
    public TMP_Text staminaLevelText;
    public TMP_Text staminaValuesText;
    public Button staminaUpgradeBtn;
    public TMP_Text staminaBtnText;

    [Header("Health Card UI")]
    public TMP_Text healthLevelText;
    public TMP_Text healthValuesText;
    public Button healthUpgradeBtn;
    public TMP_Text healthBtnText;

    [Header("Damage Card UI")]
    public TMP_Text damageLevelText;
    public TMP_Text damageValuesText;
    public Button damageUpgradeBtn;
    public TMP_Text damageBtnText;

    private bool isMenuOpen = false;
    private float previousTimeScale = 1f;
    private Coroutine coinPunchCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (scene.name == "Menu")
        {
            if (hudCoinContainer != null) hudCoinContainer.SetActive(false);
            if (upgradePanel != null) upgradePanel.SetActive(false);
            return;
        }

        RebindToCurrentScene();
    }

    public void RebindToCurrentScene()
    {
        hudCoinContainer = null;
        upgradePanel = null;
        hudCoinIcon = null;
        hudCoinText = null;

        EnsureUIConstructed();
        RefreshHUD();
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }
    }

    private void Start()
    {
        // در صورت عدم تنظیم دستی در اینسپکتور، کل رابط کاربری به صورت خودکار و زیبا ساخته می‌شود
        EnsureUIConstructed();

        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnCoinsChanged += OnCoinsChanged;
            UpgradeManager.Instance.OnUpgradeApplied += RefreshUpgradeMenu;
        }

        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.OnCoinCollectedEvent += OnCoinCollectedFeedback;
        }

        // بررسی اینکه اگر فقط آرچر در بازی است، تب آرچر به طور پیش‌فرض انتخاب شود
        CheckDefaultPlayer();

        RefreshHUD();
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnCoinsChanged -= OnCoinsChanged;
            UpgradeManager.Instance.OnUpgradeApplied -= RefreshUpgradeMenu;
        }

        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.OnCoinCollectedEvent -= OnCoinCollectedFeedback;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleMenu();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && isMenuOpen)
        {
            CloseMenu();
        }
    }

    private void CheckDefaultPlayer()
    {
        bool hasKnight = false;
        bool hasArcher = false;

        if (PlayerStateMachine.ActivePlayers != null)
        {
            foreach (var p in PlayerStateMachine.ActivePlayers)
            {
                if (p != null)
                {
                    if (p.playerType == PlayerStateMachine.PlayerType.Knight) hasKnight = true;
                    if (p.playerType == PlayerStateMachine.PlayerType.Archer) hasArcher = true;
                }
            }
        }

        if (!hasKnight && hasArcher)
        {
            selectedPlayerType = PlayerStateMachine.PlayerType.Archer;
        }
        else
        {
            selectedPlayerType = PlayerStateMachine.PlayerType.Knight;
        }
    }

    public void ToggleMenu()
    {
        if (isMenuOpen)
        {
            CloseMenu();
        }
        else
        {
            OpenMenu();
        }
    }

    public void OpenMenu()
    {
        EnsureUIConstructed();
        isMenuOpen = true;
        if (upgradePanel != null)
        {
            upgradePanel.transform.SetAsLastSibling();
            upgradePanel.SetActive(true);
        }

        if (pauseGameWhileOpen)
        {
            previousTimeScale = Time.timeScale > 0.05f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
        }

        RefreshUpgradeMenu();
    }

    public void CloseMenu()
    {
        isMenuOpen = false;
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }

        if (pauseGameWhileOpen)
        {
            Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
        }
    }

    public void SelectHero(PlayerStateMachine.PlayerType playerType)
    {
        selectedPlayerType = playerType;
        RefreshUpgradeMenu();
    }

    private void OnCoinsChanged()
    {
        RefreshHUD();
        if (isMenuOpen)
        {
            RefreshUpgradeMenu();
        }
    }

    private void OnCoinCollectedFeedback(int amount)
    {
        RefreshHUD();
        if (hudCoinIcon != null)
        {
            if (coinPunchCoroutine != null) StopCoroutine(coinPunchCoroutine);
            coinPunchCoroutine = StartCoroutine(CoinPunchRoutine());
        }
    }

    private IEnumerator CoinPunchRoutine()
    {
        Transform t = hudCoinIcon.transform;
        Vector3 orig = Vector3.one;
        float duration = 0.18f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = elapsed / duration;
            float scale = 1f + Mathf.Sin(progress * Mathf.PI) * 0.45f;
            t.localScale = orig * scale;
            yield return null;
        }

        t.localScale = orig;
        coinPunchCoroutine = null;
    }

    public void RefreshHUD()
    {
        int coins = UpgradeManager.Instance != null ? UpgradeManager.Instance.TotalCoins : 0;
        if (hudCoinText != null)
        {
            hudCoinText.text = coins.ToString();
        }

        if (hudCoinIcon != null && hudCoinIcon.sprite == null)
        {
            Sprite s = LoadShadowAshIconSprite();
            if (s != null)
            {
                hudCoinIcon.sprite = s;
                hudCoinIcon.preserveAspect = true;
            }
        }
    }

    public void RefreshUpgradeMenu()
    {
        if (UpgradeManager.Instance == null) return;

        int coins = UpgradeManager.Instance.TotalCoins;
        if (menuCoinBalanceText != null)
        {
            menuCoinBalanceText.text = $"خاکستر روح: <color=#A78BFA>{coins}</color>";
        }

        // به‌روزرسانی رنگ و استایل تب‌های شوالیه / آرچر
        bool isKnight = selectedPlayerType == PlayerStateMachine.PlayerType.Knight;
        if (knightTabButton != null)
        {
            knightTabButton.image.color = isKnight ? new Color(0.9f, 0.75f, 0.2f, 1f) : new Color(0.2f, 0.25f, 0.35f, 0.9f);
        }
        if (archerTabButton != null)
        {
            archerTabButton.image.color = !isKnight ? new Color(0.9f, 0.75f, 0.2f, 1f) : new Color(0.2f, 0.25f, 0.35f, 0.9f);
        }
        if (knightTabText != null)
        {
            knightTabText.color = isKnight ? Color.black : Color.white;
        }
        if (archerTabText != null)
        {
            archerTabText.color = !isKnight ? Color.black : Color.white;
        }

        // کارت ۱: بازیابی استامینا
        UpdateStatCard(StatUpgradeType.StaminaRecovery, staminaLevelText, staminaValuesText, staminaUpgradeBtn, staminaBtnText, "/s");

        // کارت ۲: حداکثر سلامتی
        UpdateStatCard(StatUpgradeType.Health, healthLevelText, healthValuesText, healthUpgradeBtn, healthBtnText, " HP");

        // کارت ۳: قدرت حمله
        UpdateStatCard(StatUpgradeType.Damage, damageLevelText, damageValuesText, damageUpgradeBtn, damageBtnText, " DMG");
    }

    private void UpdateStatCard(StatUpgradeType stat, TMP_Text levelTxt, TMP_Text valuesTxt, Button btn, TMP_Text btnTxt, string unit)
    {
        int currentLvl = UpgradeManager.Instance.GetUpgradeLevel(selectedPlayerType, stat);
        int maxLvl = UpgradeManager.Instance.GetMaxLevel(stat);
        int cost = UpgradeManager.Instance.GetUpgradeCost(selectedPlayerType, stat);
        bool canUpgrade = UpgradeManager.Instance.CanUpgrade(selectedPlayerType, stat);

        float curVal = UpgradeManager.Instance.GetCurrentStatValue(selectedPlayerType, stat);
        float nextVal = UpgradeManager.Instance.GetNextStatValue(selectedPlayerType, stat);

        if (levelTxt != null)
        {
            string bars = "";
            for (int i = 0; i < maxLvl; i++)
            {
                bars += (i < currentLvl) ? "<color=#FFD700>■</color> " : "<color=#555555>□</color> ";
            }
            levelTxt.text = $"سطح {currentLvl} / {maxLvl}   {bars}";
        }

        if (valuesTxt != null)
        {
            if (currentLvl >= maxLvl)
            {
                valuesTxt.text = $"مقدار فعلی: <color=#00FFAA>{curVal:0.#}{unit}</color> (حداکثر)";
            }
            else
            {
                valuesTxt.text = $"فعلی: <color=#FFFFFF>{curVal:0.#}{unit}</color>  ➔  بعدی: <color=#00FFAA>{nextVal:0.#}{unit}</color>";
            }
        }

        if (btn != null && btnTxt != null)
        {
            if (currentLvl >= maxLvl)
            {
                btn.interactable = false;
                btn.image.color = new Color(0.35f, 0.35f, 0.35f, 0.7f);
                btnTxt.text = "حداکثر (MAX)";
                btnTxt.color = new Color(0.7f, 0.7f, 0.7f, 1f);
            }
            else
            {
                btn.interactable = canUpgrade;
                btn.image.color = canUpgrade ? new Color(0.85f, 0.65f, 0.1f, 1f) : new Color(0.4f, 0.25f, 0.25f, 0.8f);
                btnTxt.text = $"ارتقا ({cost} 🪙)";
                btnTxt.color = canUpgrade ? Color.black : new Color(0.8f, 0.6f, 0.6f, 1f);
            }
        }
    }

    public void OnClickUpgradeStamina()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.TryUpgrade(selectedPlayerType, StatUpgradeType.StaminaRecovery);
        }
    }

    public void OnClickUpgradeHealth()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.TryUpgrade(selectedPlayerType, StatUpgradeType.Health);
        }
    }

    public void OnClickUpgradeDamage()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.TryUpgrade(selectedPlayerType, StatUpgradeType.Damage);
        }
    }

    #region Auto-Construct UI Runtime Hierarchy
    public static Sprite LoadShadowAshIconSprite()
    {
        Sprite s = Resources.Load<Sprite>("ShadowAsh");
        if (s != null) return s;

        s = Resources.Load<Sprite>("ShadowAsh/ShadowAsh_0");
        if (s != null) return s;

        Sprite[] all = Resources.LoadAll<Sprite>("ShadowAsh");
        if (all != null && all.Length > 0 && all[0] != null) return all[0];

        // جستجوی مستقیم در پوشه پروژه برای تضمین بارگذاری فوری
        string[] candidatePaths = new string[]
        {
            Path.Combine(Application.dataPath, "Resources", "ShadowAsh.png"),
            Path.Combine(Application.dataPath, "Resources", "ShadowAsh", "ShadowAsh_0.png"),
            Path.Combine(Application.dataPath, "Sprites", "AshDrops", "ShadowAsh", "ShadowAsh_0.png")
        };

        foreach (string p in candidatePaths)
        {
            if (File.Exists(p))
            {
                byte[] bytes = File.ReadAllBytes(p);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Bilinear;
                if (tex.LoadImage(bytes))
                {
                    return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                }
            }
        }

        return Resources.Load<Sprite>("Coin");
    }

    private Canvas FindTargetCanvas()
    {
        Canvas[] allCanvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach (Canvas c in allCanvases)
        {
            if (c != null && c.gameObject.activeInHierarchy && c.renderMode != RenderMode.WorldSpace)
            {
                return c;
            }
        }
        foreach (Canvas c in allCanvases)
        {
            if (c != null && c.renderMode != RenderMode.WorldSpace)
            {
                return c;
            }
        }

        GameObject canvasObj = new GameObject("UpgradeCanvas");
        Canvas newCanvas = canvasObj.AddComponent<Canvas>();
        newCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        newCanvas.sortingOrder = 150;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();
        return newCanvas;
    }

    private void EnsureUIConstructed()
    {
        if (hudCoinContainer != null && upgradePanel != null) return;

        Canvas canvas = FindTargetCanvas();
        if (canvas == null) return;

        TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (font == null) font = TMP_Settings.defaultFontAsset;

        Sprite coinSprite = LoadShadowAshIconSprite();

        // 1. ساخت ابزارک سکه در HUD به استایل کراش باندیکوت (بالا وسط، بدون بک‌گراند، آیکون و عدد متناسب)
        if (hudCoinContainer == null)
        {
            hudCoinContainer = new GameObject("HUD_Coin_Widget", typeof(RectTransform));
            hudCoinContainer.transform.SetParent(canvas.transform, false);
            RectTransform hudRect = hudCoinContainer.GetComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(0.5f, 1f);
            hudRect.anchorMax = new Vector2(0.5f, 1f);
            hudRect.pivot = new Vector2(0.5f, 1f);
            hudRect.anchoredPosition = new Vector2(0f, -18f);
            hudRect.sizeDelta = new Vector2(200f, 64f);

            // آیکون Shadow Ash با ابعاد بهینه 58x58
            GameObject iconObj = new GameObject("ShadowAsh_Icon", typeof(RectTransform));
            iconObj.transform.SetParent(hudCoinContainer.transform, false);
            RectTransform iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0f, 0.5f);
            iconRect.anchorMax = new Vector2(0f, 0.5f);
            iconRect.pivot = new Vector2(0f, 0.5f);
            iconRect.anchoredPosition = new Vector2(0f, 0f);
            iconRect.sizeDelta = new Vector2(58f, 58f);
            hudCoinIcon = iconObj.AddComponent<Image>();
            hudCoinIcon.preserveAspect = true;
            hudCoinIcon.sprite = LoadShadowAshIconSprite();
            if (hudCoinIcon.sprite == null) hudCoinIcon.color = new Color(0.85f, 0.88f, 1f, 1f);

            // عدد شمارنده بولد با سایز متناسب 38
            GameObject textObj = new GameObject("ShadowAsh_CountText", typeof(RectTransform));
            textObj.transform.SetParent(hudCoinContainer.transform, false);
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0f, 0.5f);
            textRect.anchorMax = new Vector2(1f, 0.5f);
            textRect.pivot = new Vector2(0f, 0.5f);
            textRect.anchoredPosition = new Vector2(70f, 0f);
            textRect.sizeDelta = new Vector2(130f, 56f);
            hudCoinText = textObj.AddComponent<TextMeshProUGUI>();
            hudCoinText.font = font;
            hudCoinText.fontSize = 38;
            hudCoinText.fontStyle = FontStyles.Bold;
            hudCoinText.alignment = TextAlignmentOptions.MidlineLeft;
            hudCoinText.color = Color.white;
            hudCoinText.text = "0";

            // قابلیت کلیک روی ویجت جهت باز کردن پنجره ارتقا (U)
            Button clickArea = hudCoinContainer.AddComponent<Button>();
            clickArea.transition = Selectable.Transition.None;
            clickArea.onClick.AddListener(ToggleMenu);
        }
        else
        {
            RectTransform hudRect = hudCoinContainer.GetComponent<RectTransform>();
            if (hudRect != null)
            {
                hudRect.anchorMin = new Vector2(0.5f, 1f);
                hudRect.anchorMax = new Vector2(0.5f, 1f);
                hudRect.pivot = new Vector2(0.5f, 1f);
                hudRect.anchoredPosition = new Vector2(0f, -18f);
                hudRect.sizeDelta = new Vector2(200f, 64f);
            }

            Image bg = hudCoinContainer.GetComponent<Image>();
            if (bg != null) bg.color = Color.clear;

            if (hudCoinIcon != null)
            {
                hudCoinIcon.sprite = LoadShadowAshIconSprite();
                hudCoinIcon.preserveAspect = true;
                RectTransform iconRect = hudCoinIcon.GetComponent<RectTransform>();
                if (iconRect != null)
                {
                    iconRect.anchorMin = new Vector2(0f, 0.5f);
                    iconRect.anchorMax = new Vector2(0f, 0.5f);
                    iconRect.pivot = new Vector2(0f, 0.5f);
                    iconRect.anchoredPosition = new Vector2(0f, 0f);
                    iconRect.sizeDelta = new Vector2(58f, 58f);
                }
            }

            if (hudCoinText != null)
            {
                hudCoinText.fontSize = 38;
                hudCoinText.fontStyle = FontStyles.Bold;
                hudCoinText.color = Color.white;
                RectTransform textRect = hudCoinText.GetComponent<RectTransform>();
                if (textRect != null)
                {
                    textRect.anchorMin = new Vector2(0f, 0.5f);
                    textRect.anchorMax = new Vector2(1f, 0.5f);
                    textRect.pivot = new Vector2(0f, 0.5f);
                    textRect.anchoredPosition = new Vector2(70f, 0f);
                    textRect.sizeDelta = new Vector2(130f, 56f);
                }
            }

            Transform oldBtn = hudCoinContainer.transform.Find("LevelUpHUDButton");
            if (oldBtn != null) oldBtn.gameObject.SetActive(false);
        }

        // 2. ساخت پنجره ارتقا (Upgrade Modal Window)
        if (upgradePanel == null)
        {
            upgradePanel = new GameObject("Upgrade_Modal_Panel", typeof(RectTransform));
            upgradePanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = upgradePanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(580f, 620f);
            panelRect.anchoredPosition = Vector2.zero;

            // پس‌زمینه پنل
            Image panelBg = upgradePanel.AddComponent<Image>();
            panelBg.color = new Color(0.08f, 0.1f, 0.14f, 0.96f);

            // عنوان پنجره
            CreateText(upgradePanel.transform, "Title", "✨ ارتقای مهارت و لول‌آپ ✨", font, 28, FontStyles.Bold, new Color(1f, 0.85f, 0.25f, 1f),
                new Vector2(0f, 260f), new Vector2(500f, 40f));

            // موجودی سکه در منو
            menuCoinBalanceText = CreateText(upgradePanel.transform, "CoinBalance", "خاکستر روح: 0", font, 20, FontStyles.Normal, Color.white,
                new Vector2(0f, 215f), new Vector2(400f, 32f));

            // تب‌های انتخاب هیرو (شوالیه و کماندار)
            GameObject tabsObj = new GameObject("HeroTabs", typeof(RectTransform));
            tabsObj.transform.SetParent(upgradePanel.transform, false);
            RectTransform tabsRect = tabsObj.GetComponent<RectTransform>();
            tabsRect.anchoredPosition = new Vector2(0f, 165f);
            tabsRect.sizeDelta = new Vector2(460f, 44f);

            // دکمه تب شوالیه
            knightTabButton = CreateTabButton(tabsObj.transform, "KnightTab", "⚔️ شوالیه (Knight)", font, new Vector2(-115f, 0f), out knightTabText);
            knightTabButton.onClick.AddListener(() => SelectHero(PlayerStateMachine.PlayerType.Knight));

            // دکمه تب کماندار
            archerTabButton = CreateTabButton(tabsObj.transform, "ArcherTab", "🏹 کماندار (Archer)", font, new Vector2(115f, 0f), out archerTabText);
            archerTabButton.onClick.AddListener(() => SelectHero(PlayerStateMachine.PlayerType.Archer));

            // ۳ کارت ارتقا: استامینا، هلث، دمیج
            CreateStatCardUI(upgradePanel.transform, "Card_Stamina", "⚡ بازیابی استامینا (Stamina Regen)", font, new Vector2(0f, 70f),
                out staminaLevelText, out staminaValuesText, out staminaUpgradeBtn, out staminaBtnText);
            staminaUpgradeBtn.onClick.AddListener(OnClickUpgradeStamina);

            CreateStatCardUI(upgradePanel.transform, "Card_Health", "❤️ حداکثر سلامتی (Max Health)", font, new Vector2(0f, -40f),
                out healthLevelText, out healthValuesText, out healthUpgradeBtn, out healthBtnText);
            healthUpgradeBtn.onClick.AddListener(OnClickUpgradeHealth);

            CreateStatCardUI(upgradePanel.transform, "Card_Damage", "⚔️ قدرت ضربه و حمله (Attack Damage)", font, new Vector2(0f, -150f),
                out damageLevelText, out damageValuesText, out damageUpgradeBtn, out damageBtnText);
            damageUpgradeBtn.onClick.AddListener(OnClickUpgradeDamage);

            // دکمه بستن (X)
            GameObject closeObj = new GameObject("CloseButton", typeof(RectTransform));
            closeObj.transform.SetParent(upgradePanel.transform, false);
            RectTransform closeRect = closeObj.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1f, 1f);
            closeRect.anchorMax = new Vector2(1f, 1f);
            closeRect.pivot = new Vector2(1f, 1f);
            closeRect.anchoredPosition = new Vector2(-12f, -12f);
            closeRect.sizeDelta = new Vector2(42f, 42f);
            Image closeBg = closeObj.AddComponent<Image>();
            closeBg.color = new Color(0.7f, 0.2f, 0.2f, 0.9f);
            closeButton = closeObj.AddComponent<Button>();
            closeButton.onClick.AddListener(CloseMenu);

            CreateText(closeObj.transform, "Txt", "✕", font, 24, FontStyles.Bold, Color.white, Vector2.zero, new Vector2(40f, 40f));

            // دکمه بستن پایین
            GameObject bottomCloseObj = new GameObject("BottomCloseBtn", typeof(RectTransform));
            bottomCloseObj.transform.SetParent(upgradePanel.transform, false);
            RectTransform bcRect = bottomCloseObj.GetComponent<RectTransform>();
            bcRect.anchoredPosition = new Vector2(0f, -250f);
            bcRect.sizeDelta = new Vector2(180f, 40f);
            Image bcImg = bottomCloseObj.AddComponent<Image>();
            bcImg.color = new Color(0.25f, 0.3f, 0.4f, 0.9f);
            Button bcBtn = bottomCloseObj.AddComponent<Button>();
            bcBtn.onClick.AddListener(CloseMenu);
            CreateText(bottomCloseObj.transform, "Txt", "بستن (Close)", font, 18, FontStyles.Normal, Color.white, Vector2.zero, new Vector2(180f, 40f));
        }
    }

    private Button CreateTabButton(Transform parent, string name, string label, TMP_FontAsset font, Vector2 pos, out TMP_Text textComp)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(210f, 42f);

        Image img = obj.AddComponent<Image>();
        img.color = new Color(0.2f, 0.25f, 0.35f, 0.9f);
        Button btn = obj.AddComponent<Button>();

        GameObject txtObj = new GameObject("Text", typeof(RectTransform));
        txtObj.transform.SetParent(obj.transform, false);
        RectTransform tRt = txtObj.GetComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero;
        tRt.anchorMax = Vector2.one;
        tRt.sizeDelta = Vector2.zero;
        textComp = txtObj.AddComponent<TextMeshProUGUI>();
        textComp.font = font;
        textComp.fontSize = 17;
        textComp.fontStyle = FontStyles.Bold;
        textComp.alignment = TextAlignmentOptions.Center;
        textComp.color = Color.white;
        textComp.text = label;

        return btn;
    }

    private void CreateStatCardUI(Transform parent, string cardName, string title, TMP_FontAsset font, Vector2 pos,
        out TMP_Text levelTxt, out TMP_Text valuesTxt, out Button upgradeBtn, out TMP_Text btnTxt)
    {
        GameObject card = new GameObject(cardName, typeof(RectTransform));
        card.transform.SetParent(parent, false);
        RectTransform cardRt = card.GetComponent<RectTransform>();
        cardRt.anchoredPosition = pos;
        cardRt.sizeDelta = new Vector2(510f, 95f);

        Image cardBg = card.AddComponent<Image>();
        cardBg.color = new Color(0.12f, 0.15f, 0.22f, 0.95f);

        // عنوان ویژگی
        CreateText(card.transform, "Title", title, font, 18, FontStyles.Bold, new Color(0.95f, 0.85f, 0.4f, 1f),
            new Vector2(-90f, 24f), new Vector2(300f, 30f), TextAlignmentOptions.MidlineLeft);

        // لول و پیشرفت
        levelTxt = CreateText(card.transform, "Level", "سطح 0 / 5", font, 14, FontStyles.Normal, new Color(0.85f, 0.85f, 0.85f, 1f),
            new Vector2(-90f, -2f), new Vector2(300f, 24f), TextAlignmentOptions.MidlineLeft);

        // مقادیر فعلی و بعدی
        valuesTxt = CreateText(card.transform, "Values", "فعلی ➔ بعدی", font, 13, FontStyles.Normal, new Color(0.7f, 0.8f, 0.9f, 1f),
            new Vector2(-90f, -26f), new Vector2(300f, 22f), TextAlignmentOptions.MidlineLeft);

        // دکمه ارتقا
        GameObject btnObj = new GameObject("UpgradeBtn", typeof(RectTransform));
        btnObj.transform.SetParent(card.transform, false);
        RectTransform btnRt = btnObj.GetComponent<RectTransform>();
        btnRt.anchoredPosition = new Vector2(175f, 0f);
        btnRt.sizeDelta = new Vector2(125f, 46f);

        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.85f, 0.65f, 0.1f, 1f);
        upgradeBtn = btnObj.AddComponent<Button>();

        GameObject bTxtObj = new GameObject("Text", typeof(RectTransform));
        bTxtObj.transform.SetParent(btnObj.transform, false);
        RectTransform bTxtRt = bTxtObj.GetComponent<RectTransform>();
        bTxtRt.anchorMin = Vector2.zero;
        bTxtRt.anchorMax = Vector2.one;
        bTxtRt.sizeDelta = Vector2.zero;
        btnTxt = bTxtObj.AddComponent<TextMeshProUGUI>();
        btnTxt.font = font;
        btnTxt.fontSize = 16;
        btnTxt.fontStyle = FontStyles.Bold;
        btnTxt.alignment = TextAlignmentOptions.Center;
        btnTxt.color = Color.black;
        btnTxt.text = "ارتقا (5 🪙)";
    }

    private TMP_Text CreateText(Transform parent, string name, string text, TMP_FontAsset font, float size, FontStyles style, Color color,
        Vector2 pos, Vector2 sizeDelta, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = sizeDelta;

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.alignment = align;
        tmp.color = color;
        tmp.text = text;
        return tmp;
    }
    #endregion
}
