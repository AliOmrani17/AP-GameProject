using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossStateMachine : MonoBehaviour, IDamageable
{
    public enum BossPhase { Phase1, Phase2, Phase3 }

    [Header("Boss Settings")]
    public BossPhase currentPhase = BossPhase.Phase1;
    public int maxHealth = 500;
    public int currentHealth = 500;
    public int attackDamage = 40;
    [HideInInspector] public bool isEnraged = false;

    [Header("Movement & Physics")]
    public float walkSpeed = 3.5f;
    public float dashSpeed = 12f;
    public float attackRadius = 1.5f;
    public float teleportRadius = 5f;
    public Transform arenaCenter;

    [Header("Timers & Cooldowns")]
    public float attackCooldown = 1.5f;

    [Header("Ranged/Sit Ability")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 6f;
    public float sitCooldown = 10f;
    [HideInInspector] public float sitTimer;

    [Header("Colliders")]
    public Collider2D movementCollider;
    public Collider2D hitboxCollider;

    [Header("Components")]
    public Animator anim;
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;

    public BaseState currentState { get; private set; }
    public WaitState waitState { get; private set; }
    public ChaseState chaseState { get; private set; }
    public AttackState attackState { get; private set; }
    public VanishState vanishState { get; private set; }
    public AppearState appearState { get; private set; }
    public AggroDashState aggroDashState { get; private set; }
    public P2ShortDashState p2ShortDashState { get; private set; }
    public StunState stunState { get; private set; }
    public SitState sitState { get; private set; }

    [HideInInspector] public Transform targetPlayer;
    [HideInInspector] public float aggroSwitchTimer;
    [HideInInspector] public float p2VanishTimer;
    private bool isDead = false;
    private Coroutine flashRoutine;

    private void Awake()
    {
        anim = anim ? anim : GetComponent<Animator>();
        rb = rb ? rb : GetComponent<Rigidbody2D>();
        spriteRenderer = spriteRenderer ? spriteRenderer : GetComponent<SpriteRenderer>();
        movementCollider = movementCollider ? movementCollider : GetComponent<Collider2D>();

        waitState = new WaitState(this);
        chaseState = new ChaseState(this);
        attackState = new AttackState(this);
        vanishState = new VanishState(this);
        appearState = new AppearState(this);
        aggroDashState = new AggroDashState(this);
        p2ShortDashState = new P2ShortDashState(this);
        stunState = new StunState(this);
        sitState = new SitState(this);
    }

    private void Start()
    {
        currentHealth = maxHealth;
        sitTimer = sitCooldown;
        aggroSwitchTimer = Random.Range(7f, 18f);
        p2VanishTimer = Random.Range(7f, 8f);
        ChangeState(waitState);
    }

    private void Update()
    {
        if (isDead) return;

        if (targetPlayer == null && currentState != aggroDashState) FindTarget();

        if (currentState != sitState && currentState != stunState && currentState != vanishState && currentState != appearState)
        {
            sitTimer -= Time.deltaTime;

            aggroSwitchTimer -= Time.deltaTime;
            if (aggroSwitchTimer <= 0 && currentState == chaseState)
            {
                CheckAndSwitchAggro();
            }

            if (currentPhase == BossPhase.Phase2 || currentPhase == BossPhase.Phase3)
            {
                p2VanishTimer -= Time.deltaTime;
                if (p2VanishTimer <= 0 && (currentState == chaseState || currentState == waitState))
                {
                    p2VanishTimer = Random.Range(7f, 8f);
                    ChangeState(vanishState);
                }
            }
        }

        currentState?.Tick();
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        currentState?.FixedTick();
    }

    public void ChangeState(BaseState newState)
    {
        currentState?.OnExit();
        currentState = newState;
        currentState.OnEnter();

        if (!isDead && flashRoutine == null) spriteRenderer.color = GetPhaseColor();
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, false);
    }

    public void TakeDamage(int damage, bool isRanged)
    {
        if (isDead || currentState == vanishState) return;

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashEffect());

        currentHealth -= damage;
        EvaluateHealth();

        if (currentHealth <= 0) KillBoss();
    }

    private void EvaluateHealth()
    {
        float ratio = (float)currentHealth / maxHealth;

        if (ratio <= 0.15f && !isEnraged)
        {
            isEnraged = true;
            walkSpeed *= 1.35f;
            attackCooldown *= 0.6f;
            if (flashRoutine == null) spriteRenderer.color = GetPhaseColor();
        }
        else if (ratio <= 0.7f && ratio > 0.3f && currentPhase == BossPhase.Phase1)
        {
            currentPhase = BossPhase.Phase2;
            p2VanishTimer = Random.Range(7f, 8f);
            ChangeState(vanishState);
        }
        else if (ratio <= 0.3f && currentPhase != BossPhase.Phase3 && !isEnraged)
        {
            currentPhase = BossPhase.Phase3;
            if (flashRoutine == null) spriteRenderer.color = GetPhaseColor();
            ChangeState(vanishState);
        }
    }

    private IEnumerator FlashEffect()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        if (!isDead && currentState != vanishState) spriteRenderer.color = GetPhaseColor();
        flashRoutine = null;
    }

    public Color GetPhaseColor()
    {
        if (isEnraged) return new Color(0.8f, 0f, 0f);
        if (currentPhase == BossPhase.Phase3) return new Color(1f, 0.5f, 0.5f);
        return Color.white;
    }

    public void ToggleVisibility(bool hide)
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        float alpha = hide ? 0f : 1f;
        spriteRenderer.color = new Color(1f, 1f, 1f, alpha);

        if (movementCollider != null) movementCollider.enabled = !hide;
        if (hitboxCollider != null) hitboxCollider.enabled = !hide;
    }

    public void FireProjectiles()
    {
        if (projectilePrefab == null) return;

        for (int i = 0; i < 8; i++)
        {
            float angle = i * 45f;
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;

            GameObject p = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            float rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            p.transform.rotation = Quaternion.AngleAxis(rot, Vector3.forward);

            Rigidbody2D prb = p.GetComponent<Rigidbody2D>();
            if (prb != null) prb.linearVelocity = dir * projectileSpeed;
        }
    }

    private void CheckAndSwitchAggro()
    {
        if (PlayerStateMachine.ActivePlayers == null || PlayerStateMachine.ActivePlayers.Count <= 1) return;

        Transform newTarget = null;
        foreach (var p in PlayerStateMachine.ActivePlayers)
        {
            if (p.transform != targetPlayer && !p.isDead)
            {
                newTarget = p.transform;
                break;
            }
        }

        if (newTarget != null)
        {
            float dist = Vector2.Distance(transform.position, newTarget.position);
            if (dist > 3.5f)
            {
                targetPlayer = newTarget;
                aggroSwitchTimer = Random.Range(7f, 18f);
                ChangeState(aggroDashState);
            }
            else
            {
                aggroSwitchTimer = Random.Range(7f, 18f);
            }
        }
    }

    private void FindTarget()
    {
        if (PlayerStateMachine.ActivePlayers == null || PlayerStateMachine.ActivePlayers.Count == 0) return;

        float nearest = Mathf.Infinity;
        Transform selected = null;

        foreach (var p in PlayerStateMachine.ActivePlayers)
        {
            if (p.isDead) continue;
            float dist = Vector2.Distance(transform.position, p.transform.position);
            if (dist < nearest)
            {
                nearest = dist;
                selected = p.transform;
            }
        }
        targetPlayer = selected;
    }

    private void KillBoss()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        anim.Play("Death");
        if (movementCollider != null) movementCollider.enabled = false;
        if (hitboxCollider != null) hitboxCollider.enabled = false;
    }

    public void LookAtTarget()
    {
        if (targetPlayer != null)
        {
            Vector2 d = (targetPlayer.position - transform.position).normalized;
            anim.SetFloat("MoveX", d.x);
            anim.SetFloat("MoveY", d.y);
        }
    }
}

public abstract class BaseState
{
    protected BossStateMachine machine;
    public BaseState(BossStateMachine m) { machine = m; }
    public abstract void OnEnter();
    public abstract void Tick();
    public abstract void FixedTick();
    public abstract void OnExit();
}

public class WaitState : BaseState
{
    private float timer;
    public WaitState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        machine.rb.linearVelocity = Vector2.zero;
        machine.LookAtTarget();
        machine.anim.Play("Idle");
        timer = 0.5f;
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;
        if (timer <= 0 && machine.targetPlayer)
        {
            if (machine.sitTimer <= 0 && machine.projectilePrefab != null)
            {
                machine.ChangeState(machine.sitState);
                return;
            }

            machine.ChangeState(machine.chaseState);
        }
    }
    public override void FixedTick() { }
    public override void OnExit() { }
}

public class ChaseState : BaseState
{
    public ChaseState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        machine.anim.Play("Walk");
    }

    public override void Tick()
    {
        if (!machine.targetPlayer) return;

        machine.LookAtTarget();

        if (machine.sitTimer <= 0 && machine.projectilePrefab != null)
        {
            machine.ChangeState(machine.sitState);
            return;
        }

        if (Vector2.Distance(machine.transform.position, machine.targetPlayer.position) <= machine.attackRadius)
        {
            machine.ChangeState(machine.attackState);
        }
    }

    public override void FixedTick()
    {
        if (machine.targetPlayer)
        {
            Vector2 path = machine.targetPlayer.position;
            machine.rb.MovePosition(Vector2.MoveTowards(machine.rb.position, path, machine.walkSpeed * Time.fixedDeltaTime));
        }
    }
    public override void OnExit() { }
}

public class AggroDashState : BaseState
{
    private Vector2 direction;
    private float duration;
    private bool hasHit;

    public AggroDashState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        machine.anim.Play("Walk");
        hasHit = false;

        if (machine.targetPlayer)
        {
            direction = (machine.targetPlayer.position - machine.transform.position).normalized;
        }
        else
        {
            direction = Random.insideUnitCircle.normalized;
        }

        duration = 0.4f;
    }

    public override void Tick()
    {
        duration -= Time.deltaTime;

        if (!hasHit)
        {
            Collider2D[] cols = Physics2D.OverlapCircleAll(machine.transform.position, machine.attackRadius * 0.8f);
            foreach (Collider2D col in cols)
            {
                PlayerStateMachine p = col.GetComponent<PlayerStateMachine>();
                if (p != null && !p.isDead)
                {
                    p.TakeDamage(machine.attackDamage);
                    hasHit = true;
                }
            }
        }

        if (duration <= 0)
        {
            machine.ChangeState(machine.chaseState);
        }
    }

    public override void FixedTick()
    {
        machine.rb.linearVelocity = direction * machine.dashSpeed;
    }

    public override void OnExit()
    {
        machine.rb.linearVelocity = Vector2.zero;
    }
}

public class P2ShortDashState : BaseState
{
    private Vector2 direction;
    private float duration;
    private bool hasHit;

    public P2ShortDashState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        machine.anim.Play("Walk");
        hasHit = false;

        if (machine.targetPlayer)
        {
            direction = (machine.targetPlayer.position - machine.transform.position).normalized;
        }
        else
        {
            direction = Random.insideUnitCircle.normalized;
        }

        duration = 0.25f;
    }

    public override void Tick()
    {
        duration -= Time.deltaTime;

        if (!hasHit)
        {
            Collider2D[] cols = Physics2D.OverlapCircleAll(machine.transform.position, machine.attackRadius * 0.8f);
            foreach (Collider2D col in cols)
            {
                PlayerStateMachine p = col.GetComponent<PlayerStateMachine>();
                if (p != null && !p.isDead)
                {
                    p.TakeDamage(machine.attackDamage);
                    hasHit = true;
                }
            }
        }

        if (duration <= 0)
        {
            machine.ChangeState(machine.chaseState);
        }
    }

    public override void FixedTick()
    {
        machine.rb.linearVelocity = direction * (machine.walkSpeed * 2.5f);
    }

    public override void OnExit()
    {
        machine.rb.linearVelocity = Vector2.zero;
    }
}

public class AttackState : BaseState
{
    private float durationTimer;
    private bool damageApplied;
    private Vector2 lungeDirection;

    public AttackState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        machine.LookAtTarget();
        machine.anim.speed = 1f;
        machine.anim.Play("Attack");
        durationTimer = machine.attackCooldown;
        damageApplied = false;
        lungeDirection = machine.targetPlayer ? (machine.targetPlayer.position - machine.transform.position).normalized : Vector2.zero;
    }

    public override void Tick()
    {
        durationTimer -= Time.deltaTime;
        float elapsed = machine.attackCooldown - durationTimer;

        if (!damageApplied && elapsed >= 0.3f)
        {
            ApplyDamage();
            damageApplied = true;
        }

        if (durationTimer <= 0) machine.ChangeState(machine.waitState);
    }

    private void ApplyDamage()
    {
        Collider2D[] objects = Physics2D.OverlapCircleAll(machine.transform.position, machine.attackRadius);
        foreach (Collider2D obj in objects)
        {
            PlayerStateMachine p = obj.GetComponent<PlayerStateMachine>();
            if (p != null && !p.isDead) p.TakeDamage(machine.attackDamage);
        }
    }

    public override void FixedTick()
    {
        float elapsed = machine.attackCooldown - durationTimer;
        if (elapsed < 0.2f) machine.rb.linearVelocity = lungeDirection * (machine.walkSpeed * 1.2f);
        else machine.rb.linearVelocity = Vector2.zero;
    }

    public override void OnExit()
    {
        machine.rb.linearVelocity = Vector2.zero;
    }
}

public class SitState : BaseState
{
    private float stateTimer;
    private bool fired;

    public SitState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        machine.rb.linearVelocity = Vector2.zero;
        machine.anim.speed = 1f;
        machine.anim.Play("Sit");
        stateTimer = 2.0f;
        fired = false;
    }

    public override void Tick()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0 && !fired)
        {
            machine.FireProjectiles();
            fired = true;
            machine.sitTimer = machine.sitCooldown;
            machine.ChangeState(machine.waitState);
        }
    }

    public override void FixedTick() { }
    public override void OnExit() { }
}

public class VanishState : BaseState
{
    private float invisibleTimer;
    public VanishState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        machine.rb.linearVelocity = Vector2.zero;
        machine.ToggleVisibility(true);
        invisibleTimer = 1f;
    }

    public override void Tick()
    {
        invisibleTimer -= Time.deltaTime;
        if (invisibleTimer <= 0) machine.ChangeState(machine.appearState);
    }
    public override void FixedTick() { }
    public override void OnExit()
    {
        machine.ToggleVisibility(false);
    }
}

public class AppearState : BaseState
{
    private float delayTimer;
    public AppearState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        if (machine.arenaCenter != null)
        {
            Vector2 offset = Random.insideUnitCircle.normalized;
            machine.transform.position = (Vector2)machine.arenaCenter.position + (offset * machine.teleportRadius);
        }
        else if (machine.targetPlayer)
        {
            Vector2 offset = Random.insideUnitCircle.normalized;
            machine.transform.position = (Vector2)machine.targetPlayer.position + (offset * machine.teleportRadius);
        }

        machine.LookAtTarget();
        delayTimer = 0.2f;
    }

    public override void Tick()
    {
        delayTimer -= Time.deltaTime;
        if (delayTimer <= 0)
        {
            machine.ChangeState(machine.p2ShortDashState);
        }
    }
    public override void FixedTick() { }
    public override void OnExit() { }
}

public class StunState : BaseState
{
    private float timer;
    private float activeDuration = 1.3f;

    public StunState(BossStateMachine m) : base(m) { }

    public void SetDuration(float d) { activeDuration = d; }

    public override void OnEnter()
    {
        machine.rb.linearVelocity = Vector2.zero;
        timer = activeDuration;
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            machine.ChangeState(machine.chaseState);
        }
    }

    public override void FixedTick() { }
    public override void OnExit() { }
}