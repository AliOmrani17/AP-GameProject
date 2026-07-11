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
            return;
        }
        UpdateHealthBar();
    }

    void LateUpdate()
    {
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (player != null && healthFillImage != null)
        {
            float healthRatio = (float)player.currentHealth / player.maxHealth;

            healthFillImage.fillAmount = Mathf.Clamp01(healthRatio);
        }
    }
}