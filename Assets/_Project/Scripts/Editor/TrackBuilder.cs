using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Builds the 3 locked MVP fictional tracks (docs/GAME_DESIGN.md Sections 5 & 7):
//   1. Sunbelt Oval   - fast desert stadium oval
//   2. Harbor Circuit - technical coastal circuit with chicane and sweeping bends
//   3. Neon Canyon    - twilight canyon street circuit with neon barriers and S-curves
//
// All track visuals are combined into persistent static meshes (MeshCombineUtility) for 60 FPS split-screen.
public static class TrackBuilder
{
    public enum TrackId
    {
        SunbeltOval,
        HarborCircuit,
        NeonCanyon
    }

    public const string TrackRootName = "PrototypeTrack";
    public const string ScenesFolder = "Assets/_Project/Scenes";
    public const int GridSlotCount = 8; // 4 players + 4 AI bots (GAME_DESIGN.md Section 7)

    const int RoadSegments = 128;
    const int WaypointCount = 48;
    const int CheckpointCount = 6;
    const float BarrierHeight = 1.3f;
    const float BarrierThickness = 1.1f;
    const float StartGridBack = 7f;
    const float GridRowGap = 8.5f;
    const float LaneOffset = 3.8f;

    struct TrackPreset
    {
        public TrackId id;
        public string sceneName;
        public string nextSceneName;
        public string displayName;
        public string themeDescription;
        public float roadWidth;
        public Color groundColor;
        public Color roadColor;
        public Color barrierColorA;
        public Color barrierColorB;
        public Color landmarkColor;
        public Color lightColor;
        public float lightIntensity;
        public Vector3 lightEuler;
        public Color skyBackdropColor;
        public int powerUpRowCount;
        public Vector3[] controlPoints;
    }

    struct SampledLoop
    {
        public Vector3[] points;
        public float[] cumulative;
        public float totalLength;

        public void Evaluate(float s, out Vector3 position, out Vector3 forward)
        {
            s = Mathf.Repeat(s, totalLength);
            int n = points.Length;
            int lo = 0;
            int hi = n - 1;
            while (lo < hi - 1)
            {
                int mid = (lo + hi) / 2;
                if (cumulative[mid] <= s)
                    lo = mid;
                else
                    hi = mid;
            }

            float segLen = Mathf.Max(0.0001f, cumulative[hi] - cumulative[lo]);
            float t = (s - cumulative[lo]) / segLen;
            int nextIdx = hi % n;
            position = Vector3.Lerp(points[lo], points[nextIdx], t);

            Vector3 dir = points[nextIdx] - points[lo];
            dir.y = 0f;
            forward = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector3.forward;
        }
    }

    [MenuItem("BLUR/Build Track/Sunbelt Oval (Current Scene)")]
    public static void BuildSunbeltOval() => BuildInActiveScene(TrackId.SunbeltOval);

    [MenuItem("BLUR/Build Track/Harbor Circuit (Current Scene)")]
    public static void BuildHarborCircuit() => BuildInActiveScene(TrackId.HarborCircuit);

    [MenuItem("BLUR/Build Track/Neon Canyon (Current Scene)")]
    public static void BuildNeonCanyon() => BuildInActiveScene(TrackId.NeonCanyon);

    [MenuItem("BLUR/Build All 3 Track Scenes")]
    public static void BuildAllThreeTrackScenes()
    {
        CarPrefabBuilder.EnsureFolder("Assets/_Project", "Scenes");
        CarPrefabBuilder.RebuildPrefab();
        CarPrefabBuilder.RebuildCarSpecs();

        TrackId[] all = { TrackId.SunbeltOval, TrackId.HarborCircuit, TrackId.NeonCanyon };
        var buildScenes = new List<EditorBuildSettingsScene>();

        for (int i = 0; i < all.Length; i++)
        {
            var preset = GetPreset(all[i]);
            string scenePath = ScenesFolder + "/" + preset.sceneName + ".unity";

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            BuildInActiveScene(all[i]);
            EditorSceneManager.SaveScene(scene, scenePath);
            buildScenes.Add(new EditorBuildSettingsScene(scenePath, true));
        }

        // Preserve Prototype.unity in build settings if it exists.
        string protoPath = ScenesFolder + "/Prototype.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(protoPath) != null)
        {
            buildScenes.Insert(0, new EditorBuildSettingsScene(protoPath, true));
        }

        EditorBuildSettings.scenes = buildScenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("BLUR: Built all 3 track scenes in " + ScenesFolder + " and updated Build Settings.");
    }

    public static void BuildInActiveScene(TrackId trackId)
    {
        var preset = GetPreset(trackId);
        SampledLoop loop = SampleCatmullRomLoop(preset.controlPoints, 24);

        RemoveIfExists(TrackRootName);
        RemoveIfExists("Ground");
        RemoveIfExists("PlayerCar");
        RemoveIfExists("AICar");
        RemoveIfExists(SetupPrototypeScene.SplitScreenName);
        RemoveIfExists(SetupPrototypeScene.SpawnManagerName);
        RemoveIfExists("RaceManager");

        var root = new GameObject(TrackRootName);
        var info = root.AddComponent<TrackInfo>();
        info.trackId = preset.id.ToString();
        info.displayName = preset.displayName;
        info.themeDescription = preset.themeDescription;
        info.nextSceneName = preset.nextSceneName;

        ConfigureLighting(preset);
        BuildGround(root.transform, preset);
        BuildRoad(root.transform, preset, loop);
        BuildBarriers(root.transform, preset, loop);
        BuildStartLineAndArch(root.transform, preset, loop);
        BuildLandmarks(root.transform, preset, loop);
        Transform waypoints = BuildWaypoints(root.transform, loop);
        BuildCheckpoints(root.transform, preset, loop);
        BuildPowerUps(root.transform, preset, loop);
        Transform[] grid = BuildStartGrid(root.transform, loop);
        Undo.RegisterCreatedObjectUndo(root, "Build " + preset.displayName);

        var splitScreen = BuildSplitScreen(preset);

        var spawnGo = new GameObject(SetupPrototypeScene.SpawnManagerName);
        var spawn = spawnGo.AddComponent<SpawnManager>();
        spawn.carPrefab = CarPrefabBuilder.GetOrCreatePrefab();
        spawn.carSpecs = CarPrefabBuilder.GetOrCreateCarSpecs();
        spawn.gridSlots = grid;
        spawn.laneOffsets = new[] { -LaneOffset, LaneOffset, -LaneOffset, LaneOffset, -LaneOffset, LaneOffset, -LaneOffset, LaneOffset };
        spawn.waypoints = waypoints;
        spawn.splitScreen = splitScreen;
        Undo.RegisterCreatedObjectUndo(spawnGo, "Create Spawn Manager");

        var raceGo = new GameObject("RaceManager");
        var race = raceGo.AddComponent<RaceManager>();
        race.totalLaps = 3;
        race.countdownSeconds = 3f;
        race.spawnManager = spawn;
        race.trackInfo = info;
        Undo.RegisterCreatedObjectUndo(raceGo, "Create Race Manager");

        Selection.activeGameObject = spawnGo;
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("BLUR: Built track '" + preset.displayName + "' (" + Mathf.RoundToInt(loop.totalLength) + " m). Save (Ctrl+S), then press Play.");
    }

    static TrackPreset GetPreset(TrackId id)
    {
        switch (id)
        {
            case TrackId.HarborCircuit:
                return new TrackPreset
                {
                    id = TrackId.HarborCircuit,
                    sceneName = "Track_HarborCircuit",
                    nextSceneName = "Track_NeonCanyon",
                    displayName = "Harbor Circuit",
                    themeDescription = "Coastal circuit with sweeping dockside bends and a north chicane",
                    roadWidth = 18f,
                    groundColor = new Color(0.14f, 0.34f, 0.48f),
                    roadColor = new Color(0.22f, 0.24f, 0.27f),
                    barrierColorA = new Color(0.1f, 0.42f, 0.85f),
                    barrierColorB = new Color(0.92f, 0.94f, 0.96f),
                    landmarkColor = new Color(0.85f, 0.42f, 0.16f),
                    lightColor = new Color(0.95f, 0.98f, 1f),
                    lightIntensity = 1.25f,
                    lightEuler = new Vector3(48f, -35f, 0f),
                    skyBackdropColor = new Color(0.06f, 0.12f, 0.18f),
                    powerUpRowCount = 4,
                    controlPoints = new[]
                    {
                        new Vector3(80f, 0f, 0f),
                        new Vector3(80f, 0f, 50f),
                        new Vector3(68f, 0f, 98f),
                        new Vector3(22f, 0f, 118f),
                        new Vector3(-22f, 0f, 92f),
                        new Vector3(-56f, 0f, 112f),
                        new Vector3(-98f, 0f, 88f),
                        new Vector3(-106f, 0f, 34f),
                        new Vector3(-72f, 0f, -6f),
                        new Vector3(-98f, 0f, -58f),
                        new Vector3(-64f, 0f, -108f),
                        new Vector3(8f, 0f, -112f),
                        new Vector3(68f, 0f, -90f),
                        new Vector3(80f, 0f, -45f)
                    }
                };

            case TrackId.NeonCanyon:
                return new TrackPreset
                {
                    id = TrackId.NeonCanyon,
                    sceneName = "Track_NeonCanyon",
                    nextSceneName = "Track_SunbeltOval",
                    displayName = "Neon Canyon",
                    themeDescription = "Twilight canyon circuit with neon walls and fast S-curves",
                    roadWidth = 18f,
                    groundColor = new Color(0.14f, 0.11f, 0.19f),
                    roadColor = new Color(0.12f, 0.12f, 0.16f),
                    barrierColorA = new Color(0.92f, 0.15f, 0.65f),
                    barrierColorB = new Color(0.1f, 0.85f, 0.95f),
                    landmarkColor = new Color(0.32f, 0.2f, 0.45f),
                    lightColor = new Color(0.75f, 0.78f, 1f),
                    lightIntensity = 0.85f,
                    lightEuler = new Vector3(32f, 130f, 0f),
                    skyBackdropColor = new Color(0.05f, 0.03f, 0.1f),
                    powerUpRowCount = 4,
                    controlPoints = new[]
                    {
                        new Vector3(85f, 0f, 0f),
                        new Vector3(85f, 0f, 52f),
                        new Vector3(60f, 0f, 105f),
                        new Vector3(0f, 0f, 120f),
                        new Vector3(-65f, 0f, 100f),
                        new Vector3(-110f, 0f, 50f),
                        new Vector3(-84f, 0f, 0f),
                        new Vector3(-110f, 0f, -55f),
                        new Vector3(-70f, 0f, -110f),
                        new Vector3(0f, 0f, -120f),
                        new Vector3(65f, 0f, -104f),
                        new Vector3(85f, 0f, -54f)
                    }
                };

            default:
                return new TrackPreset
                {
                    id = TrackId.SunbeltOval,
                    sceneName = "Track_SunbeltOval",
                    nextSceneName = "Track_HarborCircuit",
                    displayName = "Sunbelt Oval",
                    themeDescription = "High-speed desert stadium oval built for pack combat",
                    roadWidth = 18f,
                    groundColor = new Color(0.55f, 0.45f, 0.30f),
                    roadColor = new Color(0.18f, 0.18f, 0.2f),
                    barrierColorA = new Color(0.82f, 0.14f, 0.12f),
                    barrierColorB = new Color(0.92f, 0.92f, 0.92f),
                    landmarkColor = new Color(0.66f, 0.38f, 0.22f),
                    lightColor = new Color(1f, 0.95f, 0.85f),
                    lightIntensity = 1.3f,
                    lightEuler = new Vector3(50f, -30f, 0f),
                    skyBackdropColor = new Color(0.12f, 0.1f, 0.08f),
                    powerUpRowCount = 3,
                    controlPoints = BuildOvalControlPoints(120f, 48f)
                };
        }
    }

    static Vector3[] BuildOvalControlPoints(float straightLength, float radius)
    {
        float half = straightLength * 0.5f;
        var pts = new List<Vector3>
        {
            new Vector3(radius, 0f, 0f),
            new Vector3(radius, 0f, half * 0.5f),
            new Vector3(radius, 0f, half)
        };
        int arcSteps = 6;
        for (int i = 1; i < arcSteps; i++)
        {
            float a = Mathf.PI * i / arcSteps;
            pts.Add(new Vector3(radius * Mathf.Cos(a), 0f, half + radius * Mathf.Sin(a)));
        }
        pts.Add(new Vector3(-radius, 0f, half));
        pts.Add(new Vector3(-radius, 0f, 0f));
        pts.Add(new Vector3(-radius, 0f, -half));
        for (int i = 1; i < arcSteps; i++)
        {
            float a = Mathf.PI + Mathf.PI * i / arcSteps;
            pts.Add(new Vector3(radius * Mathf.Cos(a), 0f, -half + radius * Mathf.Sin(a)));
        }
        pts.Add(new Vector3(radius, 0f, -half));
        pts.Add(new Vector3(radius, 0f, -half * 0.5f));
        return pts.ToArray();
    }

    static SampledLoop SampleCatmullRomLoop(Vector3[] ctrl, int samplesPerSegment)
    {
        int n = ctrl.Length;
        int total = n * samplesPerSegment;
        var pts = new Vector3[total];
        var cum = new float[total + 1];

        int idx = 0;
        for (int i = 0; i < n; i++)
        {
            Vector3 p0 = ctrl[(i - 1 + n) % n];
            Vector3 p1 = ctrl[i];
            Vector3 p2 = ctrl[(i + 1) % n];
            Vector3 p3 = ctrl[(i + 2) % n];

            for (int s = 0; s < samplesPerSegment; s++)
            {
                float t = (float)s / samplesPerSegment;
                pts[idx++] = CatmullRom(p0, p1, p2, p3, t);
            }
        }

        cum[0] = 0f;
        for (int i = 0; i < total; i++)
        {
            Vector3 a = pts[i];
            Vector3 b = pts[(i + 1) % total];
            cum[i + 1] = cum[i] + Vector3.Distance(a, b);
        }

        return new SampledLoop
        {
            points = pts,
            cumulative = cum,
            totalLength = cum[total]
        };
    }

    static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        return 0.5f * (
            (2f * p1) +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t3
        );
    }

    static Vector3 RightOf(Vector3 forward) => Vector3.Cross(Vector3.up, forward);

    static void ConfigureLighting(TrackPreset preset)
    {
        var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        Light dirLight = null;
        foreach (var l in lights)
        {
            if (l.type == LightType.Directional)
            {
                dirLight = l;
                break;
            }
        }
        if (dirLight == null)
        {
            var go = new GameObject("Directional Light");
            dirLight = go.AddComponent<Light>();
            dirLight.type = LightType.Directional;
        }
        dirLight.color = preset.lightColor;
        dirLight.intensity = preset.lightIntensity;
        dirLight.transform.eulerAngles = preset.lightEuler;
    }

    static void BuildGround(Transform parent, TrackPreset preset)
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.SetParent(parent, false);
        ground.transform.localScale = new Vector3(45f, 1f, 45f); // 450 x 450 meters
        var mr = ground.GetComponent<Renderer>();
        mr.sharedMaterial = CarPrefabBuilder.GetOrCreateMaterial(preset.id + "_Ground", preset.groundColor);
        mr.shadowCastingMode = ShadowCastingMode.Off;
        GameObjectUtility.SetStaticEditorFlags(ground, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }

    static void BuildRoad(Transform parent, TrackPreset preset, SampledLoop loop)
    {
        var road = new GameObject("Road");
        road.transform.SetParent(parent, false);
        var mat = CarPrefabBuilder.GetOrCreateMaterial(preset.id + "_Road", preset.roadColor);
        BuildStrip(road.transform, "RoadSeg", loop, 0f, preset.roadWidth, 0.02f, 0.01f, 0.7f, mat, null, false);
        MeshCombineUtility.CombineByMaterial(road, preset.id + "_Road", castShadows: false, keepColliders: false);
    }

    static void BuildBarriers(Transform parent, TrackPreset preset, SampledLoop loop)
    {
        var barriers = new GameObject("Barriers");
        barriers.transform.SetParent(parent, false);
        var matA = CarPrefabBuilder.GetOrCreateMaterial(preset.id + "_BarrierA", preset.barrierColorA);
        var matB = CarPrefabBuilder.GetOrCreateMaterial(preset.id + "_BarrierB", preset.barrierColorB);
        float offset = preset.roadWidth * 0.5f + BarrierThickness * 0.5f;
        BuildStrip(barriers.transform, "Outer", loop, offset, BarrierThickness, BarrierHeight, BarrierHeight * 0.5f, BarrierThickness, matA, matB, true);
        BuildStrip(barriers.transform, "Inner", loop, -offset, BarrierThickness, BarrierHeight, BarrierHeight * 0.5f, BarrierThickness, matA, matB, true);
        MeshCombineUtility.CombineByMaterial(barriers, preset.id + "_Barriers", castShadows: true, keepColliders: true);
    }

    static void BuildStrip(Transform parent, string name, SampledLoop loop, float offset, float width, float height, float y,
                           float extraLength, Material matA, Material matB, bool keepCollider)
    {
        float step = loop.totalLength / RoadSegments;
        for (int i = 0; i < RoadSegments; i++)
        {
            loop.Evaluate(i * step, out Vector3 p0, out Vector3 f0);
            loop.Evaluate((i + 1) * step, out Vector3 p1, out Vector3 f1);
            Vector3 a = p0 + RightOf(f0) * offset;
            Vector3 b = p1 + RightOf(f1) * offset;
            Vector3 dir = b - a;
            if (dir.sqrMagnitude < 0.0001f)
            {
                continue;
            }

            var seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            seg.name = name + "_" + i.ToString("000");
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

    static void BuildStartLineAndArch(Transform parent, TrackPreset preset, SampledLoop loop)
    {
        loop.Evaluate(0f, out Vector3 p, out Vector3 f);
        Vector3 right = RightOf(f);

        var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = "StartFinishLine";
        Object.DestroyImmediate(line.GetComponent<Collider>());
        line.transform.SetParent(parent, false);
        line.transform.position = p + Vector3.up * 0.025f;
        line.transform.rotation = Quaternion.LookRotation(f, Vector3.up);
        line.transform.localScale = new Vector3(preset.roadWidth, 0.02f, 1.8f);
        var lineMr = line.GetComponent<Renderer>();
        lineMr.sharedMaterial = CarPrefabBuilder.GetOrCreateMaterial("StartLine", Color.white);
        lineMr.shadowCastingMode = ShadowCastingMode.Off;

        // Overhead start/finish gantry arch so the line is readable from far away.
        var arch = new GameObject("StartArch");
        arch.transform.SetParent(parent, false);
        var pillarMat = CarPrefabBuilder.GetOrCreateMaterial(preset.id + "_BarrierA", preset.barrierColorA);
        var beamMat = CarPrefabBuilder.GetOrCreateMaterial(preset.id + "_BarrierB", preset.barrierColorB);
        float halfSpan = preset.roadWidth * 0.5f + 1.2f;

        CreateStaticBox(arch.transform, "PillarLeft", p - right * halfSpan + Vector3.up * 4f, Quaternion.LookRotation(f, Vector3.up), new Vector3(1.2f, 8f, 1.2f), pillarMat);
        CreateStaticBox(arch.transform, "PillarRight", p + right * halfSpan + Vector3.up * 4f, Quaternion.LookRotation(f, Vector3.up), new Vector3(1.2f, 8f, 1.2f), pillarMat);
        CreateStaticBox(arch.transform, "Crossbeam", p + Vector3.up * 7.6f, Quaternion.LookRotation(f, Vector3.up), new Vector3(halfSpan * 2f + 1.2f, 1.2f, 1.4f), beamMat);
        MeshCombineUtility.CombineByMaterial(arch, preset.id + "_Arch", castShadows: true, keepColliders: false);
    }

    // Lightweight environment landmarks placed well outside the outer barrier, combined into one mesh.
    static void BuildLandmarks(Transform parent, TrackPreset preset, SampledLoop loop)
    {
        var decor = new GameObject("Landmarks");
        decor.transform.SetParent(parent, false);
        var mat = CarPrefabBuilder.GetOrCreateMaterial(preset.id + "_Landmark", preset.landmarkColor);

        int count = 16;
        float step = loop.totalLength / count;
        for (int i = 0; i < count; i++)
        {
            loop.Evaluate(i * step, out Vector3 p, out Vector3 f);
            Vector3 outward = RightOf(f);
            float dist = preset.roadWidth * 0.5f + 14f + (i % 3) * 6f;
            float height = 8f + (i % 4) * 5f;
            float width = 5f + (i % 3) * 3f;
            Vector3 pos = p + outward * dist + Vector3.up * (height * 0.5f);
            CreateStaticBox(decor.transform, "Landmark_" + i, pos, Quaternion.LookRotation(f, Vector3.up), new Vector3(width, height, width), mat);
        }
        MeshCombineUtility.CombineByMaterial(decor, preset.id + "_Landmarks", castShadows: false, keepColliders: false);
    }

    static void CreateStaticBox(Transform parent, string name, Vector3 pos, Quaternion rot, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(pos, rot);
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static Transform BuildWaypoints(Transform parent, SampledLoop loop)
    {
        var waypoints = new GameObject(SetupPrototypeScene.WaypointsName);
        waypoints.transform.SetParent(parent, false);
        float step = loop.totalLength / WaypointCount;
        for (int i = 0; i < WaypointCount; i++)
        {
            loop.Evaluate(i * step, out Vector3 p, out Vector3 f);
            var wp = new GameObject("WP_" + i.ToString("00"));
            wp.transform.SetParent(waypoints.transform, false);
            wp.transform.position = p;
            wp.transform.rotation = Quaternion.LookRotation(f, Vector3.up);
        }
        return waypoints.transform;
    }

    static void BuildCheckpoints(Transform parent, TrackPreset preset, SampledLoop loop)
    {
        var checkpoints = new GameObject("Checkpoints");
        checkpoints.transform.SetParent(parent, false);
        float step = loop.totalLength / CheckpointCount;
        for (int i = 0; i < CheckpointCount; i++)
        {
            loop.Evaluate(i * step, out Vector3 p, out Vector3 f);
            var cp = new GameObject("Checkpoint_" + i);
            cp.transform.SetParent(checkpoints.transform, false);
            cp.transform.position = p;
            cp.transform.rotation = Quaternion.LookRotation(f, Vector3.up);
            var box = cp.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 2f, 0f);
            box.size = new Vector3(preset.roadWidth + 2f, 4.5f, 2.5f);
            cp.AddComponent<Checkpoint>().index = i;
        }
    }

    static void BuildPowerUps(Transform parent, TrackPreset preset, SampledLoop loop)
    {
        var pickupsRoot = new GameObject("PowerUps");
        pickupsRoot.transform.SetParent(parent, false);

        Material sharedMat = CarPrefabBuilder.GetOrCreateMaterial("PowerUpPad", Color.white);
        float[] laneOffsets = { -4.8f, 0f, 4.8f };
        int rows = Mathf.Max(2, preset.powerUpRowCount);
        float spacing = loop.totalLength / rows;

        int typeIdx = 0;
        for (int r = 0; r < rows; r++)
        {
            float s = 35f + r * spacing;
            loop.Evaluate(s, out Vector3 p, out Vector3 f);
            Vector3 right = RightOf(f);

            for (int lane = 0; lane < laneOffsets.Length; lane++)
            {
                PowerUpType type = PowerUpInfo.AllPlayable[typeIdx % PowerUpInfo.AllPlayable.Length];
                typeIdx++;

                var pickup = new GameObject("Pickup_" + r + "_" + type);
                pickup.transform.SetParent(pickupsRoot.transform, false);
                pickup.transform.position = p + right * laneOffsets[lane];
                pickup.transform.rotation = Quaternion.LookRotation(f, Vector3.up);

                var trigger = pickup.AddComponent<BoxCollider>();
                trigger.isTrigger = true;
                trigger.center = new Vector3(0f, 1.4f, 0f);
                trigger.size = new Vector3(3.4f, 2.8f, 3.0f);

                var visual = CarPrefabBuilder.AddPart(pickup, "Visual", PrimitiveType.Cube, new Vector3(0f, 1.3f, 0f),
                    new Vector3(45f, 0f, 45f), new Vector3(1.2f, 1.2f, 1.2f), sharedMat);
                visual.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

                var comp = pickup.AddComponent<PowerUpPickup>();
                comp.powerUpType = type;
                comp.visual = visual;
                comp.ApplyColor();
            }
        }
    }

    // 8 start grid slots in 4 rows of 2 (P1-P4 in front two rows, AI bots in back two rows).
    static Transform[] BuildStartGrid(Transform parent, SampledLoop loop)
    {
        var gridRoot = new GameObject("StartGrid");
        gridRoot.transform.SetParent(parent, false);
        var slots = new Transform[GridSlotCount];
        for (int i = 0; i < slots.Length; i++)
        {
            float back = StartGridBack + (i / 2) * GridRowGap;
            float lateral = (i % 2 == 0) ? -LaneOffset : LaneOffset;
            loop.Evaluate(-back, out Vector3 p, out Vector3 f);
            Vector3 pos = p + RightOf(f) * lateral + Vector3.up * 0.05f;
            Quaternion rot = Quaternion.LookRotation(f, Vector3.up);

            var slot = new GameObject("Slot_" + (i + 1));
            slot.transform.SetParent(gridRoot.transform, false);
            slot.transform.SetPositionAndRotation(pos, rot);
            slots[i] = slot.transform;
        }
        return slots;
    }

    static SplitScreenManager BuildSplitScreen(TrackPreset preset)
    {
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
            Undo.DestroyObjectImmediate(oldFollow);
        }

        var go = new GameObject(SetupPrototypeScene.SplitScreenName);
        var manager = go.AddComponent<SplitScreenManager>();
        go.AddComponent<FpsCounter>();
        manager.backdropCamera = mainCam;
        manager.backdropColor = preset.skyBackdropColor;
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
