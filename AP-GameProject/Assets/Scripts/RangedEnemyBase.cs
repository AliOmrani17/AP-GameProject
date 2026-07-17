using UnityEngine;

public class RangedEnemyBase : EnemyBase
{
    [Header("Ranged Settings")]
    public int rangedDamage = 15;
    public float attackDuration = 1f;
    public GameObject arrowPrefab;
    public Transform firePoint;
    public float attackCooldown = 2f;
    [HideInInspector] public float lastAttackTime = -100f;

    [Header("Patrol Settings")]
    public Transform patrolStart;
    public Transform patrolEnd;
    public float patrolWaitTime = 2f;

    [Header("Dash Settings")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public GameObject dashEffect;
    [HideInInspector] public bool hasDashed = false;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip enemyDashSound;
    public float enemyDashSoundDelay = 0.1f;
    public AudioClip enemyBowSound;
    public float enemyBowSoundDelay = 0.2f;

    [HideInInspector] public Transform currentPatrolTarget;

    [HideInInspector] public bool isAggroed = false;

    protected override void Start()
    {
        base.Start();
        currentPatrolTarget = patrolEnd;
        StateMachine.Initialize(new RangedPatrolState(this, StateMachine));
    }

    protected override void Update()
    {
        if (isDead) return;

        if (!isAggroed)
        {
            base.FindClosestPlayer();
            if (currentTarget != null)
            {
                isAggroed = true; 
            }
        }
        else
        {
            FindClosestActivePlayerGlobal();
        }

        StateMachine.CurrentState?.Update();
    }

    private void FindClosestActivePlayerGlobal()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        float minDistance = Mathf.Infinity;
        Transform closest = null;

        foreach (GameObject p in players)
        {
            PlayerStateMachine psm = p.GetComponent<PlayerStateMachine>();
            if (psm != null && psm.isDead) continue;

            float dist = Vector2.Distance(transform.position, p.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = p.transform; 
            }
        }

        currentTarget = closest;

        if (closest == null) isAggroed = false;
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