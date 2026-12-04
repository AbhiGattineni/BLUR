using UnityEngine;

// Arcade car controller for the Phase 0 prototype.
// Rigidbody-based, no wheel colliders. The script sets the car's velocity
// directly each physics step, so the driving feel comes only from the values below.
// Input comes in through SetInput: from CarInput for a player, or from AIOpponent for the AI.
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

    Rigidbody rb;
    float throttleInput;
    float steerInput;

    // Live forward speed in m/s (negative when reversing) and km/h for HUD/AI.
    public float ForwardSpeed { get; private set; }
    public float SpeedKmh => Mathf.Abs(ForwardSpeed) * 3.6f;

    // Control lock (used during race countdown, wreck, and post-finish).
    public bool IsControlLocked { get; private set; }
    public bool IsBoosting => boosting;
    public bool IsSlowed => slowTimeLeft > 0f;
    public bool IsSpinningOut => spinOutTimeLeft > 0f;

    // Called every frame by CarInput or AIOpponent: throttle -1..1 (negative = brake/reverse), steer -1..1 (negative = left).
    public void SetInput(float throttle, float steer)
    {
        throttleInput = Mathf.Clamp(throttle, -1f, 1f);
        steerInput = Mathf.Clamp(steer, -1f, 1f);
    }

    public void SetControlLocked(bool locked)
    {
        IsControlLocked = locked;
        if (locked)
        {
            throttleInput = 0f;
            steerInput = 0f;
            StopBoost();
        }
    }

    // Boost (used by Nitro): raises top speed and pushes the car forward.
    bool boosting;
    float boostTopSpeedMultiplier = 1f;
    float boostAcceleration;

    // Slow (used by Shock): temporarily caps top speed.
    float slowTimeLeft;
    float slowMultiplier = 1f;

    // Spin-out (used by Mine / Shunt): temporarily spins the car and sheds speed.
    float spinOutTimeLeft;
    float spinOutRate;

    public void StartBoost(float topSpeedMultiplier, float acceleration)
    {
        if (IsControlLocked || IsSpinningOut)
        {
            return;
        }
        boosting = true;
        boostTopSpeedMultiplier = topSpeedMultiplier;
        boostAcceleration = acceleration;
    }

    public void StopBoost()
    {
        boosting = false;
        boostTopSpeedMultiplier = 1f;
    }

    public void ApplySlow(float speedMultiplier, float duration)
    {
        float clamped = Mathf.Clamp(speedMultiplier, 0.2f, 1f);
        if (slowTimeLeft <= 0f || clamped < slowMultiplier)
        {
            slowMultiplier = clamped;
        }
        slowTimeLeft = Mathf.Max(slowTimeLeft, duration);
    }

    public void ApplySpinOut(float duration, float degreesPerSecond = 540f)
    {
        StopBoost();
        spinOutTimeLeft = Mathf.Max(spinOutTimeLeft, duration);
        spinOutRate = degreesPerSecond;
    }

    public void ClearStatusEffects()
    {
        StopBoost();
        slowTimeLeft = 0f;
        slowMultiplier = 1f;
        spinOutTimeLeft = 0f;
        spinOutRate = 0f;
    }

    // Clean physics-safe teleport (used by wreck respawn and AI stuck recovery).
    public void TeleportTo(Vector3 position, Quaternion rotation)
    {
        ClearStatusEffects();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = position;
            rb.rotation = rotation;
        }
        transform.SetPositionAndRotation(position, rotation);
        ForwardSpeed = 0f;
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

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        if (slowTimeLeft > 0f)
        {
            slowTimeLeft -= dt;
            if (slowTimeLeft <= 0f)
            {
                slowTimeLeft = 0f;
                slowMultiplier = 1f;
            }
        }

        if (spinOutTimeLeft > 0f)
        {
            spinOutTimeLeft = Mathf.Max(0f, spinOutTimeLeft - dt);
        }

        if (!IsGrounded())
        {
            return; // In the air: let gravity do its thing.
        }

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, forward);

        Vector3 velocity = rb.linearVelocity;
        float forwardSpeed = Vector3.Dot(velocity, forward);
        float sideSpeed = Vector3.Dot(velocity, right);

        if (IsControlLocked)
        {
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, 0f, brakeForce * dt);
            sideSpeed = Mathf.MoveTowards(sideSpeed, 0f, brakeForce * dt);
            rb.linearVelocity = forward * forwardSpeed + right * sideSpeed + Vector3.up * velocity.y;
            ForwardSpeed = forwardSpeed;
            return;
        }

        if (spinOutTimeLeft > 0f)
        {
            // Shed speed and spin uncontrollably while spinning out.
            Vector3 flatVel = new Vector3(velocity.x, 0f, velocity.z);
            flatVel = Vector3.MoveTowards(flatVel, Vector3.zero, brakeForce * 0.6f * dt);
            rb.linearVelocity = new Vector3(flatVel.x, velocity.y, flatVel.z);
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, spinOutRate * dt, 0f));
            ForwardSpeed = Vector3.Dot(flatVel, forward);
            return;
        }

        // --- Throttle, brake, reverse ---
        float maxForwardSpeed = topSpeed * boostTopSpeedMultiplier * slowMultiplier;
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
                forwardSpeed = Mathf.MoveTowards(forwardSpeed, maxForwardSpeed, coastDrag * 2f * dt); // ease down after a boost or slow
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
        ForwardSpeed = forwardSpeed;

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
