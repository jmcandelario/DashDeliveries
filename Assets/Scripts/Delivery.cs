using UnityEngine;

public class Delivery : MonoBehaviour
{
    bool hasPackage;
    [SerializeField] float PackageDelay = 1f;


    void OnTriggerEnter2D(Collider2D collision)
    {
        // if (the tag is package)
        // then (print picked up package to console)
        if(collision.CompareTag("Package") && !hasPackage) // if we bump into a package and we don't have a package, then we can pick it up
        {
            Debug.Log("Picked up package");
            hasPackage = true;
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject, PackageDelay);
        }
        else if (collision.CompareTag("Customer") && hasPackage) // if we bump into a customer and we have a package, then we can deliver it
        {
            Debug.Log("Delivered package");
            hasPackage = false;
            GetComponent<ParticleSystem>().Stop();
            Destroy(collision.gameObject, 1.5f);
        }
    }
}
