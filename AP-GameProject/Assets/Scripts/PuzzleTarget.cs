using UnityEngine;

public class PuzzleTarget : MonoBehaviour
{
    public string requiredTag;
    public bool isCorrect;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(requiredTag))
        {
            isCorrect = true;
            PuzzleManager3.instance.CheckPuzzle();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(requiredTag))
        {
            isCorrect = false;
        }
    }
}
