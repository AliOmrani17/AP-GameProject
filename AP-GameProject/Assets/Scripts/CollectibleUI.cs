using UnityEngine;
using UnityEngine.UI;

public class CollectibleUI : MonoBehaviour
{
    public static CollectibleUI Instance;

    public Image[] icons;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        for (int i = 0; i < icons.Length; i++)
        {
            if (i < CollectibleManager.Instance.collectedItems.Count)
            {
                icons[i].enabled = true;
                icons[i].sprite = CollectibleManager.Instance.collectedItems[i].icon;
            }
            else
            {
                icons[i].enabled = false;
            }
        }
    }
}
