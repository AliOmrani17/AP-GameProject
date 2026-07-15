using System;
using UnityEngine;

public class TargetPlace : MonoBehaviour
{
    public GameObject keyPrefab;
    public Transform spawnPoint;
    private Boolean isSolved = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isSolved) 
        {
            return;
        }
        if (other.CompareTag("Rock"))
        {
            Instantiate(keyPrefab,spawnPoint.position,Quaternion.identity);
            isSolved = true;
        }
    }
}
