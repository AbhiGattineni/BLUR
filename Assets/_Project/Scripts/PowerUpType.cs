using UnityEngine;
using UnityEngine.Rendering;

// The 6 MVP combat power-ups locked in docs/GAME_DESIGN.md (Section 2 & 7).
public enum PowerUpType
{
    None = 0,
    Nitro = 1,
    Shunt = 2,
    Shield = 3,
    Shock = 4,
    Repair = 5,
    Mine = 6
}

public static class PowerUpInfo
{
    public static readonly PowerUpType[] AllPlayable =
    {
        PowerUpType.Nitro,
        PowerUpType.Shunt,
        PowerUpType.Shield,
        PowerUpType.Shock,
        PowerUpType.Repair,
        PowerUpType.Mine
    };

    public static string DisplayName(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.Nitro: return "NITRO";
            case PowerUpType.Shunt: return "SHUNT";
            case PowerUpType.Shield: return "SHIELD";
            case PowerUpType.Shock: return "SHOCK";
            case PowerUpType.Repair: return "REPAIR";
            case PowerUpType.Mine: return "MINE";
            default: return "";
        }
    }

    public static Color ColorFor(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.Nitro: return new Color(0.15f, 0.9f, 1f);    // electric cyan
            case PowerUpType.Shunt: return new Color(1f, 0.25f, 0.15f);   // fiery red-orange
            case PowerUpType.Shield: return new Color(0.2f, 0.55f, 1f);   // cobalt blue
            case PowerUpType.Shock: return new Color(1f, 0.9f, 0.15f);    // lightning yellow
            case PowerUpType.Repair: return new Color(0.2f, 0.95f, 0.4f); // emerald green
            case PowerUpType.Mine: return new Color(0.8f, 0.25f, 0.95f);  // hazard purple
            default: return Color.white;
        }
    }

    // Creates a lightweight runtime material compatible with both URP and Built-in pipelines.
    public static Material CreateRuntimeMaterial(Color color, bool transparent = false)
    {
        var pipeline = GraphicsSettings.currentRenderPipeline;
        Shader shader = pipeline != null && pipeline.defaultMaterial != null
            ? pipeline.defaultMaterial.shader
            : Shader.Find("Standard");

        var mat = new Material(shader);
        mat.color = color;
        if (mat.HasProperty("_BaseColor"))
        {
            mat.SetColor("_BaseColor", color);
        }

        if (transparent)
        {
            // Configure alpha transparency for both URP Lit and Built-in Standard shaders.
            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f); // URP Transparent
            }
            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 3f); // Built-in Transparent
            }
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = (int)RenderQueue.Transparent;
        }

        return mat;
    }
}
