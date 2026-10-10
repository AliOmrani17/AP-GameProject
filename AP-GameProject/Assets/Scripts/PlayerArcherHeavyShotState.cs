using UnityEngine;

/// <summary>
/// استیت شلیک سنگین و شارژشده باد برای آرچر (مهارت دوم آرچر):
/// ۱. انیمیشن کشیدن کمان کندتر و سنگین‌تر اجرا می‌شود (Anim.speed = 0.48f)
/// ۲. هاله چرخان باد و مکش هوا در حین کشیدن کمان اطراف آرچر پدیدار می‌شود
/// ۳. در لحظه شلیک کل نوار استامینا مصرف شده و روی ۰ قرار می‌گیرد
/// ۴. افکت فوران تندباد (Muzzle Burst) در نقطه پرتاب و شلیک تیر جدید HeavyArrow
/// ۵. بازگشت امن سرعت انیمیشن به ۱.۰ پس از اتمام استیت
/// </summary>
public class PlayerArcherHeavyShotState : PlayerBaseState
{
    private PlayerStateMachine player;
    private float attackTimer;
    private bool hasShot;
    private float totalDuration;
    private float shootDelay;
    private GameObject chargeAura;

    public PlayerArcherHeavyShotState(PlayerStateMachine player) : base(player)
    {
        this.player = player;
    }

    public override void Enter()
    {
        player.Rb.linearVelocity = Vector2.zero;

        // تنظیم فوری جهت آرچر به سمت موقعیت موس
        Vector2 mouseAim = player.GetMouseAimDirection();
        if (mouseAim != Vector2.zero)
        {
            player.LastMovedDirection = mouseAim;
            player.Anim.SetFloat("MoveX", mouseAim.x);
            player.Anim.SetFloat("MoveY", mouseAim.y);
        }

        // اجرای انیمیشن حمله با سرعت کندتر و سنگین‌تر
        player.Anim.Play("Attack");
        float animSpeed = Mathf.Clamp(player.archerHeavyShotAnimSpeed, 0.2f, 1f);
        player.Anim.speed = animSpeed;

        // محاسبه مدت زمان شلیک و پایان بر اساس سرعت انیمیشن
        shootDelay = player.archerHeavyShootDelay > 0 ? player.archerHeavyShootDelay : (player.shootDelay / animSpeed);
        totalDuration = player.archerHeavyShotDuration > 0 ? player.archerHeavyShotDuration : (shootDelay + 0.5f);
        attackTimer = totalDuration;
        hasShot = false;

        // ایجاد هاله گردباد باد در حین کشیدن کمان
        chargeAura = WindEffectsHelper.CreateChargeAura(player.transform, Vector3.up * 0.4f);
    }

    public override void Update()
    {
        attackTimer -= Time.deltaTime;
        float elapsedTime = totalDuration - attackTimer;

        // ردیابی زنده و پیوسته نشانگر موس تا لحظه رهاسازی تیر
        if (!hasShot)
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

            // به‌روزرسانی موقعیت نوک کمان و شدت شارژ هاله مکش باد
            if (chargeAura != null)
            {
                float chargeRatio = Mathf.Clamp01(elapsedTime / Mathf.Max(0.1f, shootDelay));
                WindBowChargeController chargeCtrl = chargeAura.GetComponent<WindBowChargeController>();
                if (chargeCtrl != null)
                {
                    chargeCtrl.UpdateCharge(currentOrigin, player.LastMovedDirection, chargeRatio);
                }
            }
        }



        // لحظه شلیک تیر سنگین باد
        if (!hasShot && elapsedTime >= shootDelay)
        {
            ShootHeavyArrow();
            hasShot = true;

            // حذف هاله شارژ به محض رهاسازی تیر
            if (chargeAura != null)
            {
                Object.Destroy(chargeAura);
                chargeAura = null;
            }
        }

        // پایان انیمیشن و بازگشت به حالت ایستاده
        if (attackTimer <= 0)
        {
            player.SwitchState(player.IdleState);
        }
    }

    private void ShootHeavyArrow()
    {
        // نکته مهم طبق درخواست کاربر: کل نوار استامینا با این ضربه مصرف می‌شود (مگر اینکه استامینا نامحدود باشد)
        if (!PlayerStateMachine.infiniteStamina)
        {
            player.currentStamina = 0f;
        }

        Vector3 spawnPosition = player.arrowSpawnPoint != null
            ? player.arrowSpawnPoint.position
            : (player.transform.position + Vector3.up * 0.6f);

        Vector2 mouseAim = player.GetMouseAimDirection(spawnPosition);
        if (mouseAim != Vector2.zero)
        {
            player.LastMovedDirection = mouseAim;
            player.Anim.SetFloat("MoveX", mouseAim.x);
            player.Anim.SetFloat("MoveY", mouseAim.y);
        }

        float baseAngle = Mathf.Atan2(player.LastMovedDirection.y, player.LastMovedDirection.x) * Mathf.Rad2Deg;
        Quaternion arrowRotation = Quaternion.AngleAxis(baseAngle, Vector3.forward);

        // ۱. ایجاد افکت فوران تندباد در نقطه اسپان (Muzzle Wind Burst)
        WindEffectsHelper.SpawnMuzzleBurst(spawnPosition, player.LastMovedDirection);

        // ۲. لرزش دوربین برای ضربه پرقدرت
        if (DynamicSplitScreen.Instance != null)
        {
            DynamicSplitScreen.Instance.ShakeCameraForPlayer(player.playerType);
        }

        // ۳. ساخت یا نمونه‌برداری تیر سنگین جدید (HeavyArrow)
        GameObject arrowPrefab = player.heavyArrowPrefab != null
            ? player.heavyArrowPrefab
            : Resources.Load<GameObject>("HeavyArrow");

        GameObject arrowGo = null;
        if (arrowPrefab != null)
        {
            arrowGo = Object.Instantiate(arrowPrefab, spawnPosition, arrowRotation);
        }
        else
        {
            arrowGo = HeavyArrow.CreateRuntimeHeavyArrow(spawnPosition, arrowRotation);
        }

        HeavyArrow heavyArrowScript = arrowGo.GetComponent<HeavyArrow>();
        if (heavyArrowScript != null)
        {
            heavyArrowScript.Setup(player.AttackDamage, player.currentFloor, player.gameObject, player.playerType);
        }

        // پخش فقط یکبار صدای تیر در لحظه شلیک به صورت کشیده‌تر و سنگین‌تر
        if (player.audioSource != null && player.bowSound != null)
        {
            WindEffectsHelper.PlayElongatedShotSound(player.audioSource, player.bowSound, 0.78f);
        }
    }

    public override void FixedUpdate() { }

    public override void Exit()
    {
        // بازگرداندن ۱۰۰٪ قطعی سرعت انیماتور به حالت عادی
        if (player.Anim != null)
        {
            player.Anim.speed = 1.0f;
        }

        if (chargeAura != null)
        {
            Object.Destroy(chargeAura);
            chargeAura = null;
        }
    }
}
