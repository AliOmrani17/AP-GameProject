using UnityEngine;

public class EnemyChaseState : EnemyState
{
    public EnemyChaseState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void Enter()
    {
        enemy.Anim.Play("Walk");
    }

    public override void Update()
    {
        Transform target = enemy.GetTarget();

        if (target == null)
        {
            stateMachine.ChangeState(new EnemyIdleState(enemy, stateMachine));
            return;
        }

        PlayerStateMachine player = target.GetComponent<PlayerStateMachine>();
        if (player != null && player.isDead)
        {
            stateMachine.ChangeState(new EnemyIdleState(enemy, stateMachine));
            return;
        }

        Vector2 direction = ((Vector2)target.position - (Vector2)enemy.transform.position).normalized;
        enemy.LastLookDirection = direction;

        enemy.Anim.SetFloat("MoveX", direction.x);
        enemy.Anim.SetFloat("MoveY", direction.y);

        if (Vector2.Distance(enemy.transform.position, target.position) <= enemy.attackRadius)
        {
            stateMachine.ChangeState(new EnemyAttackState(enemy, stateMachine));
        }
    }

    public override void FixedUpdate()
    {
        Transform target = enemy.GetTarget();
        if (target != null)
        {
            float distance = Vector2.Distance(enemy.transform.position, target.position);
            if (distance > enemy.attackRadius)
            {
                Vector2 direction = ((Vector2)target.position - enemy.Rb.position).normalized;
                enemy.Rb.MovePosition(enemy.Rb.position + direction * enemy.moveSpeed * Time.fixedDeltaTime);
            }
        }
    }

    public override void Exit() { }
}