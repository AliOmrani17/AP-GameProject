using System.Collections.Generic;
using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    public enum PlayerType { Knight, Archer }
    [Header("Character Class Settings")]
    public PlayerType playerType;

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
    public float attackOffset = 0.8f; // فاصله نقطه مرکز دایره ضربه از پلیر

    // پروپرتی عمومی برای دسترسی و تغییر دمیج از کدهای دیگر (مثال: معجون یا لول آپ)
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

    public Rigidbody2D Rb { get; private set; }
    public Animator Anim { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public Vector2 LastMovedDirection { get; private set; }
    public bool AttackInput { get; private set; }

    public static List<PlayerStateMachine> ActivePlayers = new List<PlayerStateMachine>();

    [Header("Elevation")]
    public int currentFloor = 1;

    public GameObject arrowPrefab;

    [Header("Ranged Attack Settings")]
    public Transform arrowSpawnPoint;
    public float shootDelay = 0.9f;


    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Anim = GetComponent<Animator>();

        IdleState = new PlayerIdleState(this);
        MoveState = new PlayerMoveState(this);

        // بررسی نوع پلیر برای تخصیص استیت حمله مناسب
        if (playerType == PlayerType.Knight)
        {
            AttackState = new PlayerAttackState(this); // استیت شمشیرزنی قبلی
        }
        else if (playerType == PlayerType.Archer)
        {
            AttackState = new PlayerRangedAttackState(this); // استیت تیراندازی جدید
        }

        LastMovedDirection = new Vector2(0, -1);
    }

    void Start()
    {
        currentHealth = maxHealth;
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

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;

        if (currentHealth <= 0)
        {
            isDead = true;
            Rb.linearVelocity = Vector2.zero;
            Anim.Play("Death");
        }
    }

    private void ReadInput()
    {
        if (playerType == PlayerType.Knight)
        {
            float x = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
            float y = (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
            MoveInput = new Vector2(x, y);
        }
        else if (playerType == PlayerType.Archer)
        {
            float x = (Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
            float y = (Input.GetKey(KeyCode.UpArrow) ? 1 : 0) - (Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
            MoveInput = new Vector2(x, y);
        }

        if (MoveInput != Vector2.zero)
        {
            MoveInput = MoveInput.normalized;
            LastMovedDirection = MoveInput;
        }

        if (playerType == PlayerType.Knight)
        {
            AttackInput = Input.GetKeyDown(KeyCode.Space);
        }
        else if (playerType == PlayerType.Archer)
        {
            AttackInput = Input.GetKeyDown(KeyCode.Return);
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
        ActivePlayers.Remove(this);
    }

    private void OnDrawGizmosSelected()
    {
        // فقط اگر پلیر از نوع شوالیه بود، دایره دیباگ ضربه رو رسم کن
        if (playerType == PlayerType.Knight)
        {
            Vector2 attackPosition = (Vector2)transform.position + LastMovedDirection * attackOffset;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPosition, attackRadius);
        }
    }
}