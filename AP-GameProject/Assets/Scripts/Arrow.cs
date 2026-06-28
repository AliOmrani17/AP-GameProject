using UnityEngine;
using System.Collections;
using System.Collections.Generic; // اضافه شده برای مدیریت لیست بوته‌ها

public class Arrow : MonoBehaviour
{
    public float speed = 12f;
    public float lifeTime = 5f;

    [Header("Bush Radar Settings")]
    public float revealRadius = 3f;       // شعاع دایره رادار دور تیر
    public float fadeDuration = 0.25f;    // سرعت کم و زیاد شدن آلفا (انیمیشن نرم)
    public float revealDuration = 1f;     // مدت زمانی که بوته کم‌رنگ باقی می‌ماند (۱ ثانیه)
    [Range(0f, 1f)]
    public float targetAlpha = 0.3f;      // آلفای هدف (۳۰ درصد)

    private int damage;
    private int arrowFloor;
    private GameObject shooter;

    // این لیست جلو شلاق خوردن و اجرای هزارباره‌ی کوروتین روی یک بوته را می‌گیرد
    private HashSet<SpriteRenderer> detectedBushes = new HashSet<SpriteRenderer>();

    public void Setup(int dmg, int floor, GameObject owner)
    {
        this.damage = dmg;
        this.arrowFloor = floor;
        this.shooter = owner;

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // حرکت رو به جلوی تیر
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        // اسکن مداوم محیط اطراف تیر در حال پرواز
        ScanBushesMidAir();
    }

    private void ScanBushesMidAir()
    {
        // پیدا کردن تمام کولایدرهای درون دایره رادار تیر
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, revealRadius);

        foreach (var col in colliders)
        {
            if (col.CompareTag("Bush"))
            {
                SpriteRenderer bushSr = col.GetComponent<SpriteRenderer>();

                // اگر این بوته را قبلاً همین تیر فعال نکرده است، پروسه را شروع کن
                if (bushSr != null && !detectedBushes.Contains(bushSr))
                {
                    detectedBushes.Add(bushSr);
                    // شروع مدیریت انیمیشن (کم شدن -> انتظار -> برگشتن به حالت اول)
                    StartCoroutine(FadeAndRestoreBushRoutine(bushSr));
                }
            }
        }
    }

    private IEnumerator FadeAndRestoreBushRoutine(SpriteRenderer targetSr)
    {
        if (targetSr == null) yield break;

        // ذخیره رنگ اولیه بوته (برای بازگشت دقیق به آلفای ۱۰۰٪)
        Color startColor = targetSr.color;
        Color ghostColor = new Color(startColor.r, startColor.g, startColor.b, targetAlpha);
        float elapsed = 0f;

        // گام اول: کم شدن نرم آلفا تا ۳۰ درصد
        while (elapsed < fadeDuration)
        {
            if (targetSr == null) yield break;
            elapsed += Time.deltaTime;
            targetSr.color = Color.Lerp(startColor, ghostColor, elapsed / fadeDuration);
            yield return null;
        }
        if (targetSr != null) targetSr.color = ghostColor;

        // گام دوم: بوته به مدت ۱ ثانیه کم‌رنگ باقی می‌ماند
        yield return new WaitForSeconds(revealDuration);

        // گام سوم: بازگشت نرم آلفا به حالت اولیه (۱۰۰ درصد)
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

                Destroy(gameObject); // برخورد به انمی و نابودی عادی تیر
                return;
            }
        }

        // برخورد با موانع یا دیوارها تیر را نابود می‌کند (بوته‌ها نادیده گرفته می‌شوند تا تیر از آن‌ها رد شود)
        if (collision.CompareTag("Obstacle") || collision.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        // تغییر متد به OnDrawGizmos تا دایره آبی رادار را در حال حرکت توی Scene ببینی
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, revealRadius);
    }
}