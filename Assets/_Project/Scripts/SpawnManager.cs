using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Spawns 4 cars from the Car prefab on the start grid when Play starts, one per player slot:
//   slot 1 = keyboard, slots 2-4 = 1st-3rd gamepad (in the order they were connected).
// A slot with no controller is driven by the AI. Human players get a split-screen view each.
// Connect gamepads before pressing Play; slots are assigned once, at the start.
public class SpawnManager : MonoBehaviour
{
    public const int CarCount = 4;

    [Tooltip("Assets/_Project/Prefabs/Car.prefab")]
    public GameObject carPrefab;

    [Tooltip("Start grid positions in order: slot 1, 2, 3, 4.")]
    public Transform[] gridSlots = new Transform[CarCount];

    [Tooltip("Side offset from the centerline (meters) the AI keeps for each slot, so AI cars hold their lanes.")]
    public float[] laneOffsets = { -3.5f, 3.5f, -3.5f, 3.5f };

    [Tooltip("Track waypoints for the AI (PrototypeTrack/Waypoints).")]
    public Transform waypoints;

    public SplitScreenManager splitScreen;

    [Tooltip("Fictional vehicle specs (Assets/_Project/Cars/). Cycled across spawned cars.")]
    public CarSpec[] carSpecs;

    [Tooltip("Body color for slots 1-4 (used if no CarSpec is assigned).")]
    public Color[] colors =
    {
        new Color(1f, 0.45f, 0f),    // P1 orange
        new Color(0.15f, 0.4f, 1f),  // P2 blue
        new Color(0.2f, 0.8f, 0.25f),// P3 green
        new Color(0.85f, 0.2f, 0.85f)// P4 magenta
    };

    [Tooltip("Testing: also give AI-driven cars a split-screen view, so all 4 views show with only a keyboard.")]
    public bool showAICarViews = false;

    readonly List<GameObject> cars = new List<GameObject>();

    // The spawned cars, in slot order (index 0 = slot 1).
    public IReadOnlyList<GameObject> Cars => cars;

    void Start()
    {
        if (carPrefab == null || gridSlots == null || gridSlots.Length < CarCount)
        {
            Debug.LogError("SpawnManager: car prefab or grid slots missing. Run BLUR > Setup Prototype Scene.");
            return;
        }

        var views = new List<Transform>();
        for (int i = 0; i < CarCount; i++)
        {
            int slot = i + 1;
            Transform grid = gridSlots[i];
            var car = Instantiate(carPrefab, grid.position, grid.rotation);
            car.name = "Car_P" + slot;

            var setup = car.GetComponent<CarSetup>();
            if (setup != null)
            {
                if (carSpecs != null && carSpecs.Length > 0 && carSpecs[i % carSpecs.Length] != null)
                {
                    setup.ApplySpec(carSpecs[i % carSpecs.Length], slot);
                }
                else
                {
                    setup.Setup(colors[i % colors.Length], slot);
                }
            }

            var health = car.GetComponent<CarHealth>();
            if (health != null)
            {
                health.SetRespawnWaypoints(waypoints);
                health.RememberSafePose(grid.position, grid.rotation);
            }

            bool human = SlotHasController(slot);
            if (!human)
            {
                car.name += "_AI";
                var ai = car.AddComponent<AIOpponent>(); // also switches off this car's player input
                ai.waypoints = waypoints;
                ai.laneOffset = i < laneOffsets.Length ? laneOffsets[i] : 0f;
            }

            if (human || showAICarViews)
            {
                views.Add(car.transform);
            }
            cars.Add(car);
        }

        if (splitScreen != null)
        {
            splitScreen.Build(views);
        }
    }

    // Slot 1 needs a keyboard; slot N (2-4) needs at least N-1 connected gamepads.
    public static bool SlotHasController(int slot)
    {
        if (slot == 1)
        {
            return Keyboard.current != null;
        }
        return Gamepad.all.Count >= slot - 1;
    }
}
