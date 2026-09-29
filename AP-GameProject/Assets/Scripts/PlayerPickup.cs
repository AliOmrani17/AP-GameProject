using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    public CollectibleManager collectibleManager;
    public ItemUseController itemUseController;
    public PlayerStateMachine player;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable != null && itemUseController != null)
        {
            itemUseController.currentInteractable = interactable;
        }

        Collectible collectible = other.GetComponent<Collectible>();
        if (collectible == null || collectible.item == null) return;
        if (player == null || collectibleManager == null) return;

        string itemName = collectible.item.itemName;

        if (itemName == "Key1" && player.playerType != PlayerStateMachine.PlayerType.Knight)
            return;

        if (itemName == "Key2" && player.playerType != PlayerStateMachine.PlayerType.Archer)
            return;

        bool picked = collectibleManager.AddItem(collectible.item);
        if (picked)
        {
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.runtimeDestroyedItems.Add(collectible.GetItemID());
            }
            Destroy(other.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable != null && itemUseController != null)
        {
            if (itemUseController.currentInteractable == interactable)
            {
                itemUseController.currentInteractable = null;
            }
        }
    }
}