using UnityEngine;

public class Collision : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Binangga ng Capsule yung Circle Object");
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Na Trigger ng Capsule ang Square");
    }
}
