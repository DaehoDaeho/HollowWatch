using UnityEngine;

public class AxisInputDemo : MonoBehaviour
{
    public float smoothHorizontal;
    public float rawHorizontal;
    public float rawVertical;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        smoothHorizontal = Input.GetAxis("Horizontal");
        rawHorizontal = Input.GetAxisRaw("Horizontal");
        rawVertical = Input.GetAxisRaw("Vertical");
    }
}
