using UnityEngine;

// One player's HUD, drawn inside that player's camera viewport (its split-screen quadrant).
// Shows held power-up (top left), LAP / LAST / BEST times (top right),
// vehicle health bar (bottom left), and speed readout (bottom right).
[RequireComponent(typeof(Camera))]
public class PlayerHUD : MonoBehaviour
{
    public LapTimer lapTimer;
    public PowerUpHolder powerUps;
    public CarHealth carHealth;
    public CarController carController;
    public Color nitroColor = new Color(0.2f, 0.9f, 1f);

    Camera cam;
    GUIStyle powerUpStyle;
    GUIStyle lapStyle;
    GUIStyle speedStyle;
    GUIStyle statusStyle;
    Texture2D whiteTex;

    void Awake()
    {
        cam = GetComponent<Camera>();
        whiteTex = new Texture2D(1, 1);
        whiteTex.SetPixel(0, 0, Color.white);
        whiteTex.Apply();
    }

    void OnDestroy()
    {
        if (whiteTex != null)
        {
            Destroy(whiteTex);
        }
    }

    void OnGUI()
    {
        // Camera pixelRect has its origin at the bottom left; GUI uses the top left.
        Rect px = cam.pixelRect;
        Rect area = new Rect(px.x, Screen.height - px.yMax, px.width, px.height);

        EnsureStyles();
        float pad = Mathf.Max(12f, area.height * 0.03f);

        // Top-left: Held power-up & active combat statuses
        if (powerUps != null)
        {
            powerUpStyle.fontSize = Mathf.Max(15, Mathf.RoundToInt(area.height * 0.04f));
            float y = area.y + pad;

            if (powerUps.HasPowerUp)
            {
                powerUpStyle.normal.textColor = PowerUpInfo.ColorFor(powerUps.HeldPowerUp);
                string label = PowerUpInfo.DisplayName(powerUps.HeldPowerUp) + " READY";
                GUI.Label(new Rect(area.x + pad, y, area.width * 0.55f, powerUpStyle.fontSize * 1.4f), label, powerUpStyle);
                y += powerUpStyle.fontSize * 1.35f;
            }

            if (powerUps.IsShieldActive)
            {
                powerUpStyle.normal.textColor = PowerUpInfo.ColorFor(PowerUpType.Shield);
                GUI.Label(new Rect(area.x + pad, y, area.width * 0.55f, powerUpStyle.fontSize * 1.3f), "SHIELD ACTIVE", powerUpStyle);
                y += powerUpStyle.fontSize * 1.25f;
            }

            if (carController != null && carController.IsSlowed)
            {
                powerUpStyle.normal.textColor = PowerUpInfo.ColorFor(PowerUpType.Shock);
                GUI.Label(new Rect(area.x + pad, y, area.width * 0.55f, powerUpStyle.fontSize * 1.3f), "SHOCKED!", powerUpStyle);
            }
        }

        // Top-right: Lap times
        if (lapTimer != null)
        {
            lapStyle.fontSize = Mathf.Max(13, Mathf.RoundToInt(area.height * 0.03f));
            string text =
                "LAP   " + (lapTimer.IsLapRunning ? LapTimer.Format(lapTimer.CurrentLapTime) : LapTimer.Format(-1f)) + "\n" +
                "LAST  " + LapTimer.Format(lapTimer.LastLapTime) + "\n" +
                "BEST  " + LapTimer.Format(lapTimer.BestLapTime);
            float width = area.width * 0.42f;
            GUI.Label(new Rect(area.xMax - width - pad, area.y + pad, width, lapStyle.fontSize * 5f), text, lapStyle);
        }

        // Bottom-left: Vehicle health bar
        if (carHealth != null)
        {
            float barW = Mathf.Clamp(area.width * 0.28f, 110f, 220f);
            float barH = Mathf.Clamp(area.height * 0.03f, 12f, 20f);
            float bx = area.x + pad;
            float by = area.yMax - pad - barH;

            float hpNorm = carHealth.HealthNormalized;
            Color fill = hpNorm > 0.5f ? new Color(0.2f, 0.85f, 0.35f)
                       : (hpNorm > 0.25f ? new Color(1f, 0.78f, 0.15f) : new Color(0.95f, 0.2f, 0.2f));

            DrawRect(new Rect(bx - 2f, by - 2f, barW + 4f, barH + 4f), new Color(0f, 0f, 0f, 0.7f));
            DrawRect(new Rect(bx, by, barW * hpNorm, barH), fill);

            statusStyle.fontSize = Mathf.Max(11, Mathf.RoundToInt(barH * 0.85f));
            string hpLabel = carHealth.IsWrecked
                ? "WRECKED — RESPAWNING"
                : "HP " + Mathf.CeilToInt(carHealth.CurrentHealth) + "/" + Mathf.RoundToInt(carHealth.maxHealth);
            statusStyle.normal.textColor = carHealth.IsWrecked ? new Color(1f, 0.35f, 0.35f) : Color.white;
            GUI.Label(new Rect(bx, by - statusStyle.fontSize * 1.45f, barW + 80f, statusStyle.fontSize * 1.4f), hpLabel, statusStyle);
        }

        // Bottom-right: Speedometer
        if (carController != null)
        {
            speedStyle.fontSize = Mathf.Max(16, Mathf.RoundToInt(area.height * 0.045f));
            string speedText = Mathf.RoundToInt(carController.SpeedKmh) + " KM/H";
            float w = area.width * 0.35f;
            GUI.Label(new Rect(area.xMax - w - pad, area.yMax - pad - speedStyle.fontSize * 1.3f, w, speedStyle.fontSize * 1.5f), speedText, speedStyle);
        }
    }

    void EnsureStyles()
    {
        if (powerUpStyle != null)
        {
            return;
        }
        powerUpStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
        lapStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperRight };
        lapStyle.normal.textColor = Color.white;
        speedStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerRight };
        speedStyle.normal.textColor = Color.white;
        statusStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerLeft };
    }

    void DrawRect(Rect rect, Color color)
    {
        Color prev = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, whiteTex);
        GUI.color = prev;
    }
}
