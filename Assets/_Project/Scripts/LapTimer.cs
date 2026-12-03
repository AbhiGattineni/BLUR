using UnityEngine;

// Lap timing for one car. It is on the Car prefab (it needs the car's Rigidbody and collider).
// The numbers are shown by that player's PlayerHUD.
// The first time the car crosses the start line the timer starts. A lap only counts when
// every checkpoint has been passed in order (1, 2, 3, 4, then the start line again).
// Checkpoints hit out of order are ignored, so driving backwards never counts a lap.
public class LapTimer : MonoBehaviour
{
    public float CurrentLapTime => lapRunning ? Time.time - lapStartTime : 0f;
    public float LastLapTime => lastLap;
    public float BestLapTime => bestLap;
    public bool IsLapRunning => lapRunning;

    int checkpointCount;
    int nextCheckpoint;  // index of the checkpoint the car must hit next
    bool lapRunning;
    float lapStartTime;
    float lastLap = -1f;
    float bestLap = -1f;

    void Start()
    {
        checkpointCount = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None).Length;
        if (checkpointCount == 0)
        {
            Debug.LogError("LapTimer: no checkpoints in the scene. Run BLUR > Setup Prototype Scene.");
            enabled = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!enabled)
        {
            return;
        }

        var checkpoint = other.GetComponent<Checkpoint>();
        if (checkpoint == null || checkpoint.index != nextCheckpoint)
        {
            return;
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
            }
            lapRunning = true;
            lapStartTime = Time.time;
        }

        nextCheckpoint = (checkpoint.index + 1) % checkpointCount;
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
