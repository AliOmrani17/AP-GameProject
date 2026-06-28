using UnityEngine;

public class EnemyIdleState : EnemyState
{
    public EnemyIdleState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void Enter()
    {
        enemy.Anim.Play("Idle");
        enemy.Anim.SetFloat("MoveX", enemy.LastLookDirection.x);
        enemy.Anim.SetFloat("MoveY", enemy.LastLookDirection.y);
    }

    public override void Update()
    {
        if (enemy.GetTarget() != null)
        {
            stateMachine.ChangeState(new EnemyChaseState(enemy, stateMachine));
        }
    }

    public override void FixedUpdate()
    {
        enemy.Rb.linearVelocity = Vector2.zero;
    }

    public override void Exit() { }
}
