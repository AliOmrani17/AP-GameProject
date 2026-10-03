using UnityEngine;

public class ItemUseController : MonoBehaviour
{
    public CollectibleManager collectibleManager;
    public PlayerStateMachine player;

    [HideInInspector]
    public Interactable currentInteractable;

    [Header("Input Settings")]
    public KeyCode slot1Key = KeyCode.Alpha1;
    public KeyCode slot2Key = KeyCode.Alpha2;
    public KeyCode slot3Key = KeyCode.Alpha3;
    public KeyCode slot4Key = KeyCode.Alpha4;
    public KeyCode useKey = KeyCode.T;

    void Update()
    {
        if (Input.GetKeyDown(slot1Key)) collectibleManager.SelectSlot(0);
        if (Input.GetKeyDown(slot2Key)) collectibleManager.SelectSlot(1);
        if (Input.GetKeyDown(slot3Key)) collectibleManager.SelectSlot(2);
        if (Input.GetKeyDown(slot4Key)) collectibleManager.SelectSlot(3);

        if (Input.GetKeyDown(useKey))
        {
            ItemData selectedItem = collectibleManager.GetSelectedItem();

            if (currentInteractable != null)
            {
                bool success = currentInteractable.Interact(selectedItem);

                if (success && selectedItem != null)
                {
                    collectibleManager.UseSelectedItem();
                }
            }
            else
            {
                if (selectedItem == null) return;

                if (selectedItem.itemType.ToString().Contains("HealthPotion"))
                {
                    if (player.currentHealth < player.maxHealth)
                    {
                        player.Heal(selectedItem.healAmount);
                        collectibleManager.UseSelectedItem();
                    }
                }
                else if (selectedItem.itemType.ToString().Contains("EnergyPotion"))
                {
                    player.IncreaseDamageTemporarily(15, 20f);
                    collectibleManager.UseSelectedItem();
                }
            }
        }
    }
}