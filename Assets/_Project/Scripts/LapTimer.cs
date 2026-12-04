using System;
using UnityEngine;

// Lap timing, checkpoint progress, and wrong-way detection for one car.
// Attached to the Car prefab (needs the car's Rigidbody and collider).
// Checkpoints must be crossed in index order (0 = start/finish, 1..N-1 around the loop),
// so driving backwards never counts a lap.
public class LapTimer : MonoBehaviour
{
    public float CurrentLapTime => lapRunning ? Time.time - lapStartTime : 0f;
    public float LastLapTime => lastLap;
    public float BestLapTime => bestLap;
    public float TotalRaceTime => raceStarted ? Time.time - raceStartTime : 0f;
    public bool IsLapRunning => lapRunning;
    public int CompletedLaps => completedLaps;
    public int NextCheckpointIndex => nextCheckpoint;
    public int CheckpointCount => orderedCheckpoints != null ? orderedCheckpoints.Length : 0;
    public bool IsWrongWay { get; private set; }

    // Monotonically increasing score used by RaceManager to rank all cars in real time.
    public float ProgressScore { get; private set; }

    public event Action<LapTimer, int> OnLapCompleted;

    Checkpoint[] orderedCheckpoints;
    CarHealth carHealth;
    CarController carController;
    int nextCheckpoint;
    int completedLaps;
    bool lapRunning;
    bool raceStarted;
    float raceStartTime;
    float lapStartTime;
    float lastLap = -1f;
    float bestLap = -1f;
    float wrongWayTimer;

    void Awake()
    {
        carHealth = GetComponent<CarHealth>();
        carController = GetComponent<CarController>();
    }

    void Start()
    {
        var found = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None);
        if (found.Length == 0)
        {
            Debug.LogError("LapTimer: no checkpoints in the scene. Run BLUR > Setup Prototype Scene.");
            enabled = false;
            return;
        }

        Array.Sort(found, (a, b) => a.index.CompareTo(b.index));
        orderedCheckpoints = found;
    }

    void Update()
    {
        if (orderedCheckpoints == null || orderedCheckpoints.Length == 0)
        {
            return;
        }

        Checkpoint target = orderedCheckpoints[nextCheckpoint];
        if (target == null)
        {
            return;
        }

        // Compute continuous progress score: completed laps + checkpoints passed + proximity to next checkpoint.
        int count = orderedCheckpoints.Length;
        int passed = lapRunning ? (nextCheckpoint == 0 ? count - 1 : nextCheckpoint - 1) : -1;
        float distToNext = Vector3.Distance(transform.position, target.transform.position);
        float proximity = 1f / (1f + distToNext * 0.02f); // 0..1, rises smoothly as car approaches target
        ProgressScore = completedLaps * (count + 1f) + (passed + 1f) + proximity;

        // Wrong-way check: moving forward at speed while facing away from the track direction.
        if (carController != null && !carController.IsControlLocked && !carController.IsSpinningOut && carController.ForwardSpeed > 5f)
        {
            Vector3 toNext = target.transform.position - transform.position;
            toNext.y = 0f;
            Vector3 carFwd = transform.forward;
            carFwd.y = 0f;
            bool facingWrong = toNext.sqrMagnitude > 4f && Vector3.Dot(carFwd.normalized, toNext.normalized) < -0.45f;
            if (facingWrong)
            {
                wrongWayTimer += Time.deltaTime;
                IsWrongWay = wrongWayTimer > 0.6f;
            }
            else
            {
                wrongWayTimer = 0f;
                IsWrongWay = false;
            }
        }
        else
        {
            wrongWayTimer = 0f;
            IsWrongWay = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!enabled || orderedCheckpoints == null || orderedCheckpoints.Length == 0)
        {
            return;
        }

        var checkpoint = other.GetComponent<Checkpoint>();
        if (checkpoint == null || checkpoint.index != nextCheckpoint)
        {
            return;
        }

        if (carHealth != null)
        {
            carHealth.RememberSafePose(checkpoint.transform.position, checkpoint.transform.rotation);
        }

        if (checkpoint.index == 0)
        {
            if (lapRunning)
            {
                lastLap = Time.time - lapStartTime;
                if (bestLap < 0f || lastLap < bestLap)
                {
                    bestLap = lastLap;
                }
                completedLaps++;
                OnLapCompleted?.Invoke(this, completedLaps);
            }
            else
            {
                raceStarted = true;
                raceStartTime = Time.time;
            }
            lapRunning = true;
            lapStartTime = Time.time;
        }

        nextCheckpoint = (checkpoint.index + 1) % orderedCheckpoints.Length;
    }

    // Lap time as m:ss.cc, or --:--.-- for "no time yet" (negative).
    public static string Format(float seconds)
    {
        if (seconds < 0f)
        {
            return "--:--.--";
        }
        int minutes = (int)(seconds / 60f);
        return minutes + ":" + (seconds - minutes * 60f).ToString("00.00");
    }
}
