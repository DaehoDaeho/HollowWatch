using UnityEngine;

public class EnemyFollow2D : EnemyBase2D
{
    public Transform target;
    public float moveSpeed = 1.5f;

    [SerializeField] private Transform visualRoot;
    [SerializeField] private Animator walkAnimator;
    [SerializeField] private bool facesRightByDefault = true;

    private Rigidbody2D rb;

    protected void Awake()
    {
        base.InitializeHealth();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void UpdateWalk(Vector2 velocity)
    {
        if(walkAnimator == null)
        {
            return;
        }

        // magnitude : 벡터의 크기.
        if(velocity.magnitude > 0.001f)
        {
            walkAnimator.speed = 1.0f;
        }
        else
        {
            walkAnimator.speed = 0.0f;
        }
    }

    private void UpdateFacing(Vector2 velocity)
    {
        if(visualRoot == null || Mathf.Abs(velocity.x) <= 0.001f)
        {
            return;
        }

        Vector3 scale = visualRoot.localScale;
        float size = Mathf.Abs(scale.x);
        bool faceRight = velocity.x > 0.0f;
        if(faceRight == facesRightByDefault)
        {
            scale.x = size;
        }
        else
        {
            scale.x = -size;
        }

        visualRoot.localScale = scale;
    }

    void Update()
    {
        Vector2 velocity = rb.linearVelocity;
        // 애니메이션 업데이트.
        UpdateWalk(velocity);
        // 방향 업데이트.
        UpdateFacing(velocity);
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
