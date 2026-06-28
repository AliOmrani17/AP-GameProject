using UnityEngine;

public class PlayerMoveState : PlayerBaseState
{
    public PlayerMoveState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        // ۱. اجرای مستقیم بلند تریِ راه رفتن به محض ورود به استیت
        stateMachine.Anim.Play("Walk");
    }

    public override void Update()
    {
        // ۲. اولویت اول: اگر دکمه حمله زده شد، حرکت را کات کن و فوراً شمشیر بزن
        if (stateMachine.AttackInput)
        {
            stateMachine.SwitchState(stateMachine.AttackState);
            return;
        }

        // ۳. اولویت دوم: اگر بازیکن دستش را از روی دکمه‌ها برداشت، فوراً برو به حالت ایستاده
        if (stateMachine.MoveInput == Vector2.zero)
        {
            stateMachine.SwitchState(stateMachine.IdleState);
            return; // با این کار مطمئن می‌شویم کدهای پایین‌تر در فریم توقف اجرا نمی‌شوند
        }

        // ۴. تنظیم پارامترهای جهت برای بلند تریِ Walk بر اساس دکمه‌های فشرده شده
        stateMachine.Anim.SetFloat("MoveX", stateMachine.MoveInput.x);
        stateMachine.Anim.SetFloat("MoveY", stateMachine.MoveInput.y);
    }

    public override void FixedUpdate()
    {
        // ۵. جابه‌جایی فیزیکی و نرم کاراکتر روی مپ بر اساس سرعت تنظیم شده
        stateMachine.Rb.MovePosition(stateMachine.Rb.position + stateMachine.MoveInput * stateMachine.moveSpeed * Time.fixedDeltaTime);
    }

    public override void Exit() { }
}