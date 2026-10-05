using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>
/// اسکریپت افکت دراپ خاکستر شبح‌وار (Shadow Ash Collectible):
/// اسپرایت دوم دراپ شده از انمی‌ها و آبجکت‌ها بر اساس تم دارک سولز و بازی Control.
/// هنگام مرگ انمی با پرتاب قوسی به هوا برمی‌خیزد، به شکل اثیری معلق مانده، فریم‌های متوالی
/// خاکستر شبح‌وار را پخش می‌کند و با شتاب مگنتی به سمت کاراکتر بازیکن کشیده شده و جذب می‌شود.
/// </summary>
public class CoinCollectible : MonoBehaviour
{
    [Header("Value and Lifetime")]
    public int coinValue = 1;
    public float maxLifetime = 60f;

    [Header("Shadow Ash Animation (8 Frames)")]
    public float animationFps = 10f;
    public Sprite[] customAnimationFrames;

    [Header("Magnet and Movement Settings")]
    public float initialPopDuration = 0.28f;
    public float popForce = 1.6f;
    public float startFlyDelay = 0.22f;
    public float initialFlySpeed = 4.5f;
    public float maxFlySpeed = 24f;
    public float acceleration = 30f;
    public float collectionDistance = 0.5f;

    [Header("Ethereal Breathing and Floating")]
    public bool enableEtherealEffect = true;
    public float breatheSpeed = 4.5f;
    public float breatheAmount = 0.08f;
    public float swaySpeed = 3f;
    public float swayAngle = 10f;

    // کش کردن استاتیک اسپرایت‌ها جهت مصرف بهینه حافظه و عملکرد بالای ۶۰ فریم
    private static Sprite[] cachedAshFrames;

    private SpriteRenderer spriteRenderer;
    private Transform targetPlayer;
    private PlayerStateMachine targetPlayerScript;
    private float currentFlySpeed;
    private bool isFlying = false;
    private bool isCollected = false;
    private Vector3 initialScale;
    private float animRandomOffset;
    private Sprite[] activeFrames;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        spriteRenderer.sortingOrder = 25; // بالاتر از پس‌زمینه و زمین

        if (transform.localScale == Vector3.zero || transform.localScale == Vector3.one)
        {
            transform.localScale = new Vector3(0.55f, 0.55f, 1f);
        }
        initialScale = transform.localScale;
        animRandomOffset = Random.Range(0f, 100f);
    }

    private void Start()
    {
        InitializeFrames();
        currentFlySpeed = initialFlySpeed;
        StartCoroutine(PopAndSeekRoutine());
        Destroy(gameObject, maxLifetime);
    }

    private void Update()
    {
        if (isCollected) return;

        // پخش انیمیشن فریم‌های خاکستر شبح‌وار (Shadow Ash 8 frames)
        if (activeFrames != null && activeFrames.Length > 0)
        {
            int frameIdx = (int)((Time.time + animRandomOffset) * animationFps) % activeFrames.Length;
            if (activeFrames[frameIdx] != null)
            {
                spriteRenderer.sprite = activeFrames[frameIdx];
            }
        }

        // افکت معلق بودن، تنفس و نوسان اثیری خاکستر در هوا
        if (enableEtherealEffect)
        {
            float breathe = 1f + Mathf.Sin((Time.time + animRandomOffset) * breatheSpeed) * breatheAmount;
            transform.localScale = initialScale * breathe;

            float angle = Mathf.Sin((Time.time + animRandomOffset) * swaySpeed) * swayAngle;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        if (isFlying)
        {
            FlyTowardsPlayer();
        }
    }

    public static void InvalidateCache()
    {
        cachedAshFrames = null;
    }

    private void InitializeFrames()
    {
        if (customAnimationFrames != null && customAnimationFrames.Length > 0)
        {
            activeFrames = customAnimationFrames;
            if (spriteRenderer.sprite == null) spriteRenderer.sprite = activeFrames[0];
            return;
        }

        if (cachedAshFrames == null || cachedAshFrames.Length == 0)
        {
            cachedAshFrames = LoadShadowAshFrames();
        }

        activeFrames = cachedAshFrames;

        if (activeFrames != null && activeFrames.Length > 0 && activeFrames[0] != null)
        {
            spriteRenderer.sprite = activeFrames[0];
        }
        else
        {
            spriteRenderer.sprite = GenerateFallbackAshSprite();
        }
    }

    private static Sprite[] LoadShadowAshFrames()
    {
        // ۱. تلاش برای بارگذاری فریم‌های منفرد از مسیر Resources/ShadowAsh/
        Sprite[] loaded = new Sprite[8];
        bool allFound = true;

        for (int i = 0; i < 8; i++)
        {
            Sprite s = Resources.Load<Sprite>("ShadowAsh/ShadowAsh_" + i);
            if (s != null)
            {
                loaded[i] = s;
            }
            else
            {
                allFound = false;
                break;
            }
        }

        if (allFound) return loaded;

        // ۲. تلاش برای LoadAll از منابع ShadowAsh
        Sprite[] allSprites = Resources.LoadAll<Sprite>("ShadowAsh");
        if (allSprites != null && allSprites.Length >= 8)
        {
            return allSprites;
        }

        // ۳. تلاش مستقیم از روی فایل‌های پروژه با File.ReadAllBytes (تضمین کارکرد فوری در ادیتور بدون نیاز به انتظار ری‌لود)
        string[] searchPaths = new string[]
        {
            Path.Combine(Application.dataPath, "Resources", "ShadowAsh"),
            Path.Combine(Application.dataPath, "Sprites", "AshDrops", "ShadowAsh")
        };

        foreach (string basePath in searchPaths)
        {
            if (Directory.Exists(basePath))
            {
                bool diskLoaded = true;
                Sprite[] diskSprites = new Sprite[8];
                for (int i = 0; i < 8; i++)
                {
                    string filePath = Path.Combine(basePath, $"ShadowAsh_{i}.png");
                    if (File.Exists(filePath))
                    {
                        byte[] fileData = File.ReadAllBytes(filePath);
                        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                        tex.filterMode = FilterMode.Bilinear;
                        if (tex.LoadImage(fileData))
                        {
                            diskSprites[i] = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                        }
                        else
                        {
                            diskLoaded = false;
                            break;
                        }
                    }
                    else
                    {
                        diskLoaded = false;
                        break;
                    }
                }

                if (diskLoaded) return diskSprites;
            }
        }

        // ۴. بارگذاری تک‌اسپرایت اصلی
        Sprite singleSprite = Resources.Load<Sprite>("ShadowAsh");
        if (singleSprite != null)
        {
            return new Sprite[] { singleSprite };
        }

        Sprite oldCoin = Resources.Load<Sprite>("Coin");
        if (oldCoin != null)
        {
            return new Sprite[] { oldCoin };
        }

        return null;
    }

    private Sprite GenerateFallbackAshSprite()
    {
        Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color core = new Color(0.22f, 0.25f, 0.32f, 0.95f);
        Color wisp = new Color(0.42f, 0.45f, 0.55f, 0.55f);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
                if (dist > 15f)
                {
                    tex.SetPixel(x, y, Color.clear);
                }
                else if (dist > 8f)
                {
                    tex.SetPixel(x, y, Color.Lerp(wisp, Color.clear, (dist - 8f) / 7f));
                }
                else
                {
                    tex.SetPixel(x, y, Color.Lerp(core, wisp, dist / 8f));
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
    }

    private IEnumerator PopAndSeekRoutine()
    {
        // پرتاب اولیه قوسی ملایم به بالا و اطراف (مشابه ذرات رها شده در Control)
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        if (randomDir == Vector2.zero) randomDir = Vector2.up;

        Vector3 startPos = transform.position;
        Vector3 targetPopPos = startPos + (Vector3)(randomDir * popForce);
        float elapsed = 0f;

        while (elapsed < initialPopDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / initialPopDuration;
            float ease = Mathf.Sin(t * Mathf.PI * 0.5f);
            float arc = Mathf.Sin(t * Mathf.PI) * 0.55f;

            Vector3 currentPos = Vector3.Lerp(startPos, targetPopPos, ease);
            currentPos.y += arc;
            transform.position = currentPos;

            yield return null;
        }

        // معلق ماندن کوتاه در هوا
        yield return new WaitForSeconds(startFlyDelay);

        // قفل مغناطیسی روی نزدیک‌ترین بازیکن زنده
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
            if (UpgradeManager.Instance != null)
            {
                UpgradeManager.Instance.AddCoins(coinValue);
            }
        }

        StartCoroutine(AbsorbAndDestroyRoutine());
    }

    private IEnumerator AbsorbAndDestroyRoutine()
    {
        float elapsed = 0f;
        float duration = 0.14f;
        Vector3 initialS = transform.localScale;
        Color initialC = spriteRenderer.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(initialS, Vector3.zero, t);
            spriteRenderer.color = Color.Lerp(initialC, new Color(0.85f, 0.9f, 1f, 0f), t);
            yield return null;
        }

        Destroy(gameObject);
    }
}
