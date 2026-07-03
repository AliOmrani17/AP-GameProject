using UnityEngine;

public class RangedEnemyBase : EnemyBase
{
    [Header("Ranged Settings")]
    public int rangedDamage = 15;
    public float attackDuration = 1f;
    public GameObject arrowPrefab;
    public Transform firePoint;

    [Header("Patrol Settings")]
    public Transform patrolStart;
    public Transform patrolEnd;
    public float patrolWaitTime = 2f;

    [Header("Ranged Settings")]
    public float attackCooldown = 2f; // زمان استراحت بین هر شلیک (مثلاً ۲ ثانیه)
    [HideInInspector] public float lastAttackTime = -100f;

    [Header("Dash Settings")]
    public float dashSpeed = 15f;      // سرعت فرار
    public float dashDuration = 0.2f;  // زمان دش
    public GameObject dashEffect;      // پریفب افکت دش (اختیاری)
    [HideInInspector] public bool hasDashed = false; // فقط یکبار اجرا بشه

    [HideInInspector] public bool isRelentless = false;
    [HideInInspector] public Transform currentPatrolTarget;
    private Transform lockedTarget = null;

    protected override void Start()
    {
        base.Start();
        currentPatrolTarget = patrolEnd;
        StateMachine.Initialize(new RangedPatrolState(this, StateMachine));
    }

    protected override void Update()
    {
        if (isDead) return;

        if (!isRelentless)
        {
            base.FindClosestPlayer();
            if (currentTarget != null)
            {
                isRelentless = true;
                lockedTarget = currentTarget;
            }
        }
        else
        {
            currentTarget = lockedTarget;
            if (lockedTarget != null)
            {
                PlayerStateMachine player = lockedTarget.GetComponent<PlayerStateMachine>();
                if (player != null && player.isDead)
                {
                    isRelentless = false;
                    lockedTarget = null;
                    currentTarget = null;
                    StateMachine.ChangeState(new RangedPatrolState(this, StateMachine));
                }
            }
        }

        StateMachine.CurrentState?.Update();
    }

    public virtual void FireArrow(Vector2 targetPos)
    {
        if (arrowPrefab == null || firePoint == null) return;
        Vector2 direction = (targetPos - (Vector2)firePoint.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        GameObject arrow = Instantiate(arrowPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        EnemyArrow enemyArrow = arrow.GetComponent<EnemyArrow>();
        if (enemyArrow != null) enemyArrow.Setup(rangedDamage, currentFloor);
    }
}