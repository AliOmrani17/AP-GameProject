using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    [Header("Drop Settings")]
    [Range(0f, 100f)]
    public float dropChance = 10f;
    public float yOffset = 2.5f;

    [Header("Coin Drop Settings")]
    public bool dropCoins = true;
    public int minCoins = 2;
    public int maxCoins = 5;
    [Range(0f, 100f)]
    public float coinDropChance = 100f;

    [Header("Items to Drop")]
    public GameObject[] potionPrefabs;

    public void TryDropItem()
    {
        TryDropCoins();

        if (potionPrefabs == null || potionPrefabs.Length == 0) return;

        float randomValue = Random.Range(0f, 100f);

        if (randomValue <= dropChance)
        {
            int randomIndex = Random.Range(0, potionPrefabs.Length);
            GameObject selectedPotion = potionPrefabs[randomIndex];

            if (selectedPotion != null)
            {
                Vector3 spawnPosition = transform.position + new Vector3(0f, yOffset, 0f);
                Instantiate(selectedPotion, spawnPosition, Quaternion.identity);
            }
        }
    }

    public void TryDropCoins()
    {
        if (!dropCoins) return;

        float rnd = Random.Range(0f, 100f);
        if (rnd <= coinDropChance)
        {
            int count = Random.Range(minCoins, maxCoins + 1);
            Vector3 spawnPosition = transform.position + new Vector3(0f, yOffset * 0.4f, 0f);

            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.SpawnCoins(spawnPosition, count);
            }
        }
    }
}