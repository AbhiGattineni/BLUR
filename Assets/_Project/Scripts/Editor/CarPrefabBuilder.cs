using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

// Builds the reusable car prefab (Assets/_Project/Prefabs/Car.prefab) from primitives,
// and spawns cars from it. Editor menu: BLUR > Rebuild Car Prefab.
// The prefab is built once (or when you rebuild it); scenes spawn copies of it.
public static class CarPrefabBuilder
{
    public const string PrefabPath = "Assets/_Project/Prefabs/Car.prefab";
    public const string InputActionsPath = "Assets/_Project/Input/PlayerInputActions.inputactions";
    const string MaterialsFolder = "Assets/_Project/Materials";

    public static readonly Color PlayerColor = new Color(1f, 0.45f, 0f); // bright orange

    [MenuItem("BLUR/Rebuild Car Prefab")]
    public static GameObject RebuildPrefab()
    {
        EnsureFolder("Assets/_Project", "Prefabs");

        var car = BuildCarObject();
        var prefab = PrefabUtility.SaveAsPrefabAsset(car, PrefabPath);
        Object.DestroyImmediate(car);
        Debug.Log("BLUR: car prefab saved to " + PrefabPath);
        return prefab;
    }

    public static GameObject GetOrCreatePrefab()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        return prefab != null ? prefab : RebuildPrefab();
    }

    // Puts a copy of the prefab in the open scene with its own color and player slot.
    public static GameObject SpawnCar(string name, Vector3 position, Quaternion rotation, Color color, int playerSlot)
    {
        var car = (GameObject)PrefabUtility.InstantiatePrefab(GetOrCreatePrefab());
        car.name = name;
        car.transform.SetPositionAndRotation(position, rotation);
        var setup = car.GetComponent<CarSetup>();
        setup.color = color;
        setup.playerSlot = playerSlot;
        setup.ApplyColor();
        PrefabUtility.RecordPrefabInstancePropertyModifications(setup);
        return car;
    }

    // The car: Rigidbody + one BoxCollider + driving scripts on the root, primitive visuals as children.
    static GameObject BuildCarObject()
    {
        var car = new GameObject("Car");
        car.AddComponent<Rigidbody>();
        var box = car.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.6f, 0f);
        box.size = new Vector3(2.3f, 1.2f, 4f);
        car.AddComponent<CarController>();
        var input = car.AddComponent<CarInput>();
        input.actions = LoadInputActions();
        car.AddComponent<PowerUpHolder>();

        // Body material is shared; CarSetup tints each car with a MaterialPropertyBlock.
        var bodyMat = GetOrCreateMaterial("CarBody", PlayerColor);
        var cabinMat = GetOrCreateMaterial("CarCabin", new Color(0.1f, 0.15f, 0.25f));
        var wheelMat = GetOrCreateMaterial("CarWheel", new Color(0.08f, 0.08f, 0.08f));

        var body = AddPart(car, "Body", PrimitiveType.Cube, new Vector3(0f, 0.6f, 0f), Vector3.zero, new Vector3(2f, 0.6f, 4f), bodyMat);
        AddPart(car, "Cabin", PrimitiveType.Cube, new Vector3(0f, 1.15f, -0.3f), Vector3.zero, new Vector3(1.6f, 0.5f, 2f), cabinMat);

        // Cylinder primitive is 2 units tall along Y; rotate onto X so it rolls like a wheel.
        var wheelScale = new Vector3(0.7f, 0.15f, 0.7f); // 0.7 m diameter, 0.3 m wide
        var wheelRot = new Vector3(0f, 0f, 90f);
        AddPart(car, "Wheel_FL", PrimitiveType.Cylinder, new Vector3(-1.05f, 0.35f, 1.3f), wheelRot, wheelScale, wheelMat);
        AddPart(car, "Wheel_FR", PrimitiveType.Cylinder, new Vector3(1.05f, 0.35f, 1.3f), wheelRot, wheelScale, wheelMat);
        AddPart(car, "Wheel_RL", PrimitiveType.Cylinder, new Vector3(-1.05f, 0.35f, -1.3f), wheelRot, wheelScale, wheelMat);
        AddPart(car, "Wheel_RR", PrimitiveType.Cylinder, new Vector3(1.05f, 0.35f, -1.3f), wheelRot, wheelScale, wheelMat);

        var setup = car.AddComponent<CarSetup>();
        setup.bodyRenderer = body.GetComponent<Renderer>();
        setup.color = PlayerColor;
        setup.playerSlot = 0;

        return car;
    }

    // Puts a FollowCamera on the Main Camera (creating one if needed) and points it at the target.
    public static void SetupFollowCamera(Transform target)
    {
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
        follow.target = target;
        follow.SnapToTarget();
    }

    public static InputActionAsset LoadInputActions()
    {
        var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
        if (asset == null)
        {
            Debug.LogError("BLUR: input actions not found at " + InputActionsPath + ". Is the Input System package installed?");
        }
        return asset;
    }

    public static GameObject AddPart(GameObject parent, string name, PrimitiveType type, Vector3 localPos, Vector3 localEuler, Vector3 localScale, Material mat)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        part.transform.SetParent(parent.transform, false);
        part.transform.localPosition = localPos;
        part.transform.localEulerAngles = localEuler;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = mat;
        return part;
    }

    public static Material GetOrCreateMaterial(string name, Color color)
    {
        string path = MaterialsFolder + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null)
        {
            return mat;
        }

        EnsureFolder("Assets/_Project", "Materials");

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

    static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Project"))
        {
            AssetDatabase.CreateFolder("Assets", "_Project");
        }
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
        {
            AssetDatabase.CreateFolder(parent, child);
        }
    }
}
