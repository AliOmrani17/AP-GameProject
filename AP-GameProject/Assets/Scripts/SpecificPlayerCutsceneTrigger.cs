using UnityEngine;
using System.Collections.Generic;

public class DistanceCutsceneTrigger : MonoBehaviour
{
    [Header("Distance Settings")]
    public float triggerRadius = 3f;

    [Header("Player Settings")]
    public bool triggerForAnyPlayer = true;
    public PlayerStateMachine.PlayerType requiredPlayer = PlayerStateMachine.PlayerType.Archer;

    [Header("Trigger Settings")]
    public bool playOnlyOnce = true;
    private bool hasPlayed = false;

    [Header("Cutscene Sequence")]
    public List<CutsceneEvent> cutsceneEvents;

    private void Update()
    {
        if (CutsceneManager.cutscenesDisabled) return;
        if (playOnlyOnce && hasPlayed) return;

        if (PlayerStateMachine.ActivePlayers == null) return;

        foreach (var player in PlayerStateMachine.ActivePlayers)
        {
            float distance = Vector2.Distance(transform.position, player.transform.position);
            if (distance <= triggerRadius)
            {
                if (triggerForAnyPlayer || player.playerType == requiredPlayer)
                {
                    hasPlayed = true;
                    PlayCutscene();
                    break;
                }
            }
        }
    }

    private void PlayCutscene()
    {
        if (CutsceneManager.Instance != null && cutsceneEvents != null && cutsceneEvents.Count > 0)
        {
            CutsceneManager.Instance.StartCutscene(cutsceneEvents);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerRadius);
    }
}