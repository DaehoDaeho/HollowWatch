using UnityEngine;

public class EnemyArmored2D : EnemyFollow2D
{
    public override void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            base.TakeDamage(damage);
            return;
        }

        int actualDamage = Mathf.Max(1, damage - 1);
        base.TakeDamage(actualDamage);
    }
}
