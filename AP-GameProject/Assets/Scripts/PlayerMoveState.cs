using UnityEngine;

public class PlayerMoveState : PlayerBaseState
{
    public PlayerMoveState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Anim.Play("Walk");
    }

    public override void Update()
    {
        if (stateMachine.AttackInput)
        {
            stateMachine.SwitchState(stateMachine.AttackState);
            return;
        }

        if (stateMachine.MoveInput == Vector2.zero)
        {
            stateMachine.SwitchState(stateMachine.IdleState);
            return;
        }

        stateMachine.Anim.SetFloat("MoveX", stateMachine.MoveInput.x);
        stateMachine.Anim.SetFloat("MoveY", stateMachine.MoveInput.y);
    }

    public override void FixedUpdate()
    {
        stateMachine.Rb.MovePosition(stateMachine.Rb.position + stateMachine.MoveInput * stateMachine.moveSpeed * Time.fixedDeltaTime);
    }

    public override void Exit() { }
}