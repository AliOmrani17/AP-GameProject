using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : PlayerBaseState
{
    private Vector2 dashDirection;
    private float dashTimer;
    private float trailTimer;
    private HashSet<IDamageable> damagedThisDash = new HashSet<IDamageable>();

    public PlayerDashState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.isDashing = true;
        stateMachine.lastDashTime = Time.time;
        damagedThisDash.Clear();

        if (stateMachine.playerType == PlayerStateMachine.PlayerType.Archer)
        {
            stateMachine.isInvulnerable = true;
        }

        // تعیین جهت دش: اگر در حال فشردن کلید جهت است، همان جهت؛ در غیر اینصورت جهتی که ایستاده است
        if (stateMachine.MoveInput != Vector2.zero)
        {
            dashDirection = stateMachine.MoveInput.normalized;
        }
        else if (stateMachine.LastMovedDirection != Vector2.zero)
        {
            dashDirection = stateMachine.LastMovedDirection.normalized;
        }
        else
        {
            dashDirection = new Vector2(0, -1);
        }

        stateMachine.LastMovedDirection = dashDirection;

        // تنظیم انیمیشن و فیسینگ کاراکتر
        stateMachine.Anim.Play("Walk");
        stateMachine.Anim.SetFloat("MoveX", dashDirection.x);
        stateMachine.Anim.SetFloat("MoveY", dashDirection.y);

        dashTimer = stateMachine.CurrentDashDuration;
        trailTimer = 0f;

        // تولید بلافاصله اولین سایه
        stateMachine.SpawnGhostTrail();
    }

    public override void Update()
    {
        dashTimer -= Time.deltaTime;

        if (dashTimer <= 0f)
        {
            if (stateMachine.MoveInput != Vector2.zero)
            {
                stateMachine.SwitchState(stateMachine.MoveState);
            }
            else
            {
                stateMachine.SwitchState(stateMachine.IdleState);
            }
        }
    }

    public override void FixedUpdate()
    {
        // حرکت دقیق فیزیکی در FixedUpdate به جای اعمال مستقیم سرعت
        Vector2 currentPos = stateMachine.Rb.position;
        Vector2 nextPos = currentPos + dashDirection * (stateMachine.CurrentDashSpeed * Time.fixedDeltaTime);
        stateMachine.Rb.MovePosition(nextPos);

        trailTimer += Time.fixedDeltaTime;
        if (trailTimer >= 0.05f)
        {
            trailTimer = 0f;
            stateMachine.SpawnGhostTrail();
        }

        if (stateMachine.playerType == PlayerStateMachine.PlayerType.Knight)
        {
            CheckKnightBashHit();
        }
    }

    private void CheckKnightBashHit()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(stateMachine.transform.position, 0.9f);
        foreach (var h in hits)
        {
            if (h.gameObject == stateMachine.gameObject) continue;

            EnemyBase enemy = h.GetComponent<EnemyBase>();
            if (enemy != null && enemy.currentFloor == stateMachine.currentFloor && !damagedThisDash.Contains(enemy))
            {
                enemy.TakeDamage(10, (Vector2)stateMachine.transform.position);
                damagedThisDash.Add(enemy);
            }
            else if (PlayerStateMachine.IsPvPActive)
            {
                PlayerStateMachine p = h.GetComponent<PlayerStateMachine>();
                if (p != null && !p.isDead && !damagedThisDash.Contains(p))
                {
                    p.TakeDamage(10, stateMachine.transform);
                    damagedThisDash.Add(p);
                }
            }
        }
    }

    public override void Exit()
    {
        stateMachine.isDashing = false;
        stateMachine.isInvulnerable = false;
        stateMachine.Rb.linearVelocity = Vector2.zero;
    }
}
