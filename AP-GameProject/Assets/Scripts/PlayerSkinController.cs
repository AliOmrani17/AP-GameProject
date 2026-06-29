using UnityEngine;

public class PlayerSkinController : MonoBehaviour
{
    private Animator animator;

    [Header("Default Settings")]
    // نوع متغیر را به RuntimeAnimatorController تغییر دادیم تا هر نوع کنترلری را قبول کند
    public RuntimeAnimatorController startingSkinOverride;

    void Start()
    {
        animator = GetComponent<Animator>();
        ApplyStartingSkin();
    }

    void ApplyStartingSkin()
    {
        if (startingSkinOverride != null)
        {
            animator.runtimeAnimatorController = startingSkinOverride;
        }
    }

    public void ChangeSkin(RuntimeAnimatorController newSkin)
    {
        if (newSkin != null)
        {
            animator.runtimeAnimatorController = newSkin;
        }
    }
}