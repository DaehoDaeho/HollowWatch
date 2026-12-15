using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    public float moveSpeed = 3.0f;

    // 같은 오브젝트에 붙은 2D 물리 컴포넌트를 참조하기 위한 변수.
    public Rigidbody2D rb;

    // Update에서 구한 입력 방향을 물리 단계까지 보관하기 위한 변수.
    private Vector2 moveDirection;

    private Animator animator;
    private bool wasMoving;

    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        // 스크립트가 부착되어 있는 오브젝트의 컴포넌트를 가져오는 메서드.
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // 위에서 받은 두 값을 하나의 벡터로 보관.
        moveDirection = new Vector2(horizontal, vertical);

        // 대각선 이동 시 속도를 보정하기 위해 정규화를 통해 벡터의 길이를 1로 만든다.
        moveDirection = moveDirection.normalized;

        bool isMoving = moveDirection != Vector2.zero; // x, y가 모두 0인 벡터.
        if(isMoving != wasMoving)
        {
            if (isMoving == true)
            {
                animator.Play("Base Layer.Walk", 0, 0.0f);
            }
            else
            {
                animator.Play("Base Layer.Stand", 0, 0.0f);
            }

            wasMoving = isMoving;
        }
        
        if(moveDirection.x < 0.0f)
        {
            spriteRenderer.flipX = true;
        }
        else if(moveDirection.x > 0.0f)
        {
            spriteRenderer.flipX = false;
        }
    }

    private void FixedUpdate()
    {
        // 물리 기반 이동에서는 Time.deltaTime을 곱하지 않아도 된다.
        rb.linearVelocity = moveDirection * moveSpeed;
    }
}
