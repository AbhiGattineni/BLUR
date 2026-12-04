using UnityEditor;
using UnityEngine;

// Editor menu: BLUR > Setup Prototype Scene
// Delegates to TrackBuilder (Sunbelt Oval) so the Phase 0/1 menu builds the full Phase 2
// combined-mesh track with all 6 power-ups, 6 fictional car specs, and 8-car start grid.
public static class SetupPrototypeScene
{
    public const string RootName = "PrototypeTrack";
    public const string WaypointsName = "Waypoints";
    public const string SplitScreenName = "SplitScreen";
    public const string SpawnManagerName = "SpawnManager";

    public const float StraightLength = 120f; // meters, each straight
    public const float CornerRadius = 48f;    // meters, centerline radius of each half circle
    public const float RoadWidth = 18f;       // meters, room for pack racing

    public static float PathLength => 2f * StraightLength + 2f * Mathf.PI * CornerRadius;

    [MenuItem("BLUR/Setup Prototype Scene")]
    public static void Setup()
    {
        TrackBuilder.BuildInActiveScene(TrackBuilder.TrackId.SunbeltOval);
    }

    // Position on the oval centerline at distance s (meters) from the start line, and driving direction.
    public static void PointAt(float s, out Vector3 position, out Vector3 forward)
    {
        float L = StraightLength;
        float R = CornerRadius;
        float half = L * 0.5f;
        float arc = Mathf.PI * R;
        s = Mathf.Repeat(s, PathLength);

        if (s < half)
        {
            position = new Vector3(R, 0f, s);
            forward = Vector3.forward;
            return;
        }
        s -= half;

        if (s < arc)
        {
            float a = s / R;
            position = new Vector3(R * Mathf.Cos(a), 0f, half + R * Mathf.Sin(a));
            forward = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
            return;
        }
        s -= arc;

        if (s < L)
        {
            position = new Vector3(-R, 0f, half - s);
            forward = Vector3.back;
            return;
        }
        s -= L;

        if (s < arc)
        {
            float a = Mathf.PI + s / R;
            position = new Vector3(R * Mathf.Cos(a), 0f, -half + R * Mathf.Sin(a));
            forward = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
            return;
        }
        s -= arc;

        position = new Vector3(R, 0f, -half + s);
        forward = Vector3.forward;
    }

    public static void GridSlot(float back, float lateral, out Vector3 position, out Quaternion rotation)
    {
        PointAt(-back, out Vector3 p, out Vector3 f);
        Vector3 right = Vector3.Cross(Vector3.up, f);
        position = p + right * lateral + Vector3.up * 0.05f;
        rotation = Quaternion.LookRotation(f, Vector3.up);
    }
}
