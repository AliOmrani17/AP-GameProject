using UnityEngine;

public class TargetPlace : MonoBehaviour
{
    public GameObject keyPrefab;
    public Transform spawnPoint;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Rock"))
        {
            Instantiate(keyPrefab,spawnPoint.position,Quaternion.identity);
        }
    }
}
