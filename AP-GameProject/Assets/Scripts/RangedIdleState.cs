using UnityEngine;

public class RangedIdleState : EnemyState
{
    private RangedEnemyBase rangedEnemy;
    private float waitTimer;

    public RangedIdleState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        rangedEnemy = enemy as RangedEnemyBase;
    }

    public override void Enter()
    {
        enemy.Rb.linearVelocity = Vector2.zero;
        waitTimer = rangedEnemy.patrolWaitTime;

        enemy.Anim.Play("Idle");
    }

    public override void Update()
    {
        if (enemy.GetTarget() != null)
        {
            stateMachine.ChangeState(new RangedChaseState(enemy, stateMachine));
            return;
        }

        waitTimer -= Time.deltaTime;
        if (waitTimer <= 0)
        {
            stateMachine.ChangeState(new RangedPatrolState(enemy, stateMachine));
        }
    }

    public override void FixedUpdate() { }
    public override void Exit() { }
}