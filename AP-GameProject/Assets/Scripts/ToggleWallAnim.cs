using UnityEngine;

public class ToggleWallAnim : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void SetOpen(bool open)
    {
        animator.SetBool("IsOpen", open);
    }
}
