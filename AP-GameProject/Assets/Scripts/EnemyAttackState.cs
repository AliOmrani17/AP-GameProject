using UnityEngine;

public class EnemyAttackState : EnemyState
{
    private MeleeEnemyBase meleeEnemy;
    private float attackTimer;
    private bool hasPlayedSound;

    public EnemyAttackState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        meleeEnemy = enemy as MeleeEnemyBase;
    }

    public override void Enter()
    {
        enemy.Rb.linearVelocity = Vector2.zero;
        enemy.Anim.Play("Attack");
        hasPlayedSound = false;

        Transform target = enemy.GetTarget();
        if (target != null)
        {
            Vector2 direction = ((Vector2)target.position - (Vector2)enemy.transform.position).normalized;
            enemy.LastLookDirection = direction;
        }

        enemy.Anim.SetFloat("MoveX", enemy.LastLookDirection.x);
        enemy.Anim.SetFloat("MoveY", enemy.LastLookDirection.y);

        attackTimer = meleeEnemy.attackDuration;

        if (target != null)
            meleeEnemy.PerformMeleeAttack();
    }

    public override void Update()
    {
        attackTimer -= Time.deltaTime;
        float elapsedTime = meleeEnemy.attackDuration - attackTimer;

        if (!hasPlayedSound && elapsedTime >= meleeEnemy.enemySwordSoundDelay)
        {
            if (meleeEnemy.audioSource != null && meleeEnemy.enemySwordSound != null)
            {
                meleeEnemy.audioSource.PlayOneShot(meleeEnemy.enemySwordSound);
            }
            hasPlayedSound = true;
        }

        if (attackTimer <= 0)
        {
            stateMachine.ChangeState(new EnemyIdleState(enemy, stateMachine));
        }
    }

    public override void FixedUpdate() { }
    public override void Exit() { }
}