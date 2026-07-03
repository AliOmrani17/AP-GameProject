using UnityEngine;

public class EnemyArrow : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;

    private int damage;
    private int arrowFloor;

    public void Setup(int dmg, int floor)
    {
        this.damage = dmg;
        this.arrowFloor = floor;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") || collision.CompareTag("Arrow")) return;

        PlayerStateMachine player = collision.GetComponent<PlayerStateMachine>();

        if (player != null)
        {
            if (player.currentFloor == arrowFloor && !player.isDead)
            {
                player.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
        else if (collision.CompareTag("Obstacle") || collision.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}