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
        if (enemy.GetTarget() != null)
        {
            stateMachine.ChangeState(new RangedChaseState(enemy, stateMachine));
            return;
        }

        Transform targetWaypoint = rangedEnemy.currentPatrolTarget;
        if (targetWaypoint != null)
        {
            float distance = Vector2.Distance(enemy.transform.position, targetWaypoint.position);

            if (distance <= 0.2f)
            {
                rangedEnemy.currentPatrolTarget = (targetWaypoint == rangedEnemy.patrolStart) ? rangedEnemy.patrolEnd : rangedEnemy.patrolStart;
                stateMachine.ChangeState(new RangedIdleState(enemy, stateMachine));
                return;
            }

            Vector2 direction = ((Vector2)targetWaypoint.position - (Vector2)enemy.transform.position).normalized;
            enemy.Rb.linearVelocity = direction * enemy.moveSpeed;

            enemy.LastLookDirection = direction;
            enemy.Anim.SetFloat("MoveX", direction.x);
            enemy.Anim.SetFloat("MoveY", direction.y);
        }
    }

    public override void FixedUpdate() { }

    public override void Exit()
    {
        enemy.Rb.linearVelocity = Vector2.zero;
    }
}