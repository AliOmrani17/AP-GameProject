using UnityEngine;

public class Door : MonoBehaviour, Interactable
{
    public ItemType requiredKey;

    public void Interact(CollectibleManager manager)
    {
        ItemData item = manager.GetSelectedItem();

        if (item == null)
            return;

        if (item.itemType == requiredKey)
        {
            Debug.Log("Door Open");

            manager.RemoveItem(item);
        }
    }
}
