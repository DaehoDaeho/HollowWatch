using UnityEngine;

public class EnemyHealth
{
    private int currentHealth;

    public EnemyHealth(int initialHealth)
    {
        currentHealth = initialHealth;
    }

    public bool IsDefeated()
    {
        return currentHealth <= 0;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public void TakeDamage(int damage)
    {
        if(damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
    }
}
