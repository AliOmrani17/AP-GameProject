using System.Collections.Generic;
using UnityEngine;

public class PlayerKnightChargeState : PlayerBaseState
{
    private Vector2 chargeDirection;
    private float chargeDuration;
    private float chargeSpeed;
    private float timer;

    private float frameTimer;
    private int currentFrameIndex = 0;
    private const float FRAME_RATE = 0.075f; // سرعت تغییر فریم‌ها برای لوپ روان دویدن با سپر

    private Sprite[] downFrames;
    private Sprite[] upFrames;
    private Sprite[] leftFrames;
    private Sprite[] rightFrames;

    private float trailTimer;
    private HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();

    public PlayerKnightChargeState(PlayerStateMachine stateMachine) : base(stateMachine)
    {
        LoadChargeSprites();
    }

    private void LoadChargeSprites()
    {
        downFrames = new Sprite[10];
        upFrames = new Sprite[10];
        leftFrames = new Sprite[10];
        rightFrames = new Sprite[10];

        for (int i = 0; i < 10; i++)
        {
            downFrames[i] = Resources.Load<Sprite>($"Knight_Charge/charge_down_{i}");
            upFrames[i] = Resources.Load<Sprite>($"Knight_Charge/charge_up_{i}");
            leftFrames[i] = Resources.Load<Sprite>($"Knight_Charge/charge_left_{i}");
            rightFrames[i] = Resources.Load<Sprite>($"Knight_Charge/charge_right_{i}");

            // بارگذاری مستقیم از فایل در صورت نیاز
            if (downFrames[i] == null) downFrames[i] = LoadSpriteDirect($"Character/Knight_Charge/charge_down_{i}.png");
            if (upFrames[i] == null) upFrames[i] = LoadSpriteDirect($"Character/Knight_Charge/charge_up_{i}.png");
            if (leftFrames[i] == null) leftFrames[i] = LoadSpriteDirect($"Character/Knight_Charge/charge_left_{i}.png");
            if (rightFrames[i] == null) rightFrames[i] = LoadSpriteDirect($"Character/Knight_Charge/charge_right_{i}.png");
        }
    }

    private Sprite LoadSpriteDirect(string relativePath)
    {
        string fullPath = Application.dataPath + "/" + relativePath;
        if (System.IO.File.Exists(fullPath))
        {
            byte[] bytes = System.IO.File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            if (tex.LoadImage(bytes))
            {
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0f), 100f);
            }
        }
        return null;
    }

    public override void Enter()
    {
        stateMachine.isCharging = true;
        stateMachine.isInvulnerable = true;
        hitTargets.Clear();

        // دریافت زمان شارژ و سرعت از تنظیمات اینسپکتور (پیش‌فرض ۱.۵ ثانیه)
        chargeDuration = stateMachine.knightChargeDuration > 0 ? stateMachine.knightChargeDuration : 1.5f;
        chargeSpeed = stateMachine.knightChargeSpeed > 0 ? stateMachine.knightChargeSpeed : 9.5f;

        timer = chargeDuration;
        frameTimer = 0f;
        currentFrameIndex = 0;
        trailTimer = 0f;

        // جهت شارژ بر اساس آخرین جهت نگاه/حرکت شوالیه
        if (stateMachine.LastMovedDirection != Vector2.zero)
        {
            chargeDirection = stateMachine.LastMovedDirection.normalized;
        }
        else
        {
            chargeDirection = Vector2.down;
        }

        // غیرفعال کردن انیماتور برای کنترل دقیق فریم‌های دویدن با سپر
        if (stateMachine.Anim != null)
        {
            stateMachine.Anim.enabled = false;
        }

        // اعمال سرعت اولیه به فیزیک
        if (stateMachine.Rb != null)
        {
            stateMachine.Rb.linearVelocity = chargeDirection * chargeSpeed;
        }

        // لرزش دوربین و صدای ضربه
        if (DynamicSplitScreen.Instance != null)
        {
            DynamicSplitScreen.Instance.ShakeCameraForPlayer(stateMachine.playerType);
        }

        if (stateMachine.audioSource != null && stateMachine.swordSound != null)
        {
            stateMachine.audioSource.PlayOneShot(stateMachine.swordSound);
        }

        UpdateChargeVisual();
        stateMachine.SpawnGhostTrail();
    }

    public override void Update()
    {
        timer -= Time.deltaTime;
        frameTimer += Time.deltaTime;

        // انیمیشن ۱۰ فریم به صورت لوپ روان تا پایان مدت زمان شارژ می‌چرخد
        if (frameTimer >= FRAME_RATE)
        {
            frameTimer -= FRAME_RATE;
            currentFrameIndex = (currentFrameIndex + 1) % 10;
            UpdateChargeVisual();
        }

        // پایان مدت شارژ
        if (timer <= 0f)
        {
            if (stateMachine.MoveInput != Vector2.zero)
            {
                stateMachine.SwitchState(stateMachine.MoveState);
            }
            else
            {
                stateMachine.SwitchState(stateMachine.IdleState);
            }
        }
    }

    public override void FixedUpdate()
    {
        // حرکت روبه جلو با سرعت بالا در فیزیک
        Vector2 nextPos = stateMachine.Rb.position + chargeDirection * (chargeSpeed * Time.fixedDeltaTime);
        stateMachine.Rb.MovePosition(nextPos);
        stateMachine.Rb.linearVelocity = chargeDirection * chargeSpeed;

        // تولید مداوم سایه حرکتی (Ghost Trail)
        trailTimer += Time.fixedDeltaTime;
        if (trailTimer >= 0.04f)
        {
            trailTimer = 0f;
            stateMachine.SpawnGhostTrail();
        }

        CheckChargeCollision();
    }

    private void CheckChargeCollision()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(stateMachine.transform.position, 1.35f);
        foreach (var h in hits)
        {
            if (h.gameObject == stateMachine.gameObject) continue;

            EnemyBase enemy = h.GetComponent<EnemyBase>();
            if (enemy != null && enemy.currentFloor == stateMachine.currentFloor && !hitTargets.Contains(enemy))
            {
                hitTargets.Add(enemy);

                // محاسبه دمیج طبق قانون:
                // اگر دشمن نصف یا کمتر از نصف جون داشته باشد (مثلاً ۴۰ از ۱۰۰) -> در جا می‌میرد
                // در غیر اینصورت نصف اچ‌پی فعلی‌اش کسر می‌شود
                int damageAmount;
                if (enemy.currentHealth <= enemy.maxHealth / 2)
                {
                    damageAmount = enemy.currentHealth;
                }
                else
                {
                    damageAmount = Mathf.CeilToInt(enemy.currentHealth * 0.5f);
                }

                // پرتاب زیاد رو به عقب (ناک‌بک شدید) و ۱ ثانیه سرگیجه
                Vector2 knockbackDir = chargeDirection;
                Vector2 knockbackVelocity = knockbackDir * 12.5f;

                enemy.ApplyHeavyChargeHit(damageAmount, knockbackVelocity, 1.0f);

                if (DynamicSplitScreen.Instance != null)
                {
                    DynamicSplitScreen.Instance.ShakeCameraForPlayer(stateMachine.playerType);
                }
            }
            else if (PlayerStateMachine.IsPvPActive)
            {
                PlayerStateMachine otherPlayer = h.GetComponent<PlayerStateMachine>();
                if (otherPlayer != null && !otherPlayer.isDead && !hitTargets.Contains(otherPlayer))
                {
                    hitTargets.Add(otherPlayer);
                    otherPlayer.TakeDamage((int)(stateMachine.AttackDamage * 1.8f), stateMachine.transform);
                }
            }
        }
    }

    private void UpdateChargeVisual()
    {
        if (stateMachine.CharacterSprite == null) return;

        Sprite[] currentArray = downFrames;
        Vector2 dir = chargeDirection;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            currentArray = (dir.x > 0) ? rightFrames : leftFrames;
        }
        else
        {
            currentArray = (dir.y > 0) ? upFrames : downFrames;
        }

        if (currentArray != null && currentFrameIndex < currentArray.Length && currentArray[currentFrameIndex] != null)
        {
            stateMachine.CharacterSprite.sprite = currentArray[currentFrameIndex];
        }
    }

    public override void Exit()
    {
        stateMachine.isCharging = false;
        stateMachine.isInvulnerable = false;
        stateMachine.Rb.linearVelocity = Vector2.zero;

        if (stateMachine.Anim != null)
        {
            stateMachine.Anim.enabled = true;
            stateMachine.Anim.SetFloat("MoveX", stateMachine.LastMovedDirection.x);
            stateMachine.Anim.SetFloat("MoveY", stateMachine.LastMovedDirection.y);

            if (stateMachine.MoveInput != Vector2.zero)
            {
                stateMachine.Anim.Play("Walk");
            }
            else
            {
                stateMachine.Anim.Play("Idle");
            }
        }
    }
}
