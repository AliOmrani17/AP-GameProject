using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    public string startLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveInput;
    private Vector2 lastMovedDirection; 
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.sortingLayerName = startLayer;

        lastMovedDirection = new Vector2(0, -1);
    }

    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        if (moveInput != Vector2.zero)
        {
            moveInput = moveInput.normalized;
            lastMovedDirection = moveInput;
        }

        animator.SetFloat("MoveX", lastMovedDirection.x);
        animator.SetFloat("MoveY", lastMovedDirection.y);
        animator.SetFloat("Speed", moveInput.sqrMagnitude);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }
}