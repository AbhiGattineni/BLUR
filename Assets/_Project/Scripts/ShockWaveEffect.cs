using UnityEngine;

// Expanding radial pulse visual for the Shock power-up.
public class ShockWaveEffect : MonoBehaviour
{
    public float maxRadius = 16f;
    public float duration = 0.45f;

    float elapsed;
    Material runtimeMat;
    Color baseColor;

    public static ShockWaveEffect Spawn(Vector3 center, float radius)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "ShockWave";
        var col = go.GetComponent<Collider>();
        if (col != null)
        {
            Destroy(col);
        }

        go.transform.position = center + Vector3.up * 0.4f;
        go.transform.localScale = new Vector3(2f, 0.12f, 2f);

        Color color = PowerUpInfo.ColorFor(PowerUpType.Shock);
        color.a = 0.65f;
        var mat = PowerUpInfo.CreateRuntimeMaterial(color, transparent: true);
        var mr = go.GetComponent<MeshRenderer>();
        if (mr != null)
        {
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        var fx = go.AddComponent<ShockWaveEffect>();
        fx.maxRadius = radius;
        fx.runtimeMat = mat;
        fx.baseColor = color;
        return fx;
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
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        float diameter = Mathf.Lerp(2f, maxRadius * 2f, t);
        transform.localScale = new Vector3(diameter, 0.12f, diameter);

        if (runtimeMat != null)
        {
            Color c = baseColor;
            c.a = Mathf.Lerp(0.65f, 0f, t);
            runtimeMat.color = c;
            if (runtimeMat.HasProperty("_BaseColor"))
            {
                runtimeMat.SetColor("_BaseColor", c);
            }
        }

        if (elapsed >= duration)
        {
            Destroy(gameObject);
        }
    }
}
