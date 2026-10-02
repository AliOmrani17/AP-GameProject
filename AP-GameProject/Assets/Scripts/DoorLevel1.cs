using UnityEngine;
using System.Collections.Generic;

public class DoorLevel1 : MonoBehaviour, Interactable
{
    [Header("Door Settings")]
    public string requiredKeyName = "Key3";

    public Collider2D doorCollider;

    [Header("Events")]
    public List<CutsceneEvent> openDoorEvents;

    public bool isOpened = false;

    public void SetOpenedDirectly()
    {
        isOpened = true;
        if (doorCollider != null)
        {
            doorCollider.enabled = false;
        }

        Animator anim = GetComponentInParent<Animator>();
        if (anim != null)
        {
            anim.Play("Door");
        }
        else
        {
            anim = GetComponent<Animator>();
            if (anim != null) anim.Play("Door");
        }
    }

    public bool Interact(ItemData item)
    {
        if (isOpened) return false;

        if (item != null && item.itemName == requiredKeyName)
        {
            SetOpenedDirectly();

            if (CutsceneManager.Instance != null && openDoorEvents != null && openDoorEvents.Count > 0)
            {
                CutsceneManager.Instance.StartCutscene(openDoorEvents);
            }

            return true;
        }

        return false;
    }
}