using UnityEngine;
using System.Collections;

public class BossStateMachine : MonoBehaviour, IDamageable
{
    public enum BossPhase { Phase1, Phase2, Phase3 }

    public BossPhase currentPhase = BossPhase.Phase1;
    public int maxHealth = 500;
    public int currentHealth;
    public int attackDamage = 40;
    [HideInInspector] public int dashCount = 0;

    public float walkSpeed = 3f;
    public float dashSpeed = 12f;
    public float attackRadius = 1.5f;
    public float teleportRadius = 4f;
    public Transform arenaCenter;

    public float attackCooldown = 1.5f;
    public float phase2WaitTime = 3f;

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
    public BossEvadeState bossEvadeState { get; private set; }
    public BossStunState bossStunState { get; private set; }

    [HideInInspector] public Transform targetPlayer;
    private bool isDead = false;
    private Coroutine flashRoutine;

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
        bossEvadeState = new BossEvadeState(this);
        bossStunState = new BossStunState(this);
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
        if (isDead || currentState == bossVanishState || currentState == bossAppearState) return;

        if (currentState == bossDashState)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(DashInterruptEffect());
            dashCount = 0;
            SwitchState(bossStunState);
        }
        else
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(DamageFlash());

            if (currentState != bossEvadeState && currentState != bossStunState && currentState != bossAttackState)
            {
                if (Random.value < 0.2f)
                {
                    SwitchState(bossEvadeState);
                }
            }
        }

        currentHealth -= damageAmount;
        CheckPhaseTransitions();

        if (currentHealth <= 0) Die();
    }

    private void CheckPhaseTransitions()
    {
        float hpPct = (float)currentHealth / maxHealth;

        if (hpPct <= 0.7f && hpPct > 0.3f && currentPhase == BossPhase.Phase1)
        {
            currentPhase = BossPhase.Phase2;
            SwitchState(bossVanishState);
        }
        else if (hpPct <= 0.3f && currentPhase != BossPhase.Phase3)
        {
            currentPhase = BossPhase.Phase3;
            spriteRenderer.color = new Color(1f, 0.5f, 0.5f);
            dashCount = 0;
            SwitchState(bossVanishState);
        }
    }

    private IEnumerator DashInterruptEffect()
    {
        Time.timeScale = 0f;
        spriteRenderer.color = Color.white;

        yield return new WaitForSecondsRealtime(0.3f);

        Time.timeScale = 1f;
        spriteRenderer.color = currentPhase == BossPhase.Phase3 ? new Color(1f, 0.5f, 0.5f) : Color.white;
    }

    private IEnumerator DamageFlash()
    {
        Color originalColor = currentPhase == BossPhase.Phase3 ? new Color(1f, 0.5f, 0.5f) : Color.white;
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.15f);

        if (!isDead && currentState != bossVanishState)
        {
            spriteRenderer.color = originalColor;
        }
    }

    public void SetVanishVisuals(bool vanish)
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        if (vanish)
        {
            spriteRenderer.color = new Color(1f, 1f, 1f, 0f);
            GetComponent<Collider2D>().enabled = false;
        }
        else
        {
            spriteRenderer.color = currentPhase == BossPhase.Phase3 ? new Color(1f, 0.5f, 0.5f) : Color.white;
            GetComponent<Collider2D>().enabled = true;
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

    public void UpdateFacingToPlayer()
    {
        if (targetPlayer != null)
        {
            Vector2 direction = (targetPlayer.position - transform.position).normalized;
            anim.SetFloat("MoveX", direction.x);
            anim.SetFloat("MoveY", direction.y);
        }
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

public abstract class BossBaseState
{
    protected BossStateMachine boss;
    public BossBaseState(BossStateMachine m) { boss = m; }
    public abstract void Enter();
    public abstract void Update();
    public abstract void FixedUpdate();
    public abstract void Exit();
}

public class BossIdleState : BossBaseState
{
    private float t;
    public BossIdleState(BossStateMachine m) : base(m) { }

    public override void Enter()
    {
        boss.rb.linearVelocity = Vector2.zero;
        boss.UpdateFacingToPlayer();
        boss.anim.Play("Idle");
        t = 0.5f;
    }

    public override void Update()
    {
        t -= Time.deltaTime;
        if (t <= 0 && boss.targetPlayer)
        {
            if (boss.currentPhase == BossStateMachine.BossPhase.Phase1)
                boss.SwitchState(boss.bossChaseState);
            else if (boss.currentPhase == BossStateMachine.BossPhase.Phase2)
                boss.SwitchState(boss.bossVanishState);
        }
    }
    public override void FixedUpdate() { }
    public override void Exit() { }
}

public class BossChaseState : BossBaseState
{
    public BossChaseState(BossStateMachine m) : base(m) { }

    public override void Enter() => boss.anim.Play("Walk");

    public override void Update()
    {
        if (!boss.targetPlayer) return;

        boss.UpdateFacingToPlayer();

        if (Vector2.Distance(boss.transform.position, boss.targetPlayer.position) <= boss.attackRadius)
        {
            boss.SwitchState(boss.bossAttackState);
        }
    }

    public override void FixedUpdate()
    {
        if (boss.targetPlayer)
        {
            Vector2 target = boss.targetPlayer.position;
            boss.rb.MovePosition(Vector2.MoveTowards(boss.rb.position, target, (boss.walkSpeed * 1.35f) * Time.fixedDeltaTime));
        }
    }
    public override void Exit() { }
}

public class BossAttackState : BossBaseState
{
    private float attackTimer;
    private bool hasSlashed;
    private Vector2 lungeDir;

    public BossAttackState(BossStateMachine m) : base(m) { }

    public override void Enter()
    {
        boss.UpdateFacingToPlayer();
        boss.anim.Play("Attack");
        attackTimer = boss.attackCooldown;
        hasSlashed = false;

        lungeDir = boss.targetPlayer ? (boss.targetPlayer.position - boss.transform.position).normalized : Vector2.zero;
    }

    public override void Update()
    {
        attackTimer -= Time.deltaTime;
        float elapsedTime = boss.attackCooldown - attackTimer;

        if (!hasSlashed && elapsedTime >= 0.3f)
        {
            PerformBossAttack();
            hasSlashed = true;
        }

        if (attackTimer <= 0)
        {
            boss.SwitchState(boss.bossIdleState);
        }
    }

    private void PerformBossAttack()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(boss.transform.position, boss.attackRadius);

        foreach (Collider2D collider in hitColliders)
        {
            PlayerStateMachine player = collider.GetComponent<PlayerStateMachine>();
            if (player != null && !player.isDead)
            {
                player.TakeDamage(boss.attackDamage);
            }
        }
    }

    public override void FixedUpdate()
    {
        float elapsedTime = boss.attackCooldown - attackTimer;
        if (elapsedTime < 0.2f)
        {
            boss.rb.linearVelocity = lungeDir * (boss.walkSpeed * 1.5f);
        }
        else
        {
            boss.rb.linearVelocity = Vector2.zero;
        }
    }

    public override void Exit()
    {
        boss.rb.linearVelocity = Vector2.zero;
    }
}

public class BossVanishState : BossBaseState
{
    private float vTime;
    public BossVanishState(BossStateMachine m) : base(m) { }

    public override void Enter()
    {
        boss.rb.linearVelocity = Vector2.zero;
        boss.anim.Play("Idle");
        boss.SetVanishVisuals(true);
        vTime = 1f;
    }

    public override void Update()
    {
        vTime -= Time.deltaTime;
        if (vTime <= 0) boss.SwitchState(boss.bossAppearState);
    }
    public override void FixedUpdate() { }
    public override void Exit()
    {
        boss.SetVanishVisuals(false);
    }
}

public class BossAppearState : BossBaseState
{
    private float waitTimer;

    public BossAppearState(BossStateMachine m) : base(m) { }

    public override void Enter()
    {
        boss.anim.Play("Idle");

        if (boss.arenaCenter != null)
        {
            Vector2 rDir = Random.insideUnitCircle.normalized;
            boss.transform.position = (Vector2)boss.arenaCenter.position + (rDir * boss.teleportRadius);
        }
        else if (boss.targetPlayer)
        {
            Vector2 rDir = Random.insideUnitCircle.normalized;
            boss.transform.position = (Vector2)boss.targetPlayer.position + (rDir * boss.teleportRadius);
        }

        boss.UpdateFacingToPlayer();
        waitTimer = boss.currentPhase == BossStateMachine.BossPhase.Phase2 ? boss.phase2WaitTime : 0.2f;
    }

    public override void Update()
    {
        waitTimer -= Time.deltaTime;

        if (boss.currentPhase == BossStateMachine.BossPhase.Phase2)
        {
            if (boss.targetPlayer && Vector2.Distance(boss.transform.position, boss.targetPlayer.position) <= boss.attackRadius)
            {
                boss.SwitchState(boss.bossAttackState);
                return;
            }

            if (waitTimer <= 0) boss.SwitchState(boss.bossDashState);
        }
        else if (boss.currentPhase == BossStateMachine.BossPhase.Phase3)
        {
            if (waitTimer <= 0) boss.SwitchState(boss.bossDashState);
        }
    }
    public override void FixedUpdate() { }
    public override void Exit() { }
}

public class BossDashState : BossBaseState
{
    private Vector2 dir;
    private float dashTime;
    private bool impacted;

    public BossDashState(BossStateMachine m) : base(m) { }

    public override void Enter()
    {
        impacted = false;
        dashTime = 0.5f;

        if (boss.targetPlayer)
        {
            dir = (boss.targetPlayer.position - boss.transform.position).normalized;

            Vector3 scale = boss.transform.localScale;
            scale.x = dir.x < 0 ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
            boss.transform.localScale = scale;

            boss.anim.Play("Dash");
        }
        else
        {
            boss.SwitchState(boss.bossIdleState);
        }
    }

    public override void Update()
    {
        dashTime -= Time.deltaTime;

        if (!impacted && boss.targetPlayer)
        {
            if (Vector2.Distance(boss.transform.position, boss.targetPlayer.position) <= boss.attackRadius)
            {
                boss.targetPlayer.GetComponent<IDamageable>()?.TakeDamage(boss.attackDamage);
                impacted = true;
            }
        }

        if (dashTime <= 0)
        {
            if (boss.currentPhase == BossStateMachine.BossPhase.Phase3)
            {
                boss.dashCount++;
                if (boss.dashCount < 3)
                {
                    boss.SwitchState(boss.bossVanishState);
                }
                else
                {
                    boss.dashCount = 0;
                    boss.SwitchState(boss.bossIdleState);
                }
            }
            else
            {
                boss.SwitchState(boss.bossVanishState);
            }
        }
    }

    public override void FixedUpdate() => boss.rb.linearVelocity = dir * boss.dashSpeed;

    public override void Exit()
    {
        boss.rb.linearVelocity = Vector2.zero;

        Vector3 scale = boss.transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        boss.transform.localScale = scale;
    }
}

public class BossEvadeState : BossBaseState
{
    private Vector2 evadeDir;
    private float evadeTimer;

    public BossEvadeState(BossStateMachine m) : base(m) { }

    public override void Enter()
    {
        boss.anim.Play("Walk");
        evadeTimer = 0.3f;

        if (boss.targetPlayer)
        {
            evadeDir = (boss.transform.position - boss.targetPlayer.position).normalized;
        }
        else
        {
            evadeDir = Random.insideUnitCircle.normalized;
        }
    }

    public override void Update()
    {
        evadeTimer -= Time.deltaTime;
        if (evadeTimer <= 0)
        {
            boss.SwitchState(boss.bossIdleState);
        }
    }

    public override void FixedUpdate()
    {
        boss.rb.linearVelocity = evadeDir * (boss.walkSpeed * 1.5f);
    }

    public override void Exit()
    {
        boss.rb.linearVelocity = Vector2.zero;
    }
}

public class BossStunState : BossBaseState
{
    private float stunTimer;

    public BossStunState(BossStateMachine m) : base(m) { }

    public override void Enter()
    {
        boss.rb.linearVelocity = Vector2.zero;
        boss.anim.Play("Idle");
        stunTimer = 1.0f;
    }

    public override void Update()
    {
        stunTimer -= Time.deltaTime;
        if (stunTimer <= 0)
        {
            if (boss.currentPhase == BossStateMachine.BossPhase.Phase1)
                boss.SwitchState(boss.bossChaseState);
            else
                boss.SwitchState(boss.bossVanishState);
        }
    }

    public override void FixedUpdate() { }
    public override void Exit() { }
}