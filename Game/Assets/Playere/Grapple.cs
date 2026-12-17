using UnityEngine;
using UnityEngine.InputSystem;

public class Grapple : MonoBehaviour
{
    private Rigidbody2D rb;
    private LineRenderer lr;
    private DistanceJoint2D dj;
    public LayerMask grappleLayer;
    public bool isGrappeling;
    private Vector3 point;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        lr = GetComponent<LineRenderer>();
        dj = GetComponent<DistanceJoint2D>();
        dj.enabled = false;
        lr.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            point = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            if (Physics2D.OverlapCircle(point, 0.1f, grappleLayer))
            {
                lr.enabled = true;
                lr.SetPosition(0, transform.position);
                lr.SetPosition(1, point);
                dj.enabled = true;
                isGrappeling = true;
                dj.connectedAnchor = point;
                dj.distance = Vector2.Distance(transform.position, point);
                rb.AddForce(Vector2.right * 10f, ForceMode2D.Impulse);
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isGrappeling = false;
            lr.enabled = false;
            dj.enabled = false;
        }

        if (isGrappeling)
        {
            lr.enabled = true;
            lr.SetPosition(0, transform.position);
            lr.SetPosition(1, point);
            dj.distance = Vector2.Distance(transform.position, point);
        }
    }
}
