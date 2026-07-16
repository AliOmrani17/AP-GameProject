using UnityEngine;

public interface IDamageable
{
    void TakeDamage(int damageAmount);

    void TakeDamage(int damageAmount, Transform attacker);
}