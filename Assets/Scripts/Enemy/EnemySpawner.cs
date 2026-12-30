using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public EnemyFollow2D enemyPrefab;
    [SerializeField] EnemyFollow2D armoredEnemyPrefab;
    public Transform target;
    public float spawnInterval = 2.0f;

    public float minSpawnDistance = 12.0f;
    public float maxSpawnDistance = 16.0f;
    public float spawnClearance = 0.75f;
    public LayerMask obstacleLayer;
    public int maxSpawnAttempts = 12;

    private float elapsed;
    
    // Update is called once per frame
    void Update()
    {
        if(enemyPrefab == null || target == null)
        {
            return;
        }

        elapsed += Time.deltaTime;
        if(elapsed < spawnInterval)
        {
            return;
        }

        elapsed = 0.0f;

        Vector2 center = target.position;
        for(int i=0; i<maxSpawnAttempts; i++)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;
            if(direction == Vector2.zero)
            {
                continue;
            }

            float distance = Random.Range(minSpawnDistance, maxSpawnDistance);

            Vector2 offset = direction * distance;

            Vector2 spawnPosition = center + offset;

            Collider2D obstacle = Physics2D.OverlapCircle(spawnPosition, spawnClearance, obstacleLayer);
            if(obstacle != null)
            {
                continue;
            }

            EnemyFollow2D selectedPrefab = enemyPrefab;

            if (Random.Range(0, 2) == 1)
            {
                selectedPrefab = armoredEnemyPrefab;
            }

            EnemyFollow2D enemy = Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);

            if(enemy != null)
            {
                enemy.target = target;
            }
            
            return;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(target.position, minSpawnDistance);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(target.position, maxSpawnDistance);
    }
}
