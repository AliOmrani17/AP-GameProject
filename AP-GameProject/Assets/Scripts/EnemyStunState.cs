using UnityEngine;

public class EnemyStunState : EnemyState
{
    private float stunDuration;
    private float timer;
    private Vector2 initialKnockback;

    public EnemyStunState(EnemyBase enemy, EnemyStateMachine stateMachine, float duration = 1.0f, Vector2 knockback = default) 
        : base(enemy, stateMachine)
    {
        this.stunDuration = duration;
        this.initialKnockback = knockback;
    }

    public override void Enter()
    {
        timer = stunDuration;

        // پخش انیمیشن درجا و تنظیم رنگ زرد/گیجی
        if (enemy.Anim != null)
        {
            enemy.Anim.Play("Walk");
            enemy.Anim.SetFloat("MoveX", 0);
            enemy.Anim.SetFloat("MoveY", 0);
        }

        if (enemy.Sr != null)
        {
            enemy.Sr.color = new Color(1f, 0.92f, 0.25f, 1f); // رنگ طلایی/گیج
        }

        // اعمال پرتاب به عقب اولیه سنگین
        if (initialKnockback != Vector2.zero && enemy.Rb != null)
        {
            enemy.Rb.linearVelocity = initialKnockback;
        }
    }

    public override void Update()
    {
        timer -= Time.deltaTime;

        // افکت لرزش و سرگیجه (Wobble سرگیجه)
        if (enemy.Sr != null)
        {
            float wobbleAngle = Mathf.Sin(Time.time * 25f) * 7f;
            enemy.Sr.transform.localRotation = Quaternion.Euler(0, 0, wobbleAngle);
        }

        if (timer <= 0f)
        {
            if (enemy.GetTarget() != null)
            {
                stateMachine.ChangeState(new EnemyChaseState(enemy, stateMachine));
            }
            else
            {
                stateMachine.ChangeState(new EnemyIdleState(enemy, stateMachine));
            }
        }
    }

    public override void FixedUpdate()
    {
        // اصطکاک و کاهش تدریجی نیروی ناک‌بک
        if (enemy.Rb != null)
        {
            enemy.Rb.linearVelocity = Vector2.Lerp(enemy.Rb.linearVelocity, Vector2.zero, Time.fixedDeltaTime * 5f);
        }
    }

    public override void Exit()
    {
        if (enemy.Sr != null)
        {
            enemy.Sr.color = Color.white;
            enemy.Sr.transform.localRotation = Quaternion.identity;
        }

        if (enemy.Rb != null)
        {
            enemy.Rb.linearVelocity = Vector2.zero;
        }
    }
}
