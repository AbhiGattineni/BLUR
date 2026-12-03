using UnityEngine;

// On-screen frame rate readout, bottom center of the whole screen:
//   FPS <now>  |  10s avg <average>  |  10s min <lowest>
// "now" updates twice a second. Every 10 seconds the average and minimum are also written
// to the Console, so a full lap can be read back afterwards.
public class FpsCounter : MonoBehaviour
{
    [Tooltip("Seconds per average/minimum window (also how often it logs to the Console).")]
    public float windowSeconds = 10f;
    public bool logToConsole = true;

    float sampleTime;
    int sampleFrames;
    float currentFps;

    float windowTime;
    int windowFrames;
    float windowMinFps = float.MaxValue;
    float lastAverage = -1f;
    float lastMin = -1f;

    GUIStyle style;

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        if (dt <= 0f)
        {
            return;
        }

        // Current FPS, refreshed every 0.5 s so it is readable.
        sampleTime += dt;
        sampleFrames++;
        if (sampleTime >= 0.5f)
        {
            currentFps = sampleFrames / sampleTime;
            sampleTime = 0f;
            sampleFrames = 0;
        }

        // Average and worst frame over the window.
        windowTime += dt;
        windowFrames++;
        windowMinFps = Mathf.Min(windowMinFps, 1f / dt);
        if (windowTime >= windowSeconds)
        {
            lastAverage = windowFrames / windowTime;
            lastMin = windowMinFps;
            if (logToConsole)
            {
                Debug.Log("BLUR FPS: " + windowSeconds.ToString("0") + "s average " + lastAverage.ToString("0.0") +
                          ", min " + lastMin.ToString("0.0") + ", cameras " + Camera.allCamerasCount);
            }
            windowTime = 0f;
            windowFrames = 0;
            windowMinFps = float.MaxValue;
        }
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerCenter };
        }
        style.fontSize = Mathf.Max(14, Mathf.RoundToInt(Screen.height * 0.025f));
        style.normal.textColor = currentFps >= 60f ? Color.green : (currentFps >= 30f ? Color.yellow : Color.red);

        string text = "FPS " + currentFps.ToString("0") +
                      "  |  " + windowSeconds.ToString("0") + "s avg " + (lastAverage < 0f ? "--" : lastAverage.ToString("0.0")) +
                      "  |  " + windowSeconds.ToString("0") + "s min " + (lastMin < 0f ? "--" : lastMin.ToString("0"));
        GUI.Label(new Rect(0f, Screen.height - style.fontSize * 2.5f, Screen.width, style.fontSize * 2f), text, style);
    }
}
