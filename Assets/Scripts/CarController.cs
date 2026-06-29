using UnityEngine;

// Simple Rigidbody car controller for a primitive-built car.
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public float acceleration = 35f;
    public float brakePower = 45f;
    public float steering = 90f;
    public float maxSpeed = 45f;
    public float CurrentSpeedKmh { get; private set; }
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.drag = 0.4f;
        rb.angularDrag = 2.5f;
        rb.centerOfMass = new Vector3(0, -0.5f, 0);
    }

    void FixedUpdate()
    {
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        CurrentSpeedKmh = rb.velocity.magnitude * 3.6f;

        if (vertical > 0 && rb.velocity.magnitude < maxSpeed) rb.AddForce(transform.forward * vertical * acceleration, ForceMode.Acceleration);
        if (vertical < 0) rb.AddForce(transform.forward * vertical * brakePower, ForceMode.Acceleration);

        float steerAmount = horizontal * steering * Time.fixedDeltaTime * Mathf.Clamp01(rb.velocity.magnitude / 3f + 0.25f);
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, steerAmount, 0));
    }
}
