using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    [Header("Driving")]
    public float acceleration = 27f;
    public float reverseAcceleration = 13f;
    public float maxSpeed = 54f;
    public float steering = 105f;
    public float grip = 8f;
    public float handbrakeGrip = 2.2f;
    public float downforce = 32f;

    Rigidbody body;
    float throttle, steer;
    bool handbrake;
    public float SpeedKmh => body ? body.velocity.magnitude * 3.6f : 0f;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 1250f;
        body.drag = 0.035f;
        body.angularDrag = 2.8f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.centerOfMass = new Vector3(0, -0.48f, 0.05f);
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        throttle = Mathf.Clamp(Input.GetAxisRaw("Vertical"), -1f, 1f);
        steer = Mathf.Clamp(Input.GetAxisRaw("Horizontal"), -1f, 1f);
        handbrake = Input.GetKey(KeyCode.Space);
        if (Input.GetKeyDown(KeyCode.R)) ResetCar();
    }

    public void SetMobileInput(float gas, float turn, bool brake)
    {
        throttle = Mathf.Clamp(gas, -1f, 1f);
        steer = Mathf.Clamp(turn, -1f, 1f);
        handbrake = brake;
    }

    void FixedUpdate()
    {
        float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
        if (throttle > 0f && body.velocity.magnitude < maxSpeed)
            body.AddForce(transform.forward * throttle * acceleration, ForceMode.Acceleration);
        else if (throttle < 0f)
        {
            if (forwardSpeed > 1.5f) body.AddForce(-transform.forward * -throttle * acceleration * 1.25f, ForceMode.Acceleration);
            else if (body.velocity.magnitude < 15f) body.AddForce(-transform.forward * -throttle * reverseAcceleration, ForceMode.Acceleration);
        }

        float speedFactor = Mathf.Clamp01(body.velocity.magnitude / 5f);
        float direction = forwardSpeed >= -0.5f ? 1f : -1f;
        float yaw = steer * steering * speedFactor * direction * Time.fixedDeltaTime;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));

        Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
        float lateralGrip = handbrake ? handbrakeGrip : grip;
        Vector3 lateralCorrection = -transform.right * localVelocity.x * lateralGrip;
        body.AddForce(lateralCorrection, ForceMode.Acceleration);
        body.AddForce(-transform.up * downforce * body.velocity.magnitude, ForceMode.Acceleration);
        if (body.velocity.magnitude > maxSpeed) body.velocity = body.velocity.normalized * maxSpeed;
    }

    public void ResetCar()
    {
        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(new Vector3(-28, 1.15f, -24), Quaternion.Euler(0f, 90f, 0f));
    }
}
