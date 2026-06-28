using UnityEngine;

public class EnemyHitState : EnemyState
{
    private float walkTimer;
    private float flashTimer;
    private const float FLASH_DURATION = 0.15f; // مدت زمان چشمک زدن قرمز

    private float knockbackDelayTimer;
    private bool knockbackApplied;

    private Vector2 shooterPos;
    private Vector2 moveDirection;
    private bool isArrowHit;

    // سازنده ضربه نزدیک (میلی)
    public EnemyHitState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        this.shooterPos = (Vector2)enemy.transform.position;
        this.isArrowHit = false;
    }

    // سازنده ضربه تیر
    public EnemyHitState(EnemyBase enemy, EnemyStateMachine stateMachine, Vector2 shooterPosition) : base(enemy, stateMachine)
    {
        this.shooterPos = shooterPosition;
        this.isArrowHit = true;
    }

    public override void Enter()
    {
        enemy.Anim.Play("Walk");

        if (!isArrowHit)
        {
            enemy.Rb.linearVelocity = Vector2.zero;

            // 🔴 مقداردهی تاخیر دقیقاً از متغیر اینسپکتور (مثلاً 0.2)
            knockbackDelayTimer = enemy.knockbackDelay;
            knockbackApplied = false;

            enemy.Anim.SetFloat("MoveX", enemy.LastLookDirection.x);
            enemy.Anim.SetFloat("MoveY", enemy.LastLookDirection.y);

            // 🔴 زمان کل استیت = تاخیر پرتاب + مدت زمان شوک (هر دو از اینسپکتور)
            walkTimer = enemy.knockbackDelay + enemy.hitStunDuration;
        }
        else
        {
            enemy.Sr.color = Color.red;
            flashTimer = FLASH_DURATION;

            moveDirection = (shooterPos - (Vector2)enemy.transform.position).normalized;
            enemy.LastLookDirection = moveDirection;

            enemy.Anim.SetFloat("MoveX", moveDirection.x);
            enemy.Anim.SetFloat("MoveY", moveDirection.y);

            walkTimer = enemy.arrowChaseDistance / enemy.moveSpeed;
        }
    }

    public override void Update()
    {
        walkTimer -= Time.deltaTime;

        if (flashTimer > 0)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0)
            {
                enemy.Sr.color = Color.white;
            }
        }

        // منطق تاخیر پرتاب برای ضربه شمشیر
        if (!isArrowHit && !knockbackApplied)
        {
            knockbackDelayTimer -= Time.deltaTime;
            if (knockbackDelayTimer <= 0)
            {
                knockbackApplied = true;

                enemy.Sr.color = Color.red;
                flashTimer = FLASH_DURATION;

                Vector2 knockbackDirection = -enemy.LastLookDirection;
                if (enemy.GetTarget() != null)
                {
                    knockbackDirection = ((Vector2)enemy.transform.position - (Vector2)enemy.GetTarget().position).normalized;
                }

                // 🔴 تنظیم قدرت پرتاب دقیقاً بر اساس متغیر Knockback Force اینسپکتور
                enemy.Rb.linearVelocity = knockbackDirection * enemy.knockbackForce;
            }
        }

        if (isArrowHit)
        {
            if (enemy.GetTarget() != null)
            {
                stateMachine.ChangeState(new EnemyChaseState(enemy, stateMachine));
                return;
            }
        }

        if (walkTimer <= 0)
        {
            stateMachine.ChangeState(new EnemyIdleState(enemy, stateMachine));
        }
    }

    public override void FixedUpdate()
    {
        if (isArrowHit)
        {
            enemy.Rb.linearVelocity = moveDirection * enemy.moveSpeed;
        }
    }

    public override void Exit()
    {
        enemy.Sr.color = Color.white;
        enemy.Rb.linearVelocity = Vector2.zero;
    }
}