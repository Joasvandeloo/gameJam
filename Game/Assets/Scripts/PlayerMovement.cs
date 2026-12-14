using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Vector2 moveInput;
    public float moveSpeed;

    public Vector2 mousePos;

    public GameObject bulletPrefab;
    public float timeBetweenShots;
    private float shotCounter;

    public Transform firePoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnShoot(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            GameObject Bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Debug.Log("I shoot");
        }

        else if (ctx.performed)
        {
            Debug.Log("I shot");
        }

        else if (ctx.canceled)
        {
            Debug.Log("I no shooty no more");
        }
    }
}
