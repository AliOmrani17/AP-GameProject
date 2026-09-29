using UnityEngine;
using System.Collections;

public class MapChanger : MonoBehaviour
{
    public Animator fadeAnimator;
    public string fadeAnimationName;

    public Transform knightSpawnPoint;
    public Transform archerSpawnPoint;

    public GameObject[] objectsToDeactivate;
    public GameObject[] objectsToActivate;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;
            StartCoroutine(TransitionRoutine());
        }
    }

    private IEnumerator TransitionRoutine()
    {
        if (fadeAnimator != null)
        {
            fadeAnimator.Play(fadeAnimationName);
        }

        yield return new WaitForSeconds(0.2f);

        foreach (var player in PlayerStateMachine.ActivePlayers)
        {
            if (player.playerType == PlayerStateMachine.PlayerType.Knight)
            {
                if (knightSpawnPoint != null)
                {
                    player.transform.position = knightSpawnPoint.position;
                }
            }
            else if (player.playerType == PlayerStateMachine.PlayerType.Archer)
            {
                if (archerSpawnPoint != null)
                {
                    player.transform.position = archerSpawnPoint.position;
                }
            }

            SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sortingLayerName = "Layer 2";
            }

            player.gameObject.layer = LayerMask.NameToLayer("Player");
        }

        if (objectsToDeactivate != null)
        {
            for (int i = 0; i < objectsToDeactivate.Length; i++)
            {
                if (objectsToDeactivate[i] != null)
                {
                    objectsToDeactivate[i].SetActive(false);
                }
            }
        }

        if (objectsToActivate != null)
        {
            for (int i = 0; i < objectsToActivate.Length; i++)
            {
                if (objectsToActivate[i] != null)
                {
                    objectsToActivate[i].SetActive(true);
                }
            }
        }

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.isMap2Active = true;
        }
    }
}