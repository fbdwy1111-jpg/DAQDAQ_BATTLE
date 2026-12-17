using UnityEngine;

// Step 4: basic WheelCollider vehicle controller.
// Build a car body, add four WheelColliders and assign them in the Inspector.
public class VehicleController : MonoBehaviour
{
    [Header("Wheel colliders")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Wheel meshes (optional)")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Driving")]
    public float motorTorque = 1500f;
    public float brakeTorque = 2800f;
    public float maxSteerAngle = 30f;
    public float maxSpeedKmh = 110f;

    [Range(-1, 1)] public float mobileSteer;
    [Range(-1, 1)] public float mobileThrottle;
    public bool mobileBrake;

    private Rigidbody body;
    private bool activeDriver;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        if (!body) body = gameObject.AddComponent<Rigidbody>();
        body.mass = 1100f;
        body.centerOfMass = new Vector3(0, -0.45f, 0);
    }

    public void SetDriving(bool enabled) { activeDriver = enabled; }

    void FixedUpdate()
    {
        if (!frontLeft || !frontRight || !rearLeft || !rearRight) return;

        float steer = activeDriver ? Input.GetAxis("Horizontal") + mobileSteer : 0f;
        float throttle = activeDriver ? Input.GetAxis("Vertical") + mobileThrottle : 0f;
        bool brake = activeDriver && (Input.GetKey(KeyCode.Space) || mobileBrake);

        float speed = body.velocity.magnitude * 3.6f;
        float torque = speed < maxSpeedKmh ? Mathf.Clamp(throttle, -1f, 1f) * motorTorque : 0f;

        frontLeft.steerAngle = Mathf.Clamp(steer, -1f, 1f) * maxSteerAngle;
        frontRight.steerAngle = frontLeft.steerAngle;
        rearLeft.motorTorque = torque;
        rearRight.motorTorque = torque;

        float brakeValue = brake ? brakeTorque : 0f;
        frontLeft.brakeTorque = brakeValue;
        frontRight.brakeTorque = brakeValue;
        rearLeft.brakeTorque = brakeValue;
        rearRight.brakeTorque = brakeValue;

        UpdateWheel(frontLeft, frontLeftMesh);
        UpdateWheel(frontRight, frontRightMesh);
        UpdateWheel(rearLeft, rearLeftMesh);
        UpdateWheel(rearRight, rearRightMesh);
    }

    void UpdateWheel(WheelCollider wheel, Transform mesh)
    {
        if (!mesh) return;
        wheel.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.SetPositionAndRotation(pos, rot);
    }

    public void SetMobileSteer(float value) { mobileSteer = Mathf.Clamp(value, -1f, 1f); }
    public void SetMobileThrottle(float value) { mobileThrottle = Mathf.Clamp(value, -1f, 1f); }
    public void SetMobileBrake(bool value) { mobileBrake = value; }
}
