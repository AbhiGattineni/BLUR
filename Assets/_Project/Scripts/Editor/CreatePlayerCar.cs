using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Editor menu: BLUR > Create Player Car (Task 002)
// Builds the placeholder car from primitives, a flat ground plane, and the follow camera
// in the currently open scene. Safe to run more than once: it replaces the old PlayerCar.
public static class CreatePlayerCar
{
    const string CarName = "PlayerCar";
    const string GroundName = "Ground";
    const string MaterialsFolder = "Assets/_Project/Materials";

    [MenuItem("BLUR/Create Player Car (Task 002)")]
    public static void Create()
    {
        // --- Ground (only if there is none yet) ---
        if (GameObject.Find(GroundName) == null)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = GroundName;
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(20f, 1f, 20f); // 200 x 200 meters
            ground.GetComponent<Renderer>().sharedMaterial = GetOrCreateMaterial("Ground", new Color(0.35f, 0.38f, 0.35f));
            Undo.RegisterCreatedObjectUndo(ground, "Create Ground");
        }

        // --- Remove an old car so this can be re-run ---
        var oldCar = GameObject.Find(CarName);
        if (oldCar != null)
        {
            Undo.DestroyObjectImmediate(oldCar);
        }

        // --- Car root: physics lives here ---
        var car = new GameObject(CarName);
        car.transform.position = new Vector3(0f, 0.05f, 0f);
        car.AddComponent<Rigidbody>();
        var box = car.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.6f, 0f);
        box.size = new Vector3(2.3f, 1.2f, 4f);
        car.AddComponent<CarController>();

        // --- Visuals (no colliders on children) ---
        var bodyMat = GetOrCreateMaterial("CarBody", new Color(1f, 0.45f, 0f)); // bright orange
        var cabinMat = GetOrCreateMaterial("CarCabin", new Color(0.1f, 0.15f, 0.25f));
        var wheelMat = GetOrCreateMaterial("CarWheel", new Color(0.08f, 0.08f, 0.08f));

        AddPart(car, "Body", PrimitiveType.Cube, new Vector3(0f, 0.6f, 0f), Vector3.zero, new Vector3(2f, 0.6f, 4f), bodyMat);
        AddPart(car, "Cabin", PrimitiveType.Cube, new Vector3(0f, 1.15f, -0.3f), Vector3.zero, new Vector3(1.6f, 0.5f, 2f), cabinMat);

        // Cylinder primitive is 2 units tall along Y; rotate onto X so it rolls like a wheel.
        var wheelScale = new Vector3(0.7f, 0.15f, 0.7f); // 0.7 m diameter, 0.3 m wide
        var wheelRot = new Vector3(0f, 0f, 90f);
        AddPart(car, "Wheel_FL", PrimitiveType.Cylinder, new Vector3(-1.05f, 0.35f, 1.3f), wheelRot, wheelScale, wheelMat);
        AddPart(car, "Wheel_FR", PrimitiveType.Cylinder, new Vector3(1.05f, 0.35f, 1.3f), wheelRot, wheelScale, wheelMat);
        AddPart(car, "Wheel_RL", PrimitiveType.Cylinder, new Vector3(-1.05f, 0.35f, -1.3f), wheelRot, wheelScale, wheelMat);
        AddPart(car, "Wheel_RR", PrimitiveType.Cylinder, new Vector3(1.05f, 0.35f, -1.3f), wheelRot, wheelScale, wheelMat);

        Undo.RegisterCreatedObjectUndo(car, "Create Player Car");

        // --- Follow camera on the Main Camera ---
        var cam = Camera.main;
        if (cam == null)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            Undo.RegisterCreatedObjectUndo(camGo, "Create Main Camera");
        }

        var follow = cam.GetComponent<FollowCamera>();
        if (follow == null)
        {
            follow = Undo.AddComponent<FollowCamera>(cam.gameObject);
        }
        Undo.RecordObject(follow, "Set Follow Target");
        Undo.RecordObject(cam.transform, "Move Camera");
        follow.target = car.transform;
        follow.SnapToTarget();

        Selection.activeGameObject = car;
        EditorSceneManager.MarkSceneDirty(car.scene);
        Debug.Log("BLUR: PlayerCar, Ground and FollowCamera set up. Save the scene (Ctrl+S), then press Play.");
    }

    static void AddPart(GameObject parent, string name, PrimitiveType type, Vector3 localPos, Vector3 localEuler, Vector3 localScale, Material mat)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        part.transform.SetParent(parent.transform, false);
        part.transform.localPosition = localPos;
        part.transform.localEulerAngles = localEuler;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static Material GetOrCreateMaterial(string name, Color color)
    {
        string path = MaterialsFolder + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null)
        {
            return mat;
        }

        if (!AssetDatabase.IsValidFolder(MaterialsFolder))
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Project"))
            {
                AssetDatabase.CreateFolder("Assets", "_Project");
            }
            AssetDatabase.CreateFolder("Assets/_Project", "Materials");
        }

        // Use the active render pipeline's default shader (URP Lit), or Standard for the built-in pipeline.
        var pipeline = GraphicsSettings.currentRenderPipeline;
        Shader shader = pipeline != null && pipeline.defaultMaterial != null
            ? pipeline.defaultMaterial.shader
            : Shader.Find("Standard");

        mat = new Material(shader) { name = name };
        mat.color = color;
        if (mat.HasProperty("_BaseColor"))
        {
            mat.SetColor("_BaseColor", color);
        }
        AssetDatabase.CreateAsset(mat, path);
        AssetDatabase.SaveAssets();
        return mat;
    }
}
