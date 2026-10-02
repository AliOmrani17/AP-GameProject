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
        transform.Translate(Vector2.right * speed * Time.deltaTime);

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

        if (collision.CompareTag("Obstacle") || collision.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, revealRadius);
    }
}