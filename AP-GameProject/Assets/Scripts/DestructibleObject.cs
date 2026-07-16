using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class DestructibleObject : MonoBehaviour, IDamageable
{
    [Header("Destruction Settings")]
    public int maxHits = 3;

    private int currentHits;
    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        currentHits = maxHits;
    }

    public void TakeDamageWithDelay(int damageAmount, float delay)
    {
        if (currentHits <= 0) return;
        StartCoroutine(DelayDamageRoutine(damageAmount, delay));
    }

    private IEnumerator DelayDamageRoutine(int damageAmount, float delay)
    {
        yield return new WaitForSeconds(delay);
        TakeDamage(damageAmount);
    }

    public void TakeDamage(int damageAmount)
    {
        if (currentHits <= 0) return;

        currentHits--;

        UpdateOpacity();

        if (currentHits <= 0)
        {
            BreakObject();
        }
    }

    public void TakeDamage(int damageAmount, Transform attacker)
    {
        TakeDamage(damageAmount);
    }

    private void UpdateOpacity()
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = (float)currentHits / maxHits;
            spriteRenderer.color = color;
        }
    }

    private void BreakObject()
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 0f;
            spriteRenderer.color = color;
        }

        if (col != null)
        {
            col.isTrigger = true;
        }
    }
}