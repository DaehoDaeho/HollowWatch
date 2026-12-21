using UnityEngine;

public class Test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int a = 10;
        int b = 20;

        Debug.Log("교체하기 전 a: " + a + " b: " + b);

        Swap(a, b);

        Debug.Log("교체한 후 a: " + a + " b: " + b);
    }

    void Swap(int a, int b)
    {
        int c = a;  // a -> 10, c -> 10
        a = b;  // a -> 20, b -> 20
        b = c;  // b -> 10
        Debug.Log("메서드 실행 a: " + a + " b: " + b);
    }
}
