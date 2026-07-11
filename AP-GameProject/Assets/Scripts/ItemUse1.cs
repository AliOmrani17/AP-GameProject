using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private Interactable currentInteractable;
    public CollectibleManager collectibleManager;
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
                    case ItemType.EnergyPotion:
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
