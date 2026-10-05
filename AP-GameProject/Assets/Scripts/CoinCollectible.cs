using System.Collections;
using UnityEngine;

/// <summary>
/// اسکریپت سکه دراپ شده: از روی زمین به پرتاب درآمده، سپس با شتاب به سمت نزدیک‌ترین بازیکن جذب شده
/// و پس از جذب، فیدبک بصری و صوتی داده و به هاد (HUD) و موجودی سکه اضافه می‌شود.
/// </summary>
public class CoinCollectible : MonoBehaviour
{
    [Header("Coin Properties")]
    public int coinValue = 1;

    [Header("Magnet & Movement Settings")]
    public float initialPopDuration = 0.28f;
    public float popForce = 1.8f;
    public float startFlyDelay = 0.2f;
    public float initialFlySpeed = 5f;
    public float maxFlySpeed = 24f;
    public float acceleration = 28f;
    public float collectionDistance = 0.45f;
    public float maxLifetime = 60f;

    [Header("Visual Shimmer / Spin")]
    public bool enableSpinEffect = true;
    public float spinSpeed = 12f;

    private SpriteRenderer spriteRenderer;
    private Transform targetPlayer;
    private PlayerStateMachine targetPlayerScript;
    private float currentFlySpeed;
    private bool isFlying = false;
    private bool isCollected = false;
    private Vector3 initialScale;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        spriteRenderer.sortingOrder = 25; // بالاتر از زمین و اجسام معمولی
        initialScale = transform.localScale != Vector3.zero ? transform.localScale : Vector3.one;
    }

    private void Start()
    {
        EnsureSprite();
        currentFlySpeed = initialFlySpeed;
        StartCoroutine(PopAndSeekRoutine());
        Destroy(gameObject, maxLifetime);
    }

    private void Update()
    {
        if (isCollected) return;

        // افکت چرخش دوبعدی سکه با تغییر اسکیل محور افقی
        if (enableSpinEffect)
        {
            float spinScale = Mathf.Cos(Time.time * spinSpeed);
            transform.localScale = new Vector3(Mathf.Abs(spinScale) * initialScale.x, initialScale.y, initialScale.z);
        }

        if (isFlying)
        {
            FlyTowardsPlayer();
        }
    }

    private void EnsureSprite()
    {
        if (spriteRenderer.sprite != null) return;

        // تلاش برای بارگذاری اسپرایت تولید شده
        Sprite loadedSprite = Resources.Load<Sprite>("Coin");
        if (loadedSprite != null)
        {
            spriteRenderer.sprite = loadedSprite;
            return;
        }

        // اگر اسپرایت موجود نبود، اسپرایت طلایی دایره‌ای درجا تولید می‌شود
        spriteRenderer.sprite = GenerateFallbackCoinSprite();
    }

    private Sprite GenerateFallbackCoinSprite()
    {
        Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color goldCore = new Color(1f, 0.8f, 0.1f, 1f);
        Color goldBorder = new Color(0.5f, 0.32f, 0.05f, 1f);
        Color goldHighlight = new Color(1f, 1f, 0.8f, 1f);

        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(7.5f, 7.5f));
                if (dist > 7.2f)
                {
                    tex.SetPixel(x, y, Color.clear);
                }
                else if (dist > 5.8f)
                {
                    tex.SetPixel(x, y, goldBorder);
                }
                else if (dist < 3.5f && x <= 7 && y >= 7)
                {
                    tex.SetPixel(x, y, goldHighlight);
                }
                else
                {
                    tex.SetPixel(x, y, goldCore);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
    }

    private IEnumerator PopAndSeekRoutine()
    {
        // مرحله اول: پرتاب تصادفی روی زمین (Pop / Scatter)
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        if (randomDir == Vector2.zero) randomDir = Vector2.up;

        Vector3 startPos = transform.position;
        Vector3 targetPopPos = startPos + (Vector3)(randomDir * popForce);
        float elapsed = 0f;

        while (elapsed < initialPopDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / initialPopDuration;
            // حرکت با شتاب کاهنده
            float ease = Mathf.Sin(t * Mathf.PI * 0.5f);
            // قوس عمودی کوچک مثل پرش
            float arc = Mathf.Sin(t * Mathf.PI) * 0.6f;

            Vector3 currentPos = Vector3.Lerp(startPos, targetPopPos, ease);
            currentPos.y += arc;
            transform.position = currentPos;

            yield return null;
        }

        yield return new WaitForSeconds(startFlyDelay);

        // یافتن نزدیک‌ترین بازیکن برای جذب
        FindTargetPlayer();
        isFlying = true;
    }

    private void FindTargetPlayer()
    {
        targetPlayer = null;
        targetPlayerScript = null;
        float minDistSq = float.MaxValue;

        if (PlayerStateMachine.ActivePlayers != null && PlayerStateMachine.ActivePlayers.Count > 0)
        {
            foreach (var player in PlayerStateMachine.ActivePlayers)
            {
                if (player == null || player.isDead) continue;

                float distSq = ((Vector2)player.transform.position - (Vector2)transform.position).sqrMagnitude;
                if (distSq < minDistSq)
                {
                    minDistSq = distSq;
                    targetPlayer = player.transform;
                    targetPlayerScript = player;
                }
            }
        }

        // جستجوی اضافه در صورت خالی بودن لیست استاتیک
        if (targetPlayer == null)
        {
            PlayerStateMachine[] found = Object.FindObjectsByType<PlayerStateMachine>(FindObjectsSortMode.None);
            foreach (var p in found)
            {
                if (p != null && !p.isDead)
                {
                    targetPlayer = p.transform;
                    targetPlayerScript = p;
                    break;
                }
            }
        }
    }

    private void FlyTowardsPlayer()
    {
        // در صورت از دست رفتن تارگت، دوباره جستجو کن
        if (targetPlayer == null || (targetPlayerScript != null && targetPlayerScript.isDead))
        {
            FindTargetPlayer();
            if (targetPlayer == null) return;
        }

        Vector3 playerCenter = targetPlayer.position + Vector3.up * 0.5f;
        Vector3 dir = (playerCenter - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, playerCenter);

        currentFlySpeed = Mathf.MoveTowards(currentFlySpeed, maxFlySpeed, acceleration * Time.deltaTime);
        transform.position += dir * (currentFlySpeed * Time.deltaTime);

        // وقتی سکه به بازیکن رسید
        if (distance <= collectionDistance)
        {
            CollectCoin();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        PlayerStateMachine p = other.GetComponent<PlayerStateMachine>();
        if (p != null && !p.isDead)
        {
            targetPlayerScript = p;
            CollectCoin();
        }
    }

    private void CollectCoin()
    {
        if (isCollected) return;
        isCollected = true;

        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.CollectCoin(targetPlayerScript, coinValue, transform.position);
        }
        else
        {
            // اگر CoinManager در صحنه نبود، مستقیماً به UpgradeManager بفرست
            if (UpgradeManager.Instance != null)
            {
                UpgradeManager.Instance.AddCoins(coinValue);
            }
        }

        StartCoroutine(AbsorbAndDestroyRoutine());
    }

    private IEnumerator AbsorbAndDestroyRoutine()
    {
        // فیدبک محو شدن سریع و جمع شدن سکه به سمت نقطه برخورد
        float elapsed = 0f;
        float duration = 0.12f;
        Vector3 initialS = transform.localScale;
        Color initialC = spriteRenderer.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(initialS, Vector3.zero, t);
            spriteRenderer.color = Color.Lerp(initialC, new Color(1f, 1f, 0.4f, 0f), t);
            yield return null;
        }

        Destroy(gameObject);
    }
}
