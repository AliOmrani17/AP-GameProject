using UnityEngine;
using System.Collections;
using System.Collections.Generic;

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

        boss.FaceTarget();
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
            boss.rb.MovePosition(Vector2.MoveTowards(boss.rb.position, target, boss.walkSpeed * Time.fixedDeltaTime));
        }
    }
    public override void Exit() { }
}

public class BossAttackState : BossBaseState
{
    private float attackTimer;
    private bool hasSlashed;

    public BossAttackState(BossStateMachine m) : base(m) { }

    public override void Enter()
    {
        boss.rb.linearVelocity = Vector2.zero;
        boss.anim.Play("Attack");
        attackTimer = boss.attackCooldown;
        hasSlashed = false;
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

    public override void FixedUpdate() { }
    public override void Exit() { }
}

public class BossVanishState : BossBaseState
{
    private float vTime;
    public BossVanishState(BossStateMachine m) : base(m) { }

    public override void Enter()
    {
        boss.rb.linearVelocity = Vector2.zero;
        boss.anim.Play("Idle");

        var c = boss.spriteRenderer.color;
        boss.spriteRenderer.color = new Color(c.r, c.g, c.b, 0f);
        boss.GetComponent<Collider2D>().enabled = false;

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
        var c = boss.spriteRenderer.color;
        boss.spriteRenderer.color = new Color(c.r, c.g, c.b, 1f);
        boss.GetComponent<Collider2D>().enabled = true;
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

        if (boss.targetPlayer)
        {
            boss.FaceTarget();
        }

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
        boss.anim.Play("Walk");
        impacted = false;
        dashTime = 0.5f;

        if (boss.targetPlayer)
        {
            dir = (boss.targetPlayer.position - boss.transform.position).normalized;
            boss.FaceTarget();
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

        if (dashTime <= 0 || impacted)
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

    public override void Exit() => boss.rb.linearVelocity = Vector2.zero;
}

