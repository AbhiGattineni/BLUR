using UnityEngine;

// One player's HUD, drawn inside that player's camera viewport (its split-screen quadrant).
// Shows "NITRO READY" (top left) when the car holds Nitro, and LAP / LAST / BEST times (top right).
// SplitScreenManager adds one to each player camera and points it at that player's car.
// With one full-screen player it looks the same as the Phase 0 HUD.
[RequireComponent(typeof(Camera))]
public class PlayerHUD : MonoBehaviour
{
    public LapTimer lapTimer;
    public PowerUpHolder powerUps;
    public Color nitroColor = new Color(0.2f, 0.9f, 1f);

    Camera cam;
    GUIStyle nitroStyle;
    GUIStyle lapStyle;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void OnGUI()
    {
        // Camera pixelRect has its origin at the bottom left; GUI uses the top left.
        Rect px = cam.pixelRect;
        Rect area = new Rect(px.x, Screen.height - px.yMax, px.width, px.height);

        if (nitroStyle == null)
        {
            nitroStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            lapStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperRight };
            lapStyle.normal.textColor = Color.white;
        }
        nitroStyle.normal.textColor = nitroColor;

        if (powerUps != null && powerUps.HasNitro)
        {
            nitroStyle.fontSize = Mathf.Max(16, Mathf.RoundToInt(area.height * 0.04f));
            GUI.Label(new Rect(area.x + 20f, area.y + 20f, area.width * 0.5f, nitroStyle.fontSize * 1.5f), "NITRO READY", nitroStyle);
        }

        if (lapTimer != null)
        {
            lapStyle.fontSize = Mathf.Max(14, Mathf.RoundToInt(area.height * 0.03f));
            string text =
                "LAP   " + (lapTimer.IsLapRunning ? LapTimer.Format(lapTimer.CurrentLapTime) : LapTimer.Format(-1f)) + "\n" +
                "LAST  " + LapTimer.Format(lapTimer.LastLapTime) + "\n" +
                "BEST  " + LapTimer.Format(lapTimer.BestLapTime);
            float width = area.width * 0.4f;
            GUI.Label(new Rect(area.xMax - width - 20f, area.y + 20f, width, lapStyle.fontSize * 5f), text, lapStyle);
        }
    }
}
