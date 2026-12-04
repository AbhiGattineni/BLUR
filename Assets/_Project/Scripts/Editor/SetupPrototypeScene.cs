using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor menu: BLUR > Setup Prototype Scene
// Builds the oval track from primitives in the open scene, plus the start grid, the split-screen
// manager and the spawn manager (which puts 4 cars on the grid at Play).
// Safe to run more than once: it deletes what it built last time first.
//
// Layout: a "stadium" oval. Two straights along Z joined by two half circles.
// Driving direction is counter-clockwise seen from above (left turns).
// The start/finish line is in the middle of the straight at x = +CornerRadius, cars face +Z.
public static class SetupPrototypeScene
{
    public const string RootName = "PrototypeTrack";
    public const string WaypointsName = "Waypoints";
    // Cars placed by older versions of this script (now SpawnManager spawns them at Play); removed on re-run.
    const string PlayerCarName = "PlayerCar";
    const string AICarName = "AICar";
    public const string SplitScreenName = "SplitScreen";
    public const string SpawnManagerName = "SpawnManager";

    public const float StraightLength = 120f; // meters, each straight
    public const float CornerRadius = 45f;    // meters, centerline radius of each half circle
    public const float RoadWidth = 16f;       // meters, room for two cars side by side

    const int RoadSegments = 96;
    const int WaypointCount = 32;
    const float BarrierHeight = 1.2f;
    const float BarrierThickness = 1f;
    const float StartGridBack = 6f;  // how far behind the start line the front row sits
    const float GridRowGap = 8f;     // distance between grid rows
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
        RemoveIfExists(SpawnManagerName);

        var root = new GameObject(RootName);
        BuildGround(root.transform);
        BuildRoad(root.transform);
        BuildBarriers(root.transform);
        BuildStartLine(root.transform);
        Transform waypoints = BuildWaypoints(root.transform);
        BuildCheckpoints(root.transform);
        BuildNitroPickup(root.transform);
        Transform[] grid = BuildStartGrid(root.transform);
        Undo.RegisterCreatedObjectUndo(root, "Setup Prototype Track");

        // --- Split-screen (cameras are made at Play by SpawnManager, one per human player) ---
        var splitScreen = BuildSplitScreen();

        // --- Spawn manager: puts 4 cars from the prefab on the grid when Play starts ---
        var spawnGo = new GameObject(SpawnManagerName);
        var spawn = spawnGo.AddComponent<SpawnManager>();
        spawn.carPrefab = CarPrefabBuilder.GetOrCreatePrefab();
        spawn.carSpecs = CarPrefabBuilder.GetOrCreateCarSpecs();
        spawn.gridSlots = grid;
        spawn.laneOffsets = new[] { -LaneOffset, LaneOffset, -LaneOffset, LaneOffset };
        spawn.waypoints = waypoints;
        spawn.splitScreen = splitScreen;
        Undo.RegisterCreatedObjectUndo(spawnGo, "Create Spawn Manager");

        Selection.activeGameObject = spawnGo;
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
    public static void GridSlot(float back, float lateral, out Vector3 position, out Quaternion rotation)
    {
        PointAt(-back, out Vector3 p, out Vector3 f);
        position = p + RightOf(f) * lateral + Vector3.up * 0.05f;
        rotation = Quaternion.LookRotation(f, Vector3.up);
    }

    static void BuildGround(Transform parent)
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.SetParent(parent, false);
        ground.transform.localScale = new Vector3(30f, 1f, 30f); // 300 x 300 meters
        var mr = ground.GetComponent<Renderer>();
        mr.sharedMaterial = CarPrefabBuilder.GetOrCreateMaterial("Grass", new Color(0.3f, 0.45f, 0.28f));
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        GameObjectUtility.SetStaticEditorFlags(ground, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }

    static void BuildRoad(Transform parent)
    {
        var road = new GameObject("Road");
        road.transform.SetParent(parent, false);
        var mat = CarPrefabBuilder.GetOrCreateMaterial("Road", new Color(0.18f, 0.18f, 0.2f));
        // Visual only: the car drives on the ground collider, so segment joins cause no bumps.
        BuildStrip(road.transform, "RoadSegment", 0f, RoadWidth, 0.02f, 0.01f, 0.5f, mat, null, false);
        MeshCombineUtility.CombineByMaterial(road, "Prototype_Road", castShadows: false, keepColliders: false);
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
        MeshCombineUtility.CombineByMaterial(barriers, "Prototype_Barriers", castShadows: true, keepColliders: true);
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
        var mr = line.GetComponent<Renderer>();
        mr.sharedMaterial = CarPrefabBuilder.GetOrCreateMaterial("StartLine", Color.white);
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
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

    // Two rows of 3 power-up pads covering all 6 MVP power-ups (front straight and back straight).
    static void BuildNitroPickup(Transform parent)
    {
        var pickupsRoot = new GameObject("PowerUps");
        pickupsRoot.transform.SetParent(parent, false);

        Material sharedMat = CarPrefabBuilder.GetOrCreateMaterial("PowerUpPad", Color.white);
        float[] rowDistances = { NitroPickupDistance, PathLength * 0.5f + 25f };
        float[] laneOffsets = { -4.5f, 0f, 4.5f };

        int idx = 0;
        for (int row = 0; row < rowDistances.Length; row++)
        {
            PointAt(rowDistances[row], out Vector3 p, out Vector3 f);
            Vector3 right = RightOf(f);

            for (int lane = 0; lane < laneOffsets.Length; lane++)
            {
                PowerUpType type = PowerUpInfo.AllPlayable[idx % PowerUpInfo.AllPlayable.Length];
                idx++;

                var pickup = new GameObject("Pickup_" + type);
                pickup.transform.SetParent(pickupsRoot.transform, false);
                pickup.transform.position = p + right * laneOffsets[lane];
                pickup.transform.rotation = Quaternion.LookRotation(f, Vector3.up);

                var trigger = pickup.AddComponent<BoxCollider>();
                trigger.isTrigger = true;
                trigger.center = new Vector3(0f, 1.4f, 0f);
                trigger.size = new Vector3(3.4f, 2.8f, 3.0f);

                var visual = CarPrefabBuilder.AddPart(pickup, "Visual", PrimitiveType.Cube, new Vector3(0f, 1.3f, 0f),
                    new Vector3(45f, 0f, 45f), new Vector3(1.2f, 1.2f, 1.2f), sharedMat);
                visual.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                var comp = pickup.AddComponent<PowerUpPickup>();
                comp.powerUpType = type;
                comp.visual = visual;
                comp.ApplyColor();
            }
        }
    }

    // 4 grid slots in two rows: P1 front inner, P2 front outer, P3 back inner, P4 back outer.
    static Transform[] BuildStartGrid(Transform parent)
    {
        var gridRoot = new GameObject("StartGrid");
        gridRoot.transform.SetParent(parent, false);
        var slots = new Transform[SpawnManager.CarCount];
        for (int i = 0; i < slots.Length; i++)
        {
            float back = StartGridBack + (i / 2) * GridRowGap;
            float lateral = (i % 2 == 0) ? -LaneOffset : LaneOffset;
            GridSlot(back, lateral, out Vector3 pos, out Quaternion rot);
            var slot = new GameObject("Slot_P" + (i + 1));
            slot.transform.SetParent(gridRoot.transform, false);
            slot.transform.SetPositionAndRotation(pos, rot);
            slots[i] = slot.transform;
        }
        return slots;
    }

    static SplitScreenManager BuildSplitScreen()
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
        go.AddComponent<FpsCounter>(); // task 012: frame rate readout for the split-screen test
        manager.backdropCamera = mainCam;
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
