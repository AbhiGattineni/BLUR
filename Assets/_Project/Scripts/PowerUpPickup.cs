using UnityEngine;

// A power-up pickup pad on the track for any of the 6 MVP power-ups.
// Driving through it gives the car that power-up (if its slot is empty), hides the visual,
// and respawns after a few seconds. Tints the visual automatically via MaterialPropertyBlock.
[ExecuteAlways]
[RequireComponent(typeof(Collider))]
public class PowerUpPickup : MonoBehaviour
{
    [Tooltip("Which power-up this pad grants (ignored when randomType is ticked).")]
    public PowerUpType powerUpType = PowerUpType.Nitro;
    [Tooltip("If ticked, grants a random power-up from the 6 MVP power-ups on each pickup.")]
    public bool randomType = false;
    [Tooltip("Seconds until the pickup comes back after being taken.")]
    public float respawnTime = 5f;
    [Tooltip("Spin speed of the visual, degrees per second.")]
    public float spinSpeed = 90f;
    [Tooltip("The visible part (a child object). Hidden while the pickup is respawning.")]
    public GameObject visual;

    Collider trigger;
    float respawnAt = -1f;
    MaterialPropertyBlock block;

    void Awake()
    {
        trigger = GetComponent<Collider>();
        if (trigger != null)
        {
            trigger.isTrigger = true;
        }
        ApplyColor();
    }

    void OnEnable()
    {
        ApplyColor();
    }

    void OnValidate()
    {
        ApplyColor();
    }

    public void ApplyColor()
    {
        if (visual == null)
        {
            return;
        }
        var mr = visual.GetComponent<Renderer>();
        if (mr == null)
        {
            return;
        }
        Color color = randomType ? Color.white : PowerUpInfo.ColorFor(powerUpType);
        if (block == null)
        {
            block = new MaterialPropertyBlock();
        }
        mr.GetPropertyBlock(block);
        block.SetColor("_BaseColor", color);
        block.SetColor("_Color", color);
        mr.SetPropertyBlock(block);
    }

    void Update()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (visual != null && visual.activeSelf)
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
        if (holder == null)
        {
            return;
        }

        PowerUpType granted = randomType
            ? PowerUpInfo.AllPlayable[Random.Range(0, PowerUpInfo.AllPlayable.Length)]
            : powerUpType;

        if (holder.TryGivePowerUp(granted))
        {
            SetAvailable(false);
            respawnAt = Time.time + respawnTime;
        }
    }

    void SetAvailable(bool available)
    {
        if (trigger != null)
        {
            trigger.enabled = available;
        }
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
