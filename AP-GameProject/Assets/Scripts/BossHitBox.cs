using UnityEngine;

public class BossHitbox : MonoBehaviour, IDamageable
{
    public BossStateMachine boss;

    public void TakeDamage(int damageAmount)
    {
        if (boss != null) boss.TakeDamage(damageAmount, false);
    }

    public void TakeDamage(int damageAmount, bool isRanged)
    {
        if (boss != null) boss.TakeDamage(damageAmount, isRanged);
    }
}