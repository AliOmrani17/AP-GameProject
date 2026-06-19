using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public PlayerIdleState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Anim.Play("Idle");
        stateMachine.Anim.SetFloat("MoveX", stateMachine.LastMovedDirection.x);
        stateMachine.Anim.SetFloat("MoveY", stateMachine.LastMovedDirection.y);
        stateMachine.Anim.SetFloat("Speed", 0f);
    }

    public override void Update()
    {
        if (stateMachine.AttackInput)
        {
            stateMachine.SwitchState(stateMachine.AttackState);
            return;
        }

        if (stateMachine.MoveInput != Vector2.zero)
        {
            stateMachine.SwitchState(stateMachine.MoveState);
        }
    }

    public override void FixedUpdate()
    {
        stateMachine.Rb.linearVelocity = Vector2.zero;
    }

    public override void Exit() { }
}