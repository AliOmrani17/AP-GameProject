using System;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemData item;
    public int amount;

    public InventorySlot(ItemData item)
    {
        this.item = item;
        amount = 1;
    }
}
