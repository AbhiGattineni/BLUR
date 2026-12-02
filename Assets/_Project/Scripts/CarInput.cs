using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

// Reads one player's driving input from the Input System and feeds it to the CarController.
// Uses the "Driving" map in PlayerInputActions (Accelerate, BrakeReverse, Steer, FirePowerUp).
// Each car gets its own copy of the actions, limited to its own device, so 4 players never share input.
[RequireComponent(typeof(CarController))]
public class CarInput : MonoBehaviour
{
    [Tooltip("Assets/_Project/Input/PlayerInputActions.inputactions")]
    public InputActionAsset actions;

    [Tooltip("0 = any keyboard or gamepad (single-player testing). 1 = keyboard. 2, 3, 4 = 1st, 2nd, 3rd connected gamepad.")]
    [Range(0, 4)]
    public int playerSlot = 0;

    [Tooltip("How fast keyboard input ramps up and down, per second. 3 matches the old Input Manager feel from Phase 0.")]
    public float keyboardSensitivity = 3f;

    // True when this slot has a device to listen to (slot 1: a keyboard, slots 2-4: enough gamepads).
    public bool HasDevice { get; private set; }

    CarController car;
    InputActionAsset instance;
    InputAction accelerate;
    InputAction brakeReverse;
    InputAction steer;
    InputAction fire;

    bool usingKeyboard = true;
    float throttle;
    float steering;

    void Awake()
    {
        car = GetComponent<CarController>();
        if (actions == null)
        {
            Debug.LogError("CarInput on " + name + " has no actions asset. Assign Assets/_Project/Input/PlayerInputActions.inputactions.");
            enabled = false;
            return;
        }

        instance = Instantiate(actions);
        var map = instance.FindActionMap("Driving", true);
        accelerate = map.FindAction("Accelerate", true);
        brakeReverse = map.FindAction("BrakeReverse", true);
        steer = map.FindAction("Steer", true);
        fire = map.FindAction("FirePowerUp", true);
    }

    void OnEnable()
    {
        if (instance == null)
        {
            return;
        }
        ApplyDevices();
        instance.Enable();
        InputSystem.onDeviceChange += OnDeviceChange;
    }

    void OnDisable()
    {
        if (instance == null)
        {
            return;
        }
        instance.Disable();
        InputSystem.onDeviceChange -= OnDeviceChange;
    }

    void OnDestroy()
    {
        if (instance != null)
        {
            Destroy(instance);
        }
    }

    // Change which player this car listens to (0-4, see playerSlot).
    public void SetPlayerSlot(int slot)
    {
        playerSlot = slot;
        if (instance != null)
        {
            ApplyDevices();
        }
    }

    // True on the frame the fire button was pressed.
    public bool WasFirePressed()
    {
        return enabled && fire != null && fire.WasPressedThisFrame();
    }

    void Update()
    {
        float rawThrottle = accelerate.ReadValue<float>() - brakeReverse.ReadValue<float>();
        float rawSteer = steer.ReadValue<float>();

        // Remember which kind of device was used last, so released keys still ramp down smoothly.
        InputControl active = accelerate.activeControl ?? brakeReverse.activeControl ?? steer.activeControl;
        if (active != null)
        {
            usingKeyboard = active.device is Keyboard;
        }

        if (usingKeyboard)
        {
            // Keys are on/off; ramp them like the Phase 0 Input Manager did so the feel is unchanged.
            throttle = Ramp(throttle, rawThrottle);
            steering = Ramp(steering, rawSteer);
        }
        else
        {
            throttle = rawThrottle;
            steering = rawSteer;
        }

        car.SetInput(throttle, steering);
    }

    float Ramp(float current, float target)
    {
        // Snap to zero when the direction flips, like the Input Manager's "Snap" option.
        if (target != 0f && current != 0f && Mathf.Sign(target) != Mathf.Sign(current))
        {
            current = 0f;
        }
        return Mathf.MoveTowards(current, target, keyboardSensitivity * Time.deltaTime);
    }

    void ApplyDevices()
    {
        if (playerSlot <= 0)
        {
            instance.devices = null; // any device
            HasDevice = Keyboard.current != null || Gamepad.all.Count > 0;
            return;
        }

        InputDevice device = null;
        if (playerSlot == 1)
        {
            device = Keyboard.current;
        }
        else
        {
            int index = playerSlot - 2;
            if (index < Gamepad.all.Count)
            {
                device = Gamepad.all[index];
            }
        }

        HasDevice = device != null;
        instance.devices = HasDevice
            ? new ReadOnlyArray<InputDevice>(new[] { device })
            : new ReadOnlyArray<InputDevice>(new InputDevice[0]);
    }

    void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (change == InputDeviceChange.Added || change == InputDeviceChange.Removed ||
            change == InputDeviceChange.Reconnected || change == InputDeviceChange.Disconnected)
        {
            ApplyDevices();
        }
    }
}
