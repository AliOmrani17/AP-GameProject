using UnityEngine;

public class PlayerCutsceneState : PlayerBaseState
{
    private Vector3 lastPosition;
    private bool isPlayingCustomAnim = false;

    public PlayerCutsceneState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        lastPosition = stateMachine.transform.position;
        stateMachine.Rb.linearVelocity = Vector2.zero;
        isPlayingCustomAnim = false;
        stateMachine.Anim.Play("Idle");
    }

    public void PlayCustomAnimation(string animName)
    {
        isPlayingCustomAnim = true;
        stateMachine.Anim.Play(animName);
    }

    public override void Update()
    {
        Vector3 currentPosition = stateMachine.transform.position;
        Vector3 direction = (currentPosition - lastPosition).normalized;

        if (direction.sqrMagnitude > 0.001f)
        {
            isPlayingCustomAnim = false;

            stateMachine.Anim.Play("Walk");
            stateMachine.Anim.SetFloat("MoveX", direction.x);
            stateMachine.Anim.SetFloat("MoveY", direction.y);

            stateMachine.LastMovedDirection = direction;
        }
        else if (!isPlayingCustomAnim)
        {
            stateMachine.Anim.Play("Idle");
            stateMachine.Anim.SetFloat("MoveX", stateMachine.LastMovedDirection.x);
            stateMachine.Anim.SetFloat("MoveY", stateMachine.LastMovedDirection.y);
        }

        lastPosition = currentPosition;
    }

    public override void FixedUpdate()
    {
        stateMachine.Rb.linearVelocity = Vector2.zero;
    }

    public override void Exit()
    {
        isPlayingCustomAnim = false;
    }
}