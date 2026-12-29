using UnityEngine;

public class PlayerAutoAttack : MonoBehaviour
{
    public float attackRange = 2.5f;
    public float attackInterval = 1.0f;

    public int attackDamage = 1;

    public LayerMask enemyLayer;

    [SerializeField] private Projectile2D projectilePrefab;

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
        if(projectilePrefab == null)
        {
            Debug.LogWarning("투사체 프리팹을 참조하고 있지 않음");
            return;
        }

        Vector2 center = transform.position;
        Collider2D[] enemies = Physics2D.OverlapCircleAll(center, attackRange, enemyLayer);

        float bestDistance = attackRange; // 2.5f
        Collider2D nearest = null;

        for(int i=0; i<enemies.Length; i++)
        {
            IDamageable enemy = enemies[i].GetComponent<IDamageable>();
            if(enemy == null)
            {
                continue;
            }

            float distance = Vector2.Distance(center, enemies[i].transform.position);

            if(distance <= bestDistance)
            {
                bestDistance = distance;
                nearest = enemies[i];
            }
        }

        if(nearest != null)
        {
            Vector2 direction = (Vector2)nearest.transform.position - center;
            if (direction == Vector2.zero)
            {
                return;
            }

            Projectile2D projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            projectile.Launch(direction, attackDamage);
        }
    }
}
