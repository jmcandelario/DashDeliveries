using UnityEngine;

public class Driver : MonoBehaviour
{
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, 5f);
        transform.Translate(0, 0.3f, 0);
    }
}
