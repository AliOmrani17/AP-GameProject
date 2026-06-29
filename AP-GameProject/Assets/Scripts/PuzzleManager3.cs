using UnityEngine;

public class PuzzleManager3 : MonoBehaviour
{
    public static PuzzleManager3 instance;

    public PuzzleTarget target1;
    public PuzzleTarget target2;
    public PuzzleTarget target3;

    public GameObject keyPrefab;
    public Transform spawnPoint;

    bool keySpawned = false;

    private void Awake()
    {
        instance = this;
    }

    public void CheckPuzzle()
    {
        if (keySpawned)
            return;

        if (target1.isCorrect && target2.isCorrect && target3.isCorrect)
        {
            keySpawned = true;
            Instantiate(keyPrefab, spawnPoint.position, Quaternion.identity);
        }
    }
}
