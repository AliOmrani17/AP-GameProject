using UnityEngine;

public class PuzzleTrigger : MonoBehaviour
{
    public PuzzleManager manager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            manager.StartPuzzle();
            gameObject.SetActive(false);
        }
    }
}