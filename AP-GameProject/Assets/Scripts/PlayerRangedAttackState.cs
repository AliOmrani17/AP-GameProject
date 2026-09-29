using UnityEngine;

public class PlayerRangedAttackState : PlayerBaseState
{
    private PlayerStateMachine player;
    private float attackTimer;
    private bool hasShot;
    private bool hasPlayedSound;

    public PlayerRangedAttackState(PlayerStateMachine player) : base(player)
    {
        this.player = player;
    }

    public override void Enter()
    {
        player.Rb.linearVelocity = Vector2.zero;
        player.Anim.Play("Attack");
        attackTimer = Mathf.Max(player.attackDuration, player.shootDelay + 0.1f);
        hasShot = false;
        hasPlayedSound = false;
    }

    public override void Update()
    {
        attackTimer -= Time.deltaTime;
        float elapsedTime = player.attackDuration - attackTimer;

        if (!hasPlayedSound && elapsedTime >= player.bowSoundDelay)
        {
            if (player.audioSource != null && player.bowSound != null)
            {
                player.audioSource.PlayOneShot(player.bowSound);
            }
            hasPlayedSound = true;
        }

        if (!hasShot && elapsedTime >= player.shootDelay)
        {
            ShootArrow();
            hasShot = true;
        }

        if (attackTimer <= 0)
        {
            player.SwitchState(player.IdleState);
        }
    }

    private void ShootArrow()
    {
        if (player.arrowPrefab == null) return;

        Vector3 spawnPosition = player.transform.position;

        if (player.arrowSpawnPoint != null)
        {
            spawnPosition = player.arrowSpawnPoint.position;
        }

        float angle = Mathf.Atan2(player.LastMovedDirection.y, player.LastMovedDirection.x) * Mathf.Rad2Deg;
        Quaternion arrowRotation = Quaternion.AngleAxis(angle, Vector3.forward);

        GameObject arrowGo = Object.Instantiate(player.arrowPrefab, spawnPosition, arrowRotation);

        Arrow arrowScript = arrowGo.GetComponent<Arrow>();
        if (arrowScript != null)
        {
            arrowScript.Setup(player.AttackDamage, player.currentFloor, player.gameObject);
        }
    }

    public override void FixedUpdate() { }
    public override void Exit() { }
}