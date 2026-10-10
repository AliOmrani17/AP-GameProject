using UnityEngine;
using System.Collections.Generic;

public class CutsceneActivator : MonoBehaviour
{
    public enum AllowedPlayer { AnyPlayer, OnlyKnight, OnlyArcher }

    [Header("Trigger Settings")]
    public AllowedPlayer allowedPlayer = AllowedPlayer.AnyPlayer;
    public bool playOnlyOnce = true;
    private bool hasPlayed = false;

    public List<CutsceneEvent> cutsceneEvents = new List<CutsceneEvent>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (CutsceneManager.cutscenesDisabled) return;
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

            StartCutscene();
        }
    }

    public void StartCutscene()
    {
        if (CutsceneManager.cutscenesDisabled) return;
        if (playOnlyOnce && hasPlayed) return;
        hasPlayed = true;

        if (CutsceneManager.Instance != null)
        {
            CutsceneManager.Instance.StartCutscene(cutsceneEvents);
        }
    }
}