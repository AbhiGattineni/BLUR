using UnityEngine;

// Chase camera: trails behind the target and looks at a point ahead of it.
// Put this on the Main Camera and drag the car into "Target".
public class FollowCamera : MonoBehaviour
{
    public Transform target;

    [Tooltip("How far behind the car the camera sits.")]
    public float distance = 7f;
    [Tooltip("How high above the car the camera sits.")]
    public float height = 3f;
    [Tooltip("How far ahead of the car the camera looks.")]
    public float lookAhead = 6f;
    [Tooltip("Height of the look-at point above the car's pivot.")]
    public float lookHeight = 1f;
    [Tooltip("How quickly the camera catches up to its position. Higher = tighter.")]
    public float positionSmoothing = 6f;
    [Tooltip("How quickly the camera turns to face the look-ahead point. Higher = tighter.")]
    public float rotationSmoothing = 8f;

    void Start()
    {
        SnapToTarget();
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        float dt = Time.deltaTime;
        Vector3 flatForward = FlatForward();

        Vector3 desiredPosition = target.position - flatForward * distance + Vector3.up * height;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, 1f - Mathf.Exp(-positionSmoothing * dt));

        Vector3 lookPoint = target.position + flatForward * lookAhead + Vector3.up * lookHeight;
        Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, 1f - Mathf.Exp(-rotationSmoothing * dt));
    }

    // Jump straight to the follow position (used at start so the camera does not swoop in).
    public void SnapToTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 flatForward = FlatForward();
        transform.position = target.position - flatForward * distance + Vector3.up * height;
        Vector3 lookPoint = target.position + flatForward * lookAhead + Vector3.up * lookHeight;
        transform.rotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
    }

    Vector3 FlatForward()
    {
        Vector3 f = target.forward;
        f.y = 0f;
        return f.sqrMagnitude > 0.0001f ? f.normalized : Vector3.forward;
    }
}
