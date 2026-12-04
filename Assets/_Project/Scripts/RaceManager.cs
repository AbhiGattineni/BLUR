using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Manages a 3-lap arcade combat race:
//   - 3-2-1-GO! start countdown (cars stay locked until GO!)
//   - Real-time race positions (1st..8th) across all spawned cars
//   - Finish detection, standings table, Restart Race (R), and Next Track (N)
public class RaceManager : MonoBehaviour
{
    public enum RaceState
    {
        Countdown,
        Racing,
        Finished
    }

    public class RacerEntry
    {
        public GameObject car;
        public CarController controller;
        public CarSetup setup;
        public LapTimer lapTimer;
        public bool isHuman;
        public string slotLabel;
        public int position;
        public bool finished;
        public int finishRank;
        public float finishTime;
    }

    [Header("Race rules")]
    [Tooltip("Number of laps to finish the race (GAME_DESIGN.md Section 7 suggests 3).")]
    public int totalLaps = 3;
    [Tooltip("Countdown duration before cars launch, in seconds.")]
    public float countdownSeconds = 3f;

    [Header("Scene links")]
    public SpawnManager spawnManager;
    public TrackInfo trackInfo;

    public RaceState State { get; private set; } = RaceState.Countdown;
    public int RacerCount => racers.Count;
    public string TrackDisplayName => trackInfo != null ? trackInfo.displayName : SceneManager.GetActiveScene().name;
    public string CountdownBanner { get; private set; } = "";

    readonly List<RacerEntry> racers = new List<RacerEntry>();
    readonly Dictionary<GameObject, RacerEntry> byCar = new Dictionary<GameObject, RacerEntry>();

    bool initialized;
    float countdownRemaining;
    float goBannerTimeLeft;
    float raceStartTime;
    int nextFinishRank = 1;

    Texture2D panelTex;
    GUIStyle bannerStyle;
    GUIStyle titleStyle;
    GUIStyle rowStyle;
    GUIStyle buttonStyle;

    void Awake()
    {
        if (spawnManager == null)
        {
            spawnManager = FindFirstObjectByType<SpawnManager>();
        }
        if (trackInfo == null)
        {
            trackInfo = FindFirstObjectByType<TrackInfo>();
        }
        if (spawnManager != null)
        {
            spawnManager.OnCarsSpawned += InitializeRace;
        }

        panelTex = new Texture2D(1, 1);
        panelTex.SetPixel(0, 0, Color.white);
        panelTex.Apply();
    }

    void Start()
    {
        if (!initialized && spawnManager != null && spawnManager.Cars.Count > 0)
        {
            InitializeRace(spawnManager.Cars);
        }
    }

    void OnDestroy()
    {
        if (spawnManager != null)
        {
            spawnManager.OnCarsSpawned -= InitializeRace;
        }
        foreach (var entry in racers)
        {
            if (entry.lapTimer != null)
            {
                entry.lapTimer.OnLapCompleted -= OnCarLapCompleted;
            }
        }
        if (panelTex != null)
        {
            Destroy(panelTex);
        }
    }

    void InitializeRace(IReadOnlyList<GameObject> spawnedCars)
    {
        if (initialized || spawnedCars == null || spawnedCars.Count == 0)
        {
            return;
        }
        initialized = true;

        racers.Clear();
        byCar.Clear();
        nextFinishRank = 1;

        for (int i = 0; i < spawnedCars.Count; i++)
        {
            GameObject car = spawnedCars[i];
            if (car == null)
            {
                continue;
            }

            var controller = car.GetComponent<CarController>();
            var setup = car.GetComponent<CarSetup>();
            var lap = car.GetComponent<LapTimer>();
            var ai = car.GetComponent<AIOpponent>();
            bool isHuman = ai == null;

            var entry = new RacerEntry
            {
                car = car,
                controller = controller,
                setup = setup,
                lapTimer = lap,
                isHuman = isHuman,
                slotLabel = isHuman ? ("P" + (setup != null && setup.playerSlot > 0 ? setup.playerSlot : i + 1)) : ("AI " + (i + 1)),
                position = i + 1
            };

            if (lap != null)
            {
                lap.OnLapCompleted += OnCarLapCompleted;
            }
            if (controller != null)
            {
                controller.SetControlLocked(true);
            }

            racers.Add(entry);
            byCar[car] = entry;
        }

        State = RaceState.Countdown;
        countdownRemaining = Mathf.Max(0f, countdownSeconds);
        goBannerTimeLeft = 0f;
    }

    public int GetPosition(GameObject car)
    {
        return car != null && byCar.TryGetValue(car, out var entry) ? entry.position : 1;
    }

    public bool HasCarFinished(GameObject car, out int finishRank)
    {
        if (car != null && byCar.TryGetValue(car, out var entry) && entry.finished)
        {
            finishRank = entry.finishRank;
            return true;
        }
        finishRank = 0;
        return false;
    }

    void Update()
    {
        if (!initialized)
        {
            return;
        }

        if (State == RaceState.Countdown)
        {
            countdownRemaining -= Time.deltaTime;
            if (countdownRemaining > 0f)
            {
                CountdownBanner = Mathf.CeilToInt(countdownRemaining).ToString();
            }
            else
            {
                StartRacing();
            }
            return;
        }

        if (goBannerTimeLeft > 0f)
        {
            goBannerTimeLeft -= Time.deltaTime;
            CountdownBanner = goBannerTimeLeft > 0f ? "GO!" : "";
        }

        UpdatePositions();

        if (State == RaceState.Finished && Keyboard.current != null)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartRace();
            }
            else if (Keyboard.current.nKey.wasPressedThisFrame)
            {
                LoadNextTrack();
            }
        }
    }

    void StartRacing()
    {
        State = RaceState.Racing;
        raceStartTime = Time.time;
        goBannerTimeLeft = 0.9f;
        CountdownBanner = "GO!";

        foreach (var entry in racers)
        {
            if (entry.controller != null)
            {
                entry.controller.SetControlLocked(false);
            }
        }
    }

    void OnCarLapCompleted(LapTimer lap, int completedLaps)
    {
        if (State != RaceState.Racing || lap == null || completedLaps < totalLaps)
        {
            return;
        }

        if (!byCar.TryGetValue(lap.gameObject, out var entry) || entry.finished)
        {
            return;
        }

        entry.finished = true;
        entry.finishRank = nextFinishRank++;
        entry.finishTime = Time.time - raceStartTime;

        if (entry.isHuman && entry.controller != null)
        {
            entry.controller.SetControlLocked(true);
        }

        UpdatePositions();
        CheckRaceComplete();
    }

    void CheckRaceComplete()
    {
        int humanCount = 0;
        int finishedHumans = 0;
        foreach (var entry in racers)
        {
            if (entry.isHuman)
            {
                humanCount++;
                if (entry.finished)
                {
                    finishedHumans++;
                }
            }
        }

        bool allHumansDone = humanCount > 0 ? (finishedHumans >= humanCount) : (nextFinishRank > 1);
        if (allHumansDone)
        {
            State = RaceState.Finished;
            foreach (var entry in racers)
            {
                var health = entry.car != null ? entry.car.GetComponent<CarHealth>() : null;
                if (health != null)
                {
                    health.ResetToFull();
                }
                if (entry.controller != null)
                {
                    entry.controller.SetControlLocked(true);
                }
            }
        }
    }

    void UpdatePositions()
    {
        racers.Sort((a, b) =>
        {
            if (a.finished && b.finished)
            {
                return a.finishRank.CompareTo(b.finishRank);
            }
            if (a.finished != b.finished)
            {
                return a.finished ? -1 : 1;
            }
            float scoreA = a.lapTimer != null ? a.lapTimer.ProgressScore : 0f;
            float scoreB = b.lapTimer != null ? b.lapTimer.ProgressScore : 0f;
            return scoreB.CompareTo(scoreA);
        });

        for (int i = 0; i < racers.Count; i++)
        {
            racers[i].position = i + 1;
        }
    }

    public void RestartRace()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextTrack()
    {
        if (trackInfo != null && !string.IsNullOrEmpty(trackInfo.nextSceneName) &&
            Application.CanStreamedLevelBeLoaded(trackInfo.nextSceneName))
        {
            SceneManager.LoadScene(trackInfo.nextSceneName);
            return;
        }

        int count = SceneManager.sceneCountInBuildSettings;
        if (count > 1)
        {
            int next = (SceneManager.GetActiveScene().buildIndex + 1) % count;
            SceneManager.LoadScene(next);
        }
        else
        {
            RestartRace();
        }
    }

    void OnGUI()
    {
        if (!initialized)
        {
            return;
        }

        EnsureStyles();

        if (!string.IsNullOrEmpty(CountdownBanner))
        {
            bannerStyle.fontSize = Mathf.Max(42, Mathf.RoundToInt(Screen.height * 0.11f));
            bannerStyle.normal.textColor = CountdownBanner == "GO!"
                ? new Color(0.25f, 1f, 0.45f)
                : new Color(1f, 0.85f, 0.2f);
            GUI.Label(new Rect(0f, Screen.height * 0.26f, Screen.width, bannerStyle.fontSize * 1.4f), CountdownBanner, bannerStyle);
        }

        if (State == RaceState.Finished)
        {
            DrawResultsOverlay();
        }
    }

    void DrawResultsOverlay()
    {
        float panelW = Mathf.Clamp(Screen.width * 0.56f, 420f, 680f);
        float rowH = 30f;
        float panelH = 140f + racers.Count * rowH;
        float x = (Screen.width - panelW) * 0.5f;
        float y = (Screen.height - panelH) * 0.5f;

        Color prev = GUI.color;
        GUI.color = new Color(0.05f, 0.07f, 0.12f, 0.9f);
        GUI.DrawTexture(new Rect(x, y, panelW, panelH), panelTex);
        GUI.color = prev;

        GUI.Label(new Rect(x, y + 14f, panelW, 36f), "RACE COMPLETE — " + TrackDisplayName.ToUpperInvariant(), titleStyle);

        float curY = y + 60f;
        for (int i = 0; i < racers.Count; i++)
        {
            var r = racers[i];
            string carName = r.setup != null ? r.setup.DisplayName : r.car.name;
            string timeText = r.finished ? LapTimer.Format(r.finishTime) : ("Lap " + (r.lapTimer != null ? r.lapTimer.CompletedLaps + 1 : 1) + "/" + totalLaps);
            string bestText = r.lapTimer != null && r.lapTimer.BestLapTime >= 0f ? ("Best " + LapTimer.Format(r.lapTimer.BestLapTime)) : "";
            string line = string.Format("{0,-4}  {1,-5}  {2,-18}  {3,-10}  {4}",
                Ordinal(r.position), r.slotLabel, carName, timeText, bestText);

            rowStyle.normal.textColor = r.isHuman ? new Color(1f, 0.85f, 0.25f) : Color.white;
            GUI.Label(new Rect(x + 24f, curY, panelW - 48f, rowH), line, rowStyle);
            curY += rowH;
        }

        float btnW = 190f;
        float btnH = 38f;
        float btnY = y + panelH - btnH - 18f;
        if (GUI.Button(new Rect(x + panelW * 0.5f - btnW - 12f, btnY, btnW, btnH), "Restart Race (R)", buttonStyle))
        {
            RestartRace();
        }
        if (GUI.Button(new Rect(x + panelW * 0.5f + 12f, btnY, btnW, btnH), "Next Track (N)", buttonStyle))
        {
            LoadNextTrack();
        }
    }

    void EnsureStyles()
    {
        if (bannerStyle != null)
        {
            return;
        }
        bannerStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        titleStyle.normal.textColor = Color.white;
        rowStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 15, fontStyle = FontStyle.Bold };
    }

    public static string Ordinal(int rank)
    {
        if (rank == 1) return "1st";
        if (rank == 2) return "2nd";
        if (rank == 3) return "3rd";
        return rank + "th";
    }
}
