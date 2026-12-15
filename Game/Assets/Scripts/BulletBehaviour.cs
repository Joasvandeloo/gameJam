
using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    public float bulletSpeed = 25f;
    public Rigidbody2D bulletRB;

    void Start()
    {
        bulletRB.gravityScale = 0;

        bulletRB.linearVelocity =
            transform.up * bulletSpeed;

        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.root.CompareTag("Player"))
        {
            return;
        }

        if (collision.GetComponent<DamageBehaviour>() != null)
        {
            collision.GetComponent<DamageBehaviour>().TakeDamage();
        }

        Destroy(gameObject);
    }
}
