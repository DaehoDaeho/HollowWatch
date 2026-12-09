using UnityEngine;

public class InputStateDemo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if(Input.GetKeyDown(KeyCode.Space) == true)
        //{
        //    Debug.Log("Space Down");
        //}

        //if(Input.GetKey(KeyCode.Space) == true)
        //{
        //    Debug.Log("Space Held");
        //}

        //if(Input.GetKeyUp(KeyCode.Space) == true)
        //{
        //    Debug.Log("Space Up");
        //}

        if(Input.GetButtonDown("Jump") == true)
        {
            Debug.Log("Jump Down");
        }

        if(Input.GetButton("Jump") == true)
        {
            Debug.Log("Jump Held");
        }

        if(Input.GetButtonUp("Jump") == true)
        {
            Debug.Log("Jump Up");
        }
    }
}
