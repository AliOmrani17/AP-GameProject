using UnityEngine;

public class EnemyHitState : EnemyState
{
    private float hitTimer;

    public EnemyHitState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void Enter()
    {
        enemy.Anim.Play("Hit");

        enemy.Anim.SetFloat("MoveX", enemy.LastLookDirection.x);
        enemy.Anim.SetFloat("MoveY", enemy.LastLookDirection.y);

        enemy.Sr.color = Color.red;

        hitTimer = enemy.hitStunDuration;
    }

    public override void Update()
    {
        hitTimer -= Time.deltaTime;

        if (hitTimer <= 0)
        {
            stateMachine.ChangeState(new EnemyIdleState(enemy, stateMachine));
        }
    }

    public override void FixedUpdate() { }

    public override void Exit()
    {
        enemy.Sr.color = Color.white;
    }
}