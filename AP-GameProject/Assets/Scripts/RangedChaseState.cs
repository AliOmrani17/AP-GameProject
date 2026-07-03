using UnityEngine;

public class RangedChaseState : EnemyState
{
    private RangedEnemyBase rangedEnemy;

    public RangedChaseState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        rangedEnemy = enemy as RangedEnemyBase;
    }

    public override void Enter()
    {
        enemy.Anim.Play("Walk");
    }

    public override void Update()
    {
        Transform target = enemy.GetTarget();
        if (target == null)
        {
            rangedEnemy.isRelentless = false;
            stateMachine.ChangeState(new RangedPatrolState(enemy, stateMachine));
            return;
        }

        float distance = Vector2.Distance(enemy.transform.position, target.position);

        // ۱. اولویت اول: پلیر خیلی نزدیکه (دایره قرمز) -> فرار کن!
        if (distance <= enemy.attackRadius && !rangedEnemy.hasDashed)
        {
            stateMachine.ChangeState(new RangedDashState(enemy, stateMachine));
            return;
        }

        // ۲. اولویت دوم: پلیر توی دایره زرده
        if (distance <= enemy.detectionRadius)
        {
            // آیا زمان کافی از شلیک قبلی گذشته؟
            if (Time.time >= rangedEnemy.lastAttackTime + rangedEnemy.attackCooldown)
            {
                stateMachine.ChangeState(new EnemyRangedAttackState(enemy, stateMachine));
            }
            else
            {
                // توقف و انتظار برای شارژ شدن تیر
                enemy.Rb.linearVelocity = Vector2.zero;

                // فقط نگاهش می‌کنه و آیدل می‌مونه
                Vector2 lookDir = ((Vector2)target.position - (Vector2)enemy.transform.position).normalized;
                enemy.LastLookDirection = lookDir;
                enemy.Anim.SetFloat("MoveX", lookDir.x);
                enemy.Anim.SetFloat("MoveY", lookDir.y);
                enemy.Anim.Play("Idle");
            }
            return;
        }

        // ۳. اولویت سوم: پلیر دوره -> بدو دنبالش
        Vector2 direction = ((Vector2)target.position - (Vector2)enemy.transform.position).normalized;
        enemy.Rb.linearVelocity = direction * enemy.moveSpeed;
        enemy.LastLookDirection = direction;
        enemy.Anim.SetFloat("MoveX", direction.x);
        enemy.Anim.SetFloat("MoveY", direction.y);
        enemy.Anim.Play("Move");
    }

    public override void FixedUpdate() { }

    public override void Exit()
    {
        enemy.Rb.linearVelocity = Vector2.zero;
    }
}