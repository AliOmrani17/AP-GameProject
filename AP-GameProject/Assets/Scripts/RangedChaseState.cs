using UnityEngine;

public class RangedChaseState : EnemyState
{
    private RangedEnemyBase rangedEnemy;

    public RangedChaseState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        rangedEnemy = enemy as RangedEnemyBase;
    }

    public override void Enter()
    {
        enemy.Anim.Play("Walk");
    }

    public override void Update()
    {
        Transform target = enemy.GetTarget();
        if (target == null)
        {
            stateMachine.ChangeState(new RangedPatrolState(enemy, stateMachine));
            return;
        }

        float distance = Vector2.Distance(enemy.transform.position, target.position);

        if (distance <= enemy.attackRadius)
        {
            if (!rangedEnemy.hasDashed)
            {
                stateMachine.ChangeState(new RangedDashState(enemy, stateMachine));
            }
            else
            {
                stateMachine.ChangeState(new RangedRetreatState(enemy, stateMachine));
            }
            return;
        }

        if (distance <= enemy.detectionRadius)
        {
            if (Time.time >= rangedEnemy.lastAttackTime + rangedEnemy.attackCooldown)
            {
                stateMachine.ChangeState(new EnemyRangedAttackState(enemy, stateMachine));
            }
            else
            {
                enemy.Rb.linearVelocity = Vector2.zero;

                Vector2 lookDir = ((Vector2)target.position - (Vector2)enemy.transform.position).normalized;
                enemy.LastLookDirection = lookDir;
                enemy.Anim.SetFloat("MoveX", lookDir.x);
                enemy.Anim.SetFloat("MoveY", lookDir.y);
                enemy.Anim.Play("Idle");
            }
            return;
        }

        Vector2 direction = ((Vector2)target.position - (Vector2)enemy.transform.position).normalized;
        enemy.Rb.linearVelocity = direction * enemy.moveSpeed;
        enemy.LastLookDirection = direction;
        enemy.Anim.SetFloat("MoveX", direction.x);
        enemy.Anim.SetFloat("MoveY", direction.y);
        enemy.Anim.Play("Walk");
    }

    public override void FixedUpdate() { }

    public override void Exit()
    {
        enemy.Rb.linearVelocity = Vector2.zero;
    }
}