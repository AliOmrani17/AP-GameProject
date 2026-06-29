using UnityEngine;

public class SkinChangerTrigger : MonoBehaviour
{
    [Header("Target Skin Settings")]
    // اینجا هم نوع متغیر تغییر کرد
    public RuntimeAnimatorController targetSkinOverride;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerSkinController skinController = collision.GetComponent<PlayerSkinController>();

            if (skinController != null)
            {
                skinController.ChangeSkin(targetSkinOverride);
            }
        }
    }
}