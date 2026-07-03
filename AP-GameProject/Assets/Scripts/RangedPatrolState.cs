using UnityEngine;

public class RangedPatrolState : EnemyState
{
    private RangedEnemyBase rangedEnemy;

    public RangedPatrolState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        rangedEnemy = enemy as RangedEnemyBase;
    }

    public override void Enter()
    {
        if (rangedEnemy.currentPatrolTarget == null)
            rangedEnemy.currentPatrolTarget = rangedEnemy.patrolEnd;

        enemy.Anim.Play("Walk");
    }

    public override void Update()
    {
        if (rangedEnemy.isRelentless)
        {
            stateMachine.ChangeState(new RangedChaseState(enemy, stateMachine));
            return;
        }

        if (rangedEnemy.currentPatrolTarget != null)
        {
            Vector2 direction = ((Vector2)rangedEnemy.currentPatrolTarget.position - (Vector2)enemy.transform.position).normalized;
            enemy.Rb.linearVelocity = direction * enemy.moveSpeed;

            enemy.LastLookDirection = direction;
            enemy.Anim.SetFloat("MoveX", direction.x);
            enemy.Anim.SetFloat("MoveY", direction.y);

            float distanceToTarget = Vector2.Distance(enemy.transform.position, rangedEnemy.currentPatrolTarget.position);
            if (distanceToTarget < 0.5f)
            {
                rangedEnemy.currentPatrolTarget = (rangedEnemy.currentPatrolTarget == rangedEnemy.patrolStart) ? rangedEnemy.patrolEnd : rangedEnemy.patrolStart;

                stateMachine.ChangeState(new RangedIdleState(enemy, stateMachine));
            }
        }
    }

    public override void FixedUpdate() { }

    public override void Exit()
    {
        enemy.Rb.linearVelocity = Vector2.zero;
    }
}