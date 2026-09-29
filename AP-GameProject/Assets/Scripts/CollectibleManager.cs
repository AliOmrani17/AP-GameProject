using System.Collections.Generic;
using UnityEngine;

public class CollectibleManager : MonoBehaviour
{
    public int selectedSlot = 0;

    public CollectibleUI ui;

    public List<InventorySlot> collectedItems = new();

    public int maxItems = 4;

    public bool AddItem(ItemData item)
    {
        if (item == null) return false;

        if (item.stackable)
        {
            foreach (var slot in collectedItems)
            {
                if (slot.item == item)
                {
                    if (slot.amount < item.maxStack)
                    {
                        slot.amount++;
                        if (ui != null) ui.Refresh();
                        return true;
                    }
                }
            }
        }
        if (collectedItems.Count >= maxItems)
            return false;

        collectedItems.Add(new InventorySlot(item));

        if (ui != null) ui.Refresh();

        return true;
    }

    public bool HasItem(ItemData item)
    {
        foreach (var slot in collectedItems)
        {
            if (slot.item == item)
                return true;
        }

        return false;
    }

    public void RemoveItem(ItemData item)
    {
        foreach (var slot in collectedItems)
        {
            if (slot.item == item)
            {
                slot.amount--;

                if (slot.amount <= 0)
                {
                    collectedItems.Remove(slot);
                }

                if (ui != null) ui.Refresh();
                return;
            }
        }
    }
    public void SelectSlot(int index)
    {
        if (index >= 0 && index < collectedItems.Count)
        {
            selectedSlot = index;
            if (ui != null) ui.UpdateSelection(selectedSlot);
        }
    }

    public void UseSelectedItem()
    {
        if (selectedSlot < 0 || selectedSlot >= collectedItems.Count)
            return;

        InventorySlot slot = collectedItems[selectedSlot];

        ItemData item = slot.item;

        Debug.Log("Use : " + item.itemName);
        RemoveItem(item);
        if (selectedSlot >= collectedItems.Count)
            selectedSlot = collectedItems.Count - 1;

        if (ui != null)
        {
            ui.Refresh();
            ui.UpdateSelection(selectedSlot);
        }
    }
    public ItemData GetSelectedItem()
    {
        if (selectedSlot < 0 || selectedSlot >= collectedItems.Count)
            return null;

        return collectedItems[selectedSlot].item;
    }
}
