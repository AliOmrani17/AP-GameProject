using System.Collections.Generic;
using UnityEngine;

public class CollectibleManager : MonoBehaviour
{
    public static CollectibleManager Instance;

    public List<ItemData> collectedItems = new();

    public int maxItems = 4;

    private void Awake()
    {
        Instance = this;
    }

    public bool AddItem(ItemData item)
    {
        if (collectedItems.Count >= maxItems)
            return false;

        if (collectedItems.Contains(item))
            return false;

        collectedItems.Add(item);
        CollectibleUI.Instance.Refresh();

        return true;
    }

    public bool HasItem(ItemData item)
    {
        return collectedItems.Contains(item);
    }

    public void RemoveItem(ItemData item)
    {
        collectedItems.Remove(item);
        CollectibleUI.Instance.Refresh();
    }
}
