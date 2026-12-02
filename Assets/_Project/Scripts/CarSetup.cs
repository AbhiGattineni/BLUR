using UnityEngine;

// Per-car setup on the Car prefab: body color and player slot.
// Each spawned car can have its own color and listen to its own controller.
// The color is applied with a MaterialPropertyBlock, so all cars share one material asset.
[ExecuteAlways]
public class CarSetup : MonoBehaviour
{
    [Tooltip("Body color of this car.")]
    public Color color = new Color(1f, 0.45f, 0f);

    [Tooltip("0 = any device (single-player testing). 1 = keyboard. 2, 3, 4 = 1st, 2nd, 3rd connected gamepad.")]
    [Range(0, 4)]
    public int playerSlot = 0;

    [Tooltip("The renderer that gets the body color (the 'Body' child).")]
    public Renderer bodyRenderer;

    [Tooltip("What the follow camera should track. Falls back to the car itself.")]
    public Transform cameraTarget;

    public Transform CameraTarget => cameraTarget != null ? cameraTarget : transform;

    MaterialPropertyBlock block;

    void OnEnable()
    {
        ApplyColor();
        if (Application.isPlaying)
        {
            ApplySlot();
        }
    }

    void OnValidate()
    {
        ApplyColor();
    }

    // Set color and player slot in one go (used when spawning).
    public void Setup(Color newColor, int newSlot)
    {
        color = newColor;
        playerSlot = newSlot;
        ApplyColor();
        ApplySlot();
    }

    public void ApplyColor()
    {
        SetBodyColor(color);
    }

    // Temporarily show another body color (used by the Nitro flash). ApplyColor() restores it.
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
