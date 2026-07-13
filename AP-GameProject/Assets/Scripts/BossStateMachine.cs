using UnityEngine;

public class BossStateMachine : MonoBehaviour, IDamageable
{
    public enum BossPhase { Phase1, Phase2, Phase3 }

    [Header("Core")]
    public BossPhase currentPhase = BossPhase.Phase1;
    public int maxHealth = 500;
    public int currentHealth;
    public int attackDamage = 40;

    // متغیر جدید برای شمارش دش های زنجیره ای در فاز 3
    [HideInInspector] public int dashCount = 0;

    [Header("Locomotion")]
    public float walkSpeed = 3f;
    public float dashSpeed = 12f;
    public float attackRadius = 1.5f;
    public float teleportRadius = 4f;
    public Transform arenaCenter;

    [Header("Pacing")]
    public float attackCooldown = 1.5f;
    public float phase2WaitTime = 3f;

    [Header("Components")]
    public Animator anim;
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;

    public BossBaseState currentState { get; private set; }
    public BossIdleState bossIdleState { get; private set; }
    public BossChaseState bossChaseState { get; private set; }
    public BossAttackState bossAttackState { get; private set; }
    public BossVanishState bossVanishState { get; private set; }
    public BossAppearState bossAppearState { get; private set; }
    public BossDashState bossDashState { get; private set; }

    [HideInInspector] public Transform targetPlayer;
    private bool isDead = false;

    private void Awake()
    {
        anim = anim ? anim : GetComponent<Animator>();
        rb = rb ? rb : GetComponent<Rigidbody2D>();
        spriteRenderer = spriteRenderer ? spriteRenderer : GetComponent<SpriteRenderer>();

        bossIdleState = new BossIdleState(this);
        bossChaseState = new BossChaseState(this);
        bossAttackState = new BossAttackState(this);
        bossVanishState = new BossVanishState(this);
        bossAppearState = new BossAppearState(this);
        bossDashState = new BossDashState(this);
    }

    private void Start()
    {
        currentHealth = maxHealth;
        SwitchState(bossIdleState);
    }

    private void Update()
    {
        if (isDead) return;
        FindClosestPlayer();
        currentState?.Update();
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        currentState?.FixedUpdate();
    }

    public void SwitchState(BossBaseState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead || currentState == bossVanishState) return;

        // مکانیزم Parry: اگر پلیر در لحظه دش زدن به باس ضربه بزنه
        if (currentState == bossDashState)
        {
            Debug.Log("Boss Dash Parried!"); // میتونی اینجا افکت صوتی یا جرقه شمشیر بذاری
            dashCount = 0; // لغو زنجیره دش
            SwitchState(bossVanishState); // باس درجا فرار میکنه و محو میشه
        }

        currentHealth -= damageAmount;
        CheckPhaseTransitions();

        if (currentHealth <= 0) Die();
    }

    private void CheckPhaseTransitions()
    {
        float hpPct = (float)currentHealth / maxHealth;

        if (hpPct <= 0.6f && hpPct > 0.1f && currentPhase == BossPhase.Phase1)
        {
            currentPhase = BossPhase.Phase2;
            SwitchState(bossVanishState);
        }
        else if (hpPct <= 0.1f && currentPhase != BossPhase.Phase3)
        {
            currentPhase = BossPhase.Phase3;
            spriteRenderer.color = new Color(1f, 0.5f, 0.5f);
            dashCount = 0;
            SwitchState(bossVanishState);
        }
    }

    private void FindClosestPlayer()
    {
        if (PlayerStateMachine.ActivePlayers == null || PlayerStateMachine.ActivePlayers.Count == 0) return;

        float minDst = Mathf.Infinity;
        Transform bestTarget = null;

        foreach (var p in PlayerStateMachine.ActivePlayers)
        {
            if (p.isDead) continue;
            float d = Vector2.Distance(transform.position, p.transform.position);
            if (d < minDst)
            {
                minDst = d;
                bestTarget = p.transform;
            }
        }
        targetPlayer = bestTarget;
    }

    private void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        anim.Play("Death");
        GetComponent<Collider2D>().enabled = false;
    }

    public void FaceTarget()
    {
        if (!targetPlayer) return;

        Vector3 scale = transform.localScale;
        scale.x = targetPlayer.position.x > transform.position.x ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);

        Gizmos.color = Color.cyan;
        if (arenaCenter != null)
        {
            Gizmos.DrawWireSphere(arenaCenter.position, teleportRadius);
        }
        else
        {
            Gizmos.DrawWireSphere(transform.position, teleportRadius);
        }
    }
}