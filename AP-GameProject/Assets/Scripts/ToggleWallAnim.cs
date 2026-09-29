using UnityEngine;

public class ToggleWallAnim : MonoBehaviour
{
    private Animator animator;
    private AudioSource audioSource;
    [SerializeField] private AudioClip openSound;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    public void SetOpen(bool open)
    {
        if (animator != null) animator.SetBool("IsOpen", open);
        if (audioSource != null && openSound != null) audioSource.PlayOneShot(openSound);
    }
}
