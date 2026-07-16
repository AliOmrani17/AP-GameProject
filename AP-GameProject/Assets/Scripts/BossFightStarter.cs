using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossFightStarter : MonoBehaviour
{
    [Header("Boss Fight Setup")]
    public BossStateMachine boss;
    public GameObject bossHealthUI;
    public Collider2D doorBlocker;

    [Header("Cutscene Settings")]
    public bool playOnlyOnce = true;
    private bool hasPlayed = false;

    public List<CutsceneEvent> cutsceneEvents = new List<CutsceneEvent>();

    private void Start()
    {
        if (boss != null) boss.gameObject.SetActive(false);
        if (bossHealthUI != null) bossHealthUI.SetActive(false);
        if (doorBlocker != null) doorBlocker.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (playOnlyOnce && hasPlayed) return;
            StartCoroutine(StartBossSequence());
        }
    }

    private IEnumerator StartBossSequence()
    {
        hasPlayed = true;

        if (doorBlocker != null) doorBlocker.isTrigger = false;

        if (bossHealthUI != null) bossHealthUI.SetActive(true);

        if (boss != null)
        {
            boss.gameObject.SetActive(true);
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
}