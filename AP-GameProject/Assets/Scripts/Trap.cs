using System.Collections.Generic;
using UnityEngine;

public class Trap : MonoBehaviour
{
    [Header("Trap Settings")]
    [SerializeField] private int damageAmount = 50;
    [SerializeField] private bool destroyOnTrigger = false;

    [Header("Damage Cooldown")]
    [SerializeField] private float damageCooldown = 0.5f;

    private Dictionary<PlayerStateMachine, float> lastDamageTimes = new Dictionary<PlayerStateMachine, float>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerStateMachine player = collision.GetComponent<PlayerStateMachine>();

        if (player != null)
        {
            if (lastDamageTimes.ContainsKey(player))
            {
                if (Time.time < lastDamageTimes[player] + damageCooldown)
                {
                    return;
                }
            }

            player.TakeDamage(damageAmount);

            if (lastDamageTimes.ContainsKey(player))
                lastDamageTimes[player] = Time.time;
            else
                lastDamageTimes.Add(player, Time.time);

            if (destroyOnTrigger)
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        OnTriggerEnter2D(collision);
    }
}