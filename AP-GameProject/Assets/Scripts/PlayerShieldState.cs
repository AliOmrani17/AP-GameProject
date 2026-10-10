using UnityEngine;

public class PlayerShieldState : PlayerBaseState
{
    private Sprite shieldDownSprite;
    private Sprite shieldUpSprite;
    private Sprite shieldLeftSprite;
    private Sprite shieldRightSprite;

    public PlayerShieldState(PlayerStateMachine stateMachine) : base(stateMachine)
    {
        LoadShieldSprites();
    }

    private void LoadShieldSprites()
    {
        // 1. بارگذاری از Resources/Knight_Shield
        shieldDownSprite = Resources.Load<Sprite>("Knight_Shield/shield_guard_down");
        shieldUpSprite = Resources.Load<Sprite>("Knight_Shield/shield_guard_up");
        shieldLeftSprite = Resources.Load<Sprite>("Knight_Shield/shield_guard_left");
        shieldRightSprite = Resources.Load<Sprite>("Knight_Shield/shield_guard_right");

        // 2. بارگذاری مستقیم از ریشه Resources در صورت وجود
        if (shieldDownSprite == null) shieldDownSprite = Resources.Load<Sprite>("shield_guard_down");
        if (shieldUpSprite == null) shieldUpSprite = Resources.Load<Sprite>("shield_guard_up");
        if (shieldLeftSprite == null) shieldLeftSprite = Resources.Load<Sprite>("shield_guard_left");
        if (shieldRightSprite == null) shieldRightSprite = Resources.Load<Sprite>("shield_guard_right");

        // 3. استفاده از مقادیر تعیین‌شده در اینسپکتور (در صورت موجود بودن)
        if (shieldDownSprite == null && stateMachine.shieldGuardDown != null) shieldDownSprite = stateMachine.shieldGuardDown;
        if (shieldUpSprite == null && stateMachine.shieldGuardUp != null) shieldUpSprite = stateMachine.shieldGuardUp;
        if (shieldLeftSprite == null && stateMachine.shieldGuardLeft != null) shieldLeftSprite = stateMachine.shieldGuardLeft;
        if (shieldRightSprite == null && stateMachine.shieldGuardRight != null) shieldRightSprite = stateMachine.shieldGuardRight;

        // 4. بارگذاری فایل دیسک به صورت مستقیم برای تضمین ۱۰۰ درصدی اجرا در ادیتور و بیلد
        if (shieldDownSprite == null) shieldDownSprite = LoadSpriteFromFile("Character/Knight_Shield/shield_guard_down.png");
        if (shieldUpSprite == null) shieldUpSprite = LoadSpriteFromFile("Character/Knight_Shield/shield_guard_up.png");
        if (shieldLeftSprite == null) shieldLeftSprite = LoadSpriteFromFile("Character/Knight_Shield/shield_guard_left.png");
        if (shieldRightSprite == null) shieldRightSprite = LoadSpriteFromFile("Character/Knight_Shield/shield_guard_right.png");
    }

    private Sprite LoadSpriteFromFile(string relativePath)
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
        if (!stateMachine.isWeaponUnlocked || stateMachine.isShieldAirborne)
        {
            stateMachine.SwitchState(stateMachine.IdleState);
            return;
        }

        stateMachine.isShielding = true;
        stateMachine.Rb.linearVelocity = Vector2.zero;

        // غیرفعال کردن انیماتور برای جلوگیری از بازنویسی اسپرایت توسط انیمیشن Idle/Walk
        if (stateMachine.Anim != null)
        {
            stateMachine.Anim.enabled = false;
        }

        if (shieldDownSprite == null || shieldUpSprite == null)
        {
            LoadShieldSprites();
        }

        UpdateShieldVisual();
    }

    public override void Update()
    {
        // کلید R در حالت گارد: پرتاب فوری سپر بومرنگ و خروج از گارد
        if (Input.GetKeyDown(KeyCode.R) && stateMachine.playerType == PlayerStateMachine.PlayerType.Knight)
        {
            stateMachine.ThrowShieldBoomerang();
            return;
        }

        // رها کردن کلید E یا عدم آنلاک بودن سلاح/لباس یا مرگ شوالیه یا پرتاب شدن سپر -> خروج از حالت گارد
        if (!stateMachine.isWeaponUnlocked || stateMachine.isShieldAirborne || !Input.GetKey(KeyCode.E) || stateMachine.isDead)
        {
            if (stateMachine.MoveInput != Vector2.zero)
            {
                stateMachine.SwitchState(stateMachine.MoveState);
            }
            else
            {
                stateMachine.SwitchState(stateMachine.IdleState);
            }
            return;
        }

        // کلید Space در حالت گارد: شارژ سلحشور شوالیه با مصرف کل نوار استامینا (یا رایگان در حالت استامینای نامحدود)
        if (Input.GetKeyDown(KeyCode.Space) && stateMachine.playerType == PlayerStateMachine.PlayerType.Knight)
        {
            if (PlayerStateMachine.infiniteStamina || stateMachine.currentStamina >= 95f)
            {
                if (!PlayerStateMachine.infiniteStamina)
                {
                    stateMachine.currentStamina = 0f;
                }
                stateMachine.SwitchState(stateMachine.KnightChargeState);
                return;
            }
        }

        // بررسی تغییر جهت با کلیدهای حرکتی W, A, S, D یا MoveInput
        // نکته مهم: بازیکن حرکت نمی‌کند و ثابت می‌ماند، فقط جهت نگاه و اسپرایت عوض می‌شود
        Vector2 inputDir = stateMachine.MoveInput;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            inputDir = Vector2.up;
        }
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            inputDir = Vector2.down;
        }
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            inputDir = Vector2.left;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            inputDir = Vector2.right;
        }

        if (inputDir != Vector2.zero)
        {
            Vector2 cardinalDir = Vector2.zero;
            if (Mathf.Abs(inputDir.x) > Mathf.Abs(inputDir.y))
            {
                cardinalDir = (inputDir.x > 0) ? Vector2.right : Vector2.left;
            }
            else
            {
                cardinalDir = (inputDir.y > 0) ? Vector2.up : Vector2.down;
            }

            if (stateMachine.LastMovedDirection != cardinalDir)
            {
                stateMachine.LastMovedDirection = cardinalDir;
                UpdateShieldVisual();
            }
        }
    }

    public override void FixedUpdate()
    {
        // شوالیه در این حالت کاملاً ثابت است و حرکت نمی‌کند
        stateMachine.Rb.linearVelocity = Vector2.zero;
    }

    private void UpdateShieldVisual()
    {
        if (stateMachine.CharacterSprite == null) return;

        Vector2 dir = stateMachine.LastMovedDirection;
        Sprite targetSprite = shieldDownSprite;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            if (dir.x > 0)
            {
                targetSprite = shieldRightSprite != null ? shieldRightSprite : shieldDownSprite;
            }
            else
            {
                targetSprite = shieldLeftSprite != null ? shieldLeftSprite : shieldDownSprite;
            }
        }
        else
        {
            if (dir.y > 0)
            {
                targetSprite = shieldUpSprite != null ? shieldUpSprite : shieldDownSprite;
            }
            else
            {
                targetSprite = shieldDownSprite;
            }
        }

        if (targetSprite != null)
        {
            stateMachine.CharacterSprite.sprite = targetSprite;
        }
    }

    public override void Exit()
    {
        stateMachine.isShielding = false;

        // بازگرداندن انیماتور و تنظیم جهت برای انیمیشن بعدی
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
