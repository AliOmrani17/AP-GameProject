using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// کنترلر سیستم ریوایو (Revive) دو نفره برای هر پلیر.
/// ویژگی‌ها:
/// ۱. اگر یک پلیر بمیرد، بازی تمام نمی‌شود و وارد حالت Downed می‌شود.
/// ۲. فقط در صورتی که هر دو پلیر بمیرند، گیم‌اور می‌شود.
/// ۳. ریوایو ۳ ثانیه طول می‌کشد و پلیر زنده باید دکمه را ۳ ثانیه کامل نگه دارد (Hold).
/// ۴. اگر دست از روی دکمه برداشته شود یا پلیر دور شود، تایمر فوراً ریست شده و از اول می‌آید.
/// ۵. پس از پایان ۳ ثانیه، پلیر با ۳۰ درصد جون پر احیا می‌شود.
/// </summary>
public class PlayerReviveController : MonoBehaviour
{
    [Header("Settings")]
    public float reviveDuration = 3.0f;
    public float reviveRadius = 2.5f;
    [Range(0.1f, 1.0f)]
    public float revivedHealthPercentage = 0.30f;

    private PlayerStateMachine player;
    private float currentHoldTimer = 0f;
    private bool isDowned = false;

    // UI Elements
    private GameObject reviveCanvasObj;
    private Image fillImage;
    private Image bgImage;
    private TMP_Text promptText;
    private TMP_Text timerText;
    private AudioSource audioSource;

    private AudioClip channelingClip;
    private AudioClip successClip;
    private AudioClip cancelClip;

    private void Awake()
    {
        player = GetComponent<PlayerStateMachine>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        CreateProceduralAudioClips();
    }

    private void Start()
    {
        CreateReviveUI();
        if (reviveCanvasObj != null)
        {
            reviveCanvasObj.SetActive(false);
        }
    }

    public void OnDowned()
    {
        isDowned = true;
        currentHoldTimer = 0f;

        if (reviveCanvasObj == null)
        {
            CreateReviveUI();
        }

        if (reviveCanvasObj != null)
        {
            reviveCanvasObj.SetActive(true);
        }
    }

    public void OnRevived()
    {
        isDowned = false;
        currentHoldTimer = 0f;

        if (reviveCanvasObj != null)
        {
            reviveCanvasObj.SetActive(false);
        }

        PlaySuccessSound();
    }

    private void Update()
    {
        if (!isDowned || (player != null && !player.isDead))
        {
            if (reviveCanvasObj != null && reviveCanvasObj.activeSelf)
            {
                reviveCanvasObj.SetActive(false);
            }
            currentHoldTimer = 0f;
            return;
        }

        // بررسی اینکه آیا بازی گیم‌اور شده است یا خیر
        if (GameOverManager.Instance != null && GameOverManager.Instance.IsGameOver)
        {
            if (reviveCanvasObj != null) reviveCanvasObj.SetActive(false);
            return;
        }

        // جستجوی نزدیک‌ترین هم‌تیمی زنده
        PlayerStateMachine rescuer = FindClosestLivingTeammate();

        if (rescuer == null)
        {
            // هیچ پلیری زنده نیست -> هر دو مردند! گیم‌اور تریگر می‌شود
            if (reviveCanvasObj != null) reviveCanvasObj.SetActive(false);
            TriggerGameOverIfAllDead();
            return;
        }

        if (reviveCanvasObj != null && !reviveCanvasObj.activeSelf)
        {
            reviveCanvasObj.SetActive(true);
        }

        float distance = Vector2.Distance(transform.position, rescuer.transform.position);

        if (distance <= reviveRadius)
        {
            bool isHoldingKey = IsRescuerHoldingReviveKey(rescuer);

            if (isHoldingKey)
            {
                // پلیر در حال نگه داشتن دکمه است
                currentHoldTimer += Time.deltaTime;

                // متوقف کردن حرکت هم‌تیمی حین عملیات ریوایو
                if (rescuer.Rb != null)
                {
                    rescuer.Rb.linearVelocity = Vector2.zero;
                }

                if (currentHoldTimer >= reviveDuration)
                {
                    // تکمیل موفقیت‌آمیز ریوایو!
                    currentHoldTimer = 0f;
                    player.Revive(revivedHealthPercentage);
                    return;
                }
            }
            else
            {
                // کاربر دست خود را از روی دکمه برداشت: تایمر ریست می‌شود
                if (currentHoldTimer > 0.05f)
                {
                    PlayCancelSound();
                }
                currentHoldTimer = 0f;
            }

            UpdateUI(rescuer, true);
        }
        else
        {
            // هم‌تیمی خارج از شعاع ریوایو است: تایمر ریست می‌شود
            if (currentHoldTimer > 0.05f)
            {
                PlayCancelSound();
            }
            currentHoldTimer = 0f;
            UpdateUI(rescuer, false);
        }
    }

    private PlayerStateMachine FindClosestLivingTeammate()
    {
        PlayerStateMachine closest = null;
        float minDst = float.MaxValue;

        PlayerStateMachine[] allPlayers = Object.FindObjectsByType<PlayerStateMachine>(FindObjectsInactive.Exclude);
        foreach (var p in allPlayers)
        {
            if (p != null && p != player && !p.isDead)
            {
                float d = Vector2.Distance(transform.position, p.transform.position);
                if (d < minDst)
                {
                    minDst = d;
                    closest = p;
                }
            }
        }

        return closest;
    }

    private bool IsRescuerHoldingReviveKey(PlayerStateMachine rescuer)
    {
        if (rescuer == null) return false;

        if (rescuer.playerType == PlayerStateMachine.PlayerType.Knight)
        {
            // کلیدهای ریوایو شوالیه (سمت چپ کیبورد / WASD)
            return Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.F);
        }
        else if (rescuer.playerType == PlayerStateMachine.PlayerType.Archer)
        {
            // کلیدهای ریوایو کماندار (سمت راست کیبورد / کلیدهای جهت‌نما و ماوس)
            return Input.GetKey(KeyCode.RightControl) ||
                   Input.GetKey(KeyCode.Keypad0) ||
                   Input.GetKey(KeyCode.RightShift) ||
                   Input.GetKey(KeyCode.Return) ||
                   Input.GetKey(KeyCode.KeypadEnter) ||
                   Input.GetKey(KeyCode.L) ||
                   Input.GetMouseButton(1);
        }

        return false;
    }

    private string GetRescuerPromptKey(PlayerStateMachine rescuer)
    {
        if (rescuer == null) return "[E]";

        if (rescuer.playerType == PlayerStateMachine.PlayerType.Knight)
        {
            return "[ E ]";
        }
        else
        {
            return "[ R-CTRL / NUM0 ]";
        }
    }

    private void UpdateUI(PlayerStateMachine rescuer, bool inRange)
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = Mathf.Clamp01(currentHoldTimer / reviveDuration);
        }

        if (timerText != null)
        {
            timerText.text = $"{currentHoldTimer:0.0}s / {reviveDuration:0.0}s";
        }

        if (promptText != null)
        {
            if (currentHoldTimer > 0f)
            {
                promptText.text = $"REVIVING... {Mathf.RoundToInt((currentHoldTimer / reviveDuration) * 100)}%";
                promptText.color = new Color(0f, 1f, 0.7f, 1f);
            }
            else if (inRange)
            {
                string keyName = GetRescuerPromptKey(rescuer);
                promptText.text = $"HOLD {keyName} TO REVIVE";
                promptText.color = new Color(1f, 0.85f, 0.2f, 1f);
            }
            else
            {
                float ping = Mathf.PingPong(Time.time * 2.5f, 1f);
                promptText.text = "[ FALLEN ALLY ]";
                promptText.color = Color.Lerp(new Color(1f, 0.3f, 0.3f, 1f), new Color(1f, 0.8f, 0.2f, 1f), ping);
            }
        }
    }

    private void TriggerGameOverIfAllDead()
    {
        if (GameOverManager.Instance != null && !GameOverManager.Instance.IsGameOver)
        {
            GameOverManager.Instance.ShowGameOverMenu();
        }
        else
        {
            GameOverManager gom = Object.FindAnyObjectByType<GameOverManager>();
            if (gom != null)
            {
                gom.ShowGameOverMenu();
            }
        }
    }

    #region Procedural UI & Audio
    private void CreateReviveUI()
    {
        if (reviveCanvasObj != null) return;

        reviveCanvasObj = new GameObject("Revive_WorldCanvas");
        reviveCanvasObj.transform.SetParent(this.transform, false);
        reviveCanvasObj.transform.localPosition = new Vector3(0f, 1.45f, 0f);

        Canvas canvas = reviveCanvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 350;

        RectTransform canvasRt = reviveCanvasObj.GetComponent<RectTransform>();
        canvasRt.sizeDelta = new Vector2(240f, 75f);
        canvasRt.localScale = new Vector3(0.013f, 0.013f, 0.013f);

        TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts/PixeloidSans SDF");
        if (font == null) font = TMP_Settings.defaultFontAsset;

        // کادر تیره پس‌زمینه نوار
        GameObject bgObj = new GameObject("BarBackground", typeof(RectTransform));
        bgObj.transform.SetParent(reviveCanvasObj.transform, false);
        RectTransform bgRt = bgObj.GetComponent<RectTransform>();
        bgRt.anchoredPosition = new Vector2(0f, -6f);
        bgRt.sizeDelta = new Vector2(210f, 26f);
        bgImage = bgObj.AddComponent<Image>();
        bgImage.color = new Color(0.06f, 0.08f, 0.12f, 0.92f);

        // نوار پرشونده (Fill Bar)
        GameObject fillObj = new GameObject("BarFill", typeof(RectTransform));
        fillObj.transform.SetParent(bgObj.transform, false);
        RectTransform fillRt = fillObj.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.sizeDelta = new Vector2(-4f, -4f);
        fillRt.anchoredPosition = Vector2.zero;

        fillImage = fillObj.AddComponent<Image>();
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImage.fillAmount = 0f;
        fillImage.color = new Color(0.15f, 0.95f, 0.5f, 0.95f);

        // متن راهنما و کلید (HOLD [E] TO REVIVE)
        GameObject promptObj = new GameObject("PromptText", typeof(RectTransform));
        promptObj.transform.SetParent(reviveCanvasObj.transform, false);
        RectTransform pRt = promptObj.GetComponent<RectTransform>();
        pRt.anchoredPosition = new Vector2(0f, 18f);
        pRt.sizeDelta = new Vector2(250f, 26f);

        promptText = promptObj.AddComponent<TextMeshProUGUI>();
        promptText.font = font;
        promptText.fontSize = 17;
        promptText.fontStyle = FontStyles.Bold;
        promptText.alignment = TextAlignmentOptions.Center;
        promptText.color = new Color(1f, 0.85f, 0.2f, 1f);
        promptText.text = "HOLD [E] TO REVIVE";

        // متن تایمر داخل بار (0.0s / 3.0s)
        GameObject timerObj = new GameObject("TimerText", typeof(RectTransform));
        timerObj.transform.SetParent(bgObj.transform, false);
        RectTransform tRt = timerObj.GetComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero;
        tRt.anchorMax = Vector2.one;
        tRt.sizeDelta = Vector2.zero;

        timerText = timerObj.AddComponent<TextMeshProUGUI>();
        timerText.font = font;
        timerText.fontSize = 13;
        timerText.fontStyle = FontStyles.Bold;
        timerText.alignment = TextAlignmentOptions.Center;
        timerText.color = Color.white;
        timerText.text = "0.0s / 3.0s";
    }

    private void CreateProceduralAudioClips()
    {
        int sampleRate = 44100;

        // 1. صدای موفقیت آمیز ریوایو (نت‌های شاد و الهام‌بخش C5 -> E5 -> G5 -> C6)
        float duration = 0.5f;
        int count = (int)(sampleRate * duration);
        float[] successSamples = new float[count];
        float[] notes = new float[] { 523.25f, 659.25f, 783.99f, 1046.50f };
        float noteDur = duration / notes.Length;

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / sampleRate;
            int nIdx = Mathf.Clamp((int)(t / noteDur), 0, notes.Length - 1);
            float freq = notes[nIdx];
            float noteT = t - (nIdx * noteDur);
            float env = Mathf.Clamp01(1f - (noteT / noteDur) * 0.75f);
            successSamples[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * 0.5f * env;
        }

        successClip = AudioClip.Create("ReviveSuccess", count, 1, sampleRate, false);
        successClip.SetData(successSamples, 0);

        // 2. صدای کنسل شدن و رها کردن دکمه (بیس ملایم و محو شونده)
        float cancelDur = 0.12f;
        int cancelCount = (int)(sampleRate * cancelDur);
        float[] cancelSamples = new float[cancelCount];
        for (int i = 0; i < cancelCount; i++)
        {
            float t = (float)i / sampleRate;
            float env = 1f - (t / cancelDur);
            cancelSamples[i] = Mathf.Sin(2 * Mathf.PI * 160f * t) * 0.35f * env;
        }
        cancelClip = AudioClip.Create("ReviveCancel", cancelCount, 1, sampleRate, false);
        cancelClip.SetData(cancelSamples, 0);
    }

    private void PlaySuccessSound()
    {
        if (audioSource != null && successClip != null)
        {
            audioSource.PlayOneShot(successClip, 0.95f);
        }
    }

    private void PlayCancelSound()
    {
        if (audioSource != null && cancelClip != null)
        {
            audioSource.PlayOneShot(cancelClip, 0.45f);
        }
    }
    #endregion
}
