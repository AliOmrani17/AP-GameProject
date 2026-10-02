using UnityEngine;

public class PlayerRangedAttackState : PlayerBaseState
{
    private PlayerStateMachine player;
    private float attackTimer;
    private bool hasShot;
    private bool hasPlayedSound;

    private float totalDuration;

    public PlayerRangedAttackState(PlayerStateMachine player) : base(player)
    {
        this.player = player;
    }

    public override void Enter()
    {
        player.Rb.linearVelocity = Vector2.zero;
        player.Anim.Play("Attack");
        totalDuration = Mathf.Max(player.attackDuration, player.shootDelay + 0.1f);
        attackTimer = totalDuration;
        hasShot = false;
        hasPlayedSound = false;
    }

    public override void Update()
    {
        attackTimer -= Time.deltaTime;
        float elapsedTime = totalDuration - attackTimer;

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

        float baseAngle = Mathf.Atan2(player.LastMovedDirection.y, player.LastMovedDirection.x) * Mathf.Rad2Deg;

        if (player.isMultiShotActive)
        {
            float[] angleOffsets = new float[] { -15f, 0f, 15f };
            foreach (float offset in angleOffsets)
            {
                Quaternion arrowRotation = Quaternion.AngleAxis(baseAngle + offset, Vector3.forward);
                GameObject arrowGo = Object.Instantiate(player.arrowPrefab, spawnPosition, arrowRotation);
                Arrow arrowScript = arrowGo.GetComponent<Arrow>();
                if (arrowScript != null)
                {
                    arrowScript.Setup((int)(player.AttackDamage * 0.9f), player.currentFloor, player.gameObject);
                }
            }
            player.isMultiShotActive = false;
        }
        else
        {
            Quaternion arrowRotation = Quaternion.AngleAxis(baseAngle, Vector3.forward);
            GameObject arrowGo = Object.Instantiate(player.arrowPrefab, spawnPosition, arrowRotation);
            Arrow arrowScript = arrowGo.GetComponent<Arrow>();
            if (arrowScript != null)
            {
                arrowScript.Setup(player.AttackDamage, player.currentFloor, player.gameObject);
            }
        }
    }

    public override void FixedUpdate() { }
    public override void Exit() { }
}