using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] float steerSpeed = 6f;
    [SerializeField] float moveSpeed = 0.5f;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            Debug.Log("We are pushing forward");
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            Debug.Log("We are pushing backward");
        }
        if (Keyboard.current.aKey.isPressed)
        {
            Debug.Log("We are pushing Left");
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            Debug.Log("We are pushing Right");
        }


        transform.Rotate(0, 0, steerSpeed);
        transform.Translate(0, moveSpeed, 0);
    }
}
