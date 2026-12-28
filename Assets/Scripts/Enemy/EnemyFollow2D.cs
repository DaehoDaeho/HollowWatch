using UnityEngine;

public class EnemyFollow2D : EnemyBase2D
{
    public Transform target;
    public float moveSpeed = 1.5f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    protected void Awake()
    {
        base.InitializeHealth();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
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

    protected private void FixedUpdate()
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
}
