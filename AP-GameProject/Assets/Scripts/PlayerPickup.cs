using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Collectible collectible = other.GetComponent<Collectible>();

        if (collectible == null)
            return;

        bool picked = CollectibleManager.Instance.AddItem(collectible.item);

        if (picked)
        {
            Destroy(other.gameObject);
        }
    }
}
