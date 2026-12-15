
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float launchForce = 3f;
    public float swingRange = 20f;
    public float maxFallSpeed = 2f;
    public float aimRadius = 2f;



    public Vector2 mousePos;

    public GameObject bulletPrefab;
    public Transform firePoint;
    public Transform armPivot;
    public Transform swingArm;
    public Transform swingPoint;

    public Rigidbody2D playerRB;
    public DistanceJoint2D swingJoint;
    public LineRenderer webLine;

    private Transform anchor;
    private bool swinging;

    void Start()
    {
        swingJoint.enabled = false;

        webLine.enabled = false;
        webLine.positionCount = 2;
        webLine.useWorldSpace = true;

        webLine.widthMultiplier = 1f;
        webLine.startWidth = 0.02f;
        webLine.endWidth = 0.02f;
        webLine.startColor = Color.white;
        webLine.endColor = Color.white;

        playerRB.gravityScale = 0.6f;
        playerRB.linearDamping = 0.3f;

        playerRB.linearVelocity =
            Vector2.right * moveSpeed;
    }

    void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(
            Mouse.current.position.ReadValue()
        );

        RotateArm(armPivot, mousePos);

        // Schiet web
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }

        // Als je space drukt
        if (Keyboard.current.spaceKey.isPressed)
        {
            if (!swinging)
            {
                StartSwing();
            }
        }
        else
        {
            // Stopt als je niet space inhoud
            if (swinging)
            {
                StopSwing();
            }
        }
    }

    void FixedUpdate()
    {
        if (!swinging)
        {
            Vector2 velocity = playerRB.linearVelocity;

            if (velocity.x < moveSpeed)
            {
                velocity.x = moveSpeed;
            }

            if (velocity.y < -maxFallSpeed)
            {
                velocity.y = -maxFallSpeed;
            }

            playerRB.linearVelocity = velocity;
        }
    }

    void LateUpdate()
    {
        if (swinging && anchor != null)
        {
            RotateArm(swingArm, anchor.position);

            webLine.SetPosition(0, swingPoint.position);
            webLine.SetPosition(1, anchor.position);
        }
        else
        {
            swingArm.localRotation =
                Quaternion.Euler(0, 0, 60);
        }
    }

    void StartSwing()
    {
        anchor = FindAnchor();

        if (anchor == null)
        {
            return;
        }

        swingJoint.enabled = false;

        swingJoint.connectedBody = null;
        swingJoint.autoConfigureConnectedAnchor = false;
        swingJoint.autoConfigureDistance = false;

        swingJoint.anchor = Vector2.zero;
        swingJoint.connectedAnchor = anchor.position;

        swingJoint.distance = Vector2.Distance(
            transform.position,
            anchor.position
        );

        // Fix de web op goede lengte
        swingJoint.maxDistanceOnly = false;

        swingJoint.enabled = true;
        webLine.enabled = true;

        swinging = true;

        Debug.Log("Attached to " + anchor.name);
    }

    void StopSwing()
    {
        swingJoint.enabled = false;
        webLine.enabled = false;

        swinging = false;
        anchor = null;

        Vector2 velocity = playerRB.linearVelocity;

        velocity.x = Mathf.Max(velocity.x, moveSpeed);
        velocity.y = Mathf.Max(velocity.y, launchForce);

        playerRB.linearVelocity = velocity;

        Debug.Log("Released web");
    }

    Transform FindAnchor()
    {
        GameObject[] anchors =
            GameObject.FindGameObjectsWithTag("Anchor");

        Transform closest = null;

        float closestMouseDistance = aimRadius;

        foreach (GameObject point in anchors)
        {
            float playerDistance = Vector2.Distance(
                transform.position,
                point.transform.position
            );

            float mouseDistance = Vector2.Distance(
                mousePos,
                point.transform.position
            );

            if (playerDistance <= swingRange
                && mouseDistance <= closestMouseDistance)
            {
                closest = point.transform;
                closestMouseDistance = mouseDistance;
            }
        }

        return closest;
    }

    void RotateArm(Transform arm, Vector2 target)
    {
        Vector2 direction = target - (Vector2)arm.position;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        arm.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Shoot()
    {
        Instantiate(
            bulletPrefab,
            firePoint.position,
            firePoint.rotation
        );
    }
}
