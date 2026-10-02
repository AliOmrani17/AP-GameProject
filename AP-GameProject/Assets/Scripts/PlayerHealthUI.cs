using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Player Reference")]
    [SerializeField] private PlayerStateMachine player;

    [Header("UI Elements")]
    [SerializeField] private Image healthFillImage;
    [SerializeField] private Image staminaFillImage;

    void Start()
    {
        FindPlayerIfNeeded();
        SetupStaminaBarIfNeeded();
        UpdateBars();
    }

    void LateUpdate()
    {
        if (player == null)
        {
            FindPlayerIfNeeded();
        }
        UpdateBars();
    }

    private void FindPlayerIfNeeded()
    {
        if (player != null) return;

        bool isPlayer1 = gameObject.name.Contains("Player1") || transform.parent != null && transform.parent.name.Contains("Player1");
        PlayerStateMachine.PlayerType targetType = isPlayer1 ? PlayerStateMachine.PlayerType.Knight : PlayerStateMachine.PlayerType.Archer;

        foreach (var p in PlayerStateMachine.ActivePlayers)
        {
            if (p != null && (p.playerType == targetType || (isPlayer1 && p.playerID == 1) || (!isPlayer1 && p.playerID == 2)))
            {
                player = p;
                break;
            }
        }

        if (player == null)
        {
            PlayerStateMachine[] allPlayers = Object.FindObjectsByType<PlayerStateMachine>(FindObjectsInactive.Exclude);
            foreach (var p in allPlayers)
            {
                if (p != null && (p.playerType == targetType || (isPlayer1 && p.playerID == 1) || (!isPlayer1 && p.playerID == 2)))
                {
                    player = p;
                    break;
                }
            }
        }
    }

    private void SetupStaminaBarIfNeeded()
    {
        if (staminaFillImage != null || healthFillImage == null) return;

        Transform barParent = healthFillImage.transform.parent;
        if (barParent == null) return;

        // شبیه‌سازی و ایجاد نوار استامینا هماهنگ با تم گرافیکی نوار سلامت موجود
        GameObject staminaBarObj = new GameObject("StaminaBar", typeof(RectTransform));
        staminaBarObj.transform.SetParent(barParent, false);

        RectTransform parentRt = barParent.GetComponent<RectTransform>();
        RectTransform staminaRt = staminaBarObj.GetComponent<RectTransform>();

        staminaRt.anchorMin = new Vector2(0f, 0f);
        staminaRt.anchorMax = new Vector2(1f, 0f);
        staminaRt.pivot = new Vector2(0.5f, 1f);
        staminaRt.anchoredPosition = new Vector2(0f, -6f);
        staminaRt.sizeDelta = new Vector2(0f, 9f);

        // پس‌زمینه تیره استامینا
        GameObject bgObj = new GameObject("Stamina_BG", typeof(RectTransform), typeof(Image));
        bgObj.transform.SetParent(staminaBarObj.transform, false);
        RectTransform bgRt = bgObj.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.sizeDelta = Vector2.zero;
        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.color = new Color(0.12f, 0.12f, 0.14f, 0.85f);

        // نوار پر شونده استامینا
        GameObject fillObj = new GameObject("Stamina_Fill", typeof(RectTransform), typeof(Image));
        fillObj.transform.SetParent(staminaBarObj.transform, false);
        RectTransform fillRt = fillObj.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.sizeDelta = Vector2.zero;

        staminaFillImage = fillObj.GetComponent<Image>();
        staminaFillImage.type = Image.Type.Filled;
        staminaFillImage.fillMethod = Image.FillMethod.Horizontal;
        staminaFillImage.fillOrigin = 0;
        staminaFillImage.fillAmount = 1f;

        // اگر اسپرایت نوار سلامت موجود بود، همان را کپی کن
        if (healthFillImage.sprite != null)
        {
            staminaFillImage.sprite = healthFillImage.sprite;
        }

        // رنگ تم طلایی/کهربایی مناسب انرژی و استامینا
        staminaFillImage.color = new Color(1f, 0.78f, 0.15f, 1f);
    }

    private void UpdateBars()
    {
        if (player == null) return;

        if (healthFillImage != null)
        {
            float healthRatio = (float)player.currentHealth / player.maxHealth;
            healthFillImage.fillAmount = Mathf.Clamp01(healthRatio);
        }

        if (staminaFillImage != null)
        {
            float staminaRatio = player.currentStamina / player.maxStamina;
            staminaFillImage.fillAmount = Mathf.Clamp01(staminaRatio);
        }
    }
}