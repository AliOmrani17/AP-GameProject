using UnityEngine;

public class EnemyDeathState : EnemyState
{
    public EnemyDeathState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void Enter()
    {
        enemy.isDead = true;
        enemy.Rb.linearVelocity = Vector2.zero;

        // مخفی کردن قطعی هلث بار بالای سر دشمن بلافاصله پس از مرگ
        enemy.HideHealthBar();

        Collider2D collider = enemy.GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        SpriteRenderer sr = enemy.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = 1;
        }

        EnemyDrop dropSystem = enemy.GetComponent<EnemyDrop>();
        if (dropSystem != null)
        {
            dropSystem.TryDropItem();
        }
        else if (CoinManager.Instance != null)
        {
            CoinManager.Instance.SpawnCoins(enemy.transform.position, 3);
        }

        enemy.Anim.Play("Death");

        enemy.Anim.SetFloat("MoveX", enemy.LastLookDirection.x);
        enemy.Anim.SetFloat("MoveY", enemy.LastLookDirection.y);

        Object.Destroy(enemy.gameObject, 20f);
    }

    public override void Update() { }

    public override void FixedUpdate() { }

    public override void Exit() { }
}