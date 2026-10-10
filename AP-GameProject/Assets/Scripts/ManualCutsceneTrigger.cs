using UnityEngine;
using System.Collections.Generic;

public class ManualCutsceneTrigger : MonoBehaviour
{
    [Header("Cutscene Sequence")]
    public List<CutsceneEvent> cutsceneEvents;

    public void PlayCutscene()
    {
        if (CutsceneManager.cutscenesDisabled) return;
        if (CutsceneManager.Instance != null && cutsceneEvents != null && cutsceneEvents.Count > 0)
        {
            CutsceneManager.Instance.StartCutscene(cutsceneEvents);
        }
    }
}