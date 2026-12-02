using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor menu: BLUR > Setup Prototype Scene
// Builds the Phase 0 oval track from primitives in the open scene and puts the player car
// on the start line. Safe to run more than once: it deletes what it built last time first.
//
// Layout: a "stadium" oval. Two straights along Z joined by two half circles.
// Driving direction is counter-clockwise seen from above (left turns).
// The start/finish line is in the middle of the straight at x = +CornerRadius, cars face +Z.
public static class SetupPrototypeScene
{
    public const string RootName = "PrototypeTrack";
    public const string WaypointsName = "Waypoints";
    public const string PlayerCarName = "PlayerCar";
    public const string AICarName = "AICar";
    public const string SplitScreenName = "SplitScreen";

    public const float StraightLength = 120f; // meters, each straight
    public const float CornerRadius = 45f;    // meters, centerline radius of each half circle
    public const float RoadWidth = 16f;       // meters, room for two cars side by side

    const int RoadSegments = 96;
    const int WaypointCount = 32;
    const float BarrierHeight = 1.2f;
    const float BarrierThickness = 1f;
    const float StartGridBack = 6f;  // how far behind the start line the cars sit
    const float LaneOffset = 3.5f;   // distance of each grid slot from the centerline
    const float NitroPickupDistance = 35f; // meters after the start line
    const int CheckpointCount = 5;         // start line + 4 around the loop

    public static float PathLength => 2f * StraightLength + 2f * Mathf.PI * CornerRadius;

    [MenuItem("BLUR/Setup Prototype Scene")]
    public static void Setup()
    {
        // --- Remove what an earlier run (or the old task 002 menu) built ---
        RemoveIfExists(RootName);
        RemoveIfExists("Ground");
        RemoveIfExists(PlayerCarName);
        RemoveIfExists(AICarName);
        RemoveIfExists(SplitScreenName);

        var root = new GameObject(RootName);
        BuildGround(root.transform);
        BuildRoad(root.transform);
        BuildBarriers(root.transform);
        BuildStartLine(root.transform);
        Transform waypoints = BuildWaypoints(root.transform);
        BuildCheckpoints(root.transform);
        BuildNitroPickup(root.transform);
        Undo.RegisterCreatedObjectUndo(root, "Setup Prototype Track");

        // --- Player car on the start grid (inner lane) ---
        GridSlot(-LaneOffset, out Vector3 playerPos, out Quaternion playerRot);
        var car = CarPrefabBuilder.SpawnCar(PlayerCarName, playerPos, playerRot, CarPrefabBuilder.PlayerColor, 0);
        car.AddComponent<LapTimer>();
        Undo.RegisterCreatedObjectUndo(car, "Create Player Car");

        // --- AI car on the start grid (outer lane), blue ---
        GridSlot(LaneOffset, out Vector3 aiPos, out Quaternion aiRot);
        var aiCar = CarPrefabBuilder.SpawnCar(AICarName, aiPos, aiRot, new Color(0.15f, 0.4f, 1f), 0);
        var ai = aiCar.AddComponent<AIOpponent>();
        ai.waypoints = waypoints;
        Undo.RegisterCreatedObjectUndo(aiCar, "Create AI Car");

        // --- Split-screen: one camera per player car (just the player for now: full screen) ---
        BuildSplitScreen(car.transform);

        Selection.activeGameObject = car;
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("BLUR: Prototype track built. Save the scene (Ctrl+S), then press Play.");
    }

    // Position on the centerline at distance s (meters) from the start line, and the driving direction there.
    public static void PointAt(float s, out Vector3 position, out Vector3 forward)
    {
        float L = StraightLength;
        float R = CornerRadius;
        float half = L * 0.5f;
        float arc = Mathf.PI * R;
        s = Mathf.Repeat(s, PathLength);

        // 1. Front straight, first half (start line to top corner)
        if (s < half)
        {
            position = new Vector3(R, 0f, s);
            forward = Vector3.forward;
            return;
        }
        s -= half;

        // 2. Top corner
        if (s < arc)
        {
            float a = s / R;
            position = new Vector3(R * Mathf.Cos(a), 0f, half + R * Mathf.Sin(a));
            forward = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
            return;
        }
        s -= arc;

        // 3. Back straight
        if (s < L)
        {
            position = new Vector3(-R, 0f, half - s);
            forward = Vector3.back;
            return;
        }
        s -= L;

        // 4. Bottom corner
        if (s < arc)
        {
            float a = Mathf.PI + s / R;
            position = new Vector3(R * Mathf.Cos(a), 0f, -half + R * Mathf.Sin(a));
            forward = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
            return;
        }
        s -= arc;

        // 5. Front straight, second half (back to the start line)
        position = new Vector3(R, 0f, -half + s);
        forward = Vector3.forward;
    }

    // Outward direction (to the right of travel; the track turns left).
    static Vector3 RightOf(Vector3 forward)
    {
        return Vector3.Cross(Vector3.up, forward);
    }

    // A start grid slot behind the start line. lateral < 0 = inner lane, > 0 = outer lane.
    public static void GridSlot(float lateral, out Vector3 position, out Quaternion rotation)
    {
        PointAt(-StartGridBack, out Vector3 p, out Vector3 f);
        position = p + RightOf(f) * lateral + Vector3.up * 0.05f;
        rotation = Quaternion.LookRotation(f, Vector3.up);
    }

    static void BuildGround(Transform parent)
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.SetParent(parent, false);
        ground.transform.localScale = new Vector3(30f, 1f, 30f); // 300 x 300 meters
        ground.GetComponent<Renderer>().sharedMaterial = CarPrefabBuilder.GetOrCreateMaterial("Grass", new Color(0.3f, 0.45f, 0.28f));
    }

    static void BuildRoad(Transform parent)
    {
        var road = new GameObject("Road");
        road.transform.SetParent(parent, false);
        var mat = CarPrefabBuilder.GetOrCreateMaterial("Road", new Color(0.18f, 0.18f, 0.2f));
        // Visual only: the car drives on the ground collider, so segment joins cause no bumps.
        BuildStrip(road.transform, "RoadSegment", 0f, RoadWidth, 0.02f, 0.01f, 0.5f, mat, null, false);
    }

    static void BuildBarriers(Transform parent)
    {
        var barriers = new GameObject("Barriers");
        barriers.transform.SetParent(parent, false);
        var red = CarPrefabBuilder.GetOrCreateMaterial("BarrierRed", new Color(0.8f, 0.1f, 0.1f));
        var white = CarPrefabBuilder.GetOrCreateMaterial("BarrierWhite", new Color(0.9f, 0.9f, 0.9f));
        float offset = RoadWidth * 0.5f + BarrierThickness * 0.5f;
        BuildStrip(barriers.transform, "Outer", offset, BarrierThickness, BarrierHeight, BarrierHeight * 0.5f, BarrierThickness, red, white, true);
        BuildStrip(barriers.transform, "Inner", -offset, BarrierThickness, BarrierHeight, BarrierHeight * 0.5f, BarrierThickness, red, white, true);
    }

    // Lays cube segments along the loop at a sideways offset from the centerline.
    static void BuildStrip(Transform parent, string name, float offset, float width, float height, float y, float extraLength,
                           Material matA, Material matB, bool keepCollider)
    {
        float step = PathLength / RoadSegments;
        for (int i = 0; i < RoadSegments; i++)
        {
            PointAt(i * step, out Vector3 p0, out Vector3 f0);
            PointAt((i + 1) * step, out Vector3 p1, out Vector3 f1);
            Vector3 a = p0 + RightOf(f0) * offset;
            Vector3 b = p1 + RightOf(f1) * offset;
            Vector3 dir = b - a;

            var seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            seg.name = name + "_" + i.ToString("00");
            if (!keepCollider)
            {
                Object.DestroyImmediate(seg.GetComponent<Collider>());
            }
            seg.transform.SetParent(parent, false);
            seg.transform.position = (a + b) * 0.5f + Vector3.up * y;
            seg.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
            seg.transform.localScale = new Vector3(width, height, dir.magnitude + extraLength);
            seg.GetComponent<Renderer>().sharedMaterial = (matB != null && i % 2 == 1) ? matB : matA;
        }
    }

    static void BuildStartLine(Transform parent)
    {
        PointAt(0f, out Vector3 p, out Vector3 f);
        var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = "StartFinishLine";
        Object.DestroyImmediate(line.GetComponent<Collider>());
        line.transform.SetParent(parent, false);
        line.transform.position = p + Vector3.up * 0.025f;
        line.transform.rotation = Quaternion.LookRotation(f, Vector3.up);
        line.transform.localScale = new Vector3(RoadWidth, 0.02f, 1.5f);
        line.GetComponent<Renderer>().sharedMaterial = CarPrefabBuilder.GetOrCreateMaterial("StartLine", Color.white);
    }

    // Empty GameObjects on the centerline, children of "Waypoints", in driving order. WP_00 is on the start line.
    static Transform BuildWaypoints(Transform parent)
    {
        var waypoints = new GameObject(WaypointsName);
        waypoints.transform.SetParent(parent, false);
        float step = PathLength / WaypointCount;
        for (int i = 0; i < WaypointCount; i++)
        {
            PointAt(i * step, out Vector3 p, out Vector3 f);
            var wp = new GameObject("WP_" + i.ToString("00"));
            wp.transform.SetParent(waypoints.transform, false);
            wp.transform.position = p;
            wp.transform.rotation = Quaternion.LookRotation(f, Vector3.up);
        }
        return waypoints.transform;
    }

    // Invisible triggers across the road, evenly spaced. Checkpoint_0 is on the start/finish line.
    static void BuildCheckpoints(Transform parent)
    {
        var checkpoints = new GameObject("Checkpoints");
        checkpoints.transform.SetParent(parent, false);
        float step = PathLength / CheckpointCount;
        for (int i = 0; i < CheckpointCount; i++)
        {
            PointAt(i * step, out Vector3 p, out Vector3 f);
            var cp = new GameObject("Checkpoint_" + i);
            cp.transform.SetParent(checkpoints.transform, false);
            cp.transform.position = p;
            cp.transform.rotation = Quaternion.LookRotation(f, Vector3.up);
            var box = cp.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 2f, 0f);
            box.size = new Vector3(RoadWidth, 4f, 2f);
            cp.AddComponent<Checkpoint>().index = i;
        }
    }

    // One Nitro pickup on the front straight, 35 m after the start line, across the middle of the road.
    static void BuildNitroPickup(Transform parent)
    {
        PointAt(NitroPickupDistance, out Vector3 p, out Vector3 f);
        var pickup = new GameObject("NitroPickup");
        pickup.transform.SetParent(parent, false);
        pickup.transform.position = p;
        pickup.transform.rotation = Quaternion.LookRotation(f, Vector3.up);

        var trigger = pickup.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0f, 1.5f, 0f);
        trigger.size = new Vector3(10f, 3f, 3f); // wide enough to catch a car in either lane

        var visual = CarPrefabBuilder.AddPart(pickup, "Visual", PrimitiveType.Cube, new Vector3(0f, 1.3f, 0f),
            new Vector3(45f, 0f, 45f), new Vector3(1.2f, 1.2f, 1.2f),
            CarPrefabBuilder.GetOrCreateMaterial("Nitro", new Color(0.2f, 0.9f, 1f)));

        var nitro = pickup.AddComponent<NitroPickup>();
        nitro.visual = visual;
    }

    static SplitScreenManager BuildSplitScreen(params Transform[] targets)
    {
        // The scene's Main Camera becomes the backdrop that clears the screen behind the player views.
        var mainCam = Camera.main;
        if (mainCam == null)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            mainCam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            Undo.RegisterCreatedObjectUndo(camGo, "Create Main Camera");
        }
        var oldFollow = mainCam.GetComponent<FollowCamera>();
        if (oldFollow != null)
        {
            Undo.DestroyObjectImmediate(oldFollow); // left over from the Phase 0 setup
        }

        var go = new GameObject(SplitScreenName);
        var manager = go.AddComponent<SplitScreenManager>();
        manager.backdropCamera = mainCam;
        manager.targets.AddRange(targets);
        Undo.RegisterCreatedObjectUndo(go, "Create Split Screen");
        return manager;
    }

    static void RemoveIfExists(string name)
    {
        var go = GameObject.Find(name);
        if (go != null)
        {
            Undo.DestroyObjectImmediate(go);
        }
    }
}
