using UnityEngine;

public class PlayerAutoAttack : MonoBehaviour
{
    public float attackRange = 2.5f;
    public float attackInterval = 1.0f;

    public int attackDamage = 1;

    public LayerMask enemyLayer;

    private float elapsed;

    // Update is called once per frame
    void Update()
    {
        elapsed += Time.deltaTime;
        if(elapsed >= attackInterval)
        {
            elapsed = 0.0f;
            Attack();
        }
    }

    private void Attack()
    {
        Vector2 center = transform.position;
        Collider2D[] enemies = Physics2D.OverlapCircleAll(center, attackRange, enemyLayer);

        float bestDistance = attackRange; // 2.5f
        Collider2D nearest = null;

        for(int i=0; i<enemies.Length; i++)
        {
            float distance = Vector2.Distance(center, enemies[i].transform.position);

            if(distance <= bestDistance)
            {
                bestDistance = distance;
                nearest = enemies[i];
            }
        }

        if(nearest != null)
        {
            EnemyFollow2D enemy = nearest.GetComponent<EnemyFollow2D>();
            if(enemy != null)
            {
                enemy.health.currentHealth = Mathf.Max(0, enemy.health.currentHealth - attackDamage);

                Debug.Log("Enemy HP: " + enemy.health.currentHealth);

                if(enemy.health.IsDefeated() == true)
                {
                    Destroy(nearest.gameObject);
                }
            }
        }
    }
}
