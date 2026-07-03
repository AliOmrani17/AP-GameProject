using UnityEngine;

public class RangedDashState : EnemyState
{
    private RangedEnemyBase rangedEnemy;
    private float dashTimer;
    private TrailRenderer trail; // برای افکت دش

    public RangedDashState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        rangedEnemy = enemy as RangedEnemyBase;
    }

    public override void Enter()
    {
        rangedEnemy.hasDashed = true; // دیگه هیچوقت نمیتونه دش بده
        dashTimer = rangedEnemy.dashDuration;

        // اگر افکت پارتیکل داشتی اسپاونش کن
        if (rangedEnemy.dashEffect != null)
        {
            Object.Instantiate(rangedEnemy.dashEffect, enemy.transform.position, Quaternion.identity);
        }

        // روشن کردن افکت تریل (اگه روی انمی گذاشته باشی)
        trail = enemy.GetComponent<TrailRenderer>();
        if (trail != null) trail.emitting = true;

        // پرتاب فقط به سمت راست
        enemy.Rb.linearVelocity = Vector2.right * rangedEnemy.dashSpeed;

        // تنظیم انیمیشن (نگاه به راست در حین فرار)
        enemy.LastLookDirection = Vector2.right;
        enemy.Anim.SetFloat("MoveX", 1f);
        enemy.Anim.SetFloat("MoveY", 0f);
    }

    public override void Update()
    {
        dashTimer -= Time.deltaTime;

        if (dashTimer <= 0)
        {
            // خاموش کردن افکت تریل
            if (trail != null) trail.emitting = false;

            // متوقف شدن و برگشت به حالت حمله
            enemy.Rb.linearVelocity = Vector2.zero;
            stateMachine.ChangeState(new EnemyRangedAttackState(enemy, stateMachine));
        }
    }

    public override void FixedUpdate() { }

    public override void Exit()
    {
        if (trail != null) trail.emitting = false;
    }
}