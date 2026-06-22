using UnityEngine;

public class EnemyChaseState : EnemyState
{
    private EnemyBase enemy;

    // کانستراکتور کلاس که دشمن و استیت ماشین را به کلاس پدر (EnemyState) پاس می‌دهد
    public EnemyChaseState(EnemyBase enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();

        // وقتی وارد استیت تعقیب شد، انیمیشن حرکت را روشن می‌کند
        if (enemy.Anim != null)
        {
            enemy.Anim.SetBool("isMoving", true);
        }
    }

    public override void Update()
    {
        base.Update();

        Transform target = enemy.GetTarget();

        // ۱. اگر پلیر از محدوده دید خارج شد یا طبقه‌اش عوض شد، انمی متوقف می‌شود
        if (target == null)
        {
            enemy.Rb.linearVelocity = Vector2.zero; // متوقف کردن فیزیکی انمی در یونیتی 6
            return;
        }

        // ۲. چرخش هوشمند ظاهر انمی (Flip) بدون اینکه سایز و اسکیل اصلی‌اش خراب شود
        float originalXScale = Mathf.Abs(enemy.transform.localScale.x);
        float originalYScale = enemy.transform.localScale.y;
        float originalZScale = enemy.transform.localScale.z;

        if (target.position.x > enemy.transform.position.x)
        {
            enemy.transform.localScale = new Vector3(originalXScale, originalYScale, originalZScale);
        }
        else if (target.position.x < enemy.transform.position.x)
        {
            enemy.transform.localScale = new Vector3(-originalXScale, originalYScale, originalZScale);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        Transform target = enemy.GetTarget();
        if (target != null)
        {
            float distance = Vector2.Distance(enemy.transform.position, target.position);

            // ۳. جلوگیری از لرزش: فقط اگر فاصله‌اش بیشتر از فاصله حمله بود حرکت کند
            if (distance > enemy.attackRadius)
            {
                Vector2 direction = ((Vector2)target.position - enemy.Rb.position).normalized;
                enemy.Rb.MovePosition(enemy.Rb.position + direction * enemy.moveSpeed * Time.fixedDeltaTime);
            }
            else
            {
                // اگر به پلیر چسبیده بود، سرعتش را صفر کن تا لرزش (Jitter) ایجاد نشود
                enemy.Rb.linearVelocity = Vector2.zero;
            }
        }
    }

    public override void Exit()
    {
        base.Exit();

        // وقتی از این استیت خارج شد، انیمیشن حرکت را خاموش می‌کند
        if (enemy.Anim != null)
        {
            enemy.Anim.SetBool("isMoving", false);
        }
    }
}