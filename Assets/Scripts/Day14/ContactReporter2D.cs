using UnityEngine;

public class ContactReporter2D : MonoBehaviour
{
    // 접촉 유지 알림이 호출된 누적 횟수.
    private int collisionStayCount;
    private int triggerStayCount;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 충돌 상대의 이름을 출력한다.
        Debug.Log("Collision Enter: " + collision.gameObject.name);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // 로그를 매번 출력하지 않고 횟수만 증가시킨다.
        collisionStayCount++;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log("Collision Exit: " + collision.gameObject.name);
        Debug.Log("Collision Stay total: " + collisionStayCount);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 트리거에 들어온 상대의 이름을 확인한다.
        Debug.Log("Trigger Enter: " + other.gameObject.name);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // 겹침 유지 알림의 누적 횟수를 기록한다.
        triggerStayCount++;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log("Trigger Exit: " + other.gameObject.name);
        Debug.Log("Trigger Stay total: " + triggerStayCount);
    }
}
