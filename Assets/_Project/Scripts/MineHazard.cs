using UnityEngine;

// Proximity explosive dropped behind a car by the Mine power-up.
// Arms after a brief grace delay so the dropper drives clear, then damages and spins out any car that hits it.
public class MineHazard : MonoBehaviour
{
    public GameObject owner;
    public float armDelay = 0.6f;
    public float damage = 35f;
    public float spinOutDuration = 1.3f;
    public float lifetime = 30f;

    float spawnTime;
    Material runtimeMat;
    MeshRenderer meshRenderer;
    Color baseColor;

    public static MineHazard Spawn(GameObject owner, Vector3 position)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "MineHazard";
        go.transform.position = new Vector3(position.x, position.y + 0.25f, position.z);
        go.transform.localScale = new Vector3(1.6f, 0.2f, 1.6f);

        // Replace default capsule/mesh collider with a generous trigger sphere for clean arcade hits.
        var defaultCol = go.GetComponent<Collider>();
        if (defaultCol != null)
        {
            Destroy(defaultCol);
        }
        var trigger = go.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 1.35f;

        Color color = PowerUpInfo.ColorFor(PowerUpType.Mine);
        var mat = PowerUpInfo.CreateRuntimeMaterial(color);
        var mr = go.GetComponent<MeshRenderer>();
        if (mr != null)
        {
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        var mine = go.AddComponent<MineHazard>();
        mine.owner = owner;
        mine.runtimeMat = mat;
        mine.meshRenderer = mr;
        mine.baseColor = color;
        return mine;
    }

    void Awake()
    {
        spawnTime = Time.time;
    }

    void OnDestroy()
    {
        if (runtimeMat != null)
        {
            Destroy(runtimeMat);
        }
    }

    void Update()
    {
        float age = Time.time - spawnTime;
        if (age >= lifetime)
        {
            Destroy(gameObject);
            return;
        }

        if (runtimeMat != null)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 10f);
            Color c = Color.Lerp(baseColor * 0.6f, Color.white, pulse * 0.45f);
            runtimeMat.color = c;
            if (runtimeMat.HasProperty("_BaseColor"))
            {
                runtimeMat.SetColor("_BaseColor", c);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        var carHealth = other.GetComponentInParent<CarHealth>();
        if (carHealth == null || carHealth.IsWrecked)
        {
            return;
        }

        // Give the dropper time to pull away before the mine arms against them.
        if (carHealth.gameObject == owner && Time.time - spawnTime < armDelay)
        {
            return;
        }

        carHealth.TakeDamage(damage, owner, triggerSpinOut: true, spinDuration: spinOutDuration);
        Destroy(gameObject);
    }
}
