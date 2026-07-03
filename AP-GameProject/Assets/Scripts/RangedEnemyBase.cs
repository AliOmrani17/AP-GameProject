using UnityEngine;

public class RangedEnemyBase : EnemyBase
{
    [Header("Ranged Settings")]
    public int rangedDamage = 15;
    public float attackDuration = 1f; 

    [Header("Projectile Settings")]
    public GameObject arrowPrefab;
    public Transform firePoint; 

    protected override void Start()
    {
        base.Start();
        StateMachine.Initialize(new EnemyIdleState(this, StateMachine));
    }

    public virtual void FireArrow(Vector2 targetPos)
    {
        if (arrowPrefab == null || firePoint == null) return;


        Vector2 direction = (targetPos - (Vector2)firePoint.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        GameObject arrow = Instantiate(arrowPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));

        EnemyArrow enemyArrow = arrow.GetComponent<EnemyArrow>();
        if (enemyArrow != null)
        {
            enemyArrow.Setup(rangedDamage, currentFloor);
        }
    }
}