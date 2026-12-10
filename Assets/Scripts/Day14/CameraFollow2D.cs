using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    // Inspector에서 추적할 플레이어의 Transform을 연결한다.
    public Transform target;

    private void LateUpdate()
    {
        // 연결하지 않았다면 위치를 바꾸지 않는다.
        if (target == null)
        {
            return;
        }

        // 플레이어의 월드 좌표와 현재 카메라 좌표를 읽는다.
        Vector3 targetPosition = target.position;
        Vector3 cameraPosition = transform.position;

        // X, Y만 따라가고 카메라의 기존 Z는 유지한다.
        transform.position = new Vector3(
            targetPosition.x, targetPosition.y, cameraPosition.z);
    }
}
