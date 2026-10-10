using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// مدیریت رابط کاربری (UI) نمایش تعداد سکه‌ها در HUD و منوی ارتقای هیروها (Upgrade Menu).
/// منطبق بر گرافیک و استایل منوهای اصلی بازی (Pause / GameOver Panels) با فونت پیکسل و فریم گوتیک.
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

    private TMP_FontAsset cachedFont;
    private Sprite cachedMenuFrameSprite;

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
            isMenuOpen = false;
            return;
        }

        RebindToCurrentScene();
    }

    public void RebindToCurrentScene()
    {
        isMenuOpen = false;
        Time.timeScale = 1f;

        hudCoinContainer = null;
        upgradePanel = null;
        hudCoinIcon = null;
        hudCoinText = null;

        cachedFont = null;
        cachedMenuFrameSprite = null;

        EnsureUIConstructed();
        RefreshHUD();

        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }
    }

    private void Start()
    {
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
        else if (Input.GetKeyDown(KeyCode.Escape) && (isMenuOpen || (upgradePanel != null && upgradePanel.activeSelf)))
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
        bool isCurrentlyActive = (upgradePanel != null && upgradePanel.activeSelf) || isMenuOpen;
        if (isCurrentlyActive)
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

        RefreshHUD();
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
            Time.timeScale = previousTimeScale > 0.05f ? previousTimeScale : 1f;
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
        if (isMenuOpen || (upgradePanel != null && upgradePanel.activeSelf))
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
        if (hudCoinText == null && hudCoinContainer != null)
        {
            hudCoinText = hudCoinContainer.GetComponentInChildren<TMP_Text>();
        }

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
            menuCoinBalanceText.text = $"SHADOW ASH: <color=#A78BFA>{coins}</color>";
        }

        bool isKnight = selectedPlayerType == PlayerStateMachine.PlayerType.Knight;
        if (knightTabButton != null)
        {
            knightTabButton.image.color = isKnight ? new Color(0.85f, 0.7f, 0.2f, 1f) : new Color(0.18f, 0.2f, 0.26f, 0.9f);
        }
        if (archerTabButton != null)
        {
            archerTabButton.image.color = !isKnight ? new Color(0.85f, 0.7f, 0.2f, 1f) : new Color(0.18f, 0.2f, 0.26f, 0.9f);
        }
        if (knightTabText != null)
        {
            knightTabText.color = isKnight ? Color.black : Color.white;
        }
        if (archerTabText != null)
        {
            archerTabText.color = !isKnight ? Color.black : Color.white;
        }

        UpdateStatCard(StatUpgradeType.StaminaRecovery, staminaLevelText, staminaValuesText, staminaUpgradeBtn, staminaBtnText, "/s");
        UpdateStatCard(StatUpgradeType.Health, healthLevelText, healthValuesText, healthUpgradeBtn, healthBtnText, " HP");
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
            string pips = "";
            for (int i = 0; i < maxLvl; i++)
            {
                pips += (i < currentLvl) ? "<color=#FFD700>■</color> " : "<color=#4A5568>■</color> ";
            }
            levelTxt.text = $"LVL {currentLvl}/{maxLvl}   {pips}";
        }

        if (valuesTxt != null)
        {
            if (currentLvl >= maxLvl)
            {
                valuesTxt.text = $"CURRENT: <color=#00FFAA>{curVal:0.#}{unit}</color> (MAX)";
            }
            else
            {
                valuesTxt.text = $"{curVal:0.#}{unit}  ➔  <color=#00FFAA>{nextVal:0.#}{unit}</color>";
            }
        }

        if (btn != null && btnTxt != null)
        {
            if (currentLvl >= maxLvl)
            {
                btn.interactable = false;
                btn.image.color = new Color(0.25f, 0.25f, 0.28f, 0.8f);
                btnTxt.text = "MAX";
                btnTxt.color = new Color(0.6f, 0.6f, 0.6f, 1f);
            }
            else
            {
                btn.interactable = canUpgrade;
                btn.image.color = canUpgrade ? new Color(0.85f, 0.65f, 0.15f, 1f) : new Color(0.35f, 0.22f, 0.22f, 0.85f);
                btnTxt.text = $"UPGRADE ({cost})";
                btnTxt.color = canUpgrade ? Color.black : new Color(0.8f, 0.65f, 0.65f, 1f);
            }
        }
    }

    public void OnClickUpgradeStamina()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.TryUpgrade(selectedPlayerType, StatUpgradeType.StaminaRecovery);
            RefreshHUD();
            RefreshUpgradeMenu();
        }
    }

    public void OnClickUpgradeHealth()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.TryUpgrade(selectedPlayerType, StatUpgradeType.Health);
            RefreshHUD();
            RefreshUpgradeMenu();
        }
    }

    public void OnClickUpgradeDamage()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.TryUpgrade(selectedPlayerType, StatUpgradeType.Damage);
            RefreshHUD();
            RefreshUpgradeMenu();
        }
    }

    #region Font and Sprite Loaders
    private TMP_FontAsset GetMenuFont()
    {
        if (cachedFont != null) return cachedFont;

        // 1. جستجوی فونت PixeloidSans در آبجکت‌های متنی منوهای صحنه (مانند PausePanel و GameOverPanel)
        TMP_Text[] sceneTexts = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var t in sceneTexts)
        {
            if (t != null && t.font != null && t.font.name.Contains("PixeloidSans"))
            {
                cachedFont = t.font;
                return cachedFont;
            }
        }

        // 2. بارگذاری از پوشه Resources
        TMP_FontAsset resFont = Resources.Load<TMP_FontAsset>("Fonts/PixeloidSans SDF");
        if (resFont != null)
        {
            cachedFont = resFont;
            return cachedFont;
        }

        resFont = Resources.Load<TMP_FontAsset>("PixeloidSans SDF");
        if (resFont != null)
        {
            cachedFont = resFont;
            return cachedFont;
        }

        // 3. در صورت نبود، استفاده از فونت پیش‌فرض تکست‌مش‌پرو
        cachedFont = TMP_Settings.defaultFontAsset;
        return cachedFont;
    }

    private Sprite GetMenuFrameSprite()
    {
        if (cachedMenuFrameSprite != null) return cachedMenuFrameSprite;

        // استخراج اسپریت دقیق فریم گوتیک منوی بازی (از PausePanel یا GameOverPanel در سناریوی فعال)
        GameObject pauseObj = GameObject.Find("PausePanel");
        if (pauseObj != null)
        {
            Image img = pauseObj.GetComponent<Image>();
            if (img != null && img.sprite != null)
            {
                cachedMenuFrameSprite = img.sprite;
                return cachedMenuFrameSprite;
            }
        }

        GameObject gameOverObj = GameObject.Find("GameOverPanel");
        if (gameOverObj != null)
        {
            Image img = gameOverObj.GetComponent<Image>();
            if (img != null && img.sprite != null)
            {
                cachedMenuFrameSprite = img.sprite;
                return cachedMenuFrameSprite;
            }
        }

        return null;
    }

    public static Sprite LoadShadowAshIconSprite()
    {
        Sprite s = Resources.Load<Sprite>("ShadowAsh");
        if (s != null) return s;

        s = Resources.Load<Sprite>("ShadowAsh/ShadowAsh_0");
        if (s != null) return s;

        Sprite[] all = Resources.LoadAll<Sprite>("ShadowAsh");
        if (all != null && all.Length > 0 && all[0] != null) return all[0];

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
    #endregion

    #region Auto-Construct UI Hierarchy Matching Game Menu Style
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

        TMP_FontAsset font = GetMenuFont();
        Sprite menuFrameSprite = GetMenuFrameSprite();

        // 1. ویجت سکه در HUD (طراحی کراش باندیکوت، بدون پنل پس‌زمینه، با آیکون و عدد متناسب)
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

            Button clickArea = hudCoinContainer.AddComponent<Button>();
            clickArea.transition = Selectable.Transition.None;
            clickArea.onClick.AddListener(ToggleMenu);
        }
        else
        {
            if (hudCoinText == null)
            {
                hudCoinText = hudCoinContainer.GetComponentInChildren<TMP_Text>();
            }
            if (hudCoinText != null)
            {
                hudCoinText.font = font;
                hudCoinText.fontSize = 38;
                hudCoinText.fontStyle = FontStyles.Bold;
            }
        }

        // 2. ساخت پنجره ارتقا با استایل دقیق منوهای بازی (گوتیک دارک فانتزی)
        if (upgradePanel == null)
        {
            // آبجکت والد کلی پنجره ارتقا شامل پس‌زمینه نیمه‌شفاف تیره
            upgradePanel = new GameObject("UpgradeMenu_Overlay", typeof(RectTransform));
            upgradePanel.transform.SetParent(canvas.transform, false);
            RectTransform overlayRt = upgradePanel.GetComponent<RectTransform>();
            overlayRt.anchorMin = Vector2.zero;
            overlayRt.anchorMax = Vector2.one;
            overlayRt.sizeDelta = Vector2.zero;

            Image backdrop = upgradePanel.AddComponent<Image>();
            backdrop.color = new Color(0f, 0f, 0f, 0.72f); // تطابق با پس‌زمینه PausePanel

            // پنل کادر اصلی با فریم منوهای بازی (Assets/UI/3.png)
            GameObject windowObj = new GameObject("Main_Window", typeof(RectTransform));
            windowObj.transform.SetParent(upgradePanel.transform, false);
            RectTransform winRt = windowObj.GetComponent<RectTransform>();
            winRt.anchorMin = new Vector2(0.5f, 0.5f);
            winRt.anchorMax = new Vector2(0.5f, 0.5f);
            winRt.pivot = new Vector2(0.5f, 0.5f);
            winRt.anchoredPosition = Vector2.zero;
            winRt.sizeDelta = new Vector2(560f, 530f);

            Image winBg = windowObj.AddComponent<Image>();
            if (menuFrameSprite != null)
            {
                winBg.sprite = menuFrameSprite;
                winBg.type = Image.Type.Simple;
                winBg.color = Color.white;
            }
            else
            {
                winBg.color = new Color(0.10f, 0.12f, 0.18f, 0.98f);
            }

            // تیتر منو: UPGRADES با رنگ طلایی چشم‌نواز
            CreateText(windowObj.transform, "Title", "UPGRADES", font, 28, FontStyles.Bold, new Color(0.96f, 0.82f, 0.35f, 1f),
                new Vector2(0f, 210f), new Vector2(400f, 38f));

            // بالانس سکه / خاکستر در پنجره
            menuCoinBalanceText = CreateText(windowObj.transform, "AshBalance", "SHADOW ASH: 0", font, 18, FontStyles.Bold,
                new Color(0.85f, 0.75f, 1f, 1f), new Vector2(0f, 175f), new Vector2(400f, 30f));

            // ردیف تب انتخاب کاراکتر (Knight / Archer)
            GameObject tabsObj = new GameObject("TabsRow", typeof(RectTransform));
            tabsObj.transform.SetParent(windowObj.transform, false);
            RectTransform tabsRt = tabsObj.GetComponent<RectTransform>();
            tabsRt.anchoredPosition = new Vector2(0f, 130f);
            tabsRt.sizeDelta = new Vector2(460f, 40f);

            knightTabButton = CreateMenuStyledButton(tabsObj.transform, "KnightTab", "KNIGHT", font, new Vector2(-115f, 0f), new Vector2(210f, 38f), out knightTabText);
            knightTabButton.onClick.AddListener(() => SelectHero(PlayerStateMachine.PlayerType.Knight));

            archerTabButton = CreateMenuStyledButton(tabsObj.transform, "ArcherTab", "ARCHER", font, new Vector2(115f, 0f), new Vector2(210f, 38f), out archerTabText);
            archerTabButton.onClick.AddListener(() => SelectHero(PlayerStateMachine.PlayerType.Archer));

            // ۳ کارت ارتقا منطبق بر تم منوهای دارک فانتزی
            CreateStatCardUI(windowObj.transform, "Card_Stamina", "STAMINA REGEN", font, new Vector2(0f, 55f),
                out staminaLevelText, out staminaValuesText, out staminaUpgradeBtn, out staminaBtnText);
            staminaUpgradeBtn.onClick.AddListener(OnClickUpgradeStamina);

            CreateStatCardUI(windowObj.transform, "Card_Health", "MAX HEALTH", font, new Vector2(0f, -40f),
                out healthLevelText, out healthValuesText, out healthUpgradeBtn, out healthBtnText);
            healthUpgradeBtn.onClick.AddListener(OnClickUpgradeHealth);

            CreateStatCardUI(windowObj.transform, "Card_Damage", "ATTACK DAMAGE", font, new Vector2(0f, -135f),
                out damageLevelText, out damageValuesText, out damageUpgradeBtn, out damageBtnText);
            damageUpgradeBtn.onClick.AddListener(OnClickUpgradeDamage);

            // دکمه بستن (CLOSE) در پایین به استایل دکمه‌های Resume/Restart منوی بازی
            TMP_Text closeBtnText;
            closeButton = CreateMenuStyledButton(windowObj.transform, "CloseBtn", "CLOSE", font, new Vector2(0f, -225f), new Vector2(180f, 40f), out closeBtnText);
            closeButton.onClick.AddListener(CloseMenu);

            // دکمه X کوچک بالا راست
            GameObject xCloseObj = new GameObject("XCloseBtn", typeof(RectTransform));
            xCloseObj.transform.SetParent(windowObj.transform, false);
            RectTransform xRt = xCloseObj.GetComponent<RectTransform>();
            xRt.anchorMin = new Vector2(1f, 1f);
            xRt.anchorMax = new Vector2(1f, 1f);
            xRt.pivot = new Vector2(1f, 1f);
            xRt.anchoredPosition = new Vector2(-15f, -15f);
            xRt.sizeDelta = new Vector2(36f, 36f);
            Image xImg = xCloseObj.AddComponent<Image>();
            xImg.color = new Color(0.6f, 0.18f, 0.18f, 0.9f);
            Button xBtn = xCloseObj.AddComponent<Button>();
            xBtn.onClick.AddListener(CloseMenu);
            CreateText(xCloseObj.transform, "Txt", "X", font, 20, FontStyles.Bold, Color.white, Vector2.zero, new Vector2(36f, 36f));
        }
    }

    private Button CreateMenuStyledButton(Transform parent, string name, string label, TMP_FontAsset font, Vector2 pos, Vector2 size, out TMP_Text textComp)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = obj.AddComponent<Image>();
        img.color = new Color(0.18f, 0.2f, 0.26f, 0.92f);
        Button btn = obj.AddComponent<Button>();

        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(0.18f, 0.2f, 0.26f, 0.92f);
        cb.highlightedColor = new Color(0.35f, 0.4f, 0.5f, 1f);
        cb.pressedColor = new Color(0.12f, 0.14f, 0.18f, 1f);
        btn.colors = cb;

        GameObject txtObj = new GameObject("Text", typeof(RectTransform));
        txtObj.transform.SetParent(obj.transform, false);
        RectTransform tRt = txtObj.GetComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero;
        tRt.anchorMax = Vector2.one;
        tRt.sizeDelta = Vector2.zero;
        textComp = txtObj.AddComponent<TextMeshProUGUI>();
        textComp.font = font;
        textComp.fontSize = 18;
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
        cardRt.sizeDelta = new Vector2(490f, 82f);

        Image cardBg = card.AddComponent<Image>();
        cardBg.color = new Color(0.08f, 0.09f, 0.14f, 0.92f);

        // تیتر ویژگی
        CreateText(card.transform, "Title", title, font, 16, FontStyles.Bold, new Color(0.96f, 0.82f, 0.35f, 1f),
            new Vector2(-95f, 20f), new Vector2(270f, 26f), TextAlignmentOptions.MidlineLeft);

        // لول و پیشرفت
        levelTxt = CreateText(card.transform, "Level", "LVL 0/5", font, 13, FontStyles.Normal, new Color(0.85f, 0.85f, 0.85f, 1f),
            new Vector2(-95f, -2f), new Vector2(270f, 22f), TextAlignmentOptions.MidlineLeft);

        // مقادیر فعلی و بعدی
        valuesTxt = CreateText(card.transform, "Values", "CURRENT ➔ NEXT", font, 13, FontStyles.Normal, new Color(0.7f, 0.85f, 1f, 1f),
            new Vector2(-95f, -24f), new Vector2(270f, 22f), TextAlignmentOptions.MidlineLeft);

        // دکمه ارتقا
        GameObject btnObj = new GameObject("UpgradeBtn", typeof(RectTransform));
        btnObj.transform.SetParent(card.transform, false);
        RectTransform btnRt = btnObj.GetComponent<RectTransform>();
        btnRt.anchoredPosition = new Vector2(165f, 0f);
        btnRt.sizeDelta = new Vector2(130f, 44f);

        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.85f, 0.65f, 0.15f, 1f);
        upgradeBtn = btnObj.AddComponent<Button>();

        GameObject bTxtObj = new GameObject("Text", typeof(RectTransform));
        bTxtObj.transform.SetParent(btnObj.transform, false);
        RectTransform bTxtRt = bTxtObj.GetComponent<RectTransform>();
        bTxtRt.anchorMin = Vector2.zero;
        bTxtRt.anchorMax = Vector2.one;
        bTxtRt.sizeDelta = Vector2.zero;
        btnTxt = bTxtObj.AddComponent<TextMeshProUGUI>();
        btnTxt.font = font;
        btnTxt.fontSize = 15;
        btnTxt.fontStyle = FontStyles.Bold;
        btnTxt.alignment = TextAlignmentOptions.Center;
        btnTxt.color = Color.black;
        btnTxt.text = "UPGRADE";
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
