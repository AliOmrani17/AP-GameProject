using UnityEngine;

public class EnemyArrow : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 5f;

    private int damage;
    private int arrowFloor;
    private float timer;

    public void Setup(int dmg, int floor)
    {
        this.damage = dmg;
        this.arrowFloor = floor;
        this.timer = lifeTime;
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // نادیده گرفتن برخورد تیر با سایر دشمنان یا سایر تیرها (بدون وابستگی شکننده به تگ)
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
        }
        else if (SafeCompareTag(collision, "Obstacle") || SafeCompareTag(collision, "Wall"))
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
