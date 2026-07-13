using UnityEngine;
using System.Collections.Generic;

public class DoorLevel1 : MonoBehaviour, Interactable
{
    [Header("Door Settings")]
    public string requiredKeyName = "Key3";

    public Collider2D doorCollider;

    [Header("Events")]
    public List<CutsceneEvent> openDoorEvents;

    private bool isOpened = false;

    public bool Interact(ItemData item)
    {
        if (isOpened) return false;

        if (item != null && item.itemName == requiredKeyName)
        {
            isOpened = true;

            if (doorCollider != null)
            {
                doorCollider.enabled = false;
            }

            if (CutsceneManager.Instance != null && openDoorEvents != null && openDoorEvents.Count > 0)
            {
                CutsceneManager.Instance.StartCutscene(openDoorEvents);
            }

            return true;
        }

        return false;
    }
}