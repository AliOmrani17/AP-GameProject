using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldBoomerang : MonoBehaviour
{
    public enum BoomerangState { Outgoing, Returning }

    [Header("Flight Settings (Inspector Config)")]
    [Tooltip("حداکثر مسافتی که سپر به جلو پرواز می‌کند (چند واحد برود)")]
    public float maxDistance = 7f;

    [Tooltip("سرعت حرکت رو به جلو سپر")]
    public float outgoingSpeed = 13f;

    [Tooltip("سرعت بازگشت سپر به سمت شوالیه")]
    public float returnSpeed = 15f;

    [Tooltip("اندازه و اسکیل سپر (۱۳۰ درصد نسبت به حالت قبلی)")]
    public float shieldScale = 1.65f;

    [Tooltip("حداقل زمان پرواز قبل از امکان دریافت")]
    public float minFlightTimeBeforeCatch = 0.35f;

    [Tooltip("شعاع دریافت سپر هنگام بازگشت به شوالیه")]
    public float catchRadius = 0.55f;

    [Tooltip("تایم‌اوت حداکثر زمان پرواز برای بازگشت قطعی")]
    public float maxFlightTime = 5.0f;

    [Header("Damage Settings (Inspector Config)")]
    [Tooltip("میزان آسیب وارده به دشمنان در فاز رفت")]
    public int outgoingDamage = 20;

    [Tooltip("میزان آسیب وارده به دشمنان در فاز برگشت")]
    public int returnDamage = 15;

    [Tooltip("مدت زمان کند شدن دشمنان در رفت (ثانیه)")]
    public float outgoingSlowDuration = 0.8f;

    [Tooltip("مدت زمان کند شدن دشمنان در برگشت (ثانیه)")]
    public float returnSlowDuration = 0.5f;

    [Header("Audio Settings (Inspector Config)")]
    [Tooltip("صدای پرتاب سپر (در صورت خالی بودن هیچ صدایی پخش نمی‌شود)")]
    public AudioClip throwSound;

    [Tooltip("صدای دریافت یا پایان پرواز سپر (اختیاری)")]
    public AudioClip catchSound;

    [Header("Visual & Animation")]
    public float frameRate = 0.035f; // ~۲۸ فریم بر ثانیه برای چرخش بی‌وقفه
    private Sprite[] spinFrames;
    private SpriteRenderer sr;
    private CircleCollider2D col;
    private Rigidbody2D rb;

    private PlayerStateMachine ownerKnight;
    private Vector2 throwDirection;
    private Vector2 spawnPoint;
    private BoomerangState state = BoomerangState.Outgoing;

    private int currentFrameIndex = 0;
    private float animTimer = 0f;
    private float trailTimer = 0f;
    private float flightTimer = 0f;

    private HashSet<IDamageable> hitTargetsOutgoing = new HashSet<IDamageable>();
    private HashSet<IDamageable> hitTargetsReturn = new HashSet<IDamageable>();

    // نگهداری لیست افکت‌های دنباله جهت پاکسازی فوری و قطعی از صفحه
    private List<GameObject> activeGhosts = new List<GameObject>();

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();

        col = GetComponent<CircleCollider2D>();
        if (col == null) col = gameObject.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.38f;

        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        // تنظیم لایه رندر روی Layer 2 با اوردر بالا برای نمایش عالی روی همه اجزا
        sr.sortingLayerName = "Layer 2";
        sr.sortingOrder = 100;

        // اعمال اسکیل ۱۳۰ درصدی
        transform.localScale = new Vector3(shieldScale, shieldScale, 1f);

        spawnPoint = transform.position;

        LoadSpinFrames();
    }

    private void LoadSpinFrames()
    {
        spinFrames = new Sprite[16];
        for (int i = 0; i < 16; i++)
        {
            // ۱. تلاش برای بارگذاری از Resources
            spinFrames[i] = Resources.Load<Sprite>($"Knight_Shield_Spin/shield_spin_{i}");

            // ۲. پشتیبان: خواندن مستقیم بایت‌های تصویر از پروژه در ادیتور و بیلد
            if (spinFrames[i] == null)
            {
                spinFrames[i] = LoadSpriteDirect($"Resources/Knight_Shield_Spin/shield_spin_{i}.png");
            }
            if (spinFrames[i] == null)
            {
                spinFrames[i] = LoadSpriteDirect($"Character/Knight_Shield_Spin/shield_spin_{i}.png");
            }
        }

        if (spinFrames.Length > 0 && spinFrames[0] != null)
        {
            sr.sprite = spinFrames[0];
            sr.enabled = true;
        }
    }

    private Sprite LoadSpriteDirect(string relativePath)
    {
        string fullPath = Application.dataPath + "/" + relativePath;
        if (System.IO.File.Exists(fullPath))
        {
            byte[] bytes = System.IO.File.ReadAllBytes(fullPath);
            Texture2D tex = new Texture2D(96, 96, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            if (tex.LoadImage(bytes))
            {
                return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            }
        }
        return null;
    }

    public void Initialize(PlayerStateMachine knight, Vector2 direction)
    {
        this.ownerKnight = knight;
        this.throwDirection = direction.normalized;
        this.spawnPoint = transform.position;
        this.state = BoomerangState.Outgoing;
        this.flightTimer = 0f;
        this.currentFrameIndex = 0;
        this.animTimer = 0f;
        this.trailTimer = 0f;

        hitTargetsOutgoing.Clear();
        hitTargetsReturn.Clear();

        // تضمین اسکیل ۱۳۰ درصدی
        transform.localScale = new Vector3(shieldScale, shieldScale, 1f);

        if (ownerKnight != null)
        {
            ownerKnight.isShieldAirborne = true;

            // نادیده گرفتن فیزیکی کالیدرهای شوالیه تا هیچ باگ تداخل برخوردی رخ ندهد
            Collider2D[] knightColliders = ownerKnight.GetComponentsInChildren<Collider2D>();
            if (col != null)
            {
                foreach (Collider2D kCol in knightColliders)
                {
                    if (kCol != null)
                    {
                        Physics2D.IgnoreCollision(col, kCol, true);
                    }
                }
            }

            // پخش صدای پرتاب اختصاصی فقط در صورت تنظیم در اینسپکتور
            if (throwSound != null && ownerKnight.audioSource != null)
            {
                ownerKnight.audioSource.PlayOneShot(throwSound);
            }
        }

        if (spinFrames != null && spinFrames.Length > 0 && spinFrames[0] != null)
        {
            sr.sprite = spinFrames[0];
            sr.enabled = true;
        }
    }

    private void Update()
    {
        flightTimer += Time.deltaTime;

        if (flightTimer >= maxFlightTime || ownerKnight == null || ownerKnight.isDead)
        {
            ReleaseShieldAndDestroy();
            return;
        }

        UpdateSpinAnimation();
        UpdateGhostTrail();

        if (state == BoomerangState.Outgoing)
        {
            MoveOutgoing();
        }
        else
        {
            MoveReturning();
        }
    }

    private void UpdateSpinAnimation()
    {
        if (spinFrames == null || spinFrames.Length == 0) return;

        animTimer += Time.deltaTime;
        if (animTimer >= frameRate)
        {
            animTimer -= frameRate;
            currentFrameIndex = (currentFrameIndex + 1) % spinFrames.Length;
            if (spinFrames[currentFrameIndex] != null)
            {
                sr.sprite = spinFrames[currentFrameIndex];
            }
        }
    }

    private void UpdateGhostTrail()
    {
        trailTimer += Time.deltaTime;
        if (trailTimer >= 0.038f)
        {
            trailTimer = 0f;
            SpawnShieldGhost();
        }
    }

    private void SpawnShieldGhost()
    {
        if (sr == null || sr.sprite == null) return;

        GameObject ghost = new GameObject("ShieldTrailGhost");
        ghost.transform.position = transform.position;
        ghost.transform.rotation = transform.rotation;
        ghost.transform.localScale = transform.localScale;

        SpriteRenderer ghostSr = ghost.AddComponent<SpriteRenderer>();
        ghostSr.sprite = sr.sprite;
        ghostSr.sortingLayerID = sr.sortingLayerID;
        ghostSr.sortingLayerName = sr.sortingLayerName;
        ghostSr.sortingOrder = sr.sortingOrder - 1;

        // اسکریپت اختصاصی خودتخریب‌گر روی خود شیء شبح
        // این کار مانع از ماندن تصویر روی زمین حتی در صورت پاک شدن سپر می‌شود
        ShieldGhostFader fader = ghost.AddComponent<ShieldGhostFader>();
        fader.StartFade(new Color(1f, 0.9f, 0.4f, 0.5f), 0.16f);

        activeGhosts.Add(ghost);
    }

    private void CleanAllGhosts()
    {
        for (int i = 0; i < activeGhosts.Count; i++)
        {
            if (activeGhosts[i] != null)
            {
                Destroy(activeGhosts[i]);
            }
        }
        activeGhosts.Clear();
    }

    private void MoveOutgoing()
    {
        transform.position += (Vector3)(throwDirection * outgoingSpeed * Time.deltaTime);

        float distanceTraveled = Vector2.Distance(spawnPoint, transform.position);
        if (distanceTraveled >= maxDistance)
        {
            SwitchToReturn();
        }
    }

    private void MoveReturning()
    {
        if (ownerKnight == null)
        {
            ReleaseShieldAndDestroy();
            return;
        }

        Vector3 targetPos = ownerKnight.transform.position + Vector3.up * 0.45f;
        Vector2 toKnight = ((Vector2)targetPos - (Vector2)transform.position);
        float distanceToKnight = toKnight.magnitude;

        if (flightTimer >= minFlightTimeBeforeCatch && distanceToKnight <= catchRadius)
        {
            CatchShield();
            return;
        }

        Vector2 returnDir = toKnight.normalized;
        transform.position += (Vector3)(returnDir * returnSpeed * Time.deltaTime);
    }

    public void SwitchToReturn()
    {
        if (state == BoomerangState.Returning) return;
        state = BoomerangState.Returning;
    }

    private void CatchShield()
    {
        CleanAllGhosts();

        if (ownerKnight != null)
        {
            ownerKnight.isShieldAirborne = false;
            ownerKnight.TriggerParrySpark();

            if (catchSound != null && ownerKnight.audioSource != null)
            {
                ownerKnight.audioSource.PlayOneShot(catchSound);
            }
        }

        Destroy(gameObject);
    }

    private void ReleaseShieldAndDestroy()
    {
        CleanAllGhosts();

        if (ownerKnight != null)
        {
            ownerKnight.isShieldAirborne = false;
        }
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        CleanAllGhosts();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (ownerKnight != null && (collision.gameObject == ownerKnight.gameObject || collision.transform.IsChildOf(ownerKnight.transform)))
        {
            return;
        }

        bool isWall = false;
        if (!string.IsNullOrEmpty(collision.tag))
        {
            if (collision.CompareTag("Rock") || collision.CompareTag("barrel") || collision.CompareTag("box"))
            {
                isWall = true;
            }
            try
            {
                if (collision.CompareTag("Wall") || collision.CompareTag("Obstacle"))
                {
                    isWall = true;
                }
            }
            catch { }
        }

        if (!isWall && collision.gameObject != null)
        {
            string colName = collision.gameObject.name;
            if (colName.Contains("Wall") || colName.Contains("Pillar"))
            {
                isWall = true;
            }
        }

        if (isWall && flightTimer >= 0.15f)
        {
            SwitchToReturn();
            return;
        }

        // انهدام تیرهای دشمن
        EnemyArrow enemyArrow = collision.GetComponent<EnemyArrow>();
        if (enemyArrow != null)
        {
            Destroy(enemyArrow.gameObject);
            return;
        }

        // در حالت PvP در صورت برخورد با تیر آرچر
        if (PlayerStateMachine.IsPvPActive)
        {
            Arrow arrow = collision.GetComponent<Arrow>();
            if (arrow != null)
            {
                Destroy(arrow.gameObject);
                return;
            }
        }

        // آسیب و ناک‌بک به دشمنان (Piercing)
        EnemyBase enemy = collision.GetComponentInParent<EnemyBase>();
        if (enemy != null && ownerKnight != null && enemy.currentFloor == ownerKnight.currentFloor)
        {
            HashSet<IDamageable> targetSet = (state == BoomerangState.Outgoing) ? hitTargetsOutgoing : hitTargetsReturn;
            if (!targetSet.Contains(enemy))
            {
                targetSet.Add(enemy);

                int dmg = (state == BoomerangState.Outgoing) ? outgoingDamage : returnDamage;
                float slow = (state == BoomerangState.Outgoing) ? outgoingSlowDuration : returnSlowDuration;

                Vector2 knockDir = (state == BoomerangState.Outgoing) ? throwDirection : ((Vector2)ownerKnight.transform.position - (Vector2)transform.position).normalized;
                Vector2 knockback = knockDir * 4.5f;

                enemy.ApplyHeavyChargeHit(dmg, knockback, slow);

                if (DynamicSplitScreen.Instance != null && ownerKnight != null)
                {
                    DynamicSplitScreen.Instance.ShakeCameraForPlayer(ownerKnight.playerType);
                }
            }
            return;
        }

        // برخورد با حریف در PvP
        if (PlayerStateMachine.IsPvPActive && collision.gameObject != ownerKnight.gameObject)
        {
            PlayerStateMachine otherPlayer = collision.GetComponent<PlayerStateMachine>();
            if (otherPlayer != null && !otherPlayer.isDead)
            {
                HashSet<IDamageable> targetSet = (state == BoomerangState.Outgoing) ? hitTargetsOutgoing : hitTargetsReturn;
                if (!targetSet.Contains(otherPlayer))
                {
                    targetSet.Add(otherPlayer);

                    int dmg = (state == BoomerangState.Outgoing) ? outgoingDamage : returnDamage;
                    otherPlayer.TakeDamage(dmg, ownerKnight != null ? ownerKnight.transform : null);

                    if (DynamicSplitScreen.Instance != null)
                    {
                        DynamicSplitScreen.Instance.ShakeCameraForPlayer(otherPlayer.playerType);
                    }
                }
                return;
            }
        }

        // اشیای تخریب‌پذیر
        IDamageable damageable = collision.GetComponent<IDamageable>();
        if (damageable != null)
        {
            HashSet<IDamageable> targetSet = (state == BoomerangState.Outgoing) ? hitTargetsOutgoing : hitTargetsReturn;
            if (!targetSet.Contains(damageable))
            {
                targetSet.Add(damageable);
                int dmg = (state == BoomerangState.Outgoing) ? outgoingDamage : returnDamage;
                damageable.TakeDamage(dmg);
            }
        }
    }
}

/// <summary>
/// کامپوننت خودتخریب‌گر و محوشونده برای هاله شبحی دنباله سپر
/// به صورت کاملاً مستقل روی خود شیء شبح اجرا می‌شود تا هرگز تصویری روی زمین باقی نماند
/// </summary>
public class ShieldGhostFader : MonoBehaviour
{
    private SpriteRenderer sr;
    private Color startCol;
    private float fadeDuration = 0.16f;
    private float elapsed = 0f;

    public void StartFade(Color color, float duration)
    {
        sr = GetComponent<SpriteRenderer>();
        startCol = color;
        fadeDuration = duration;
        if (sr != null)
        {
            sr.color = startCol;
        }
        // نابودی اضطراری موتور یونیتی پس از اتمام مدت زمان
        Destroy(gameObject, fadeDuration + 0.05f);
    }

    private void Update()
    {
        if (sr == null) return;

        elapsed += Time.deltaTime;
        float alpha = Mathf.Lerp(startCol.a, 0f, elapsed / fadeDuration);
        sr.color = new Color(startCol.r, startCol.g, startCol.b, alpha);

        if (elapsed >= fadeDuration)
        {
            Destroy(gameObject);
        }
    }
}
