using UnityEngine;

public class PlayerSkinController : MonoBehaviour
{
    private Animator animator;

    [Header("Default Settings")]
    public AnimatorOverrideController startingSkinOverride;

    void Start()
    {
        animator = GetComponent<Animator>();
        //Invoke("ApplyStartingSkin", 0.05f);
    }

    void ApplyStartingSkin()
    {
        if (startingSkinOverride != null)
        {
            animator.runtimeAnimatorController = startingSkinOverride;
        }
    }

    public void ChangeSkin(AnimatorOverrideController newSkin)
    {
        if (newSkin != null)
        {
            animator.runtimeAnimatorController = newSkin;
        }
    }
}