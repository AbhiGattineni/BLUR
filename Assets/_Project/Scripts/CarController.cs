using UnityEngine;

// Arcade car controller for the Phase 0 prototype.
// Rigidbody-based, no wheel colliders. The script sets the car's velocity
// directly each physics step, so the driving feel comes only from the values below.
// Input: Unity's legacy Input Manager ("Vertical" = W/S or Up/Down, "Horizontal" = A/D or Left/Right).
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Speed (meters per second)")]
    [Tooltip("Top forward speed. 30 m/s is about 108 km/h.")]
    public float topSpeed = 30f;
    [Tooltip("How fast the car gains speed, in m/s per second.")]
    public float acceleration = 15f;
    [Tooltip("Top speed when reversing.")]
    public float reverseTopSpeed = 10f;
    [Tooltip("How fast the car gains speed in reverse.")]
    public float reverseAcceleration = 10f;
    [Tooltip("How fast the car loses speed when braking, in m/s per second.")]
    public float brakeForce = 40f;
    [Tooltip("How fast the car slows down when no key is pressed.")]
    public float coastDrag = 4f;

    [Header("Steering")]
    [Tooltip("Turn rate in degrees per second at low speed.")]
    public float steering = 110f;
    [Tooltip("Fraction of the turn rate left at top speed (0-1). Lower = calmer at high speed.")]
    [Range(0f, 1f)]
    public float highSpeedSteering = 0.45f;
    [Tooltip("Below this speed (m/s) steering fades out, so the car cannot spin on the spot.")]
    public float minSpeedToSteer = 4f;

    [Header("Grip")]
    [Tooltip("How quickly sideways sliding is removed. Higher = more grip, lower = more drift.")]
    public float grip = 6f;

    [Header("Ground check")]
    [Tooltip("How far below the car's pivot the ground can be and still count as grounded.")]
    public float groundCheckDistance = 0.3f;

    [Header("Control")]
    [Tooltip("Off = keyboard drives this car. On = another script (the AI) drives it through SetInput.")]
    public bool useExternalInput;

    Rigidbody rb;
    float throttleInput;
    float steerInput;

    // Used by the AI: throttle -1..1 (negative = brake/reverse), steer -1..1 (negative = left).
    public void SetInput(float throttle, float steer)
    {
        throttleInput = Mathf.Clamp(throttle, -1f, 1f);
        steerInput = Mathf.Clamp(steer, -1f, 1f);
    }

    // Boost (used by Nitro): raises top speed and pushes the car forward.
    bool boosting;
    float boostTopSpeedMultiplier = 1f;
    float boostAcceleration;

    public void StartBoost(float topSpeedMultiplier, float acceleration)
    {
        boosting = true;
        boostTopSpeedMultiplier = topSpeedMultiplier;
        boostAcceleration = acceleration;
    }

    public void StopBoost()
    {
        boosting = false;
        boostTopSpeedMultiplier = 1f;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1000f;
        rb.linearDamping = 0f;
        rb.angularDamping = 2f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        // Keep the car upright for the prototype: no flipping or tipping.
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.centerOfMass = new Vector3(0f, 0.3f, 0f);

        // Frictionless collider so the body slides cleanly over the ground;
        // grip is handled in code instead of by physics friction.
        var noFriction = new PhysicsMaterial("CarNoFriction")
        {
            dynamicFriction = 0f,
            staticFriction = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum,
            bounciness = 0f,
            bounceCombine = PhysicsMaterialCombine.Minimum
        };
        foreach (var col in GetComponentsInChildren<Collider>())
        {
            col.sharedMaterial = noFriction;
        }
    }

    void Update()
    {
        if (useExternalInput)
        {
            return;
        }

#if ENABLE_LEGACY_INPUT_MANAGER
        throttleInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");
#else
        throttleInput = 0f;
        steerInput = 0f;
        if (!warnedAboutInput)
        {
            warnedAboutInput = true;
            Debug.LogError("CarController uses the legacy Input Manager. Set Edit > Project Settings > Player > Other Settings > Active Input Handling to 'Both', then restart the Editor.");
        }
#endif
    }

#if !ENABLE_LEGACY_INPUT_MANAGER
    bool warnedAboutInput;
#endif

    void FixedUpdate()
    {
        if (!IsGrounded())
        {
            return; // In the air: let gravity do its thing.
        }

        float dt = Time.fixedDeltaTime;

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, forward);

        Vector3 velocity = rb.linearVelocity;
        float forwardSpeed = Vector3.Dot(velocity, forward);
        float sideSpeed = Vector3.Dot(velocity, right);

        // --- Throttle, brake, reverse ---
        float maxForwardSpeed = topSpeed * boostTopSpeedMultiplier;
        if (boosting && throttleInput >= -0.01f)
        {
            // Boost pushes the car forward on its own; braking cancels the push.
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, maxForwardSpeed, boostAcceleration * dt);
        }
        else if (throttleInput > 0.01f)
        {
            if (forwardSpeed < -0.5f)
                forwardSpeed = Mathf.MoveTowards(forwardSpeed, 0f, brakeForce * throttleInput * dt);
            else if (forwardSpeed > maxForwardSpeed)
                forwardSpeed = Mathf.MoveTowards(forwardSpeed, maxForwardSpeed, coastDrag * dt); // ease down after a boost
            else
                forwardSpeed = Mathf.MoveTowards(forwardSpeed, maxForwardSpeed, acceleration * throttleInput * dt);
        }
        else if (throttleInput < -0.01f)
        {
            float amount = -throttleInput;
            if (forwardSpeed > 0.5f)
                forwardSpeed = Mathf.MoveTowards(forwardSpeed, 0f, brakeForce * amount * dt);
            else
                forwardSpeed = Mathf.MoveTowards(forwardSpeed, -reverseTopSpeed, reverseAcceleration * amount * dt);
        }
        else
        {
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, 0f, coastDrag * dt);
        }

        // --- Grip: bleed off sideways sliding ---
        sideSpeed *= Mathf.Clamp01(1f - grip * dt);

        rb.linearVelocity = forward * forwardSpeed + right * sideSpeed + Vector3.up * velocity.y;

        // --- Steering ---
        float absSpeed = Mathf.Abs(forwardSpeed);
        float lowSpeedFade = Mathf.Clamp01(absSpeed / minSpeedToSteer);
        float highSpeedScale = Mathf.Lerp(1f, highSpeedSteering, absSpeed / topSpeed);
        float direction = forwardSpeed >= 0f ? 1f : -1f; // steer like a real car when reversing
        float turnDegrees = steerInput * steering * lowSpeedFade * highSpeedScale * direction * dt;

        if (Mathf.Abs(turnDegrees) > 0f)
        {
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turnDegrees, 0f));
        }
    }

    bool IsGrounded()
    {
        // Ray starts inside the car's own collider, which Physics.Raycast ignores.
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        return Physics.Raycast(origin, Vector3.down, 0.5f + groundCheckDistance, ~0, QueryTriggerInteraction.Ignore);
    }
}
