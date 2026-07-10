using UnityEngine;

public class Chest : MonoBehaviour, Interactable
{
    public ItemType requiredKey;

    public void Interact(CollectibleManager manager)
    {
        ItemData item = manager.GetSelectedItem();

        if (item == null)
            return;
        Debug.Log("Selected Item: " + item.itemType);
        Debug.Log("Required Key: " + requiredKey);
        if (item.itemType == requiredKey)
        {
            Debug.Log("Chest Open");

            manager.RemoveItem(item);

            // انیمیشن باز شدن
        }
    }
}
