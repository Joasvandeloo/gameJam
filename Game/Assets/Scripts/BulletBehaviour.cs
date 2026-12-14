using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    public PlayerController PlayerController;

    public float bulletSpeed;
    public Rigidbody2D bulletRB;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bulletRB.linearVelocity = transform.up * bulletSpeed;
        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.GetComponent<DamageBehaviour>() != null)
        {
            collision.gameObject.GetComponent<DamageBehaviour>().TakeDamage();
            Debug.Log(collision.gameObject.name + " Health: " + collision.gameObject.GetComponent<DamageBehaviour>().health);
        }
        Destroy(gameObject);
    }
}
