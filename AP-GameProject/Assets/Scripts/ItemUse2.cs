using UnityEngine;

public class ItemUse2 : MonoBehaviour
{
    public PlayerStateMachine player;
    private Interactable currentInteractable;
    public CollectibleManager collectibleManager;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha7))
            collectibleManager.SelectSlot(0);

        if (Input.GetKeyDown(KeyCode.Alpha8))
            collectibleManager.SelectSlot(1);

        if (Input.GetKeyDown(KeyCode.Alpha9))
            collectibleManager.SelectSlot(2);

        if (Input.GetKeyDown(KeyCode.Alpha0))
            collectibleManager.SelectSlot(3);

        if (Input.GetKeyDown(KeyCode.K))
        {
            if (currentInteractable != null)
            {
                currentInteractable.Interact(collectibleManager);
            }
            else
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

                    default:
                        Debug.Log("Can't use this item here.");
                        break;
                }
            }
        }

    }
}
