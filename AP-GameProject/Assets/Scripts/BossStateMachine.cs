using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossStateMachine : MonoBehaviour, IDamageable
{
    [Header("Boss Settings")]
    public int maxHealth = 500;
    public int currentHealth = 500;
    public int attackDamage = 40;
    [HideInInspector] public bool isEnraged = false;
    [HideInInspector] public bool isInvincible = false;

    [Header("Movement & Physics")]
    public float walkSpeed = 1.5f;
    public float dashSpeed = 12f;
    public float attackRadius = 1.5f;

    [Header("Timers & Cooldowns")]
    public float attackCooldown = 1.5f;

    [Header("Ranged/Sit Ability")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 6f;
    public float sitCooldown = 10f;
    [HideInInspector] public float sitTimer;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip attackSound;
    public AudioClip dashSound;
    public AudioClip hitSound;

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
    public AggroDashState aggroDashState { get; private set; }
    public StunState stunState { get; private set; }
    public SitState sitState { get; private set; }
    public CinematicState cinematicState { get; private set; }

    [HideInInspector] public Transform targetPlayer;
    [HideInInspector] public float aggroSwitchTimer;
    private bool isDead = false;
    private Coroutine flashRoutine;
    private Color currentColor;

    private void Awake()
    {
        anim = anim ? anim : GetComponent<Animator>();
        rb = rb ? rb : GetComponent<Rigidbody2D>();
        spriteRenderer = spriteRenderer ? spriteRenderer : GetComponent<SpriteRenderer>();
        movementCollider = movementCollider ? movementCollider : GetComponent<Collider2D>();
        audioSource = audioSource ? audioSource : GetComponent<AudioSource>();

        waitState = new WaitState(this);
        chaseState = new ChaseState(this);
        attackState = new AttackState(this);
        aggroDashState = new AggroDashState(this);
        stunState = new StunState(this);
        sitState = new SitState(this);
        cinematicState = new CinematicState(this);
    }

    private void Start()
    {
        currentHealth = maxHealth;
        sitTimer = sitCooldown;
        aggroSwitchTimer = Random.Range(4f, 8f);

        currentColor = GetPhaseColor();
        ChangeState(waitState);
    }

    private void Update()
    {
        if (isDead) return;

        if (targetPlayer == null && currentState != aggroDashState && currentState != cinematicState) FindTarget();

        if (currentState != sitState && currentState != stunState && currentState != cinematicState)
        {
            sitTimer -= Time.deltaTime;
            aggroSwitchTimer -= Time.deltaTime;

            if (aggroSwitchTimer <= 0 && currentState == chaseState)
            {
                CheckAndSwitchAggro();
            }
        }

        currentState?.Tick();
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        currentState?.FixedTick();
    }

    private void LateUpdate()
    {
        if (spriteRenderer != null)
        {
            Color finalColor = currentColor;

            if (currentState == aggroDashState)
            {
                finalColor.a = 0.5f;
            }
            else
            {
                finalColor.a = 1f;
            }

            spriteRenderer.color = finalColor;
        }
    }

    public void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void ChangeState(BaseState newState)
    {
        currentState?.OnExit();
        currentState = newState;
        currentState.OnEnter();

        if (!isDead && flashRoutine == null) currentColor = GetPhaseColor();
    }

    public void SetCutsceneMode(bool isCutscene)
    {
        if (isDead) return;

        if (isCutscene)
        {
            ChangeState(cinematicState);
        }
        else
        {
            ChangeState(waitState);
        }
    }

    public void TakeDamage(int damageAmount)
    {
        TakeDamage(damageAmount, null, false);
    }

    public void TakeDamage(int damageAmount, Transform attacker)
    {
        TakeDamage(damageAmount, attacker, false);
    }

    public void TakeDamage(int damage, Transform attacker, bool isRanged = false)
    {
        if (isDead || currentState == cinematicState || isInvincible) return;

        if (attacker != null && attacker != targetPlayer)
        {
            targetPlayer = attacker;
            aggroSwitchTimer = Random.Range(4f, 8f);

            if (currentState == aggroDashState)
            {
                ChangeState(chaseState);
            }
        }

        PlaySound(hitSound);

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashEffect());

        currentHealth -= damage;
        EvaluateHealth();

        if (currentHealth <= 0) KillBoss();
    }

    private void EvaluateHealth()
    {
        float ratio = (float)currentHealth / maxHealth;

        if (ratio <= 0.5f && !isEnraged)
        {
            isEnraged = true;
            walkSpeed = 2.2f;
            attackCooldown *= 0.7f;
            if (flashRoutine == null) currentColor = GetPhaseColor();
        }
    }

    private IEnumerator FlashEffect()
    {
        currentColor = new Color(0.2f, 0.2f, 0.2f);
        yield return new WaitForSeconds(0.15f);
        if (!isDead) currentColor = GetPhaseColor();
        flashRoutine = null;
    }

    public Color GetPhaseColor()
    {
        if (isEnraged) return Color.red;
        return Color.white;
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
                aggroSwitchTimer = Random.Range(4f, 8f);
                ChangeState(aggroDashState);
            }
            else
            {
                aggroSwitchTimer = Random.Range(4f, 8f);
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

        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.SpawnCoins(transform.position, 20);
        }

        // PvP فعلاً غیرفعال است تا سیستم‌های اصلی به بهترین حالت برسند
        StartCoroutine(ShowWinPanelRoutine());
    }

    private IEnumerator ShowWinPanelRoutine()
    {
        yield return new WaitForSeconds(2.5f);

        GameOverManager manager = Object.FindAnyObjectByType<GameOverManager>();
        if (manager != null)
        {
            manager.ShowWinMenu();
        }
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius + 0.6f);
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

public class CinematicState : BaseState
{
    public CinematicState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        machine.rb.linearVelocity = Vector2.zero;
        machine.anim.Play("Idle");
    }

    public override void Tick() { }
    public override void FixedTick()
    {
        machine.rb.linearVelocity = Vector2.zero;
    }
    public override void OnExit() { }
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
        if (timer <= 0 && machine.targetPlayer != null)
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
        if (machine.targetPlayer == null) return;

        machine.LookAtTarget();

        if (machine.sitTimer <= 0 && machine.projectilePrefab != null)
        {
            machine.ChangeState(machine.sitState);
            return;
        }

        // 👈 بافر 0.5 به شعاع اتک اضافه شد تا قبل از اینکه کلایدرها به هم برخورد کنن اتک رو اجرا کنه و گیر نکنه!
        if (Vector2.Distance(machine.transform.position, machine.targetPlayer.position) <= machine.attackRadius + 0.5f)
        {
            machine.ChangeState(machine.attackState);
        }
    }

    public override void FixedTick()
    {
        if (machine.targetPlayer != null)
        {
            float dist = Vector2.Distance(machine.transform.position, machine.targetPlayer.position);

            if (dist > machine.attackRadius - 0.2f)
            {
                Vector2 path = machine.targetPlayer.position;
                machine.rb.MovePosition(Vector2.MoveTowards(machine.rb.position, path, machine.walkSpeed * Time.fixedDeltaTime));
            }
        }
    }
    public override void OnExit() { }
}

public class AggroDashState : BaseState
{
    private Vector2 dashDirection;
    private float phaseTimer;
    private int currentDashPhase;

    public AggroDashState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        machine.anim.Play("Walk");
        currentDashPhase = 1;

        if (machine.targetPlayer != null)
        {
            dashDirection = (machine.targetPlayer.position - machine.transform.position).normalized;
        }
        else
        {
            dashDirection = Random.insideUnitCircle.normalized;
        }

        phaseTimer = 0.2f;
        machine.PlaySound(machine.dashSound);
    }

    public override void Tick()
    {
        phaseTimer -= Time.deltaTime;

        if (currentDashPhase == 1 && phaseTimer <= 0)
        {
            currentDashPhase = 2;
            phaseTimer = 0.5f;
        }

        if (currentDashPhase == 2)
        {
            if (machine.targetPlayer != null)
            {
                float currentDistance = Vector2.Distance(machine.transform.position, machine.targetPlayer.position);

                if (currentDistance <= 2.0f || phaseTimer <= 0)
                {
                    machine.ChangeState(machine.chaseState);
                }
            }
            else if (phaseTimer <= 0)
            {
                machine.ChangeState(machine.chaseState);
            }
        }
    }

    public override void FixedTick()
    {
        if (currentDashPhase == 1)
        {
            machine.rb.linearVelocity = dashDirection * machine.dashSpeed;
        }
        else if (currentDashPhase == 2 && machine.targetPlayer != null)
        {
            float currentDistance = Vector2.Distance(machine.transform.position, machine.targetPlayer.position);

            if (currentDistance > 2.0f)
            {
                Vector2 targetDir = (machine.targetPlayer.position - machine.transform.position).normalized;
                machine.rb.linearVelocity = targetDir * machine.dashSpeed;
            }
            else
            {
                machine.rb.linearVelocity = Vector2.zero;
            }
        }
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

    public AttackState(BossStateMachine m) : base(m) { }

    public override void OnEnter()
    {
        machine.rb.linearVelocity = Vector2.zero;
        machine.LookAtTarget();
        machine.anim.speed = 1f;
        machine.anim.Play("Attack");
        durationTimer = machine.attackCooldown;
        damageApplied = false;

        machine.PlaySound(machine.attackSound);
    }

    public override void Tick()
    {
        durationTimer -= Time.deltaTime;
        float elapsed = machine.attackCooldown - durationTimer;

        if (!damageApplied && elapsed >= 0.34f)
        {
            ApplyDamage();
            damageApplied = true;
        }

        if (durationTimer <= 0) machine.ChangeState(machine.waitState);
    }

    private void ApplyDamage()
    {
        Collider2D[] objects = Physics2D.OverlapCircleAll(machine.transform.position, machine.attackRadius + 0.6f);
        foreach (Collider2D obj in objects)
        {
            PlayerStateMachine p = obj.GetComponent<PlayerStateMachine>();
            if (p != null && !p.isDead) p.TakeDamage(machine.attackDamage);
        }
    }

    public override void FixedTick()
    {
        machine.rb.linearVelocity = Vector2.zero;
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
        machine.isInvincible = true;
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

    public override void OnExit()
    {
        machine.isInvincible = false;
    }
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