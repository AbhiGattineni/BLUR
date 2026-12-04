using UnityEngine;

// Per-car setup on the Car prefab: fictional CarSpec stats, body color, silhouette, and player slot.
// Each spawned car can have its own spec, color, and controller while sharing one Car.prefab.
// The color is applied with a MaterialPropertyBlock, so all cars share one material asset.
[ExecuteAlways]
public class CarSetup : MonoBehaviour
{
    [Tooltip("Optional vehicle spec (handling stats, health, silhouette).")]
    public CarSpec spec;

    [Tooltip("Body color of this car.")]
    public Color color = new Color(1f, 0.45f, 0f);

    [Tooltip("0 = any device (single-player testing). 1 = keyboard. 2, 3, 4 = 1st, 2nd, 3rd connected gamepad.")]
    [Range(0, 4)]
    public int playerSlot = 0;

    [Tooltip("The renderer that gets the body color (the 'Body' child).")]
    public Renderer bodyRenderer;

    [Tooltip("Transforms resized by CarSpec to give each fictional car a distinct silhouette.")]
    public Transform bodyTransform;
    public Transform cabinTransform;
    public GameObject spoilerVisual;

    [Tooltip("What the follow camera should track. Falls back to the car itself.")]
    public Transform cameraTarget;

    public Transform CameraTarget => cameraTarget != null ? cameraTarget : transform;
    public string DisplayName => spec != null && !string.IsNullOrEmpty(spec.carName) ? spec.carName : gameObject.name;

    MaterialPropertyBlock block;

    void OnEnable()
    {
        if (spec != null)
        {
            ApplySpecValues();
        }
        ApplyColor();
        if (Application.isPlaying)
        {
            ApplySlot();
        }
    }

    void OnValidate()
    {
        if (spec != null)
        {
            ApplySpecValues();
        }
        ApplyColor();
    }

    // Set color and player slot in one go (used when spawning without a CarSpec).
    public void Setup(Color newColor, int newSlot)
    {
        color = newColor;
        playerSlot = newSlot;
        ApplyColor();
        ApplySlot();
    }

    // Apply a CarSpec (stats, health, silhouette) plus color and player slot.
    public void ApplySpec(CarSpec newSpec, int newSlot, Color? colorOverride = null)
    {
        spec = newSpec;
        playerSlot = newSlot;
        if (spec != null)
        {
            color = colorOverride.HasValue ? colorOverride.Value : spec.defaultColor;
            ApplySpecValues();
        }
        else if (colorOverride.HasValue)
        {
            color = colorOverride.Value;
        }
        ApplyColor();
        ApplySlot();
    }

    void ApplySpecValues()
    {
        if (spec == null)
        {
            return;
        }

        var controller = GetComponent<CarController>();
        if (controller != null)
        {
            controller.topSpeed = spec.topSpeed;
            controller.acceleration = spec.acceleration;
            controller.steering = spec.steering;
            controller.highSpeedSteering = spec.highSpeedSteering;
            controller.grip = spec.grip;
            controller.brakeForce = spec.brakeForce;
        }

        var health = GetComponent<CarHealth>();
        if (health != null)
        {
            health.SetMaxHealth(spec.maxHealth, refill: true);
        }

        if (bodyTransform != null)
        {
            bodyTransform.localScale = spec.bodyScale;
        }
        if (cabinTransform != null)
        {
            cabinTransform.localScale = spec.cabinScale;
        }
        if (spoilerVisual != null)
        {
            spoilerVisual.SetActive(spec.hasSpoiler);
        }
    }

    public void ApplyColor()
    {
        SetBodyColor(color);
    }

    // Temporarily show another body color (used by Nitro / damage / heal flashes). ApplyColor() restores it.
    public void SetBodyColor(Color c)
    {
        if (bodyRenderer == null)
        {
            return;
        }
        if (block == null)
        {
            block = new MaterialPropertyBlock();
        }
        bodyRenderer.GetPropertyBlock(block);
        block.SetColor("_BaseColor", c); // URP Lit
        block.SetColor("_Color", c);     // Built-in Standard
        bodyRenderer.SetPropertyBlock(block);
    }

    void ApplySlot()
    {
        var input = GetComponent<CarInput>();
        if (input != null)
        {
            input.SetPlayerSlot(playerSlot);
        }
    }
}
