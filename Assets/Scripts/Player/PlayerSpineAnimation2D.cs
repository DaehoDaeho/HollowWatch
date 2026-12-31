using Spine.Unity;
using UnityEngine;

public class PlayerSpineAnimation2D : MonoBehaviour
{
    [SerializeField] private SkeletonAnimation skeletonAnimation;
    [SerializeField] private Transform visualRoot;
    [SerializeField] string idleAnimationName = "idle";
    [SerializeField] string walkAnimationName = "run";

    [SerializeField] private bool facesRightByDefault = true;
    [SerializeField] private PlayerMovement2D playerMovement;

    private bool wasMoving = false; // 이전 프레임의 이동 여부를 기억하기 위한 변수.

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skeletonAnimation.Initialize(false);
        if(skeletonAnimation.valid == false)
        {
            Debug.LogWarning("스파인 데이터를 다시 체크해라.");
            return;
        }

        skeletonAnimation.AnimationState.SetAnimation(0, idleAnimationName, true);
    }

    private void LateUpdate()
    {
        Vector2 moveDirection = playerMovement.GetMoveDirection();
        bool isMoving = moveDirection != Vector2.zero;
        UpdateFacing(moveDirection);

        if(isMoving != wasMoving)
        {
            if(isMoving == true)
            {
                skeletonAnimation.AnimationState.SetAnimation(0, walkAnimationName, true);
            }
            else
            {
                skeletonAnimation.AnimationState.SetAnimation(0, idleAnimationName, true);
            }

            wasMoving = isMoving;
        }
    }

    private void UpdateFacing(Vector2 moveDirection)
    {
        if (moveDirection.x == 0.0f)
        {
            return;
        }

        Vector3 scale = visualRoot.localScale;
        float width = Mathf.Abs(scale.x);
        bool faceRight = moveDirection.x > 0.0f;

        if (faceRight == facesRightByDefault)
        {
            scale.x = width;
        }
        else
        {
            scale.x = -width;
        }

        visualRoot.localScale = scale;
    }
}
