using UnityEngine;

public class Door : MonoBehaviour
{
    public ItemType requiredKey;

    public void TryOpen(CollectibleManager manager)
    {
        ItemData item = manager.GetSelectedItem();

        if (item == null)
            return;

        if (item.itemType == requiredKey)
        {
            Debug.Log("Door Opened");

            manager.RemoveItem(item);

            // باز شدن در
        }
    }
}
