using UnityEngine;

public class ItemUse2 : MonoBehaviour
{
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
            collectibleManager.UseSelectedItem();
    }
}
