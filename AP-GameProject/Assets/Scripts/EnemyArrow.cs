using UnityEngine;

public class EnemyArrow : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 5f;

    private int damage;
    private int arrowFloor;
    private float timer;

    private void Awake()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.useFullKinematicContacts = true;
        }
    }

    public void Setup(int dmg, int floor)
    {
        this.damage = dmg;
        this.arrowFloor = floor;
        this.timer = lifeTime;
    }

    void Update()
    {
        float moveDist = speed * Time.deltaTime;
        Vector2 dir = transform.right;

        // بررسی برخورد با دیوارها در طول مسیر حرکت برای جلوگیری از عبور تیر از دیوارها
        RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, dir, moveDist);
        foreach (var hit in hits)
        {
            if (hit.collider == null || hit.collider.gameObject == gameObject) continue;
            if (hit.collider.GetComponent<EnemyBase>() != null) continue;
            if (hit.collider.GetComponent<EnemyArrow>() != null) continue;

            if (Arrow.IsWallOrObstacle(hit.collider))
            {
                transform.position = hit.point;
                Destroy(gameObject);
                return;
            }
        }

        transform.Translate(Vector2.right * moveDist);

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // نادیده گرفتن برخورد تیر با سایر دشمنان یا سایر تیرها
        if (collision.GetComponent<EnemyBase>() != null || 
            collision.GetComponent<EnemyArrow>() != null || 
            collision.GetComponent<Arrow>() != null)
        {
            return;
        }

        if (SafeCompareTag(collision, "Enemy") || SafeCompareTag(collision, "Arrow")) 
        {
            return;
        }

        PlayerStateMachine player = collision.GetComponent<PlayerStateMachine>();

        if (player != null)
        {
            if (player.currentFloor == arrowFloor && !player.isDead)
            {
                if (player.isShielding)
                {
                    player.DeflectArrow(transform.position);
                    Destroy(gameObject);
                    return;
                }

                player.TakeDamage(damage);
                Destroy(gameObject);
            }
            return;
        }

        if (Arrow.IsWallOrObstacle(collision))
        {
            Destroy(gameObject);
        }
    }

    private bool SafeCompareTag(Collider2D col, string tag)
    {
        try
        {
            return col.CompareTag(tag);
        }
        catch
        {
            return false;
        }
    }
}
