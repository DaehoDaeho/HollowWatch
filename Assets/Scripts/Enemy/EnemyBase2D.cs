using System;
using UnityEngine;

public class EnemyBase2D : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 3;

    private EnemyHealth health;

    protected void InitializeHealth()
    {
        health = new EnemyHealth(maxHealth);
    }

    public virtual void TakeDamage(int damage)
    {
        if(health.IsDefeated() == true)
        {
            return;
        }

        if(damage <= 0)
        {
            Debug.LogWarning("잘못된 데미지 값: " + damage);
            return;
        }

        health.TakeDamage(damage);
        Debug.Log("Enemy HP: " + health.GetCurrentHealth());

        if(health.IsDefeated() == true)
        {
            Debug.Log("적 사망");
            Destroy(gameObject);
        }
    }
}
