using UnityEngine;

public class EnemyRangedAttackState : EnemyState
{
    private RangedEnemyBase rangedEnemy;
    private float attackTimer;
    private bool hasFired;
    private bool hasPlayedSound; // اضافه شدن کنترل‌کننده صدا

    public EnemyRangedAttackState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        rangedEnemy = enemy as RangedEnemyBase;
    }

    public override void Enter()
    {
        enemy.Rb.linearVelocity = Vector2.zero;
        enemy.Anim.Play("Attack");

        UpdateLookDirection();

        attackTimer = rangedEnemy.attackDuration;
        hasFired = false;
        hasPlayedSound = false; // ریست کردن در ابتدای هر حمله

        rangedEnemy.lastAttackTime = Time.time;
    }

    public override void Update()
    {
        Transform target = enemy.GetTarget();
        if (target == null)
        {
            stateMachine.ChangeState(new RangedChaseState(enemy, stateMachine));
            return;
        }

        float distance = Vector2.Distance(enemy.transform.position, target.position);
        if (distance <= enemy.attackRadius && !rangedEnemy.hasDashed)
        {
            stateMachine.ChangeState(new RangedDashState(enemy, stateMachine));
            return;
        }

        UpdateLookDirection();

        attackTimer -= Time.deltaTime;
        float elapsedTime = rangedEnemy.attackDuration - attackTimer; // محاسبه زمان سپری شده از انیمیشن

        // منطق پخش صدای شلیک با تاخیر
        if (!hasPlayedSound && elapsedTime >= rangedEnemy.enemyBowSoundDelay)
        {
            if (rangedEnemy.audioSource != null && rangedEnemy.enemyBowSound != null)
            {
                rangedEnemy.audioSource.PlayOneShot(rangedEnemy.enemyBowSound);
            }
            hasPlayedSound = true;
        }

        if (!hasFired && attackTimer <= rangedEnemy.attackDuration / 2f)
        {
            rangedEnemy.FireArrow(target.position);
            hasFired = true;
        }

        if (attackTimer <= 0)
        {
            stateMachine.ChangeState(new RangedChaseState(enemy, stateMachine));
        }
    }

    private void UpdateLookDirection()
    {
        Transform target = enemy.GetTarget();
        if (target != null)
        {
            Vector2 direction = ((Vector2)target.position - (Vector2)enemy.transform.position).normalized;
            enemy.LastLookDirection = direction;
            enemy.Anim.SetFloat("MoveX", enemy.LastLookDirection.x);
            enemy.Anim.SetFloat("MoveY", enemy.LastLookDirection.y);
        }
    }

    public override void FixedUpdate() { }
    public override void Exit() { }
}