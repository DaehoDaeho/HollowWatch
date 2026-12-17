using UnityEngine;

public class EnemyHealth
{
    public int currentHealth;

    public EnemyHealth(int initialHealth)
    {
        currentHealth = initialHealth;
    }

    public bool IsDefeated()
    {
        return currentHealth <= 0;
    }
}
