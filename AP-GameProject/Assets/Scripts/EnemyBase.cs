using UnityEngine;

public abstract class EnemyBase : MonoBehaviour, IDamageable
{
    [Header("Base Components")]
    public Rigidbody2D Rb { get; private set; }
    public Animator Anim { get; private set; }
    public SpriteRenderer Sr { get; private set; }
    public EnemyStateMachine StateMachine { get; private set; }

    [Header("Base Stats")]
    public float moveSpeed = 3f;
    public float detectionRadius = 7f;
    public float attackRadius = 1.5f;

    [Header("Hit & Stun Settings")]
    public float hitStunDuration = 0.52f;
    public float knockbackForce = 3f;
    public float knockbackDelay = 0.2f;

    [Header("Arrow Settings")]
    public float arrowChaseDistance = 10f;

    [Header("Health System")]
    public int maxHealth = 100;
    public int currentHealth;
    public bool isDead = false;

    [Header("Elevation System")]
    public int currentFloor = 1;

    [Header("Health Bar")]
    [SerializeField] private Transform healthBarFill;

    public Vector2 LastLookDirection { get; set; }

    protected Transform currentTarget;

    protected virtual void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Anim = GetComponent<Animator>();
        Sr = GetComponent<SpriteRenderer>();
        StateMachine = new EnemyStateMachine();
        LastLookDirection = new Vector2(0, -1);
    }

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    protected virtual void Update()
    {
        if (isDead) return;

        FindClosestPlayer();
        StateMachine.CurrentState?.Update();
    }

    protected virtual void FixedUpdate()
    {
        if (isDead) return;

        StateMachine.CurrentState?.FixedUpdate();
    }

    public virtual void TakeDamage(int damageAmount)
    {
        if (isDead) return;
        currentHealth -= damageAmount;
        UpdateHealthBar();

        if (currentHealth <= 0)
            StateMachine.ChangeState(new EnemyDeathState(this, StateMachine));
        else
            StateMachine.ChangeState(new EnemyHitState(this, StateMachine));
    }

    public virtual void TakeDamage(int damageAmount, Transform attacker)
    {
        TakeDamage(damageAmount);
    }

    public virtual void TakeDamage(int damageAmount, Vector2 shooterPosition)
    {
        if (isDead) return;
        currentHealth -= damageAmount;
        UpdateHealthBar();

        if (currentHealth <= 0)
            StateMachine.ChangeState(new EnemyDeathState(this, StateMachine));
        else
            StateMachine.ChangeState(new EnemyHitState(this, StateMachine, shooterPosition));
    }

    public virtual void ApplyHeavyChargeHit(int damageAmount, Vector2 knockbackVelocity, float stunDuration = 1.0f)
    {
        if (isDead) return;
        currentHealth -= damageAmount;
        UpdateHealthBar();

        if (currentHealth <= 0)
            StateMachine.ChangeState(new EnemyDeathState(this, StateMachine));
        else
            StateMachine.ChangeState(new EnemyStunState(this, StateMachine, stunDuration, knockbackVelocity));
    }

    public void FindClosestPlayer()
    {
        if (isDead) return;

        PlayerStateMachine closestPlayer = null;
        float closestDistance = Mathf.Infinity;

        foreach (var player in PlayerStateMachine.ActivePlayers)
        {
            if (player.isDead) continue;
            if (player.currentFloor != this.currentFloor) continue;

            float distance = Vector2.Distance(transform.position, player.transform.position);
            if (distance < detectionRadius && distance < closestDistance)
            {
                closestDistance = distance;
                closestPlayer = player;
            }
        }

        currentTarget = closestPlayer != null ? closestPlayer.transform : null;
    }

    public Transform GetTarget() => currentTarget;

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
    public void HideHealthBar()
    {
        if (healthBarFill != null)
        {
            if (healthBarFill.parent != null && healthBarFill.parent != transform)
            {
                healthBarFill.parent.gameObject.SetActive(false);
            }
            else
            {
                healthBarFill.gameObject.SetActive(false);
            }
        }

        Transform[] allChildren = GetComponentsInChildren<Transform>(true);
        foreach (Transform child in allChildren)
        {
            if (child != null && child != transform && child.name.ToLower().Contains("healthbar"))
            {
                child.gameObject.SetActive(false);
            }
        }
    }

    protected void UpdateHealthBar()
    {
        if (isDead || currentHealth <= 0)
        {
            HideHealthBar();
            return;
        }

        if (healthBarFill == null) return;

        float percent = Mathf.Clamp01((float)currentHealth / maxHealth);
        healthBarFill.localScale = new Vector3(percent, 1f, 1f);
    }
}