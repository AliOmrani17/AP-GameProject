using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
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
            collectibleManager.UseSelectedItem();
    }
}
