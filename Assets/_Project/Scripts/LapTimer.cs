using UnityEngine;

// Lap timing for the player car. Put this on the car (it needs the car's Rigidbody and collider).
// The first time the car crosses the start line the timer starts. A lap only counts when
// every checkpoint has been passed in order (1, 2, 3, 4, then the start line again).
// Checkpoints hit out of order are ignored, so driving backwards never counts a lap.
public class LapTimer : MonoBehaviour
{
    public float CurrentLapTime => lapRunning ? Time.time - lapStartTime : 0f;
    public float LastLapTime => lastLap;
    public float BestLapTime => bestLap;

    int checkpointCount;
    int nextCheckpoint;  // index of the checkpoint the car must hit next
    bool lapRunning;
    float lapStartTime;
    float lastLap = -1f;
    float bestLap = -1f;
    GUIStyle hudStyle;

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

    // Minimal HUD: three lines, top right.
    void OnGUI()
    {
        if (hudStyle == null)
        {
            hudStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperRight };
            hudStyle.normal.textColor = Color.white;
        }
        hudStyle.fontSize = Mathf.Max(14, Mathf.RoundToInt(Screen.height * 0.03f));

        string text =
            "LAP   " + (lapRunning ? Format(CurrentLapTime) : "--:--.--") + "\n" +
            "LAST  " + Format(lastLap) + "\n" +
            "BEST  " + Format(bestLap);

        float width = Screen.width * 0.4f;
        GUI.Label(new Rect(Screen.width - width - 20f, 20f, width, hudStyle.fontSize * 5f), text, hudStyle);
    }

    static string Format(float seconds)
    {
        if (seconds < 0f)
        {
            return "--:--.--";
        }
        int minutes = (int)(seconds / 60f);
        return minutes + ":" + (seconds - minutes * 60f).ToString("00.00");
    }
}
