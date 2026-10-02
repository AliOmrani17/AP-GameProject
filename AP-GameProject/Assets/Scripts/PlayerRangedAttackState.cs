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

        // تنظیم فوری جهت آرچر به سمت موس قبل از اجرای انیمیشن شلیک
        if (player.playerType == PlayerStateMachine.PlayerType.Archer)
        {
            Vector2 mouseAim = player.GetMouseAimDirection();
            if (mouseAim != Vector2.zero)
            {
                player.LastMovedDirection = mouseAim;
                player.Anim.SetFloat("MoveX", mouseAim.x);
                player.Anim.SetFloat("MoveY", mouseAim.y);
            }
        }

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

        // ردیابی زنده و پیوسته نشانگر موس تا لحظه پرتاب تیر (چرخش بی‌وقفه کمان و انیمیشن آرچر به سمت موس)
        if (!hasShot && player.playerType == PlayerStateMachine.PlayerType.Archer)
        {
            Vector3 currentOrigin = player.arrowSpawnPoint != null
                ? player.arrowSpawnPoint.position
                : (player.transform.position + Vector3.up * 0.6f);

            Vector2 liveAim = player.GetMouseAimDirection(currentOrigin);
            if (liveAim != Vector2.zero)
            {
                player.LastMovedDirection = liveAim;
                player.Anim.SetFloat("MoveX", liveAim.x);
                player.Anim.SetFloat("MoveY", liveAim.y);
            }
        }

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

        Vector3 spawnPosition = player.arrowSpawnPoint != null
            ? player.arrowSpawnPoint.position
            : (player.transform.position + Vector3.up * 0.6f);

        // اگر آرچر است، جهت شلیک دقیقاً از نقطه اسپاون تیر به سمت نشانگر موس محاسبه می‌شود تا از روی خود موس عبور کند
        if (player.playerType == PlayerStateMachine.PlayerType.Archer)
        {
            Vector2 mouseAim = player.GetMouseAimDirection(spawnPosition);
            if (mouseAim != Vector2.zero)
            {
                player.LastMovedDirection = mouseAim;
                player.Anim.SetFloat("MoveX", mouseAim.x);
                player.Anim.SetFloat("MoveY", mouseAim.y);
            }
        }

        float baseAngle = Mathf.Atan2(player.LastMovedDirection.y, player.LastMovedDirection.x) * Mathf.Rad2Deg;

        if (player.isMultiShotActive)
        {
            // شلیک ۳ تیر همزمان در زوایای ۰، ۳۰ و ۳۰- درجه (همزمان و بدون فاصله زمانی)
            float[] angleOffsets = player.archerTripleShotAngles != null && player.archerTripleShotAngles.Length > 0
                ? player.archerTripleShotAngles
                : new float[] { -30f, 0f, 30f };

            foreach (float offset in angleOffsets)
            {
                Quaternion arrowRotation = Quaternion.AngleAxis(baseAngle + offset, Vector3.forward);
                GameObject arrowGo = Object.Instantiate(player.arrowPrefab, spawnPosition, arrowRotation);
                Arrow arrowScript = arrowGo.GetComponent<Arrow>();
                if (arrowScript != null)
                {
                    arrowScript.Setup(player.AttackDamage, player.currentFloor, player.gameObject);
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