using UnityEngine;

public class Chest : MonoBehaviour
{
    public ItemType requiredKey;
    public GameObject objectToSpawn;
    public float interactDistance = 2f;

    public void Interact(CollectibleManager manager)
    {
        if (Vector2.Distance(manager.transform.position, transform.position) > interactDistance)
            return;

        ItemData item = manager.GetSelectedItem();

        if (item == null)
            return;

        if (item.itemType == requiredKey)
        {
            manager.RemoveItem(item);

            Instantiate(objectToSpawn, transform.position, transform.rotation);

            Destroy(gameObject);
        }
    }
}
