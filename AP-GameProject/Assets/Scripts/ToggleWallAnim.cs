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
        animator.SetBool("IsOpen", open);
        audioSource.PlayOneShot(openSound);
    }
}
