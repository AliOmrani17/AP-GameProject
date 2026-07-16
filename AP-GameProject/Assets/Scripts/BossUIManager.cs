using UnityEngine;
using UnityEngine.UI;

public class BossUIManager : MonoBehaviour
{
    public BossStateMachine boss;
    public Image leftFill;
    public Image rightFill;
    public GameObject uiPanel;
    public float shrinkSpeed = 5f;

    private float targetFill = 1f;

    private void Start()
    {
        if (uiPanel != null)
        {
            uiPanel.SetActive(false);
        }
    }
    private void Update()
    {
        if (boss != null && uiPanel.activeSelf)
        {
            targetFill = (float)boss.currentHealth / boss.maxHealth;

            if (leftFill != null)
            {
                leftFill.fillAmount = Mathf.Lerp(leftFill.fillAmount, targetFill, Time.deltaTime * shrinkSpeed);
            }

            if (rightFill != null)
            {
                rightFill.fillAmount = Mathf.Lerp(rightFill.fillAmount, targetFill, Time.deltaTime * shrinkSpeed);
            }

            if (boss.currentHealth <= 0)
            {
                uiPanel.SetActive(false);
            }
        }
    }
}