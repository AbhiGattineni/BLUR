using UnityEngine;

// Simple AI driver. Follows the track waypoints (children of "waypoints", in driving order)
// at a steady target speed, using the same CarController as the player.
// No rubber-banding, no power-ups.
[RequireComponent(typeof(CarController))]
public class AIOpponent : MonoBehaviour
{
    [Tooltip("Parent object whose children are the waypoints, in driving order.")]
    public Transform waypoints;
    [Tooltip("Cruising speed in m/s. 22 m/s is about 79 km/h; the player's top speed is 30.")]
    public float targetSpeed = 22f;
    [Tooltip("Switch to the next waypoint when this close (meters).")]
    public float reachDistance = 10f;
    [Tooltip("Angle to the waypoint (degrees) that gives full steering.")]
    public float fullSteerAngle = 25f;
    [Tooltip("Side offset from the centerline to drive at (meters, + = outside of the oval). Keeps AI cars in their lanes.")]
    public float laneOffset = 0f;

    CarController car;
    Rigidbody rb;
    int next;

    void Awake()
    {
        car = GetComponent<CarController>();
        // The AI drives this car, so switch off player input if the car has it.
        var playerInput = GetComponent<CarInput>();
        if (playerInput != null)
        {
            playerInput.enabled = false;
        }
        rb = GetComponent<Rigidbody>();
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

        float speed = Vector3.Dot(rb.linearVelocity, transform.forward);
        float throttle = speed < targetSpeed ? 1f : 0f; // full throttle below target, coast above

        car.SetInput(throttle, steer);
    }

    // Waypoint position shifted sideways by laneOffset (waypoints face along the track).
    Vector3 TargetPoint(int index)
    {
        Transform wp = waypoints.GetChild(index);
        return wp.position + wp.right * laneOffset;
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
