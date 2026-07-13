using UnityEngine;

public class Collectible : MonoBehaviour
{
    public ItemData item;

    public string GetItemID()
    {
        return $"{transform.position.x:F2}_{transform.position.y:F2}_{item.itemName}";
    }
}