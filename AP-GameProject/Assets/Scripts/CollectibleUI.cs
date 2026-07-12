using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectibleUI : MonoBehaviour
{
    public Image[] slotBackgrounds;

    public Image[] icons;

    public CollectibleManager manager;

    public TMP_Text[] amountTexts;

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        for (int i = 0; i < icons.Length; i++)
        {
            if (i < manager.collectedItems.Count)
            {
                InventorySlot slot = manager.collectedItems[i];

                icons[i].enabled = true;
                icons[i].sprite = slot.item.icon;

                if (slot.item.stackable && slot.amount > 1)
                    amountTexts[i].text = slot.amount.ToString();
                else
                    amountTexts[i].text = "";
            }
            else
            {
                icons[i].enabled = false;
                amountTexts[i].text = "";
            }
        }

        UpdateSelection(manager.selectedSlot);
    }
    public void UpdateSelection(int selected)
    {
        for (int i = 0; i < icons.Length; i++)
        {
            Color c = icons[i].color;

            if (i == selected)
                c.a = 1f;
            else
                c.a = 0.25f;

            icons[i].color = c;
        }
    }
}
