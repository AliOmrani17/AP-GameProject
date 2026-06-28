using UnityEngine;

public abstract class EnemyState
{
    protected EnemyBase enemy;
    protected EnemyStateMachine stateMachine;

    public EnemyState(EnemyBase enemy, EnemyStateMachine stateMachine)
    {
        this.enemy = enemy;
        this.stateMachine = stateMachine;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void FixedUpdate();
    public abstract void Exit();
}