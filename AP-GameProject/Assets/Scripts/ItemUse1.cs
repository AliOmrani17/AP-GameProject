using UnityEngine;

public class ItemUse1: MonoBehaviour
{
    public CollectibleManager collectibleManager;
    public PlayerStateMachine player;
    private Chest currentChest;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            collectibleManager.SelectSlot(0);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            collectibleManager.SelectSlot(1);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            collectibleManager.SelectSlot(2);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            collectibleManager.SelectSlot(3);

        if (Input.GetKeyDown(KeyCode.R))
        {
            ItemData item = collectibleManager.GetSelectedItem();

            if (item == null)
                return;

            switch (item.itemType)
            {
                case ItemType.HealthPotion:
                    player.Heal(item.healAmount);
                    collectibleManager.UseSelectedItem();
                    break;
                case ItemType.EnergyPotion:
                    player.IncreaseDamageTemporarily(15, 20f);
                    collectibleManager.UseSelectedItem();
                    break;
                case ItemType.ChestKey1:
                    if (currentChest != null)
                    {
                        currentChest.Interact(collectibleManager);
                    }
                    break;
                default:
                    Debug.Log("Can't use this item here.");
                    break;
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Chest chest = other.GetComponent<Chest>();

        if (chest != null)
            currentChest = chest;
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        Chest chest = other.GetComponent<Chest>();

        if (chest == currentChest)
            currentChest = null;
    }
}
