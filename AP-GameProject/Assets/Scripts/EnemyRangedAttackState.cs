using UnityEngine;

public class EnemyRangedAttackState : EnemyState
{
    private RangedEnemyBase rangedEnemy;
    private float attackTimer;
    private bool hasFired;

    public EnemyRangedAttackState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        rangedEnemy = enemy as RangedEnemyBase;
    }

    public override void Enter()
    {
        enemy.Rb.linearVelocity = Vector2.zero;
        enemy.Anim.Play("Attack");

        Transform target = enemy.GetTarget();
        if (target != null)
        {
            Vector2 direction = ((Vector2)target.position - (Vector2)enemy.transform.position).normalized;
            enemy.LastLookDirection = direction;
        }

        enemy.Anim.SetFloat("MoveX", enemy.LastLookDirection.x);
        enemy.Anim.SetFloat("MoveY", enemy.LastLookDirection.y);

        attackTimer = rangedEnemy.attackDuration;
        hasFired = false;
    }

    public override void Update()
    {
        attackTimer -= Time.deltaTime;

        if (!hasFired && attackTimer <= rangedEnemy.attackDuration / 2f)
        {
            Transform target = enemy.GetTarget();
            if (target != null)
            {
                rangedEnemy.FireArrow(target.position);
            }
            hasFired = true;
        }

        if (attackTimer <= 0)
        {
            stateMachine.ChangeState(new EnemyIdleState(enemy, stateMachine));
        }
    }

    public override void FixedUpdate() { }

    public override void Exit() { }
}