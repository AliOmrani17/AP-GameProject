using UnityEngine;

public class MeleeEnemyBase : EnemyBase
{
    [Header("Melee Settings")]
    public int meleeDamage = 10;
    public float attackDuration = 0.9f;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip enemySwordSound;
    public float enemySwordSoundDelay = 0.3f;

    protected override void Start()
    {
        base.Start();
        StateMachine.Initialize(new EnemyIdleState(this, StateMachine));
    }

    public virtual void PerformMeleeAttack()
    {
        Transform target = GetTarget();
        if (target != null)
        {
            PlayerStateMachine player = target.GetComponent<PlayerStateMachine>();
            if (player != null)
            {
                player.TakeDamage(meleeDamage);
            }
        }
    }
}