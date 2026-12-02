using UnityEngine;

// A Nitro pickup on the track. Driving through it gives the car one Nitro
// (only if it is not already holding one). It hides, then respawns after a few seconds.
[RequireComponent(typeof(Collider))]
public class NitroPickup : MonoBehaviour
{
    [Tooltip("Seconds until the pickup comes back after being taken.")]
    public float respawnTime = 5f;
    [Tooltip("Spin speed of the visual, degrees per second.")]
    public float spinSpeed = 90f;
    [Tooltip("The visible part (a child object). Hidden while the pickup is respawning.")]
    public GameObject visual;

    Collider trigger;
    float respawnAt = -1f;

    void Awake()
    {
        trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
    }

    void Update()
    {
        if (visual != null)
        {
            visual.transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        }

        if (respawnAt > 0f && Time.time >= respawnAt)
        {
            SetAvailable(true);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        var holder = other.GetComponentInParent<PowerUpHolder>();
        if (holder != null && holder.TryGiveNitro())
        {
            SetAvailable(false);
            respawnAt = Time.time + respawnTime;
        }
    }

    void SetAvailable(bool available)
    {
        trigger.enabled = available;
        if (visual != null)
        {
            visual.SetActive(available);
        }
        if (available)
        {
            respawnAt = -1f;
        }
    }
}
