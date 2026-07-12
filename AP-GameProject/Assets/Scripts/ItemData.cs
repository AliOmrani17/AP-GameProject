using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Items/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;

    public Sprite icon;
    
    public ItemType itemType;

    public bool stackable;

    public int maxStack = 99;

    public int healAmount;
}
public enum ItemType
{
    ChestKey1,
    ChestKey2,
    DoorKey,
    HealthPotion,
    EnergyPotion
}

