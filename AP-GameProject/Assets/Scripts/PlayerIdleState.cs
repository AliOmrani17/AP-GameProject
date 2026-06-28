using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public PlayerIdleState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        // ۱. اجرای مستقیم بلند تریِ ایستادن بدون هیچ تاخیری
        stateMachine.Anim.Play("Idle");

        // ۲. تنظیم جهت نگاه انیمیشن بر اساس آخرین جهتی که بازیکن حرکت کرده است
        stateMachine.Anim.SetFloat("MoveX", stateMachine.LastMovedDirection.x);
        stateMachine.Anim.SetFloat("MoveY", stateMachine.LastMovedDirection.y);
    }

    public override void Update()
    {
        // ۳. اولویت اول: اگر دکمه حمله زده شد، فوراً برو به حالت حمله و از متد خارج شو
        if (stateMachine.AttackInput)
        {
            stateMachine.SwitchState(stateMachine.AttackState);
            return;
        }

        // ۴. اولویت دوم: اگر دکمه‌های حرکتی فشرده شدند، برو به حالت حرکت
        if (stateMachine.MoveInput != Vector2.zero)
        {
            stateMachine.SwitchState(stateMachine.MoveState);
        }
    }

    public override void FixedUpdate()
    {
        // ۵. صفر کردن مطلق سرعت فیزیکی برای جلوگیری از سُر خوردن کاراکتر هنگام ایستادن
        stateMachine.Rb.linearVelocity = Vector2.zero;
    }

    public override void Exit() { }
}