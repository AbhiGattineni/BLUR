using System.Collections.Generic;
using UnityEngine;

// Creates one follow camera per player car and lays them out:
//   1 car  -> full screen
//   2-4    -> 2x2 grid (player 1 top-left, 2 top-right, 3 bottom-left, 4 bottom-right)
// Each camera only draws inside its own quadrant. The backdrop camera (the scene's Main Camera)
// draws nothing but a solid color behind them, so an unused quadrant is black.
public class SplitScreenManager : MonoBehaviour
{
    public const int MaxPlayers = 4;

    [Tooltip("Cars to follow, one camera each, in player order (up to 4). Filled by SpawnManager when there is one.")]
    public List<Transform> targets = new List<Transform>();

    [Tooltip("Camera that clears the whole screen behind the player views. Uses the Main Camera if empty.")]
    public Camera backdropCamera;
    public Color backdropColor = Color.black;

    [Header("Split-screen performance (Task 012)")]
    [Tooltip("Far clip plane for player cameras. Tighter clip reduces overdraw across 4 views.")]
    public float splitScreenFarClip = 350f;
    [Tooltip("Disable per-camera MSAA and HDR when 2+ split-screen views are active to keep 60 FPS.")]
    public bool optimizeSplitScreenCameras = true;

    readonly List<FollowCamera> playerCameras = new List<FollowCamera>();

    // The follow camera for each player, in the same order as the targets.
    public IReadOnlyList<FollowCamera> PlayerCameras => playerCameras;

    bool built;

    void Start()
    {
        if (!built && targets.Count > 0)
        {
            Build(targets);
        }
    }

    // Create the cameras for these cars (replaces any cameras built before).
    public void Build(IList<Transform> cars)
    {
        built = true;
        if (!ReferenceEquals(cars, targets))
        {
            targets = new List<Transform>(cars);
        }

        foreach (var old in playerCameras)
        {
            if (old != null)
            {
                Destroy(old.gameObject);
            }
        }
        playerCameras.Clear();

        SetupBackdrop();

        var raceManager = FindFirstObjectByType<RaceManager>();
        int count = Mathf.Min(targets.Count, MaxPlayers);
        bool isSplitScreen = count > 1;
        for (int i = 0; i < count; i++)
        {
            Transform car = targets[i];
            if (car == null)
            {
                continue;
            }

            var go = new GameObject("PlayerCamera_" + (i + 1));
            go.transform.SetParent(transform, false);
            var cam = go.AddComponent<Camera>();
            cam.rect = ViewportFor(i, count);
            cam.depth = i; // above the backdrop (-10)
            cam.farClipPlane = splitScreenFarClip;
            cam.useOcclusionCulling = true;
            if (optimizeSplitScreenCameras && isSplitScreen)
            {
                cam.allowMSAA = false;
                cam.allowHDR = false;
            }

            var follow = go.AddComponent<FollowCamera>();
            var setup = car.GetComponent<CarSetup>();
            follow.target = setup != null ? setup.CameraTarget : car;
            playerCameras.Add(follow);

            var holder = car.GetComponent<PowerUpHolder>();
            if (holder != null)
            {
                holder.SetCamera(follow); // Nitro FOV kick goes to this player's camera only
            }

            // This player's HUD, drawn inside this camera's quadrant only.
            var hud = go.AddComponent<PlayerHUD>();
            hud.carObject = car.gameObject;
            hud.lapTimer = car.GetComponent<LapTimer>();
            hud.powerUps = holder;
            hud.carHealth = car.GetComponent<CarHealth>();
            hud.carController = car.GetComponent<CarController>();
            hud.raceManager = raceManager;
        }
    }

    // Viewport rect (0-1 screen space, origin bottom-left) for player index (0-based) out of count players.
    public static Rect ViewportFor(int index, int count)
    {
        if (count <= 1)
        {
            return new Rect(0f, 0f, 1f, 1f);
        }
        int column = index % 2;
        int row = index / 2; // row 0 = top
        return new Rect(column * 0.5f, row == 0 ? 0.5f : 0f, 0.5f, 0.5f);
    }

    void SetupBackdrop()
    {
        if (backdropCamera == null)
        {
            backdropCamera = Camera.main;
        }
        if (backdropCamera == null)
        {
            return;
        }

        // The backdrop only clears the screen; it renders no objects.
        var oldFollow = backdropCamera.GetComponent<FollowCamera>();
        if (oldFollow != null)
        {
            oldFollow.enabled = false;
        }
        backdropCamera.rect = new Rect(0f, 0f, 1f, 1f);
        backdropCamera.clearFlags = CameraClearFlags.SolidColor;
        backdropCamera.backgroundColor = backdropColor;
        backdropCamera.cullingMask = 0;
        backdropCamera.depth = -10;
    }
}
