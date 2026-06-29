using UnityEngine;

public class PuzzleTile : MonoBehaviour
{
    public bool isActiveTile;
    public bool playerOnTile;

    Animator animator;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    public void SetActive(bool active)
    {
        isActiveTile = active;
        if (active) 
        {
            animator.SetTrigger("Activate");
        }    
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveTile) return;

        if (other.CompareTag("Player"))
        {
            playerOnTile = true;
        }   
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!isActiveTile) return;

        if (other.CompareTag("Player")) 
        {
            playerOnTile = false;
        }     
    }
}
