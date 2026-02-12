using UnityEngine;

public class Driver : MonoBehaviour
{
    [SerializeField] float steerSpeed = 6f;
    [SerializeField] float moveSpeed = 0.5f;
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
