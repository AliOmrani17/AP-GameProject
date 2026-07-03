using UnityEngine;

public class RangedRetreatState : EnemyState
{
    private RangedEnemyBase rangedEnemy;

    public RangedRetreatState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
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

        if (distance > enemy.attackRadius + 1.5f)
        {
            stateMachine.ChangeState(new RangedChaseState(enemy, stateMachine));
            return;
        }

        Vector2 directionAway = ((Vector2)enemy.transform.position - (Vector2)target.position).normalized;

        enemy.Rb.linearVelocity = directionAway * (enemy.moveSpeed * 2f);

        enemy.LastLookDirection = directionAway;
        enemy.Anim.SetFloat("MoveX", directionAway.x);
        enemy.Anim.SetFloat("MoveY", directionAway.y);
    }

    public override void FixedUpdate() { }

    public override void Exit()
    {
        enemy.Rb.linearVelocity = Vector2.zero;
    }
}