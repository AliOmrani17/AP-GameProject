using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// تیر سنگین و پرقدرت باد (مهارت دوم آرچر):
/// ۱. سریع‌تر از تیر عادی حرکت می‌کند (پیش‌فرض ۲۲ واحد بر ثانیه)
/// ۲. پرتابه آیرودینامیک و شیک با یک خط دنباله تیز و ظریف (بدون شلوغی بصری) و حلقه‌های ملایم شکست باد (Slipstream Rings)
/// ۳. نفوذکننده (Piercing): با برخورد به دشمنان از بین نمی‌رود و به مسیر خود ادامه می‌دهد
/// ۴. در هر برخورد یک انفجار دایره‌ای زیبا ایجاد کرده و در شعاع قابل تنظیم به تمام دشمنان آسیب و ناک‌بک می‌زند
/// </summary>
public class HeavyArrow : MonoBehaviour
{
    [Header("Flight Settings")]
    [Tooltip("سرعت حرکت تیر در هوا (بسیار سریع‌تر از تیر عادی)")]
    public float speed = 22f;

    [Tooltip("مدت زمان زنده ماندن تیر قبل از نابودی خودکار")]
    public float lifeTime = 3.5f;

    [Header("Visual & Color Customization (Inspector)")]
    [Tooltip("رنگ اسپرایت تیر سنگین (سفید درخشان با ته‌رنگ سبزآبی)")]
    public Color arrowColor = new Color(0.88f, 1f, 0.94f, 1f);

    [Tooltip("رنگ هسته خط دنباله صوتی")]
    public Color windCoreColor = new Color(0.85f, 1f, 0.93f, 1f);

    [Tooltip("رنگ تندباد دنباله (دقیقاً منطبق بر هاله دش سبز-آبی آرچر)")]
    public Color windPrimaryColor = new Color(0.3f, 1f, 0.6f, 1f);

    [Tooltip("آیا حلقه‌های صوتی ماخ در انتهای تیر پدیدار شوند؟")]
    public bool enableSlipstreamRings = true;

    [Header("Damage & AoE Settings")]
    [Tooltip("ضریب آسیب مستقیم به دشمنی که تیر از آن عبور می‌کند (پیش‌فرض ۲.۵ برابر آسیب تیر عادی - قابل تنظیم در اینسپکتور)")]
    public float directDamageMultiplier = 2.5f;

    [Tooltip("شعاع انفجار دایره‌ای باد در هر برخورد (قابل تنظیم در اینسپکتور)")]
    public float explosionRadius = 2.4f;

    [Tooltip("میزان آسیب محیطی انفجار باد به دشمنان اطراف")]
    public int aoeDamage = 45;

    [Tooltip("شدت پرتاب و ناک‌بک دشمنان در انفجار باد")]
    public float knockbackForce = 5.2f;

    [Header("Bush Radar Settings")]
    public float revealRadius = 3.5f;
    public float fadeDuration = 0.25f;
    public float revealDuration = 1.2f;
    [Range(0f, 1f)] public float targetAlpha = 0.3f;

    [Header("Audio Settings")]
    public AudioClip windHitSound;

    private int baseDamage;
    private int arrowFloor;
    private GameObject shooter;
    private PlayerStateMachine.PlayerType shooterType = PlayerStateMachine.PlayerType.Archer;

    // نگهداری اهداف نفوذ شده جهت جلوگیری از آسیب مکرر در هر فریم عبور تیر
    private HashSet<IDamageable> piercedTargets = new HashSet<IDamageable>();
    private HashSet<SpriteRenderer> detectedBushes = new HashSet<SpriteRenderer>();

    // جلوه‌های بصری تیز و آیرودینامیک
    private TrailRenderer mainTrail;
    private float ringTimer = 0f;
    private const float RING_INTERVAL = 0.075f;

    private Collider2D[] scanResults = new Collider2D[16];
    private float scanTimer = 0f;
    private const float SCAN_INTERVAL = 0.08f;

    private void Awake()
    {
        SetupVisualsAndWindTrail();
    }

    public void Setup(int dmg, int floor, GameObject owner, PlayerStateMachine.PlayerType type = PlayerStateMachine.PlayerType.Archer)
    {
        this.baseDamage = dmg;
        this.arrowFloor = floor;
        this.shooter = owner;
        this.shooterType = type;

        // محاسبه پیش‌فرض AoE بر اساس آسیب آرچر در صورت صفر بودن
        if (aoeDamage <= 0)
        {
            aoeDamage = Mathf.RoundToInt(baseDamage * 1.75f);
        }

        Destroy(gameObject, lifeTime);
    }

    private void SetupVisualsAndWindTrail()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = arrowColor;
            sr.sortingLayerName = "Layer 2";
            sr.sortingOrder = 10;
        }

        // ایجاد خط دنباله صوتی تیز و ظریف (بدون شلوغی و محوشدگی سریع)
        mainTrail = GetComponent<TrailRenderer>();
        if (mainTrail == null)
        {
            mainTrail = gameObject.AddComponent<TrailRenderer>();
        }

        mainTrail.material = WindEffectsHelper.GetSpriteDefaultMaterial();
        mainTrail.time = 0.11f;          // رد کوتاه و سریع به جای خطوط کشدار و شلوغ
        mainTrail.startWidth = 0.16f;    // عرض آیرودینامیک و ظریف
        mainTrail.endWidth = 0.005f;     // باریک شدن تیز در انتها
        mainTrail.sortingLayerName = "Layer 2";
        mainTrail.sortingOrder = 9;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(windCoreColor, 0.0f),
                new GradientColorKey(windPrimaryColor, 0.35f),
                new GradientColorKey(new Color(windPrimaryColor.r * 0.8f, windPrimaryColor.g, windPrimaryColor.b * 0.9f), 1.0f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0.95f, 0.0f),
                new GradientAlphaKey(0.60f, 0.4f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );
        mainTrail.colorGradient = gradient;
    }

    private void Update()
    {
        float moveDist = speed * Time.deltaTime;
        Vector2 dir = transform.right;

        RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, dir, moveDist);
        foreach (var hit in hits)
        {
            if (hit.collider == null || hit.collider.gameObject == gameObject) continue;
            if (hit.collider.gameObject == shooter) continue;

            if (Arrow.IsWallOrObstacle(hit.collider))
            {
                transform.position = hit.point;
                TriggerWindExplosion(transform.position);
                Destroy(gameObject);
                return;
            }
        }

        // حرکت مستقیم رو به جلو با سرعت بالا
        transform.Translate(Vector2.right * moveDist);

        // تولید حلقه‌های ملایم شکست صوتی در انتهای تیر (شبیه گلوله فراصوت انیمه‌ای)
        if (enableSlipstreamRings)
        {
            ringTimer -= Time.deltaTime;
            if (ringTimer <= 0f)
            {
                ringTimer = RING_INTERVAL;
                Vector3 ringPos = transform.position - (transform.right * 0.28f);
                WindSlipstreamRing.Spawn(ringPos, windPrimaryColor);
            }
        }

        // اسکن و محوسازی بوته‌ها در طول مسیر
        ScanBushesMidAir();
    }

    private void ScanBushesMidAir()
    {
        scanTimer -= Time.deltaTime;
        if (scanTimer > 0) return;
        scanTimer = SCAN_INTERVAL;

        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = true;
        int count = Physics2D.OverlapCircle(transform.position, revealRadius, filter, scanResults);

        for (int i = 0; i < count; i++)
        {
            var col = scanResults[i];
            if (col != null && col.CompareTag("Bush"))
            {
                SpriteRenderer bushSr = col.GetComponent<SpriteRenderer>();
                if (bushSr != null && !detectedBushes.Contains(bushSr))
                {
                    detectedBushes.Add(bushSr);
                    StartCoroutine(FadeAndRestoreBushRoutine(bushSr));
                }
            }
        }
    }

    private IEnumerator FadeAndRestoreBushRoutine(SpriteRenderer targetSr)
    {
        if (targetSr == null) yield break;

        Color startColor = targetSr.color;
        Color ghostColor = new Color(startColor.r, startColor.g, startColor.b, targetAlpha);
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            if (targetSr == null) yield break;
            elapsed += Time.deltaTime;
            targetSr.color = Color.Lerp(startColor, ghostColor, elapsed / fadeDuration);
            yield return null;
        }
        if (targetSr != null) targetSr.color = ghostColor;

        yield return new WaitForSeconds(revealDuration);

        Color normalColor = new Color(startColor.r, startColor.g, startColor.b, 1f);
        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            if (targetSr == null) yield break;
            elapsed += Time.deltaTime;
            targetSr.color = Color.Lerp(ghostColor, normalColor, elapsed / fadeDuration);
            yield return null;
        }
        if (targetSr != null) targetSr.color = normalColor;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == shooter) return;

        // برخورد با بازیکن در PvP یا دفاع شوالیه
        PlayerStateMachine hitPlayer = collision.GetComponent<PlayerStateMachine>();
        if (hitPlayer != null)
        {
            if (hitPlayer.isShielding && collision.gameObject != shooter && !hitPlayer.isDead)
            {
                hitPlayer.DeflectArrow(transform.position);
                TriggerWindExplosion(transform.position);
                Destroy(gameObject);
                return;
            }

            if (PlayerStateMachine.IsPvPActive && collision.gameObject != shooter && !hitPlayer.isDead)
            {
                int directDmg = Mathf.RoundToInt(baseDamage * directDamageMultiplier);
                hitPlayer.TakeDamage(directDmg, shooter != null ? shooter.transform : null);
                TriggerWindExplosion(transform.position);
                // در PvP تیر با اصابت به بازیکن منفجر و منهدم می‌شود
                Destroy(gameObject);
            }
            return;
        }

        // برخورد با دشمنان (نفوذ کامل بدون تخریب تیر)
        EnemyBase enemy = collision.GetComponentInParent<EnemyBase>();
        if (enemy != null)
        {
            if (enemy.currentFloor == arrowFloor && !piercedTargets.Contains(enemy))
            {
                piercedTargets.Add(enemy);

                if (enemy.GetTarget() == null)
                {
                    enemy.FindClosestPlayer();
                }

                Vector2 shooterPos = shooter != null ? (Vector2)shooter.transform.position : (Vector2)transform.position;
                int directDmg = Mathf.RoundToInt(baseDamage * directDamageMultiplier);

                // اعمال آسیب مستقیم سنگین به دشمنی که تیر از آن عبور کرد
                enemy.TakeDamage(directDmg, shooterPos);

                // ایجاد انفجار دایره‌ای باد و اعمال دمیج و ناک‌بک محیطی به همه دشمنان اطراف در شعاع explosionRadius
                TriggerWindExplosion(transform.position, enemy);

                // نکته کلیدی: تیر نابود نمی‌شود و به مسیرش ادامه می‌دهد!
                return;
            }
        }
        else
        {
            // اشیای تخریب‌پذیر
            IDamageable damageable = collision.GetComponent<IDamageable>();
            if (damageable != null && !piercedTargets.Contains(damageable))
            {
                piercedTargets.Add(damageable);
                int directDmg = Mathf.RoundToInt(baseDamage * directDamageMultiplier);
                damageable.TakeDamage(directDmg);

                TriggerWindExplosion(transform.position);
                return;
            }
        }

        // برخورد با دیوار و موانع محیطی: ایجاد انفجار نهایی باد و نابودی تیر
        if (Arrow.IsWallOrObstacle(collision))
        {
            TriggerWindExplosion(transform.position);
            Destroy(gameObject);
            return;
        }
    }

    /// <summary>
    /// فعال‌سازی انفجار دایره‌ای باد در نقطه برخورد، همراه با دمیج شعاعی و پرتاب دشمنان
    /// </summary>
    private void TriggerWindExplosion(Vector3 explosionPos, EnemyBase directHitEnemy = null)
    {
        // ۱. ایجاد افکت بصری انفجار دایره‌ای باد و پره‌های هلالی چرخنده
        WindEffectsHelper.SpawnWindExplosion(explosionPos, explosionRadius, shooterType);

        // ۲. محاسبه دمیج شعاعی (AoE) و ناک‌بک به تمام دشمنان در شعاع explosionRadius
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(explosionPos, explosionRadius);
        HashSet<IDamageable> aoeDamaged = new HashSet<IDamageable>();

        foreach (Collider2D col in hitColliders)
        {
            if (col.gameObject == gameObject || col.gameObject == shooter) continue;

            EnemyBase nearbyEnemy = col.GetComponentInParent<EnemyBase>();
            if (nearbyEnemy != null && nearbyEnemy.currentFloor == arrowFloor)
            {
                // دشمن اصلی آسیب مستقیم خورده، ولی با موج شوک ناک‌بک دریافت می‌کند
                if (nearbyEnemy == directHitEnemy)
                {
                    Vector2 push = ((Vector2)nearbyEnemy.transform.position - (Vector2)explosionPos).normalized;
                    if (push == Vector2.zero) push = (Vector2)transform.right;
                    nearbyEnemy.ApplyHeavyChargeHit(0, push * knockbackForce, 0.4f);
                    continue;
                }

                if (!aoeDamaged.Contains(nearbyEnemy))
                {
                    aoeDamaged.Add(nearbyEnemy);

                    Vector2 pushDir = ((Vector2)nearbyEnemy.transform.position - (Vector2)explosionPos).normalized;
                    if (pushDir == Vector2.zero) pushDir = (Vector2)transform.right;

                    // اعمال آسیب محیطی و پرتاب (Knockback) با موج انفجار باد
                    nearbyEnemy.ApplyHeavyChargeHit(aoeDamage, pushDir * knockbackForce, 0.5f);
                }
                continue;
            }

            IDamageable otherDamageable = col.GetComponent<IDamageable>();
            if (otherDamageable != null && !aoeDamaged.Contains(otherDamageable))
            {
                aoeDamaged.Add(otherDamageable);
                otherDamageable.TakeDamage(aoeDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = windPrimaryColor;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }

    /// <summary>
    /// ساخت رانتایم تیر سنگین در صورتی که در اینسپکتور پری‌فب ست نشده باشد
    /// </summary>
    public static GameObject CreateRuntimeHeavyArrow(Vector3 position, Quaternion rotation)
    {
        GameObject arrowObj = new GameObject("HeavyArrow");
        arrowObj.transform.position = position;
        arrowObj.transform.rotation = rotation;
        arrowObj.transform.localScale = new Vector3(-2.05f, 1.55f, 7.8f);

        SpriteRenderer sr = arrowObj.AddComponent<SpriteRenderer>();
        Sprite arrowSprite = Resources.Load<Sprite>("ArrowSprite");
        if (arrowSprite == null)
        {
            var existingArrow = Resources.Load<GameObject>("Arrow");
            if (existingArrow != null)
            {
                var origSr = existingArrow.GetComponent<SpriteRenderer>();
                if (origSr != null) arrowSprite = origSr.sprite;
            }
        }
        sr.sprite = arrowSprite;
        sr.sortingLayerName = "Layer 2";
        sr.sortingOrder = 10;
        sr.color = new Color(0.88f, 1f, 0.94f, 1f);

        BoxCollider2D boxCol = arrowObj.AddComponent<BoxCollider2D>();
        boxCol.isTrigger = true;
        boxCol.size = new Vector2(0.45f, 0.22f);

        Rigidbody2D rb = arrowObj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.useFullKinematicContacts = true;

        arrowObj.AddComponent<HeavyArrow>();
        return arrowObj;
    }
}

/// <summary>
/// حلقه ظریف و سریع شکست صوتی در انتهای تیر (Slipstream Mach Ring)
/// برای ایجاد حس سرعت فوق‌العاده بالا بدون شلوغ کردن دید بازیکن
/// </summary>
public class WindSlipstreamRing : MonoBehaviour
{
    private LineRenderer lr;
    private float lifeTime = 0.12f;
    private float timer = 0f;
    private Color baseColor;

    public static void Spawn(Vector3 pos, Color color)
    {
        GameObject ringObj = new GameObject("WindSlipstreamRing");
        ringObj.transform.position = pos;

        WindSlipstreamRing ring = ringObj.AddComponent<WindSlipstreamRing>();
        ring.Initialize(color);
    }

    private void Initialize(Color color)
    {
        baseColor = color;
        lr = gameObject.AddComponent<LineRenderer>();
        lr.material = WindEffectsHelper.GetSpriteDefaultMaterial();
        lr.useWorldSpace = true;
        lr.loop = true;
        int segs = 20;
        lr.positionCount = segs;
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.sortingLayerName = "Layer 2";
        lr.sortingOrder = 8;

        UpdateGeometry(0.08f);
        Destroy(gameObject, lifeTime + 0.02f);
    }

    private void UpdateGeometry(float radius)
    {
        int segs = lr.positionCount;
        Vector3 center = transform.position;
        for (int i = 0; i < segs; i++)
        {
            float a = i * (Mathf.PI * 2f / segs);
            Vector3 pt = center + new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f);
            lr.SetPosition(i, pt);
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float prog = Mathf.Clamp01(timer / lifeTime);
        float curRadius = Mathf.Lerp(0.08f, 0.26f, prog);
        float alpha = Mathf.Lerp(0.65f, 0f, prog);

        if (lr != null)
        {
            UpdateGeometry(curRadius);
            Color c = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
            lr.startColor = c;
            lr.endColor = c;
            lr.startWidth = Mathf.Lerp(0.05f, 0.01f, prog);
            lr.endWidth = lr.startWidth;
        }
    }
}
