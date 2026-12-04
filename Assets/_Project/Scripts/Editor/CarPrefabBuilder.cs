using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

// Builds the reusable car prefab (Assets/_Project/Prefabs/Car.prefab) from primitives
// and creates the 6 fictional arcade CarSpec assets (Assets/_Project/Cars/).
// Editor menus: BLUR > Rebuild Car Prefab, BLUR > Rebuild Car Specs.
public static class CarPrefabBuilder
{
    public const string PrefabPath = "Assets/_Project/Prefabs/Car.prefab";
    public const string InputActionsPath = "Assets/_Project/Input/PlayerInputActions.inputactions";
    public const string CarsFolder = "Assets/_Project/Cars";
    const string MaterialsFolder = "Assets/_Project/Materials";

    public static readonly Color PlayerColor = new Color(1f, 0.45f, 0f); // bright orange

    struct CarSpecTemplate
    {
        public string fileName;
        public string carName;
        public string carClass;
        public Color color;
        public float topSpeed;
        public float acceleration;
        public float steering;
        public float highSpeedSteering;
        public float grip;
        public float brakeForce;
        public float maxHealth;
        public Vector3 bodyScale;
        public Vector3 cabinScale;
        public bool hasSpoiler;
    }

    // 6 fictional arcade cars (Scope lock: 4-6 cars, zero real brands).
    static readonly CarSpecTemplate[] Roster =
    {
        new CarSpecTemplate
        {
            fileName = "ApexViper", carName = "Apex Viper", carClass = "Balanced",
            color = new Color(1f, 0.45f, 0f),
            topSpeed = 30f, acceleration = 15f, steering = 110f, highSpeedSteering = 0.45f, grip = 6.0f, brakeForce = 40f, maxHealth = 100f,
            bodyScale = new Vector3(2.0f, 0.6f, 4.0f), cabinScale = new Vector3(1.6f, 0.5f, 2.0f), hasSpoiler = true
        },
        new CarSpecTemplate
        {
            fileName = "VoltSurge", carName = "Volt Surge", carClass = "Speedster",
            color = new Color(0.1f, 0.78f, 1f),
            topSpeed = 34f, acceleration = 14.5f, steering = 102f, highSpeedSteering = 0.42f, grip = 5.3f, brakeForce = 38f, maxHealth = 80f,
            bodyScale = new Vector3(2.05f, 0.48f, 4.35f), cabinScale = new Vector3(1.45f, 0.42f, 1.9f), hasSpoiler = true
        },
        new CarSpecTemplate
        {
            fileName = "IroncladTitan", carName = "Ironclad Titan", carClass = "Heavy Bruiser",
            color = new Color(0.88f, 0.16f, 0.16f),
            topSpeed = 27.5f, acceleration = 13.5f, steering = 96f, highSpeedSteering = 0.48f, grip = 6.5f, brakeForce = 42f, maxHealth = 140f,
            bodyScale = new Vector3(2.3f, 0.78f, 4.25f), cabinScale = new Vector3(1.9f, 0.62f, 2.2f), hasSpoiler = false
        },
        new CarSpecTemplate
        {
            fileName = "DriftKitsune", carName = "Drift Kitsune", carClass = "Agile Drifter",
            color = new Color(0.25f, 0.9f, 0.25f),
            topSpeed = 29f, acceleration = 16.5f, steering = 128f, highSpeedSteering = 0.52f, grip = 7.6f, brakeForce = 44f, maxHealth = 90f,
            bodyScale = new Vector3(1.9f, 0.56f, 3.75f), cabinScale = new Vector3(1.55f, 0.48f, 1.85f), hasSpoiler = true
        },
        new CarSpecTemplate
        {
            fileName = "NovaPhantom", carName = "Nova Phantom", carClass = "Quick Launch",
            color = new Color(0.68f, 0.22f, 0.95f),
            topSpeed = 31f, acceleration = 18f, steering = 115f, highSpeedSteering = 0.46f, grip = 6.2f, brakeForce = 42f, maxHealth = 95f,
            bodyScale = new Vector3(2.0f, 0.52f, 4.15f), cabinScale = new Vector3(1.5f, 0.45f, 1.95f), hasSpoiler = true
        },
        new CarSpecTemplate
        {
            fileName = "SandstormRaider", carName = "Sandstorm Raider", carClass = "Off-Road Brawler",
            color = new Color(0.95f, 0.75f, 0.12f),
            topSpeed = 28.5f, acceleration = 16f, steering = 112f, highSpeedSteering = 0.50f, grip = 5.0f, brakeForce = 40f, maxHealth = 120f,
            bodyScale = new Vector3(2.15f, 0.7f, 3.95f), cabinScale = new Vector3(1.7f, 0.58f, 1.9f), hasSpoiler = false
        }
    };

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

    [MenuItem("BLUR/Rebuild Car Specs")]
    public static CarSpec[] RebuildCarSpecs()
    {
        EnsureFolder("Assets/_Project", "Cars");
        var specs = new CarSpec[Roster.Length];

        for (int i = 0; i < Roster.Length; i++)
        {
            var t = Roster[i];
            string path = CarsFolder + "/" + t.fileName + ".asset";
            var spec = AssetDatabase.LoadAssetAtPath<CarSpec>(path);
            bool isNew = spec == null;
            if (isNew)
            {
                spec = ScriptableObject.CreateInstance<CarSpec>();
            }

            spec.carName = t.carName;
            spec.carClass = t.carClass;
            spec.defaultColor = t.color;
            spec.topSpeed = t.topSpeed;
            spec.acceleration = t.acceleration;
            spec.steering = t.steering;
            spec.highSpeedSteering = t.highSpeedSteering;
            spec.grip = t.grip;
            spec.brakeForce = t.brakeForce;
            spec.maxHealth = t.maxHealth;
            spec.bodyScale = t.bodyScale;
            spec.cabinScale = t.cabinScale;
            spec.hasSpoiler = t.hasSpoiler;

            if (isNew)
            {
                AssetDatabase.CreateAsset(spec, path);
            }
            else
            {
                EditorUtility.SetDirty(spec);
            }

            specs[i] = spec;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("BLUR: rebuilt " + specs.Length + " fictional CarSpec assets in " + CarsFolder);
        return specs;
    }

    public static CarSpec[] GetOrCreateCarSpecs()
    {
        var specs = new CarSpec[Roster.Length];
        for (int i = 0; i < Roster.Length; i++)
        {
            string path = CarsFolder + "/" + Roster[i].fileName + ".asset";
            specs[i] = AssetDatabase.LoadAssetAtPath<CarSpec>(path);
            if (specs[i] == null)
            {
                return RebuildCarSpecs();
            }
        }
        return specs;
    }

    public static GameObject GetOrCreatePrefab()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        return prefab != null ? prefab : RebuildPrefab();
    }

    // The car: Rigidbody + one BoxCollider + driving/combat scripts on the root, primitive visuals as children.
    static GameObject BuildCarObject()
    {
        var car = new GameObject("Car");
        car.AddComponent<Rigidbody>();
        var box = car.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.6f, 0f);
        box.size = new Vector3(2.3f, 1.2f, 4f);
        car.AddComponent<CarController>();
        car.AddComponent<CarHealth>();
        var input = car.AddComponent<CarInput>();
        input.actions = LoadInputActions();
        car.AddComponent<PowerUpHolder>();
        car.AddComponent<LapTimer>();

        // Body material is shared; CarSetup tints each car with a MaterialPropertyBlock.
        var bodyMat = GetOrCreateMaterial("CarBody", PlayerColor);
        var cabinMat = GetOrCreateMaterial("CarCabin", new Color(0.1f, 0.15f, 0.25f));
        var wheelMat = GetOrCreateMaterial("CarWheel", new Color(0.08f, 0.08f, 0.08f));

        var body = AddPart(car, "Body", PrimitiveType.Cube, new Vector3(0f, 0.6f, 0f), Vector3.zero, new Vector3(2f, 0.6f, 4f), bodyMat);
        var cabin = AddPart(car, "Cabin", PrimitiveType.Cube, new Vector3(0f, 1.15f, -0.3f), Vector3.zero, new Vector3(1.6f, 0.5f, 2f), cabinMat);
        var spoiler = AddPart(car, "Spoiler", PrimitiveType.Cube, new Vector3(0f, 1.05f, -1.85f), new Vector3(10f, 0f, 0f), new Vector3(1.85f, 0.12f, 0.45f), cabinMat);

        // Cylinder primitive is 2 units tall along Y; rotate onto X so it rolls like a wheel.
        var wheelScale = new Vector3(0.7f, 0.15f, 0.7f); // 0.7 m diameter, 0.3 m wide
        var wheelRot = new Vector3(0f, 0f, 90f);
        AddPart(car, "Wheel_FL", PrimitiveType.Cylinder, new Vector3(-1.05f, 0.35f, 1.3f), wheelRot, wheelScale, wheelMat);
        AddPart(car, "Wheel_FR", PrimitiveType.Cylinder, new Vector3(1.05f, 0.35f, 1.3f), wheelRot, wheelScale, wheelMat);
        AddPart(car, "Wheel_RL", PrimitiveType.Cylinder, new Vector3(-1.05f, 0.35f, -1.3f), wheelRot, wheelScale, wheelMat);
        AddPart(car, "Wheel_RR", PrimitiveType.Cylinder, new Vector3(1.05f, 0.35f, -1.3f), wheelRot, wheelScale, wheelMat);

        var setup = car.AddComponent<CarSetup>();
        setup.bodyRenderer = body.GetComponent<Renderer>();
        setup.bodyTransform = body.transform;
        setup.cabinTransform = cabin.transform;
        setup.spoilerVisual = spoiler;
        setup.color = PlayerColor;
        setup.playerSlot = 0;

        return car;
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

    public static void EnsureFolder(string parent, string child)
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
