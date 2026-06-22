using UnityEngine;

public class MeleeEnemyBase : EnemyBase
{
    [Header("Melee Settings")]
    public int meleeDamage = 10;

    protected override void Start()
    {
        base.Start(); // حتماً بگذار باشد تا کدهای کلاس پدر اجرا شوند

        // مقداردهی اولیه استیت ماشین با استیت تعقیب
        StateMachine.Initialize(new EnemyChaseState(this, StateMachine));
    }

    public virtual void PerformMeleeAttack()
    {
        Debug.Log(gameObject.name + " ضربه نزدیکزن زد!");
    }
}