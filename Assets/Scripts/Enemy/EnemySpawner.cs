using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public EnemyFollow2D enemyPrefab;
    public Transform target;
    public float spawnInterval = 2.0f;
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

        EnemyFollow2D enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        enemy.target = target;
    }
}
