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
        FindPlayerIfNeeded();
        UpdateHealthBar();
    }

    void LateUpdate()
    {
        if (player == null)
        {
            FindPlayerIfNeeded();
        }
        UpdateHealthBar();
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

    private void UpdateHealthBar()
    {
        if (player != null && healthFillImage != null)
        {
            float healthRatio = (float)player.currentHealth / player.maxHealth;
            healthFillImage.fillAmount = Mathf.Clamp01(healthRatio);
        }
    }
}