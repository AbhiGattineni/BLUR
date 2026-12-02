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

    public bool HasNitro { get; private set; }

    CarController car;
    CarInput input;
    CarSetup carSetup;
    FollowCamera followCamera;
    float boostTimeLeft;
    GUIStyle hudStyle;

    void Awake()
    {
        car = GetComponent<CarController>();
        input = GetComponent<CarInput>();
        carSetup = GetComponent<CarSetup>();
    }

    void Start()
    {
        // Fallback for scenes without a SplitScreenManager: use the Main Camera's FollowCamera.
        if (followCamera == null && Camera.main != null)
        {
            followCamera = Camera.main.GetComponent<FollowCamera>();
        }
    }

    // The camera that gets the Nitro FOV kick (set by SplitScreenManager to this player's camera).
    public void SetCamera(FollowCamera playerCamera)
    {
        followCamera = playerCamera;
    }

    // Called by NitroPickup. Returns false if a power-up is already held (only one at a time).
    public bool TryGiveNitro()
    {
        // Only cars a player is driving can hold power-ups (the AI does not use them).
        if (HasNitro || input == null || !input.enabled)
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
            if (carSetup != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 20f);
                carSetup.SetBodyColor(Color.Lerp(carSetup.color, nitroFlashColor, pulse));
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
        if (carSetup != null)
        {
            carSetup.ApplyColor();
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
}
