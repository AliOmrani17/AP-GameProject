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

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        ScanBushesMidAir();
    }

    private void ScanBushesMidAir()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, revealRadius);

        foreach (var col in colliders)
        {
            if (col.CompareTag("Bush"))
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