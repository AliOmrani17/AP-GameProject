using UnityEngine;

public class RangedDashState : EnemyState
{
    private RangedEnemyBase rangedEnemy;
    private float dashTimer;
    private TrailRenderer trail;

    public RangedDashState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        rangedEnemy = enemy as RangedEnemyBase;
    }

    public override void Enter()
    {
        enemy.Anim.Play("Dash");
        rangedEnemy.hasDashed = true;
        dashTimer = rangedEnemy.dashDuration;

        if (rangedEnemy.dashEffect != null)
        {
            Object.Instantiate(rangedEnemy.dashEffect, enemy.transform.position, Quaternion.identity);
        }

        trail = enemy.GetComponent<TrailRenderer>();
        if (trail != null) trail.emitting = true;

        enemy.Rb.linearVelocity = Vector2.right * rangedEnemy.dashSpeed;

        enemy.LastLookDirection = Vector2.right;
        enemy.Anim.SetFloat("MoveX", 1f);
        enemy.Anim.SetFloat("MoveY", 0f);
    }

    public override void Update()
    {
        dashTimer -= Time.deltaTime;

        if (dashTimer <= 0)
        {
            if (trail != null) trail.emitting = false;

            enemy.Rb.linearVelocity = Vector2.zero;
            stateMachine.ChangeState(new EnemyRangedAttackState(enemy, stateMachine));
        }
    }

    public override void FixedUpdate() { }

    public override void Exit()
    {
        if (trail != null) trail.emitting = false;
    }
}