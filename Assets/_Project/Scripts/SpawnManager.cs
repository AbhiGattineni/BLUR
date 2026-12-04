using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Spawns an 8-car racing grid (up to 4 human players + AI bots filling the remaining slots,
// per docs/GAME_DESIGN.md Section 7: "4 players plus 4 AI bots to fill an 8-car grid, like Blur"):
//   slot 1 = keyboard, slots 2-4 = 1st-3rd connected gamepad, slots 5-8 = AI bots.
// Any human slot without a controller is also filled by an AI bot.
// Human players get a split-screen view each (up to 4 views).
public class SpawnManager : MonoBehaviour
{
    public const int MaxHumanPlayers = 4;
    public const int CarCount = 8;

    [Tooltip("Assets/_Project/Prefabs/Car.prefab")]
    public GameObject carPrefab;

    [Tooltip("Fictional vehicle specs (Assets/_Project/Cars/). Cycled across spawned cars.")]
    public CarSpec[] carSpecs;

    [Tooltip("Start grid positions in order (up to 8 slots, 4 rows of 2).")]
    public Transform[] gridSlots = new Transform[CarCount];

    [Tooltip("Side offset from the centerline (meters) the AI keeps for each slot, so AI cars hold their lanes.")]
    public float[] laneOffsets = { -3.8f, 3.8f, -3.8f, 3.8f, -3.8f, 3.8f, -3.8f, 3.8f };

    [Tooltip("Track waypoints for the AI (PrototypeTrack/Waypoints).")]
    public Transform waypoints;

    public SplitScreenManager splitScreen;

    [Tooltip("Fallback body colors when CarSpecs are not assigned.")]
    public Color[] colors =
    {
        new Color(1f, 0.45f, 0f),    // P1 orange
        new Color(0.15f, 0.4f, 1f),  // P2 blue
        new Color(0.2f, 0.8f, 0.25f),// P3 green
        new Color(0.85f, 0.2f, 0.85f),// P4 magenta
        new Color(0.9f, 0.2f, 0.2f), // AI red
        new Color(0.95f, 0.8f, 0.15f),// AI gold
        new Color(0.15f, 0.85f, 0.85f),// AI cyan
        new Color(0.75f, 0.75f, 0.8f)  // AI silver
    };

    [Tooltip("Testing: also give AI-driven cars split-screen views (up to 4 total) with only a keyboard.")]
    public bool showAICarViews = false;

    readonly List<GameObject> cars = new List<GameObject>();
    readonly List<GameObject> humanCars = new List<GameObject>();

    // All spawned cars in grid order (index 0 = slot 1).
    public IReadOnlyList<GameObject> Cars => cars;
    // Human-controlled cars only.
    public IReadOnlyList<GameObject> HumanCars => humanCars;

    public event Action<IReadOnlyList<GameObject>> OnCarsSpawned;

    void Start()
    {
        if (carPrefab == null || gridSlots == null || gridSlots.Length == 0)
        {
            Debug.LogError("SpawnManager: car prefab or grid slots missing. Run BLUR > Setup Prototype Scene.");
            return;
        }

        int spawnCount = Mathf.Min(CarCount, gridSlots.Length);
        var views = new List<Transform>();

        for (int i = 0; i < spawnCount; i++)
        {
            int slot = i + 1;
            Transform grid = gridSlots[i];
            if (grid == null)
            {
                continue;
            }

            var car = Instantiate(carPrefab, grid.position, grid.rotation);
            bool human = slot <= MaxHumanPlayers && SlotHasController(slot);
            car.name = human ? ("Car_P" + slot) : ("Car_AI_" + slot);

            var setup = car.GetComponent<CarSetup>();
            if (setup != null)
            {
                int inputSlot = human ? slot : 0;
                if (carSpecs != null && carSpecs.Length > 0 && carSpecs[i % carSpecs.Length] != null)
                {
                    // Distinct tint for duplicate specs in an 8-car field (6 specs -> 8 cars).
                    Color? colorOverride = i >= carSpecs.Length ? (Color?)colors[i % colors.Length] : null;
                    setup.ApplySpec(carSpecs[i % carSpecs.Length], inputSlot, colorOverride);
                }
                else
                {
                    setup.Setup(colors[i % colors.Length], inputSlot);
                }
            }

            var health = car.GetComponent<CarHealth>();
            if (health != null)
            {
                health.SetRespawnWaypoints(waypoints);
                health.RememberSafePose(grid.position, grid.rotation);
            }

            if (human)
            {
                humanCars.Add(car);
            }
            else
            {
                var ai = car.AddComponent<AIOpponent>(); // also switches off this car's player input
                ai.waypoints = waypoints;
                ai.laneOffset = i < laneOffsets.Length ? laneOffsets[i] : 0f;
                // Spread AI target speed across the pack (22..27 m/s) for natural racing variety.
                ai.targetSpeed = 22.5f + (i % 5) * 1.15f;
            }

            if ((human || showAICarViews) && views.Count < SplitScreenManager.MaxPlayers)
            {
                views.Add(car.transform);
            }
            cars.Add(car);
        }

        if (splitScreen != null)
        {
            splitScreen.Build(views);
        }

        OnCarsSpawned?.Invoke(cars);
    }

    // Slot 1 needs a keyboard; slot N (2-4) needs at least N-1 connected gamepads.
    public static bool SlotHasController(int slot)
    {
        if (slot == 1)
        {
            return Keyboard.current != null;
        }
        if (slot > MaxHumanPlayers)
        {
            return false;
        }
        return Gamepad.all.Count >= slot - 1;
    }
}
