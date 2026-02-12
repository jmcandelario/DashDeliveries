using UnityEngine;

public class Driver : MonoBehaviour
{
    float steerSpeed = 6f;
    float moveSpeed = 0.5f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, steerSpeed);
        transform.Translate(0, moveSpeed, 0);
    }
}
