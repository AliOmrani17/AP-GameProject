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

    public int AttackDamage
    {
        get => baseAttackDamage;
        set => baseAttackDamage = value;
    }

    [Header("State System")]
    private PlayerBaseState currentState;
    public PlayerIdleState IdleState { get; private set; }
    public PlayerMoveState MoveState { get; private set; }
    public PlayerBaseState AttackState { get; private set; }
    public PlayerCutsceneState CutsceneState { get; private set; }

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
    public float shootDelay = 0.9f;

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
        CutsceneState = new PlayerCutsceneState(this);

        if (playerType == PlayerType.Knight)
        {
            AttackState = new PlayerAttackState(this);
        }
        else if (playerType == PlayerType.Archer)
        {
            AttackState = new PlayerRangedAttackState(this);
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

        if (playerType == PlayerType.Knight)
        {
            if (overrideAnimator != null) Anim.runtimeAnimatorController = overrideAnimator;
        }
        else if (playerType == PlayerType.Archer)
        {
            if (baseAnimator != null) Anim.runtimeAnimatorController = baseAnimator;
        }

        SwitchState(IdleState);
    }

    void Update()
    {
        if (isDead) return;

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

    // پیاده‌سازی متد اول اینترفیس (بدون پاس دادن اتکر)
    public void TakeDamage(int damageAmount)
    {
        TakeDamage(damageAmount, null);
    }

    // پیاده‌سازی متد اصلی اینترفیس (به همراه اتکر) که ارور را برطرف می‌کند
    public void TakeDamage(int damageAmount, Transform attacker)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        TriggerFlashEffect();

        if (DynamicSplitScreen.Instance != null)
        {
            DynamicSplitScreen.Instance.ShakeCameraForPlayer(playerType);
        }

        if (currentHealth <= 0)
        {
            isDead = true;
            Rb.linearVelocity = Vector2.zero;
            Anim.Play("Death");

            if (ActivePlayers.Contains(this))
            {
                ActivePlayers.Remove(this);
            }
            FindObjectOfType<GameOverManager>()?.ShowGameOverMenu();
        }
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

        if (playerType == PlayerType.Knight)
        {
            MoveInput = knightInput.Move.ReadValue<Vector2>();
            AttackInput = isWeaponUnlocked && knightInput.Attack.WasPressedThisFrame();
        }
        else if (playerType == PlayerType.Archer)
        {
            MoveInput = archerInput.Move.ReadValue<Vector2>();
            AttackInput = isWeaponUnlocked && archerInput.Attack.WasPressedThisFrame();
        }

        if (MoveInput != Vector2.zero)
        {
            MoveInput = MoveInput.normalized;
            LastMovedDirection = MoveInput;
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

        if (playerType == PlayerType.Knight)
        {
            if (baseAnimator != null) Anim.runtimeAnimatorController = baseAnimator;
        }
        else if (playerType == PlayerType.Archer)
        {
            if (overrideAnimator != null) Anim.runtimeAnimatorController = overrideAnimator;
        }
    }
}