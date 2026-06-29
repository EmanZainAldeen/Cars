using UnityEngine;

// Simple Rigidbody car controller that uses the old Unity Input Manager.
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public float motorForce = 45f;
    public float reverseForce = 28f;
    public float brakeForce = 55f;
    public float steeringSpeed = 95f;
    public float maxSpeed = 38f;
    public float CurrentSpeedKmh { get; private set; }

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.drag = 0.5f;
        rb.angularDrag = 3f;
        rb.centerOfMass = new Vector3(0f, -0.6f, 0f);
    }

    private void FixedUpdate()
    {
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        bool braking = Input.GetKey(KeyCode.Space);

        CurrentSpeedKmh = rb.velocity.magnitude * 3.6f;

        if (braking)
        {
            rb.AddForce(-rb.velocity.normalized * brakeForce, ForceMode.Acceleration);
        }
        else if (vertical > 0f && rb.velocity.magnitude < maxSpeed)
        {
            rb.AddForce(transform.forward * vertical * motorForce, ForceMode.Acceleration);
        }
        else if (vertical < 0f)
        {
            rb.AddForce(transform.forward * vertical * reverseForce, ForceMode.Acceleration);
        }

        float speedFactor = Mathf.Clamp01(rb.velocity.magnitude / 8f);
        float steer = horizontal * steeringSpeed * Time.fixedDeltaTime * (0.35f + speedFactor);
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, steer, 0f));
    }
}
