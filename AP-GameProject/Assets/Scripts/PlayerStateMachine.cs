using System.Collections.Generic;
using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    [Header("Player Settings")]
    public int playerID;
    public float moveSpeed;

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

    // ۲. متغیر تعیین طبقه کاراکتر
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
        SwitchState(IdleState);
    }

    void Update()
    {
        ReadInput();

        currentState?.Update();
    }

    void FixedUpdate()
    {
        currentState?.FixedUpdate();
    }

    public void SwitchState(PlayerBaseState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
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

    

    // ... بقیه کدهای خودت (مثل استیت ماشین و متدهای آپدیت) اینجا هستند ...

    // ۳. متدهای ثبت‌نام و حذف از لیست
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
}