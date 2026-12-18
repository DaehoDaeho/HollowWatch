using UnityEngine;

public class EnemyFollow2D : MonoBehaviour
{
    public Transform target;
    public float moveSpeed = 1.5f;

    public int maxHealth = 3;
    private EnemyHealth health;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        health = new EnemyHealth(maxHealth);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if(target != null && spriteRenderer != null)
        {
            if(target.position.x > transform.position.x)
            {
                spriteRenderer.flipX = false;
            }
            else if(target.position.x < transform.position.x)
            {
                spriteRenderer.flipX = true;
            }
        }
    }

    private void FixedUpdate()
    {
        if(target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // 방향 계산.
        Vector2 direction = (Vector2)target.position - rb.position;
        rb.linearVelocity = direction.normalized * moveSpeed;
    }

    public void TakeDamage(int damage)
    {
        if(health.IsDefeated() == true)
        {
            return;
        }

        health.TakeDamage(damage);
        Debug.Log("Enemy HP: " + health.GetCurrentHealth());

        if (health.IsDefeated() == true)
        {
            Destroy(gameObject);
        }
    }
}
