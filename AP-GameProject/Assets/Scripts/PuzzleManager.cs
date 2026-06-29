using UnityEngine;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    public PuzzleTile[] tiles;
    public GameObject keyPrefab;
    public Transform spawnPoint;

    PuzzleTile firstTile;
    PuzzleTile secondTile;

    bool puzzleStarted;
    bool keySpawned;

    void Update()
    {
        if (!puzzleStarted) return;

        if (firstTile.playerOnTile && secondTile.playerOnTile)
        {
            if (!keySpawned)
            {
                Instantiate(keyPrefab, spawnPoint.position, Quaternion.identity);
                keySpawned = true;
            }
        }
    }

    public void StartPuzzle()
    {
        if (puzzleStarted) return;

        puzzleStarted = true;

        List<PuzzleTile> list = new List<PuzzleTile>(tiles);

        firstTile = list[Random.Range(0, list.Count)];
        list.Remove(firstTile);

        secondTile = list[Random.Range(0, list.Count)];

        firstTile.SetActive(true);
        secondTile.SetActive(true);
    }
}
