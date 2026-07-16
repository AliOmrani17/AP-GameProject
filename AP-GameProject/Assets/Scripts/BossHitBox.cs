using UnityEngine;

public class BossHitbox : MonoBehaviour, IDamageable
{
    public BossStateMachine boss;

    public void TakeDamage(int damageAmount)
    {
        if (boss != null)
        {
            boss.TakeDamage(damageAmount, null, false);
        }
    }

    public void TakeDamage(int damageAmount, Transform attacker)
    {
        if (boss != null)
        {
            boss.TakeDamage(damageAmount, attacker, false);
        }
    }

    public void TakeDamage(int damageAmount, bool isRanged)
    {
        if (boss != null)
        {
            boss.TakeDamage(damageAmount, null, isRanged);
        }
    }
}