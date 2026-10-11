using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Arrow : MonoBehaviour
{
    public float speed = 12f;
    public float lifeTime = 5f;

    [Header("Bush Radar Settings")]
    public float revealRadius = 3f;
    public float fadeDuration = 0.25f;
    public float revealDuration = 1f;
    [Range(0f, 1f)]
    public float targetAlpha = 0.3f;

    private int damage;
    private int arrowFloor;
    private GameObject shooter;

    private HashSet<SpriteRenderer> detectedBushes = new HashSet<SpriteRenderer>();

    private void Awake()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.useFullKinematicContacts = true;
        }
    }

    public void Setup(int dmg, int floor, GameObject owner)
    {
        this.damage = dmg;
        this.arrowFloor = floor;
        this.shooter = owner;

        Destroy(gameObject, lifeTime);
    }

    private Collider2D[] scanResults = new Collider2D[16];
    private float scanTimer = 0f;
    private const float SCAN_INTERVAL = 0.08f;

    void Update()
    {
        float moveDist = speed * Time.deltaTime;
        Vector2 dir = transform.right;

        // بررسی برخورد با دیوارها در طول مسیر حرکت برای جلوگیری قطعی از رد شدن تیر از دیوارها
        RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, dir, moveDist);
        foreach (var hit in hits)
        {
            if (hit.collider == null || hit.collider.gameObject == gameObject) continue;
            if (hit.collider.gameObject == shooter) continue;

            if (IsWallOrObstacle(hit.collider))
            {
                transform.position = hit.point;
                Destroy(gameObject);
                return;
            }
        }

        transform.Translate(Vector2.right * moveDist);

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

        // Player check (prevent friendly fire in co-op, allow in PvP)
        PlayerStateMachine hitPlayer = collision.GetComponent<PlayerStateMachine>();
        if (hitPlayer != null)
        {
            if (hitPlayer.isShielding && collision.gameObject != shooter && !hitPlayer.isDead)
            {
                hitPlayer.DeflectArrow(transform.position);
                Destroy(gameObject);
                return;
            }

            if (PlayerStateMachine.IsPvPActive && collision.gameObject != shooter && !hitPlayer.isDead)
            {
                hitPlayer.TakeDamage(damage, shooter != null ? shooter.transform : null);
                Destroy(gameObject);
            }
            return;
        }

        EnemyBase enemy = collision.GetComponentInParent<EnemyBase>();

        if (enemy != null)
        {
            if (enemy.currentFloor == arrowFloor)
            {
                if (enemy.GetTarget() == null)
                {
                    enemy.FindClosestPlayer();
                }

                Vector2 shooterPos = shooter != null ? (Vector2)shooter.transform.position : (Vector2)transform.position;
                enemy.TakeDamage(damage, shooterPos);

                Destroy(gameObject);
                return;
            }
        }
        else
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(damage);

                Destroy(gameObject);
                return;
            }
        }

        if (IsWallOrObstacle(collision))
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// تشخیص دقیق و جامع انواع دیوارها، موانع محیطی، ستون‌ها و تایل‌مپ‌ها برای جلوگیری از عبور تیر
    /// </summary>
    public static bool IsWallOrObstacle(Collider2D col)
    {
        if (col == null) return false;

        // بوته‌ها و مناطق تریگر شفاف مانع تیر نیستند
        if (col.CompareTag("Bush")) return false;

        // تگ‌های شناخته‌شده دیوار و موانع
        if (col.CompareTag("Wall") || col.CompareTag("Obstacle") ||
            col.CompareTag("Rock") || col.CompareTag("barrel") || col.CompareTag("box"))
        {
            return true;
        }

        // تایل‌مپ کلایدرها و کامپوزیت کلایدرهای نقشه
        if (col.GetComponent<UnityEngine.Tilemaps.TilemapCollider2D>() != null || 
            col.GetComponent<CompositeCollider2D>() != null)
        {
            return true;
        }

        // نام گیم‌آبجکت یا والد
        string colName = col.gameObject.name.ToLower();
        if (colName.Contains("wall") || colName.Contains("pillar") || 
            colName.Contains("gate") || colName.Contains("door") || 
            colName.Contains("obstacle") || colName.Contains("fence") ||
            colName.Contains("barrier"))
        {
            return true;
        }

        if (col.transform.parent != null)
        {
            string pName = col.transform.parent.gameObject.name.ToLower();
            if (pName.Contains("wall") || pName.Contains("pillar") || 
                pName.Contains("gate") || pName.Contains("door") || 
                pName.Contains("obstacle"))
            {
                return true;
            }
        }

        // هر کلایدر فیزیکی سالید (غیر تریگر) که کاراکتر، تیر یا بومرنگ نباشد
        if (!col.isTrigger)
        {
            if (col.GetComponentInParent<PlayerStateMachine>() == null &&
                col.GetComponentInParent<EnemyBase>() == null &&
                col.GetComponent<Arrow>() == null &&
                col.GetComponent<EnemyArrow>() == null &&
                col.GetComponent<HeavyArrow>() == null &&
                col.GetComponent<ShieldBoomerang>() == null)
            {
                return true;
            }
        }

        return false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, revealRadius);
    }
}
