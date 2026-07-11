using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Player Reference")]
    [SerializeField] private PlayerStateMachine player;

    [Header("UI Elements")]
    [SerializeField] private Image healthFillImage;

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("لطفاً اسکریپت بازیکن را در این بخش قرار دهید!");
            return;
        }
        UpdateHealthBar();
    }

    // استفاده از LateUpdate برای همگام‌سازی دقیق‌تر UI بعد از ضربه خوردن
    void LateUpdate()
    {
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (player != null && healthFillImage != null)
        {
            // محاسبه درصد خون بین 0 و 1
            float healthRatio = (float)player.currentHealth / player.maxHealth;

            // کلمپ کردن مقدار بین 0 و 1 برای جلوگیری از باگ‌های بصری
            healthFillImage.fillAmount = Mathf.Clamp01(healthRatio);
        }
    }
}