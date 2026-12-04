using UnityEngine;

// Data asset defining one fictional arcade vehicle's handling, health, color, and silhouette.
// No real car brands or licensed names (CLAUDE.md Rule 6).
// Scope lock: 4 to 6 fictional arcade cars (docs/GAME_DESIGN.md Section 5 & 7).
[CreateAssetMenu(fileName = "CarSpec", menuName = "BLUR/Car Spec")]
public class CarSpec : ScriptableObject
{
    [Header("Identity")]
    public string carName = "Apex Viper";
    public string carClass = "Balanced";
    public Color defaultColor = new Color(1f, 0.45f, 0f);

    [Header("Driving stats")]
    [Tooltip("Top forward speed in m/s.")]
    public float topSpeed = 30f;
    [Tooltip("Forward acceleration in m/s^2.")]
    public float acceleration = 15f;
    [Tooltip("Low-speed turn rate in degrees/sec.")]
    public float steering = 110f;
    [Range(0f, 1f)]
    public float highSpeedSteering = 0.45f;
    [Tooltip("Lateral grip (higher = sharper corners, lower = looser drift).")]
    public float grip = 6f;
    public float brakeForce = 40f;

    [Header("Durability")]
    public float maxHealth = 100f;

    [Header("Visual proportions")]
    public Vector3 bodyScale = new Vector3(2.0f, 0.6f, 4.0f);
    public Vector3 cabinScale = new Vector3(1.6f, 0.5f, 2.0f);
    public bool hasSpoiler = true;
}
