using System.IO;
using UnityEngine;

/// <summary>
/// استیت اختصاصی انیمیشن سنگین و پرقدرت پرتاب سپر شوالیه (مدت زمان ۰.۶۸ ثانیه):
/// ۱. فاز آماده‌سازی، کشش و انقباض بدن (Frames 0-3: ویندآپ سنگین با دو دست و جمع شدن انرژی در دست)
/// ۲. فاز رهاسازی و پرتاب سهمگین (Frame 4 در ثانیه ۰.۲۷: پرتاب سپر و فوران هلال صوتی بدون شمشیر)
/// ۳. فاز جذب لگد و ریکاوری با فریم‌های معکوس (Frames 5-9: ریورس ۵ فریم قبلی جهت مهار تکانه و بازگشت به گارد)
/// </summary>
public class PlayerKnightShieldThrowState : PlayerBaseState
{
    private PlayerStateMachine player;
    private float throwTimer;
    private const float TOTAL_DURATION = 0.68f;     // طول کل انیمیشن (بین ۰.۵ تا ۰.۸ ثانیه طبق درخواست کاربر)
    private const float RELEASE_DELAY = 0.27f;      // تاخیر زمانی پرتاب تا فریم اوج رهاسازی (فریم ۴)
    private bool hasReleased = false;
    private Vector2 throwDirection;

    private Sprite[] downFrames;
    private Sprite[] upFrames;
    private Sprite[] leftFrames;
    private Sprite[] rightFrames;
    private int currentFrameIndex = -1;

    public PlayerKnightShieldThrowState(PlayerStateMachine player) : base(player)
    {
        this.player = player;
        LoadThrowSprites();
    }

    private void LoadThrowSprites()
    {
        downFrames = new Sprite[10];
        upFrames = new Sprite[10];
        leftFrames = new Sprite[10];
        rightFrames = new Sprite[10];

        for (int i = 0; i < 10; i++)
        {
            // ۱. تلاش برای بارگذاری از Resources
            downFrames[i] = Resources.Load<Sprite>($"Knight_Shield_Throw/throw_down_{i}");
            upFrames[i] = Resources.Load<Sprite>($"Knight_Shield_Throw/throw_up_{i}");
            leftFrames[i] = Resources.Load<Sprite>($"Knight_Shield_Throw/throw_left_{i}");
            rightFrames[i] = Resources.Load<Sprite>($"Knight_Shield_Throw/throw_right_{i}");

            // ۲. بارگذاری مستقیم از فایل در ادیتور و بیلد در صورت نیاز
            if (downFrames[i] == null) downFrames[i] = LoadSpriteDirect($"Character/Knight_Shield_Throw/throw_down_{i}.png");
            if (upFrames[i] == null) upFrames[i] = LoadSpriteDirect($"Character/Knight_Shield_Throw/throw_up_{i}.png");
            if (leftFrames[i] == null) leftFrames[i] = LoadSpriteDirect($"Character/Knight_Shield_Throw/throw_left_{i}.png");
            if (rightFrames[i] == null) rightFrames[i] = LoadSpriteDirect($"Character/Knight_Shield_Throw/throw_right_{i}.png");
        }
    }

    private Sprite LoadSpriteDirect(string relativePath)
    {
        string fullPath = Application.dataPath + "/" + relativePath;
        if (File.Exists(fullPath))
        {
            byte[] bytes = File.ReadAllBytes(fullPath);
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
        player.isShieldAirborne = true;
        hasReleased = false;
        throwTimer = TOTAL_DURATION;
        currentFrameIndex = -1;

        // تعیین دقیق جهت پرتاب
        throwDirection = player.LastMovedDirection != Vector2.zero ? player.LastMovedDirection.normalized : Vector2.down;

        // توقف حرکت اولیه
        player.Rb.linearVelocity = Vector2.zero;

        // غیرفعال کردن انیماتور شمشیر به منظور کنترل انحصاری فریم‌های اختصاصی پرتاب سنگین سپر
        if (player.Anim != null)
        {
            player.Anim.enabled = false;
        }

        // اعمال فریم آغازین (فریم ۰: استقرار و گرفتن سپر با دو دست)
        UpdateThrowFrame(0);
    }

    public override void Update()
    {
        throwTimer -= Time.deltaTime;
        float elapsedTime = TOTAL_DURATION - throwTimer;

        // محاسبه ایندکس فریم فعلی از بین ۱۰ فریم (۵ فریم پرتاب + ۵ فریم ریورس شده)
        int targetFrame = Mathf.Clamp(Mathf.FloorToInt((elapsedTime / TOTAL_DURATION) * 10f), 0, 9);
        if (targetFrame != currentFrameIndex)
        {
            UpdateThrowFrame(targetFrame);
        }

        // لحظه رهاسازی و پرتاب سهمگین سپر (در اوج فریم ۴ در ثانیه ۰.۲۷)
        if (!hasReleased && elapsedTime >= RELEASE_DELAY)
        {
            ExecuteShieldThrow();
            hasReleased = true;
        }

        // مهار تدریجی تکانه پرتاب پس از رهاسازی در فریم‌های ریورس ریکاوری
        if (hasReleased)
        {
            player.Rb.linearVelocity = Vector2.Lerp(player.Rb.linearVelocity, Vector2.zero, Time.deltaTime * 12f);
        }

        // پایان کامل انیمیشن ۱۰ فریمه و زمان پرتاب (ثانیه ۰.۶۸)
        if (throwTimer <= 0f)
        {
            if (player.MoveInput != Vector2.zero)
            {
                player.SwitchState(player.MoveState);
            }
            else
            {
                player.SwitchState(player.IdleState);
            }
        }
    }

    private void UpdateThrowFrame(int frameIdx)
    {
        currentFrameIndex = frameIdx;
        if (player.CharacterSprite == null) return;

        Sprite[] frames = downFrames;
        Vector2 dir = throwDirection;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            frames = (dir.x > 0) ? rightFrames : leftFrames;
        }
        else
        {
            frames = (dir.y > 0) ? upFrames : downFrames;
        }

        if (frames != null && frameIdx < frames.Length && frames[frameIdx] != null)
        {
            player.CharacterSprite.sprite = frames[frameIdx];
        }
    }

    private Vector3 CalculateHandOffset()
    {
        Vector2 dir = throwDirection;
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            return (dir.x > 0) ? new Vector3(0.24f, 0.23f, 0f) : new Vector3(-0.24f, 0.23f, 0f);
        }
        else
        {
            return (dir.y > 0) ? new Vector3(0f, 0.30f, 0f) : new Vector3(0.06f, 0.20f, 0f);
        }
    }

    private void ExecuteShieldThrow()
    {
        // جهش رو به جلو ناشی از پرتاب وزنه سنگین
        player.Rb.linearVelocity = throwDirection * 3.8f;

        // تولید سایه شبح دش شوالیه
        player.SpawnGhostTrail();

        // نقطه شلیک از جای دقیق دست شوالیه
        Vector3 handOffset = CalculateHandOffset();
        Vector3 spawnPos = player.transform.position + handOffset + (Vector3)(throwDirection * 0.35f);

        // نمونه‌برداری و ارسال پرتابه سپر بومرنگ
        SpawnShieldProjectile(spawnPos);

        // پخش صدای پرتاب اختصاصی
        if (player.audioSource != null && player.shieldThrowSound != null)
        {
            player.audioSource.PlayOneShot(player.shieldThrowSound);
        }

        // لرزش رضایت‌بخش صفحه نمایش
        if (DynamicSplitScreen.Instance != null)
        {
            DynamicSplitScreen.Instance.ShakeCameraForPlayer(player.playerType);
        }
    }

    private void SpawnShieldProjectile(Vector3 spawnPos)
    {
        GameObject shieldObj = null;
        if (player.shieldProjectilePrefab != null)
        {
            shieldObj = Object.Instantiate(player.shieldProjectilePrefab, spawnPos, Quaternion.identity);
        }
        else
        {
            GameObject resPrefab = Resources.Load<GameObject>("ShieldProjectile");
            if (resPrefab != null)
            {
                shieldObj = Object.Instantiate(resPrefab, spawnPos, Quaternion.identity);
            }
            else
            {
                shieldObj = new GameObject("ShieldBoomerang");
                shieldObj.transform.position = spawnPos;
                shieldObj.AddComponent<ShieldBoomerang>();
            }
        }

        ShieldBoomerang boomerang = shieldObj.GetComponent<ShieldBoomerang>();
        if (boomerang != null)
        {
            boomerang.Initialize(player, throwDirection);
        }
    }

    public override void FixedUpdate() { }

    public override void Exit()
    {
        player.Rb.linearVelocity = Vector2.zero;

        // تضمین ۱۰۰ درصدی فعال‌سازی مجدد انیماتور شوالیه و بازگشت به وضعیت حرکتی عادی
        if (player.Anim != null)
        {
            player.Anim.enabled = true;
            player.Anim.speed = 1.0f;
            player.Anim.SetFloat("MoveX", player.LastMovedDirection.x);
            player.Anim.SetFloat("MoveY", player.LastMovedDirection.y);

            if (player.MoveInput != Vector2.zero)
            {
                player.Anim.Play("Walk");
            }
            else
            {
                player.Anim.Play("Idle");
            }
        }
    }
}
