using UnityEngine;

public class Scythe : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float lifeTime = 3f;

    private void Awake()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.useFullKinematicContacts = true;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerStateMachine player = other.GetComponent<PlayerStateMachine>();

        if (player != null && !player.isDead)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (Arrow.IsWallOrObstacle(other))
        {
            Destroy(gameObject);
        }
    }
}
