using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

public class ChestInteract : MonoBehaviour, Interactable
{
    [Header("Chest Settings")]
    public string requiredKeyName = "Key1";

    [Header("Events")]
    public List<CutsceneEvent> eventsToPlay;
    public UnityEvent onChestOpened;

    private bool isOpened = false;

    public bool Interact(ItemData item)
    {
        if (isOpened) return false;

        if (item != null && item.itemName == requiredKeyName)
        {
            isOpened = true;

            if (CutsceneManager.Instance != null && eventsToPlay != null && eventsToPlay.Count > 0)
            {
                CutsceneManager.Instance.StartCutscene(eventsToPlay);
            }

            onChestOpened?.Invoke();

            return true;
        }

        return false;
    }
}