using UnityEngine;

// One player's HUD, drawn inside that player's camera viewport (its split-screen quadrant).
// Shows held power-up & combat status (top left), live Position + Lap counter + Lap times (top right),
// vehicle health bar (bottom left), speedometer (bottom right), and WRONG WAY / FINISHED alerts.
[RequireComponent(typeof(Camera))]
public class PlayerHUD : MonoBehaviour
{
    public GameObject carObject;
    public LapTimer lapTimer;
    public PowerUpHolder powerUps;
    public CarHealth carHealth;
    public CarController carController;
    public RaceManager raceManager;
    public Color nitroColor = new Color(0.2f, 0.9f, 1f);

    Camera cam;
    GUIStyle powerUpStyle;
    GUIStyle lapStyle;
    GUIStyle posStyle;
    GUIStyle speedStyle;
    GUIStyle statusStyle;
    GUIStyle alertStyle;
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

        // Top-right: Live race position, lap progress, and lap times
        float rightY = area.y + pad;
        float rightW = area.width * 0.45f;
        if (raceManager != null && carObject != null && raceManager.RacerCount > 0)
        {
            int pos = raceManager.GetPosition(carObject);
            int curLap = lapTimer != null ? Mathf.Min(lapTimer.CompletedLaps + 1, raceManager.totalLaps) : 1;
            posStyle.fontSize = Mathf.Max(16, Mathf.RoundToInt(area.height * 0.045f));
            string header = RaceManager.Ordinal(pos) + " / " + raceManager.RacerCount + "   LAP " + curLap + "/" + raceManager.totalLaps;
            GUI.Label(new Rect(area.xMax - rightW - pad, rightY, rightW, posStyle.fontSize * 1.4f), header, posStyle);
            rightY += posStyle.fontSize * 1.45f;
        }

        if (lapTimer != null)
        {
            lapStyle.fontSize = Mathf.Max(12, Mathf.RoundToInt(area.height * 0.028f));
            string text =
                "LAP   " + (lapTimer.IsLapRunning ? LapTimer.Format(lapTimer.CurrentLapTime) : LapTimer.Format(-1f)) + "\n" +
                "LAST  " + LapTimer.Format(lapTimer.LastLapTime) + "\n" +
                "BEST  " + LapTimer.Format(lapTimer.BestLapTime);
            GUI.Label(new Rect(area.xMax - rightW - pad, rightY, rightW, lapStyle.fontSize * 5f), text, lapStyle);
        }

        // Center alert: FINISHED (if individual player finished before race end) or WRONG WAY
        if (raceManager != null && carObject != null && raceManager.State == RaceManager.RaceState.Racing &&
            raceManager.HasCarFinished(carObject, out int finishRank))
        {
            alertStyle.fontSize = Mathf.Max(22, Mathf.RoundToInt(area.height * 0.065f));
            alertStyle.normal.textColor = new Color(0.25f, 1f, 0.45f);
            GUI.Label(new Rect(area.x, area.y + area.height * 0.35f, area.width, alertStyle.fontSize * 1.5f),
                "FINISHED — " + RaceManager.Ordinal(finishRank).ToUpperInvariant(), alertStyle);
        }
        else if (lapTimer != null && lapTimer.IsWrongWay &&
                 (raceManager == null || raceManager.State == RaceManager.RaceState.Racing))
        {
            alertStyle.fontSize = Mathf.Max(20, Mathf.RoundToInt(area.height * 0.06f));
            alertStyle.normal.textColor = new Color(1f, 0.25f, 0.2f);
            GUI.Label(new Rect(area.x, area.y + area.height * 0.32f, area.width, alertStyle.fontSize * 1.5f), "WRONG WAY!", alertStyle);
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
        posStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperRight };
        posStyle.normal.textColor = new Color(1f, 0.9f, 0.25f);
        lapStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperRight };
        lapStyle.normal.textColor = Color.white;
        speedStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerRight };
        speedStyle.normal.textColor = Color.white;
        statusStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerLeft };
        alertStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
    }

    void DrawRect(Rect rect, Color color)
    {
        Color prev = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, whiteTex);
        GUI.color = prev;
    }
}
