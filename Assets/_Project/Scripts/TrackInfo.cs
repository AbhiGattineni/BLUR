using UnityEngine;

// Metadata component placed on each track's root GameObject by TrackBuilder.
// Used by RaceManager and PlayerHUD to display the track name and support cycling across tracks.
public class TrackInfo : MonoBehaviour
{
    public string trackId = "SunbeltOval";
    public string displayName = "Sunbelt Oval";
    public string themeDescription = "Fast desert stadium oval";
    public string nextSceneName = "Track_HarborCircuit";
}
