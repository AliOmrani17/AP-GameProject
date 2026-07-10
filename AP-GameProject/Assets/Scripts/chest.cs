using UnityEngine;

public class chest : MonoBehaviour
{
    public ItemType requiredKey;

    public void TryOpen(CollectibleManager manager)
    {
        ItemData item = manager.GetSelectedItem();

        if (item == null)
            return;

        if (item.itemType == requiredKey)
        {
            Debug.Log("Chest Opened");

            manager.RemoveItem(item);

            // انیمیشن باز شدن چست
        }
        else
        {
            Debug.Log("Wrong Key");
        }
    }
}
