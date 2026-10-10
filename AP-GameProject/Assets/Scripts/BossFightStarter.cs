using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossFightStarter : MonoBehaviour
{
    public enum AllowedPlayer { AnyPlayer, OnlyKnight, OnlyArcher }

    [Header("Trigger Settings")]
    public AllowedPlayer allowedPlayer = AllowedPlayer.AnyPlayer;
    public bool playOnlyOnce = true;
    private bool hasPlayed = false;

    [Header("Boss Fight Setup")]
    public GameObject bossParent;
    public BossStateMachine boss;
    public GameObject bossHealthUI;
    public Collider2D doorBlocker;

    [Header("Cutscene Settings")]
    public List<CutsceneEvent> cutsceneEvents = new List<CutsceneEvent>();

    private void Start()
    {
        if (boss != null && (boss.currentHealth <= 0 || !boss.gameObject.activeSelf))
        {
            if (SaveManager.Instance != null && boss.currentHealth <= 0)
            {
                hasPlayed = true;
                gameObject.SetActive(false);
                return;
            }
        }

        if (bossParent != null)
        {
            bossParent.SetActive(false);
        }
        else if (boss != null)
        {
            boss.gameObject.SetActive(false);
        }

        if (bossHealthUI != null) bossHealthUI.SetActive(false);
        if (doorBlocker != null) doorBlocker.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (playOnlyOnce && hasPlayed) return;

            PlayerStateMachine player = other.GetComponent<PlayerStateMachine>();
            if (player != null)
            {
                if (allowedPlayer == AllowedPlayer.OnlyKnight && player.playerType != PlayerStateMachine.PlayerType.Knight)
                {
                    return;
                }

                if (allowedPlayer == AllowedPlayer.OnlyArcher && player.playerType != PlayerStateMachine.PlayerType.Archer)
                {
                    return;
                }
            }

            StartCoroutine(StartBossSequence());
        }
    }

    private IEnumerator StartBossSequence()
    {
        hasPlayed = true;

        if (doorBlocker != null) doorBlocker.isTrigger = false;

        if (bossParent != null)
        {
            bossParent.SetActive(true);
        }
        else if (boss != null)
        {
            boss.gameObject.SetActive(true);
        }

        if (!CutsceneManager.cutscenesDisabled)
        {
            if (boss != null)
            {
                yield return null;
                boss.SetCutsceneMode(true);
            }

            if (CutsceneManager.Instance != null && cutsceneEvents.Count > 0)
            {
                CutsceneManager.Instance.StartCutscene(cutsceneEvents);
            }

            yield return new WaitForSeconds(0.5f);

            if (CutsceneManager.Instance != null)
            {
                while (CutsceneManager.Instance.isPlaying)
                {
                    yield return null;
                }
            }

            if (boss != null)
            {
                boss.SetCutsceneMode(false);
            }
        }
        else
        {
            if (boss != null)
            {
                boss.SetCutsceneMode(false);
            }
        }

        if (bossHealthUI != null) bossHealthUI.SetActive(true);
    }
}