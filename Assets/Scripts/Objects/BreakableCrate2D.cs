using System;
using UnityEngine;

public class BreakableCrate2D : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 4;
    private EnemyHealth health;

    void Awake()
    {
        health = new EnemyHealth(maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if(health.IsDefeated() == true)
        {
            return;
        }

        if(damage <= 0)
        {
            return;
        }

        health.TakeDamage(damage);

        if(health.IsDefeated() == true)
        {
            Destroy(gameObject);
        }
    }
}
