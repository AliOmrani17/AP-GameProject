using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerStateMachine : MonoBehaviour, IDamageable
{
    public enum PlayerType { Knight, Archer }

    [Header("Character Class Settings")]
    public PlayerType playerType;

    [Header("Skin & Progression")]
    public RuntimeAnimatorController baseAnimator;
    public AnimatorOverrideController overrideAnimator;
    public bool isWeaponUnlocked = false;

    [Header("Player Settings")]
    public int playerID;
    public float moveSpeed;

    [Header("Health System")]
    public int maxHealth = 100;
    public int currentHealth;
    public bool isDead = false;

    [Header("Attack Settings")]
    [SerializeField] private int baseAttackDamage = 25;
    public float attackRadius = 1.2f;
    public float attackDuration = 0.4f;
    public float attackOffset = 0.8f;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip swordSound;
    public float swordSoundDelay = 0.2f;
    public AudioClip bowSound;
    public float bowSoundDelay = 0.2f;
    public AudioClip shieldBlockSound;

    public int AttackDamage
    {
        get => baseAttackDamage;
        set => baseAttackDamage = value;
    }

    [Header("PvP Settings")]
    public static bool IsPvPActive = false;

    [Header("Mobility / Dash Ability")]
    public bool canDash = true;
    public float archerDashSpeed = 11f;
    public float archerDashDuration = 0.22f;
    public float archerDashCooldown = 1.2f;

    public float knightDashSpeed = 7.5f;
    public float knightDashDuration = 0.18f;
    public float knightDashCooldown = 2.4f; // دو برابر آرچر (سنگین‌تر و محدودیت بیشتر)

    public bool isInvulnerable = false;
    [HideInInspector] public bool isDashing = false;
    [HideInInspector] public float lastDashTime = -100f;

    public float CurrentDashSpeed => playerType == PlayerType.Knight ? knightDashSpeed : archerDashSpeed;
    public float CurrentDashDuration => playerType == PlayerType.Knight ? knightDashDuration : archerDashDuration;
    public float CurrentDashCooldown => playerType == PlayerType.Knight ? knightDashCooldown : archerDashCooldown;

    [Header("Special Abilities")]
    public float specialCooldown = 3.5f;
    [HideInInspector] public bool isMultiShotActive = false;
    private float lastSpecialTime = -100f;

    [Header("Archer Mouse Aim & Special Abilities")]
    public float[] archerTripleShotAngles = new float[] { -15f, 0f, 15f }; // زوایای شلیک سه تیر همزمان (قابل تنظیم در اینسپکتور)
    public float rightClickHoldThreshold = 0.35f; // آستانه زمانی تمایز تک‌کلیک و نگه داشتن کلیک راست
    [HideInInspector] public bool isRightClickHolding = false;
    private float rightClickDownTime = -100f;

    [Header("Archer Heavy Piercing Shot (Skill 2 - Right Click Hold)")]
    public GameObject heavyArrowPrefab;
    [Tooltip("حداقل استامینا برای امکان اجرای شلیک سنگین باد (در لحظه پرتاب کل استامینا مصرف می‌شود)")]
    public float archerHeavyShotMinStamina = 50f;
    [Tooltip("سرعت اجرای انیمیشن کشیدن کمان (کندتر و سنگین‌تر)")]
    public float archerHeavyShotAnimSpeed = 0.48f;
    [Tooltip("کل مدت زمان استیت شلیک سنگین")]
    public float archerHeavyShotDuration = 1.95f;
    [Tooltip("تاخیر زمانی تا لحظه رهاسازی تیر سنگین")]
    public float archerHeavyShootDelay = 1.45f;

    [Header("State System")]
    private PlayerBaseState currentState;
    public PlayerIdleState IdleState { get; private set; }
    public PlayerMoveState MoveState { get; private set; }
    public PlayerDashState DashState { get; private set; }
    public PlayerShieldState ShieldState { get; private set; }
    public PlayerBaseState AttackState { get; private set; }
    public PlayerCutsceneState CutsceneState { get; private set; }
    public PlayerKnightChargeState KnightChargeState { get; private set; }
    public PlayerKnightShieldThrowState KnightShieldThrowState { get; private set; }
    public PlayerArcherHeavyShotState ArcherHeavyShotState { get; private set; }

    [Header("Stamina System (Abstract)")]
    public static bool infiniteStamina = false;
    public float maxStamina = 100f;
    public float currentStamina = 100f;
    public float knightStaminaRegenRate = 8.5f; // شوالیه دیرتر پر می‌شود (حدود ۱۲ ثانیه)
    public float archerStaminaRegenRate = 14f; // آرچر سریع‌تر از شوالیه پر می‌شود (حدود ۷ ثانیه)
    public float CurrentStaminaRegenRate => playerType == PlayerType.Knight ? knightStaminaRegenRate : archerStaminaRegenRate;

    [Header("Knight Charge Ability")]
    public float knightChargeDuration = 1.5f; // قابل تنظیم در اینسپکتور (پیش‌فرض ۱.۵ ثانیه)
    public float knightChargeSpeed = 9.5f; // سرعت دویدن رو به جلو
    [HideInInspector] public bool isCharging = false;

    [Header("Shield Defense")]
    [HideInInspector] public bool isShielding = false;
    [HideInInspector] public bool isShieldAirborne = false;
    public Sprite[] shieldWalkSprites;
    public Sprite shieldGuardDown;
    public Sprite shieldGuardUp;
    public Sprite shieldGuardLeft;
    public Sprite shieldGuardRight;
    public SpriteRenderer CharacterSprite => characterSprite;

    [Header("Shield Boomerang Ability (Key R)")]
    public GameObject shieldProjectilePrefab;
    [Range(0, 100)] public float shieldThrowStaminaCost = 50f;
    public AudioClip shieldThrowSound;

    public Rigidbody2D Rb { get; private set; }
    public Animator Anim { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public Vector2 LastMovedDirection { get; set; }
    public bool AttackInput { get; private set; }

    public static List<PlayerStateMachine> ActivePlayers = new List<PlayerStateMachine>();

    [Header("Elevation")]
    public int currentFloor = 1;

    public GameObject arrowPrefab;

    [Header("Ranged Attack Settings")]
    public Transform arrowSpawnPoint;
    public float shootDelay = 0.77f;

    [Header("Visual Effects")]
    [SerializeField] private SpriteRenderer characterSprite;
    [SerializeField] private float flashDuration = 0.15f;
    private Color originalColor = Color.white;
    private Coroutine flashCoroutine;

    private GameInputControls inputActions;
    private GameInputControls.KnightActions knightInput;
    private GameInputControls.ArcherActions archerInput;
    private Coroutine damageBoostCoroutine;
    private int originalDamage;

    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Anim = GetComponent<Animator>();

        if (characterSprite == null)
        {
            characterSprite = GetComponent<SpriteRenderer>();
        }

        if (characterSprite != null)
        {
            originalColor = characterSprite.color;
        }

        IdleState = new PlayerIdleState(this);
        MoveState = new PlayerMoveState(this);
        DashState = new PlayerDashState(this);
        CutsceneState = new PlayerCutsceneState(this);

        if (playerType == PlayerType.Knight)
        {
            AttackState = new PlayerAttackState(this);
            ShieldState = new PlayerShieldState(this);
            KnightChargeState = new PlayerKnightChargeState(this);
            KnightShieldThrowState = new PlayerKnightShieldThrowState(this);
        }
        else if (playerType == PlayerType.Archer)
        {
            AttackState = new PlayerRangedAttackState(this);
            ArcherHeavyShotState = new PlayerArcherHeavyShotState(this);

            if (archerTripleShotAngles == null || archerTripleShotAngles.Length == 0 || (archerTripleShotAngles.Length == 3 && (Mathf.Approximately(archerTripleShotAngles[0], -30f) || Mathf.Approximately(archerTripleShotAngles[2], 30f))))
            {
                archerTripleShotAngles = new float[] { -15f, 0f, 15f };
            }
        }

        LastMovedDirection = new Vector2(0, -1);

        inputActions = new GameInputControls();

        if (playerType == PlayerType.Knight)
        {
            knightInput = inputActions.Knight;
            knightInput.Enable();
        }
        else if (playerType == PlayerType.Archer)
        {
            archerInput = inputActions.Archer;
            archerInput.Enable();
        }
    }

    void Start()
    {
        currentHealth = maxHealth;
        originalDamage = AttackDamage;
        isWeaponUnlocked = false;

        if (overrideAnimator != null)
        {
            Anim.runtimeAnimatorController = overrideAnimator;
        }

        if (shieldBlockSound == null) shieldBlockSound = Resources.Load<AudioClip>("ShieldBlock");
        if (shieldProjectilePrefab == null && playerType == PlayerType.Knight)
        {
            shieldProjectilePrefab = Resources.Load<GameObject>("ShieldProjectile");
        }

        if (heavyArrowPrefab == null && playerType == PlayerType.Archer)
        {
            heavyArrowPrefab = Resources.Load<GameObject>("HeavyArrow");
        }

        SwitchState(IdleState);

        if (GetComponent<PlayerReviveController>() == null)
        {
            gameObject.AddComponent<PlayerReviveController>();
        }

        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.ApplyUpgradesToPlayer(this);
        }
    }

    void Update()
    {
        if (isDead) return;

        // بازسازی تدریجی نوار استامینا در شرایط عادی یا پر نگه‌داشتن در حالت استامینای نامحدود
        if (infiniteStamina)
        {
            currentStamina = maxStamina;
        }
        else if (!isDashing && !isCharging && currentState != KnightChargeState && currentState != ArcherHeavyShotState && currentState != KnightShieldThrowState && currentState != CutsceneState)
        {
            if (currentStamina < maxStamina)
            {
                currentStamina = Mathf.Min(maxStamina, currentStamina + CurrentStaminaRegenRate * Time.deltaTime);
            }
        }

        ReadInput();
        currentState?.Update();
    }

    void FixedUpdate()
    {
        if (isDead) return;

        currentState?.FixedUpdate();
    }

    public void SwitchState(PlayerBaseState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public Vector3 GetMouseWorldPosition()
    {
        Camera targetCam = null;
        if (DynamicSplitScreen.Instance != null)
        {
            if (DynamicSplitScreen.Instance.IsCurrentlySplit)
            {
                if (playerType == PlayerType.Archer && DynamicSplitScreen.Instance.camArcher != null && DynamicSplitScreen.Instance.camArcher.enabled)
                {
                    targetCam = DynamicSplitScreen.Instance.camArcher;
                }
                else if (DynamicSplitScreen.Instance.camKnight != null && DynamicSplitScreen.Instance.camKnight.enabled)
                {
                    targetCam = DynamicSplitScreen.Instance.camKnight;
                }
            }
            else
            {
                if (DynamicSplitScreen.Instance.camKnight != null && DynamicSplitScreen.Instance.camKnight.enabled)
                {
                    targetCam = DynamicSplitScreen.Instance.camKnight;
                }
            }
        }

        if (targetCam == null)
        {
            targetCam = Camera.main != null ? Camera.main : Object.FindAnyObjectByType<Camera>();
        }

        if (targetCam != null)
        {
            Vector3 mouseScreen = Input.mousePosition;
            mouseScreen.z = Mathf.Abs(targetCam.transform.position.z - transform.position.z);
            Vector3 mouseWorld = targetCam.ScreenToWorldPoint(mouseScreen);
            mouseWorld.z = transform.position.z;
            return mouseWorld;
        }

        return transform.position + (Vector3)LastMovedDirection;
    }

    public Vector2 GetMouseAimDirection(Vector3? customOrigin = null)
    {
        Vector3 originPos;
        if (customOrigin.HasValue)
        {
            originPos = customOrigin.Value;
        }
        else if (arrowSpawnPoint != null)
        {
            originPos = arrowSpawnPoint.position;
        }
        else
        {
            originPos = transform.position + Vector3.up * 0.6f;
        }

        Vector3 mouseWorld = GetMouseWorldPosition();
        Vector2 aimDir = ((Vector2)mouseWorld - (Vector2)originPos).normalized;
        if (aimDir.sqrMagnitude > 0.0001f)
        {
            return aimDir;
        }

        return LastMovedDirection != Vector2.zero ? LastMovedDirection.normalized : Vector2.down;
    }

    public void TakeDamage(int damageAmount)
    {
        TakeDamage(damageAmount, null);
    }

    public void TakeDamage(int damageAmount, Transform attacker)
    {
        if (isDead || isInvulnerable) return;

        if (isShielding)
        {
            damageAmount = Mathf.Max(1, (int)(damageAmount * 0.4f)); // فقط ۴۰ درصد آسیب اعمال می‌شود (۶۰٪ دفاع)
            TriggerParrySpark();
            PlayShieldBlockSound();
        }

        currentHealth -= damageAmount;
        TriggerFlashEffect();

        if (DynamicSplitScreen.Instance != null)
        {
            DynamicSplitScreen.Instance.ShakeCameraForPlayer(playerType);
        }

        if (currentHealth <= 0)
        {
            isDead = true;
            currentHealth = 0;
            Rb.linearVelocity = Vector2.zero;
            Anim.Play("Death");

            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            if (ActivePlayers.Contains(this))
            {
                ActivePlayers.Remove(this);
            }

            if (IsPvPActive && PvPManager.Instance != null)
            {
                PvPManager.Instance.OnPlayerDefeated(this);
            }
            else
            {
                // بررسی اینکه آیا هم‌تیمی هنوز زنده است یا خیر
                bool anyOtherPlayerAlive = false;
                PlayerStateMachine[] allPlayers = Object.FindObjectsByType<PlayerStateMachine>(FindObjectsInactive.Exclude);
                foreach (var p in allPlayers)
                {
                    if (p != null && p != this && !p.isDead)
                    {
                        anyOtherPlayerAlive = true;
                        break;
                    }
                }

                if (!anyOtherPlayerAlive)
                {
                    // هر دو بازیکن جان باخته‌اند -> گیم‌اور
                    StartCoroutine(GameOverRoutine());
                }
                else
                {
                    // یک بازیکن دیگر زنده است -> فعال‌سازی سیستم ریوایو
                    PlayerReviveController reviveCtrl = GetComponent<PlayerReviveController>();
                    if (reviveCtrl == null)
                    {
                        reviveCtrl = gameObject.AddComponent<PlayerReviveController>();
                    }
                    reviveCtrl.OnDowned();
                }
            }
        }
    }

    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(1.2f);
        Object.FindAnyObjectByType<GameOverManager>()?.ShowGameOverMenu();
    }

    /// <summary>
    /// احیای بازیکن (Revive) با درصد مشخصی از ماکزیمم سلامت (پیش‌فرض ۳۰٪)
    /// </summary>
    public void Revive(float healthPercent = 0.30f)
    {
        isDead = false;
        currentHealth = Mathf.Max(1, Mathf.RoundToInt(maxHealth * healthPercent));

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        if (!ActivePlayers.Contains(this))
        {
            ActivePlayers.Add(this);
        }

        Rb.linearVelocity = Vector2.zero;
        if (Anim != null)
        {
            Anim.Play("Idle");
        }
        SwitchState(IdleState);

        StartCoroutine(ReviveInvulnerabilityRoutine(2.5f));

        PlayerReviveController reviveCtrl = GetComponent<PlayerReviveController>();
        if (reviveCtrl != null)
        {
            reviveCtrl.OnRevived();
        }
    }

    private IEnumerator ReviveInvulnerabilityRoutine(float duration)
    {
        isInvulnerable = true;
        float elapsed = 0f;
        SpriteRenderer sr = CharacterSprite != null ? CharacterSprite : GetComponent<SpriteRenderer>();
        Color origColor = sr != null ? sr.color : Color.white;

        while (elapsed < duration)
        {
            if (sr != null)
            {
                float alpha = Mathf.PingPong(elapsed * 7f, 1f) * 0.6f + 0.4f;
                sr.color = new Color(origColor.r, origColor.g, origColor.b, alpha);
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (sr != null) sr.color = origColor;
        isInvulnerable = false;
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;
    }

    private void TriggerFlashEffect()
    {
        if (characterSprite == null) return;
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRedRoutine());
    }

    private IEnumerator FlashRedRoutine()
    {
        characterSprite.color = Color.red;
        yield return new WaitForSeconds(flashDuration);
        characterSprite.color = originalColor;
        flashCoroutine = null;
    }

    private void ReadInput()
    {
        if (currentState == CutsceneState)
        {
            MoveInput = Vector2.zero;
            AttackInput = false;
            return;
        }

        bool dashPressed = false;
        bool specialPressed = false;

        if (playerType == PlayerType.Knight)
        {
            MoveInput = knightInput.Move.ReadValue<Vector2>();
            if (!isDashing && !isShielding && !isCharging)
            {
                AttackInput = isWeaponUnlocked && knightInput.Attack.WasPressedThisFrame();
                dashPressed = isWeaponUnlocked && (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.Q));
                bool nearDownedAlly = IsNearDownedTeammate();
                specialPressed = isWeaponUnlocked && !nearDownedAlly && (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.G) || Input.GetKeyDown(KeyCode.V));
            }

            // کلید R: پرتاب سپر بومرنگ شوالیه
            if (Input.GetKeyDown(KeyCode.R) && isWeaponUnlocked && !isDashing && !isCharging && !isShieldAirborne && currentState != AttackState && currentState != CutsceneState && currentState != KnightChargeState)
            {
                ThrowShieldBoomerang();
            }

            // کلید E: دفاع و گرفتن سپر شوالیه (با نگه داشتن E) - فقط زمانی که لباس/سلاح باز شده باشد و سپر پرتاب نشده باشد
            if (Input.GetKey(KeyCode.E) && isWeaponUnlocked && !isDashing && !isCharging && !isShieldAirborne && currentState != AttackState && currentState != CutsceneState && currentState != KnightChargeState)
            {
                if (currentState != ShieldState && ShieldState != null)
                {
                    SwitchState(ShieldState);
                }
            }
        }
        else if (playerType == PlayerType.Archer)
        {
            MoveInput = archerInput.Move.ReadValue<Vector2>();
            if (!isDashing && currentState != AttackState && currentState != CutsceneState)
            {
                // کلیک چپ موس یا دکمه حمله: شلیک تک‌تیر دقیقاً به سمت موقعیت موس
                bool leftClick = Input.GetMouseButtonDown(0) || archerInput.Attack.WasPressedThisFrame();
                if (leftClick && isWeaponUnlocked)
                {
                    isMultiShotActive = false;
                    Vector2 mouseAim = GetMouseAimDirection();
                    LastMovedDirection = mouseAim;
                    Anim.SetFloat("MoveX", mouseAim.x);
                    Anim.SetFloat("MoveY", mouseAim.y);
                    AttackInput = true;
                }
                else
                {
                    AttackInput = false;
                }

                // مدیریت کلیک راست موس: تک‌کلیک (شلیک ۳ تیر با ۵۰٪ استامینا) در برابر نگه داشتن (Hold برای شلیک باد سنگین)
                if (Input.GetMouseButtonDown(1))
                {
                    rightClickDownTime = Time.time;
                    isRightClickHolding = false;
                }

                if (Input.GetMouseButton(1))
                {
                    if (!isRightClickHolding && (Time.time - rightClickDownTime >= rightClickHoldThreshold))
                    {
                        isRightClickHolding = true;
                        if (isWeaponUnlocked)
                        {
                            PerformArcherHeavyShot();
                        }
                    }
                }

                if (Input.GetMouseButtonUp(1))
                {
                    // اگر کاربر دکمه را سریع رها کرد (تک‌کلیک)، ابیلیتی ۳ تیر شلیک می‌شود
                    if (!isRightClickHolding && (Time.time - rightClickDownTime < rightClickHoldThreshold))
                    {
                        if (isWeaponUnlocked)
                        {
                            PerformArcherTripleShot();
                        }
                    }
                    isRightClickHolding = false;
                }

                dashPressed = isWeaponUnlocked && (Input.GetKeyDown(KeyCode.RightShift) || Input.GetKeyDown(KeyCode.Keypad0) || Input.GetKeyDown(KeyCode.RightControl));
                specialPressed = isWeaponUnlocked && (Input.GetKeyDown(KeyCode.Keypad1) || Input.GetKeyDown(KeyCode.C));
            }
            else
            {
                AttackInput = false;
            }
        }

        if (MoveInput != Vector2.zero)
        {
            MoveInput = MoveInput.normalized;
            if (!isDashing && !isCharging && currentState != AttackState && !AttackInput)
            {
                LastMovedDirection = MoveInput;
            }
        }

        if (dashPressed && canDash && !isDashing && !isCharging && currentState != AttackState && currentState != KnightChargeState && Time.time >= lastDashTime + CurrentDashCooldown)
        {
            // مصرف یک چهارم (۲۵ واحد) از نوار استامینا در هر دش (مگر اینکه استامینا نامحدود باشد)
            if (infiniteStamina || currentStamina >= 25f)
            {
                if (!infiniteStamina)
                {
                    currentStamina -= 25f;
                }
                SwitchState(DashState);
            }
        }

        if (specialPressed && isWeaponUnlocked && !isDashing && currentState != AttackState && Time.time >= lastSpecialTime + specialCooldown)
        {
            PerformSpecialAbility();
        }
    }

    private void PerformSpecialAbility()
    {
        lastSpecialTime = Time.time;

        if (playerType == PlayerType.Knight)
        {
            PerformKnightWhirlwind();
        }
        else if (playerType == PlayerType.Archer)
        {
            PerformArcherSpreadShot();
        }
    }

    private void PerformKnightWhirlwind()
    {
        Anim.Play("Attack");
        if (audioSource != null && swordSound != null)
        {
            audioSource.PlayOneShot(swordSound);
        }

        TriggerSpecialFlash(new Color(1f, 0.85f, 0.2f));

        if (DynamicSplitScreen.Instance != null)
        {
            DynamicSplitScreen.Instance.ShakeCameraForPlayer(playerType);
        }

        float whirlwindRadius = 2.2f;
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, whirlwindRadius);
        List<IDamageable> hitTargets = new List<IDamageable>();

        foreach (Collider2D col in hitColliders)
        {
            if (col.gameObject == gameObject) continue;

            EnemyArrow enemyArrow = col.GetComponent<EnemyArrow>();
            if (enemyArrow != null)
            {
                Destroy(enemyArrow.gameObject);
                continue;
            }

            if (IsPvPActive)
            {
                Arrow incomingArrow = col.GetComponent<Arrow>();
                if (incomingArrow != null)
                {
                    Destroy(incomingArrow.gameObject);
                    continue;
                }
            }

            IDamageable damageable = col.GetComponent<IDamageable>();
            if (damageable != null && !hitTargets.Contains(damageable))
            {
                PlayerStateMachine targetPlayer = col.GetComponent<PlayerStateMachine>();
                if (targetPlayer != null && !IsPvPActive) continue;

                EnemyBase enemy = col.GetComponent<EnemyBase>();
                if (enemy != null && enemy.currentFloor != currentFloor) continue;

                damageable.TakeDamage((int)(AttackDamage * 1.4f), transform);
                hitTargets.Add(damageable);
            }
        }
    }

    public void ThrowShieldBoomerang()
    {
        if (!isWeaponUnlocked || isDashing || isCharging || isShieldAirborne || isDead) return;
        if (currentState == CutsceneState || currentState == AttackState || currentState == KnightChargeState || currentState == KnightShieldThrowState) return;

        // بررسی و کسر ۴۰ درصد استامینا
        float staminaCost = maxStamina * (shieldThrowStaminaCost / 100f);
        if (!infiniteStamina && currentStamina < staminaCost) return;
        if (!infiniteStamina) currentStamina -= staminaCost;

        // ورود به استیت انیمیشن و پرتاب سپر شوالیه
        SwitchState(KnightShieldThrowState);
    }

    public void PerformArcherTripleShot()
    {
        if (!isWeaponUnlocked || isDashing || currentState == AttackState || currentState == CutsceneState) return;

        // مصرف نصف نوار استامینا (۵۰ واحد از ۱۰۰)
        float staminaCost = maxStamina * 0.5f;
        if (infiniteStamina || currentStamina >= staminaCost)
        {
            if (!infiniteStamina) currentStamina -= staminaCost;
            isMultiShotActive = true;
            Vector2 mouseAim = GetMouseAimDirection();
            LastMovedDirection = mouseAim;
            Anim.SetFloat("MoveX", mouseAim.x);
            Anim.SetFloat("MoveY", mouseAim.y);
            SwitchState(AttackState);
        }
    }

    private void PerformArcherSpreadShot()
    {
        PerformArcherTripleShot();
    }

    public void PerformArcherHeavyShot()
    {
        if (!isWeaponUnlocked || isDashing || currentState == AttackState || currentState == ArcherHeavyShotState || currentState == CutsceneState) return;

        // بررسی حداقل استامینا برای امکان شروع شلیک سنگین باد
        if (!infiniteStamina && currentStamina < archerHeavyShotMinStamina) return;

        SwitchState(ArcherHeavyShotState);
    }

    private void TriggerSpecialFlash(Color flashCol)
    {
        if (characterSprite == null) return;
        StartCoroutine(SpecialFlashRoutine(flashCol));
    }

    private IEnumerator SpecialFlashRoutine(Color flashCol)
    {
        characterSprite.color = flashCol;
        yield return new WaitForSeconds(0.2f);
        characterSprite.color = originalColor;
    }

    public void SpawnGhostTrail()
    {
        if (characterSprite == null || characterSprite.sprite == null) return;

        GameObject trailGo = new GameObject("GhostTrail");
        trailGo.transform.position = transform.position;
        trailGo.transform.rotation = transform.rotation;
        trailGo.transform.localScale = transform.localScale;

        SpriteRenderer sr = trailGo.AddComponent<SpriteRenderer>();
        sr.sprite = characterSprite.sprite;
        sr.sortingLayerID = characterSprite.sortingLayerID;
        sr.sortingOrder = characterSprite.sortingOrder - 1;
        sr.flipX = characterSprite.flipX;
        sr.color = (playerType == PlayerType.Knight) ? new Color(0.3f, 0.7f, 1f, 0.5f) : new Color(0.3f, 1f, 0.6f, 0.5f);

        StartCoroutine(FadeGhostTrailRoutine(sr));
    }

    private IEnumerator FadeGhostTrailRoutine(SpriteRenderer trailSr)
    {
        if (trailSr == null) yield break;
        float dur = 0.25f;
        float t = 0f;
        Color initCol = trailSr.color;

        while (t < dur)
        {
            if (trailSr == null) yield break;
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(initCol.a, 0f, t / dur);
            trailSr.color = new Color(initCol.r, initCol.g, initCol.b, alpha);
            yield return null;
        }

        if (trailSr != null)
        {
            Destroy(trailSr.gameObject);
        }
    }

    public void SetCutsceneMode(bool isCutscene)
    {
        if (isDead) return;

        if (isCutscene)
        {
            SwitchState(CutsceneState);
        }
        else
        {
            SwitchState(IdleState);
        }
    }

    private void OnEnable()
    {
        if (!ActivePlayers.Contains(this))
        {
            ActivePlayers.Add(this);
        }
    }

    private void OnDisable()
    {
        if (ActivePlayers.Contains(this))
        {
            ActivePlayers.Remove(this);
        }
        inputActions?.Disable();
    }

    private void OnDrawGizmosSelected()
    {
        if (playerType == PlayerType.Knight)
        {
            Vector2 attackPosition = (Vector2)transform.position + LastMovedDirection * attackOffset;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPosition, attackRadius);
        }
    }

    public void IncreaseDamageTemporarily(int bonusDamage, float duration)
    {
        if (damageBoostCoroutine != null)
        {
            StopCoroutine(damageBoostCoroutine);
        }

        AttackDamage = originalDamage + bonusDamage;
        damageBoostCoroutine = StartCoroutine(DamageBoostRoutine(duration));
    }

    private IEnumerator DamageBoostRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        AttackDamage = originalDamage;
        damageBoostCoroutine = null;
    }

    public void UnlockWeaponAndSkin()
    {
        isWeaponUnlocked = true;

        if (baseAnimator != null)
        {
            Anim.runtimeAnimatorController = baseAnimator;
            Anim.Play("Idle");
        }
    }

    public void DeflectArrow(Vector2 arrowPos)
    {
        TriggerParrySpark();
        PlayShieldBlockSound();
        if (DynamicSplitScreen.Instance != null)
        {
            DynamicSplitScreen.Instance.ShakeCameraForPlayer(playerType);
        }
    }
    public void PlayShieldBlockSound()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        if (shieldBlockSound == null)
        {
            shieldBlockSound = Resources.Load<AudioClip>("ShieldBlock");
        }

        if (shieldBlockSound == null)
        {
            shieldBlockSound = GenerateProceduralShieldBlockSound();
        }

        if (shieldBlockSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shieldBlockSound, 1.0f);
        }
    }

    private static AudioClip proceduralBlockClip;
    private AudioClip GenerateProceduralShieldBlockSound()
    {
        if (proceduralBlockClip != null) return proceduralBlockClip;

        int sampleRate = 44100;
        float duration = 0.35f;
        int numSamples = (int)(sampleRate * duration);
        float[] samples = new float[numSamples];

        float[] modeFreqs = { 650f, 1180f, 1820f, 2750f, 4100f };
        float[] modeAmps = { 0.35f, 0.40f, 0.30f, 0.22f, 0.15f };
        float[] modeDecays = { 0.22f, 0.26f, 0.20f, 0.15f, 0.10f };

        System.Random rand = new System.Random(42);

        for (int i = 0; i < numSamples; i++)
        {
            float t = (float)i / sampleRate;

            float noiseEnv = (t < 0.03f) ? Mathf.Exp(-t / 0.007f) : 0f;
            float val = ((float)rand.NextDouble() * 2f - 1f) * noiseEnv * 0.4f;

            val += Mathf.Sin(2f * Mathf.PI * 120f * (1f + 0.3f * Mathf.Exp(-t / 0.02f)) * t) * 0.4f * Mathf.Exp(-t / 0.09f);

            for (int m = 0; m < modeFreqs.Length; m++)
            {
                float freq = modeFreqs[m];
                float env = Mathf.Exp(-t / modeDecays[m]);
                val += Mathf.Sin(2f * Mathf.PI * freq * t) * modeAmps[m] * env;
            }

            samples[i] = Mathf.Clamp(val * 0.8f, -1f, 1f);
        }

        proceduralBlockClip = AudioClip.Create("ProceduralShieldBlock", numSamples, 1, sampleRate, false);
        proceduralBlockClip.SetData(samples, 0);
        return proceduralBlockClip;
    }

    private bool IsNearDownedTeammate()
    {
        PlayerReviveController[] revs = Object.FindObjectsByType<PlayerReviveController>(FindObjectsInactive.Exclude);
        foreach (var r in revs)
        {
            if (r != null && r.gameObject != gameObject && r.IsDowned)
            {
                if (Vector2.Distance(transform.position, r.transform.position) <= r.reviveRadius)
                {
                    return true;
                }
            }
        }
        return false;
    }


    public void TriggerParrySpark()
    {
        if (characterSprite != null)
        {
            StartCoroutine(ParrySparkRoutine());
        }
    }

    private IEnumerator ParrySparkRoutine()
    {
        Color prevCol = characterSprite.color;
        characterSprite.color = new Color(1f, 0.95f, 0.4f, 1f); // درخشش طلایی هنگام دفع موفق تیر یا ضربه
        yield return new WaitForSeconds(0.08f);
        if (characterSprite != null)
        {
            characterSprite.color = originalColor;
        }
    }

    public void SetUpgradedStats(int newMaxHealth, int newAttackDamage, float newStaminaRegen)
    {
        int healthDiff = newMaxHealth - maxHealth;
        maxHealth = newMaxHealth;
        if (healthDiff > 0)
        {
            currentHealth = Mathf.Min(currentHealth + healthDiff, maxHealth);
        }

        baseAttackDamage = newAttackDamage;
        originalDamage = baseAttackDamage;

        if (playerType == PlayerType.Knight)
            knightStaminaRegenRate = newStaminaRegen;
        else
            archerStaminaRegenRate = newStaminaRegen;
    }
}