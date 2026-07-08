using UnityEngine;
using System.Collections.Generic;

public class CutsceneActivator : MonoBehaviour
{
    public bool playOnlyOnce = true;
    private bool hasPlayed = false;

    public List<CutsceneEvent> cutsceneEvents = new List<CutsceneEvent>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (playOnlyOnce && hasPlayed) return;
            StartCutscene();
        }
    }

    public void StartCutscene()
    {
        if (playOnlyOnce && hasPlayed) return;
        hasPlayed = true;

        if (CutsceneManager.Instance != null)
        {
            CutsceneManager.Instance.StartCutscene(cutsceneEvents);
        }
    }
}