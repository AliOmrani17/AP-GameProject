using UnityEngine;

public class PlayerAttackState : PlayerBaseState
{
    private float attackTimer;
    private float attackDuration = 0.9f;

    public PlayerAttackState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Rb.linearVelocity = Vector2.zero;

        stateMachine.Anim.Play("Attack");

        attackTimer = attackDuration;
    }

    public override void Update()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0)
        {
            stateMachine.SwitchState(stateMachine.IdleState);
        }
    }

    public override void FixedUpdate() { }

    public override void Exit() { }
}