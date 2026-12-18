using UnityEngine;

public class Projectile2DController : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 2f;

    void Start()
    {
        // Shoot right
        GetComponent<Rigidbody2D>().linearVelocity = transform.right * speed;

        // Destroy bullet after lifetime
        Destroy(gameObject, lifetime);  
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Destroy bullet
        Destroy(gameObject);

        // Destroy hazard if hit
        if (collision.gameObject.CompareTag("Hazard"))
        {
            Destroy(collision.gameObject);
        }
    }
}


