using UnityEngine;
using UnityEngine.InputSystem;

/// Arcade-Plus controller (v2): torque-based yaw, strong keyboard steering
[RequireComponent(typeof(Rigidbody))]
public class CarControllerArcadePlus : MonoBehaviour
{
    [Header("Input (PlayerInput -> Move Vector2)")]
    public Vector2 move; // X = steer, Y = throttle/brake

    [Header("Power & Brakes")]
    public float accelForward = 16f;   // m/s^2 at full throttle
    public float decelBrake   = 14f;   // m/s^2 at full brake
    public float accelReverse = 7f;    // m/s^2 in reverse

    [Header("Steering (speed-sensitive)")]
    public float steerAngleLow    = 45f; // deg at low speed
    public float steerAngleHigh   = 14f; // deg at high speed
    public float highSpeedForSteer= 34f; // m/s where ^ applies
    public float lowSpeedBoostMax = 1.25f; // extra steer at very low speed

    [Header("Yaw Controller (PD in angular acceleration)")]
    public float yawKp = 18f;           // proportional gain (target - current)
    public float yawKd = 6f;            // damping (reduces oscillation)
    public float yawMaxAccel = 40f;     // rad/s^2 cap (safety)
    public float yawDampingFloor = 0.5f;// extra damping at crawl

    [Header("Grip & Stability")]
    public float muGrip = 1.15f;        // lateral grip coeff
    public float lateralFriction = 14f; // damps sideways velocity
    public float brakeRotationBoost = 0.20f; // more rotation under braking
    public float throttleStability  = 0.20f; // calmer under throttle

    [Header("Aero & Rolling")]
    public float dragK = 0.28f;         // v^2 drag
    public float rollingK = 3.0f;       // linear drag
    public float downforceK = 12f;      // v^2 downforce
    public float maxSpeedMS = 44f;      // soft cap (~158 km/h)

    [Header("Geometry")]
    public float cgToFrontAxle = 1.20f;
    public float cgToRearAxle  = 1.30f;
    public float wheelbase => cgToFrontAxle + cgToRearAxle;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass += new Vector3(0f, -0.3f, 0f);
    }

    public void OnMove(InputAction.CallbackContext ctx) => move = ctx.ReadValue<Vector2>();

    void FixedUpdate()
    {
        Vector3 v = rb.linearVelocity;
        float speed = v.magnitude;
        Vector3 fwd = transform.forward;
        Vector3 right = transform.right;

        float vLong = Vector3.Dot(v, fwd);
        float vLat  = Vector3.Dot(v, right);

        // ---------- Throttle / Brake ----------
        float longInput = Mathf.Clamp(move.y, -1f, 1f);
        float aLong = 0f;
        if (longInput > 0f) aLong = longInput * accelForward;
        else if (longInput < 0f) aLong = longInput * decelBrake;
        if (Mathf.Abs(vLong) < 0.5f && longInput < -0.5f) aLong = longInput * accelReverse; // reverse at near stop
        // Soft top speed fade
        if (vLong > maxSpeedMS && longInput > 0f) aLong *= 0.25f;

        rb.AddForce(fwd * (aLong * rb.mass), ForceMode.Force);

        // ---------- Aero / Rolling ----------
        if (speed > 0.001f)
        {
            Vector3 d = v / speed;
            rb.AddForce(-d * (dragK * speed * speed) - d * (rollingK * speed), ForceMode.Force);
            rb.AddForce(Vector3.down * (downforceK * speed * speed), ForceMode.Force);
        }

        // ---------- Lateral tire friction ----------
        // Pulls velocity back in-line with car to avoid hovercraft feel
        rb.AddForce(-right * (vLat * lateralFriction * rb.mass), ForceMode.Force);

        // ---------- Steering & Yaw (THIS is the big change) ----------
        float steerRaw = Mathf.Clamp(move.x, -1f, 1f);

        // Speed-based steering range
        float steerDeg = Mathf.Lerp(steerAngleLow, steerAngleHigh, Mathf.Clamp01(Mathf.Abs(vLong) / highSpeedForSteer));

        // Extra angle at crawl for snappy parking-lot turns
        float lowSpeedBoost = Mathf.Lerp(lowSpeedBoostMax, 1f, Mathf.Clamp01(speed / 8f));
        steerDeg *= lowSpeedBoost;

        // Desired wheel angle (radians)
        float delta = steerRaw * steerDeg * Mathf.Deg2Rad;

        // Target yaw rate from bicycle kinematics: r = U/L * tan(delta)
        float U = Mathf.Max(0.1f, Mathf.Abs(vLong));
        float rTarget = U / Mathf.Max(0.5f, wheelbase) * Mathf.Tan(delta);

        // Trail-brake rotation / throttle calm
        if (longInput < -0.05f) rTarget *= (1f + brakeRotationBoost * (-longInput));
        if (longInput >  0.05f) rTarget *= (1f - throttleStability  * ( longInput));

        // Grip limit: a_lat_max = mu*g  ->  r_max = (mu*g)/U
        float rMax = (muGrip * 9.81f) / U;
        rTarget = Mathf.Clamp(rTarget, -rMax, rMax);

        // PD control in angular acceleration (independent of inertia)
        float rNow = rb.angularVelocity.y;
        float rErr = rTarget - rNow;

        // Add a little extra damping at crawl to prevent micro spins
        float kd = (speed < 2f) ? (yawKd + yawDampingFloor) : yawKd;

        float yawAccel = yawKp * rErr - kd * rNow;
        yawAccel = Mathf.Clamp(yawAccel, -yawMaxAccel, yawMaxAccel);

        // Apply as angular acceleration (world Y)
        rb.AddTorque(0f, yawAccel, 0f, ForceMode.Acceleration);

        // Guard: if basically stopped & not steering, kill residual yaw
        if (speed < 0.4f && Mathf.Abs(steerRaw) < 0.05f)
            rb.angularVelocity = new Vector3(0f, 0f, 0f);
    }
}
