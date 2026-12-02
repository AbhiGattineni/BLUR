using UnityEngine;

// Holds one power-up at a time and fires it. Phase 0 has only Nitro.
// Put this on the player car (next to CarController and CarInput).
// Fire uses the FirePowerUp action (Space on keyboard, A / Cross on a gamepad).
[RequireComponent(typeof(CarController))]
public class PowerUpHolder : MonoBehaviour
{
    [Header("Nitro")]
    [Tooltip("How long the boost lasts, in seconds.")]
    public float nitroDuration = 3f;
    [Tooltip("Top speed during the boost, as a multiple of the car's normal top speed.")]
    public float nitroTopSpeedMultiplier = 1.5f;
    [Tooltip("How fast the boost adds speed, in m/s per second.")]
    public float nitroAcceleration = 40f;
    [Tooltip("Extra camera field of view (degrees) while boosting.")]
    public float nitroFovKick = 15f;
    [Tooltip("Color the car body flashes while boosting.")]
    public Color nitroFlashColor = new Color(0.2f, 0.9f, 1f);
    [Tooltip("Renderer that flashes while boosting. Found automatically from a child named 'Body' if empty.")]
    public Renderer bodyRenderer;

    public bool HasNitro { get; private set; }

    CarController car;
    CarInput input;
    FollowCamera followCamera;
    Material bodyMaterial;
    Color bodyBaseColor;
    float boostTimeLeft;
    GUIStyle hudStyle;

    void Awake()
    {
        car = GetComponent<CarController>();
        input = GetComponent<CarInput>();

        if (bodyRenderer == null)
        {
            var body = transform.Find("Body");
            if (body != null)
            {
                bodyRenderer = body.GetComponent<Renderer>();
            }
        }
        if (bodyRenderer != null)
        {
            bodyMaterial = bodyRenderer.material; // per-car copy, so the flash does not change the material asset
            bodyBaseColor = bodyMaterial.color;
        }
    }

    void Start()
    {
        if (Camera.main != null)
        {
            followCamera = Camera.main.GetComponent<FollowCamera>();
        }
    }

    // Called by NitroPickup. Returns false if a power-up is already held (only one at a time).
    public bool TryGiveNitro()
    {
        if (HasNitro)
        {
            return false;
        }
        HasNitro = true;
        return true;
    }

    void Update()
    {
        if (HasNitro && boostTimeLeft <= 0f && input != null && input.WasFirePressed())
        {
            FireNitro();
        }

        if (boostTimeLeft > 0f)
        {
            boostTimeLeft -= Time.deltaTime;
            if (bodyMaterial != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 20f);
                SetBodyColor(Color.Lerp(bodyBaseColor, nitroFlashColor, pulse));
            }
            if (boostTimeLeft <= 0f)
            {
                EndNitro();
            }
        }
    }

    void FireNitro()
    {
        HasNitro = false;
        boostTimeLeft = nitroDuration;
        car.StartBoost(nitroTopSpeedMultiplier, nitroAcceleration);
        if (followCamera != null)
        {
            followCamera.SetFovKick(nitroFovKick);
        }
    }

    void EndNitro()
    {
        boostTimeLeft = 0f;
        car.StopBoost();
        if (followCamera != null)
        {
            followCamera.SetFovKick(0f);
        }
        if (bodyMaterial != null)
        {
            SetBodyColor(bodyBaseColor);
        }
    }

    void SetBodyColor(Color c)
    {
        bodyMaterial.color = c;
        if (bodyMaterial.HasProperty("_BaseColor"))
        {
            bodyMaterial.SetColor("_BaseColor", c);
        }
    }

    // Minimal HUD: one line, top left.
    void OnGUI()
    {
        if (!HasNitro)
        {
            return;
        }
        if (hudStyle == null)
        {
            hudStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            hudStyle.normal.textColor = nitroFlashColor;
        }
        hudStyle.fontSize = Mathf.Max(16, Mathf.RoundToInt(Screen.height * 0.04f));
        GUI.Label(new Rect(20f, 20f, Screen.width * 0.5f, hudStyle.fontSize * 1.5f), "NITRO READY", hudStyle);
    }

    void OnDestroy()
    {
        if (bodyMaterial != null)
        {
            Destroy(bodyMaterial);
        }
    }
}
