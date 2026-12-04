using UnityEngine;

// Combat-capable AI driver for the 8-car racing grid.
// Follows track waypoints with corner-aware braking, stuck recovery, and tactical use of all 6 power-ups.
[RequireComponent(typeof(CarController))]
public class AIOpponent : MonoBehaviour
{
    [Header("Navigation")]
    [Tooltip("Parent object whose children are the waypoints, in driving order.")]
    public Transform waypoints;
    [Tooltip("Cruising speed on straights in m/s.")]
    public float targetSpeed = 24f;
    [Tooltip("Minimum cornering speed in m/s on sharp turns.")]
    public float minCornerSpeed = 14f;
    [Tooltip("Switch to the next waypoint when this close (meters).")]
    public float reachDistance = 11f;
    [Tooltip("Angle to the waypoint (degrees) that gives full steering.")]
    public float fullSteerAngle = 25f;
    [Tooltip("Side offset from the centerline to drive at (meters). Keeps AI cars in lanes.")]
    public float laneOffset = 0f;

    [Header("Combat & Recovery")]
    [Tooltip("Allow this AI bot to fire power-ups it picks up.")]
    public bool usePowerUps = true;
    [Tooltip("Minimum delay (seconds) after picking up a power-up before firing.")]
    public float powerUpReactionDelay = 0.8f;
    [Tooltip("Seconds spent nearly stopped before resetting onto the nearest waypoint.")]
    public float stuckRecoveryTime = 2.5f;

    CarController car;
    CarHealth health;
    PowerUpHolder powerUps;
    Rigidbody rb;
    int next;

    float stuckTimer;
    PowerUpType lastSeenPowerUp = PowerUpType.None;
    float powerUpPickupTime;
    float nextCombatCheckTime;

    void Awake()
    {
        car = GetComponent<CarController>();
        health = GetComponent<CarHealth>();
        powerUps = GetComponent<PowerUpHolder>();
        rb = GetComponent<Rigidbody>();

        // The AI drives this car, so switch off player input if the car has it.
        var playerInput = GetComponent<CarInput>();
        if (playerInput != null)
        {
            playerInput.enabled = false;
        }
    }

    void Start()
    {
        if (waypoints == null || waypoints.childCount == 0)
        {
            Debug.LogError("AIOpponent: no waypoints assigned. Run BLUR > Setup Prototype Scene.");
            enabled = false;
            return;
        }
        next = NearestWaypointAhead();
    }

    void Update()
    {
        if (car.IsControlLocked || (health != null && health.IsWrecked))
        {
            stuckTimer = 0f;
            return;
        }

        Vector3 local = transform.InverseTransformPoint(TargetPoint(next));
        float flatDistance = new Vector2(local.x, local.z).magnitude;

        // Move on once the waypoint is close or already behind the car.
        if (flatDistance < reachDistance || local.z < 0f)
        {
            next = (next + 1) % waypoints.childCount;
            local = transform.InverseTransformPoint(TargetPoint(next));
        }

        float angle = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
        float steer = Mathf.Clamp(angle / fullSteerAngle, -1f, 1f);

        // Look ahead to the upcoming bend so the bot brakes smoothly on technical circuits.
        float desiredSpeed = ComputeDesiredSpeed(Mathf.Abs(angle));
        float speed = Vector3.Dot(rb.linearVelocity, transform.forward);

        float throttle;
        if (speed > desiredSpeed + 3f)
        {
            throttle = -0.45f; // gentle brake for sharp corners
        }
        else if (speed < desiredSpeed)
        {
            throttle = 1f;
        }
        else
        {
            throttle = 0f;
        }

        car.SetInput(throttle, steer);

        UpdateStuckRecovery(speed);
        if (usePowerUps && powerUps != null)
        {
            UpdatePowerUpLogic(steer);
        }
    }

    float ComputeDesiredSpeed(float currentSteerAngle)
    {
        int count = waypoints.childCount;
        Transform wpCur = waypoints.GetChild(next);
        Transform wpAhead = waypoints.GetChild((next + 2) % count);
        float upcomingBend = Vector3.Angle(wpCur.forward, wpAhead.forward);

        float sharpness = Mathf.Clamp01(Mathf.Max(currentSteerAngle / 45f, upcomingBend / 55f));
        float cap = Mathf.Min(targetSpeed, car.topSpeed);
        return Mathf.Lerp(cap, Mathf.Min(minCornerSpeed, cap), sharpness);
    }

    void UpdateStuckRecovery(float forwardSpeed)
    {
        if (car.IsSpinningOut)
        {
            stuckTimer = 0f;
            return;
        }

        if (Mathf.Abs(forwardSpeed) < 2.2f)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer >= stuckRecoveryTime)
            {
                stuckTimer = 0f;
                int wpIndex = NearestWaypointIndex();
                Transform wp = waypoints.GetChild(wpIndex);
                car.TeleportTo(wp.position + Vector3.up * 0.25f, wp.rotation);
                next = (wpIndex + 1) % waypoints.childCount;
            }
        }
        else
        {
            stuckTimer = 0f;
        }
    }

    void UpdatePowerUpLogic(float steer)
    {
        PowerUpType held = powerUps.HeldPowerUp;
        if (held != lastSeenPowerUp)
        {
            lastSeenPowerUp = held;
            powerUpPickupTime = Time.time;
        }

        if (held == PowerUpType.None)
        {
            return;
        }

        float heldFor = Time.time - powerUpPickupTime;
        if (heldFor < powerUpReactionDelay || Time.time < nextCombatCheckTime)
        {
            return;
        }
        nextCombatCheckTime = Time.time + 0.35f;

        bool shouldFire = false;
        switch (held)
        {
            case PowerUpType.Nitro:
                shouldFire = Mathf.Abs(steer) < 0.35f || heldFor > 5f;
                break;
            case PowerUpType.Repair:
                shouldFire = health != null && health.HealthNormalized < 0.65f;
                break;
            case PowerUpType.Shield:
                shouldFire = (health != null && health.HealthNormalized < 0.55f) || HasOpponentWithin(16f, behindOnly: false) || heldFor > 7f;
                break;
            case PowerUpType.Shock:
                shouldFire = HasOpponentWithin(powerUps.shockRadius * 0.9f, behindOnly: false);
                break;
            case PowerUpType.Shunt:
                shouldFire = powerUps.FindBestShuntTarget() != null;
                break;
            case PowerUpType.Mine:
                shouldFire = HasOpponentWithin(24f, behindOnly: true) || heldFor > 6f;
                break;
        }

        if (shouldFire)
        {
            powerUps.TryFireHeldPowerUp();
        }
    }

    bool HasOpponentWithin(float radius, bool behindOnly)
    {
        var all = FindObjectsByType<CarHealth>(FindObjectsSortMode.None);
        float rSq = radius * radius;
        Vector3 flatFwd = transform.forward;
        flatFwd.y = 0f;
        flatFwd.Normalize();

        foreach (var other in all)
        {
            if (other == null || other.gameObject == gameObject || other.IsWrecked)
            {
                continue;
            }
            Vector3 delta = other.transform.position - transform.position;
            delta.y = 0f;
            if (delta.sqrMagnitude > rSq)
            {
                continue;
            }
            if (behindOnly && Vector3.Dot(flatFwd, delta) > 0f)
            {
                continue;
            }
            return true;
        }
        return false;
    }

    Vector3 TargetPoint(int index)
    {
        Transform wp = waypoints.GetChild(index);
        return wp.position + wp.right * laneOffset;
    }

    int NearestWaypointIndex()
    {
        int best = 0;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < waypoints.childCount; i++)
        {
            float d = (waypoints.GetChild(i).position - transform.position).sqrMagnitude;
            if (d < bestDistance)
            {
                bestDistance = d;
                best = i;
            }
        }
        return best;
    }

    int NearestWaypointAhead()
    {
        int best = 0;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < waypoints.childCount; i++)
        {
            Vector3 local = transform.InverseTransformPoint(waypoints.GetChild(i).position);
            if (local.z <= 0f)
            {
                continue;
            }
            float d = local.sqrMagnitude;
            if (d < bestDistance)
            {
                bestDistance = d;
                best = i;
            }
        }
        return best;
    }
}
