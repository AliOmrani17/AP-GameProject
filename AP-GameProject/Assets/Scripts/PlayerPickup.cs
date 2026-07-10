using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    public CollectibleManager collectibleManager;
    private Interactable currentInteractable;
    private void OnTriggerEnter2D(Collider2D other)
    {
        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable != null)
        {
            currentInteractable = interactable;
        }
        Collectible collectible = other.GetComponent<Collectible>();

        if (collectible == null)
            return;

        bool picked = collectibleManager.AddItem(collectible.item);

        if (picked)
        {
            Destroy(other.gameObject);
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        Interactable interactable = other.GetComponent<Interactable>();

        if (interactable == currentInteractable)
        {
            currentInteractable = null;
        }
    }
}
