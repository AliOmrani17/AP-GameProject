using System.Collections.Generic;
using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    [Header("Player Settings")]
    public int playerID;
    public float moveSpeed;

    [Header("Health System")]
    public int maxHealth = 100;
    public int currentHealth;
    public bool isDead = false;

    [Header("Attack Settings (تغییر پویا در یونیتی و کد)")]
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
    public PlayerAttackState AttackState { get; private set; }

    public Rigidbody2D Rb { get; private set; }
    public Animator Anim { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public Vector2 LastMovedDirection { get; private set; }
    public bool AttackInput { get; private set; }

    public static List<PlayerStateMachine> ActivePlayers = new List<PlayerStateMachine>();

    [Header("Elevation")]
    public int currentFloor = 1;

    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Anim = GetComponent<Animator>();

        IdleState = new PlayerIdleState(this);
        MoveState = new PlayerMoveState(this);
        AttackState = new PlayerAttackState(this);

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
        if (playerID == 1)
        {
            float x = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
            float y = (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
            MoveInput = new Vector2(x, y);
        }
        else if (playerID == 2)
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

        if (playerID == 1)
        {
            AttackInput = Input.GetKeyDown(KeyCode.Space);
        }
        else if (playerID == 2)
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
        // رسم دایره دیباگ کاملاً متصل به مقادیر زنده اینسپکتور یونیتی
        Vector2 attackPosition = (Vector2)transform.position + LastMovedDirection * attackOffset;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPosition, attackRadius);
    }
}