using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    [Header("Base Components")]
    public Rigidbody2D Rb { get; private set; }
    public Animator Anim { get; private set; }
    public EnemyStateMachine StateMachine { get; private set; }

    [Header("Base Stats")]
    public float moveSpeed = 3f;
    public float detectionRadius = 7f;
    public float attackRadius = 1.5f;

    [Header("Elevation System")]
    public int currentFloor = 1; // طبقه فعلی خود انمی (1، 2 یا 3)

    protected Transform currentTarget;

    protected virtual void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Anim = GetComponent<Animator>();
        StateMachine = new EnemyStateMachine();
    }

    protected virtual void Start()
    {
        // این متد را اینجا می‌نویسیم تا خطای کامپایل MeleeEnemyBase برطرف شود
    }

    protected virtual void Update()
    {
        FindClosestPlayer();

        // اگر استیت ماشین مقداردهی شده بود، آپدیتش کن
        StateMachine.CurrentState?.Update();
    }

    protected virtual void FixedUpdate()
    {
        StateMachine.CurrentState?.PhysicsUpdate();
    }

    public void FindClosestPlayer()
    {
        // پیدا کردن اسکریپتی که روی کاراکترهای پلیر چسبیده (باید بجای Player اسم کلاس مونو پلیرت را بگذاری)
        if (PlayerStateMachine.ActivePlayers.Count == 0)
        {
            currentTarget = null;
            return;
        }

        Transform closest = null;
        float minDistance = Mathf.Infinity;

        foreach (var player in PlayerStateMachine.ActivePlayers)
        {
            // فیلتر طبقات مپ: اگر شوالیه در طبقه انمی نباشد، انمی او را نادیده می‌گیرد
            if (player.currentFloor != this.currentFloor) continue;

            float distance = Vector2.Distance(transform.position, player.transform.position);

            // چک کردن محدوده رادار دید انمی
            if (distance < minDistance && distance <= detectionRadius)
            {
                minDistance = distance;
                closest = player.transform;
            }
        }

        currentTarget = closest;
    }

    public Transform GetTarget() => currentTarget;

    // رسم دایره رادار در ادیتور برای اینکه راحت‌تر محدوده دید انمی را تنظیم کنی
    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}