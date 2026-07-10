using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    public CollectibleManager collectibleManager;
    private void OnTriggerEnter2D(Collider2D other)
    {
        Collectible collectible = other.GetComponent<Collectible>();

        if (collectible == null)
            return;

        bool picked = collectibleManager.AddItem(collectible.item);

        if (picked)
        {
            Destroy(other.gameObject);
        }
    }
}
