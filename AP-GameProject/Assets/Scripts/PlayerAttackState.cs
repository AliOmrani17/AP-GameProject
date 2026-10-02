using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackState : PlayerBaseState
{
    private PlayerStateMachine player;
    private float attackTimer;
    private bool hasSlashed;
    private bool hasPlayedSound;

    public PlayerAttackState(PlayerStateMachine player) : base(player)
    {
        this.player = player;
    }

    public override void Enter()
    {
        player.Rb.linearVelocity = Vector2.zero;
        player.Anim.Play("Attack");
        attackTimer = player.attackDuration;
        hasSlashed = false;
        hasPlayedSound = false;
    }

    public override void Update()
    {
        attackTimer -= Time.deltaTime;
        float elapsedTime = player.attackDuration - attackTimer;

        if (!hasPlayedSound && elapsedTime >= player.swordSoundDelay)
        {
            if (player.audioSource != null && player.swordSound != null)
            {
                player.audioSource.PlayOneShot(player.swordSound);
            }
            hasPlayedSound = true;
        }

        if (!hasSlashed && elapsedTime >= 0.2f)
        {
            PerformSwordSlash();
            hasSlashed = true;
        }

        if (attackTimer <= 0)
        {
            player.SwitchState(player.IdleState);
        }
    }

    private void PerformSwordSlash()
    {
        Vector2 attackPosition = (Vector2)player.transform.position + player.LastMovedDirection * player.attackOffset;
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(attackPosition, player.attackRadius);

        List<IDamageable> alreadyHitTargets = new List<IDamageable>();

        foreach (Collider2D collider in hitColliders)
        {
            IDamageable damageable = collider.GetComponent<IDamageable>();

            if (damageable != null && collider.gameObject != player.gameObject && !alreadyHitTargets.Contains(damageable))
            {
                PlayerStateMachine targetPlayer = collider.GetComponent<PlayerStateMachine>();
                if (targetPlayer != null && !PlayerStateMachine.IsPvPActive)
                {
                    continue;
                }

                EnemyBase enemy = collider.GetComponent<EnemyBase>();

                if (enemy != null)
                {
                    if (enemy.currentFloor == player.currentFloor)
                    {
                        damageable.TakeDamage(player.AttackDamage, player.transform);
                        alreadyHitTargets.Add(damageable);
                    }
                }
                else
                {
                    damageable.TakeDamage(player.AttackDamage, player.transform);
                    alreadyHitTargets.Add(damageable);
                }
            }
        }
    }

    public override void FixedUpdate() { }
    public override void Exit() { }
}