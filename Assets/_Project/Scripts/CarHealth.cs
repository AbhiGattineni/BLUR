using System;
using UnityEngine;

// Vehicle health, damage, wreck, and automatic track respawn.
// Attached to the Car prefab next to CarController.
// Power-ups deal damage through TakeDamage(); Repair heals through Heal().
// If a Shield is active on the car, ShieldAbsorbCheck intercepts incoming hits.
[RequireComponent(typeof(CarController))]
public class CarHealth : MonoBehaviour
{
    [Header("Health")]
    [Tooltip("Maximum vehicle integrity.")]
    public float maxHealth = 100f;
    [Tooltip("Seconds a wrecked car stays disabled before respawning on track.")]
    public float wreckDuration = 2f;
    [Tooltip("Seconds of invulnerability after respawning.")]
    public float respawnInvulnerability = 2f;

    [Header("Heavy collision damage")]
    [Tooltip("Minimum impact speed (m/s) before wall/car collisions deal chip damage.")]
    public float collisionDamageThreshold = 15f;
    [Tooltip("Damage per m/s above the collision threshold.")]
    public float collisionDamageScale = 1.2f;
    [Tooltip("Minimum seconds between collision damage ticks.")]
    public float collisionCooldown = 0.5f;

    [Header("Respawn")]
    [Tooltip("Optional track waypoints parent used to find the safest respawn spot.")]
    public Transform respawnWaypoints;

    public float CurrentHealth { get; private set; }
    public float HealthNormalized => maxHealth > 0f ? Mathf.Clamp01(CurrentHealth / maxHealth) : 0f;
    public bool IsWrecked => wreckTimeLeft > 0f;
    public bool IsInvulnerable => invulnerableTimeLeft > 0f;

    // Optional hook registered by PowerUpHolder when a Shield is active.
    // Returns true if the shield absorbed the hit.
    public Func<bool> ShieldAbsorbCheck;

    public event Action<float, GameObject> OnDamaged;
    public event Action OnWrecked;
    public event Action OnRespawned;

    CarController car;
    CarSetup carSetup;
    float wreckTimeLeft;
    float invulnerableTimeLeft;
    float flashTimeLeft;
    Color flashColor;
    float lastCollisionDamageTime = -10f;
    Vector3 fallbackRespawnPosition;
    Quaternion fallbackRespawnRotation;

    void Awake()
    {
        car = GetComponent<CarController>();
        carSetup = GetComponent<CarSetup>();
        CurrentHealth = maxHealth;
        fallbackRespawnPosition = transform.position;
        fallbackRespawnRotation = transform.rotation;
    }

    public void SetMaxHealth(float newMax, bool refill = true)
    {
        maxHealth = Mathf.Max(10f, newMax);
        if (refill)
        {
            CurrentHealth = maxHealth;
        }
        else
        {
            CurrentHealth = Mathf.Min(CurrentHealth, maxHealth);
        }
    }

    public void SetRespawnWaypoints(Transform waypointsRoot)
    {
        respawnWaypoints = waypointsRoot;
    }

    public void RememberSafePose(Vector3 position, Quaternion rotation)
    {
        fallbackRespawnPosition = position;
        fallbackRespawnRotation = rotation;
    }

    // Applies damage unless wrecked, invulnerable, or blocked by an active Shield.
    // Returns true if damage was taken.
    public bool TakeDamage(float amount, GameObject attacker = null, bool triggerSpinOut = false, float spinDuration = 0.9f)
    {
        if (amount <= 0f || IsWrecked || IsInvulnerable)
        {
            return false;
        }

        if (ShieldAbsorbCheck != null && ShieldAbsorbCheck())
        {
            FlashBody(new Color(0.3f, 0.7f, 1f), 0.2f);
            return false;
        }

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnDamaged?.Invoke(amount, attacker);

        if (CurrentHealth <= 0f)
        {
            Wreck();
            return true;
        }

        FlashBody(new Color(1f, 0.15f, 0.15f), 0.22f);
        if (triggerSpinOut && car != null)
        {
            car.ApplySpinOut(spinDuration);
        }
        return true;
    }

    // Restores vehicle health (used by Repair power-up). Returns amount healed.
    public float Heal(float amount)
    {
        if (amount <= 0f || IsWrecked)
        {
            return 0f;
        }
        float before = CurrentHealth;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        float healed = CurrentHealth - before;
        if (healed > 0f)
        {
            FlashBody(new Color(0.2f, 1f, 0.4f), 0.35f);
        }
        return healed;
    }

    public void ResetToFull()
    {
        CurrentHealth = maxHealth;
        wreckTimeLeft = 0f;
        invulnerableTimeLeft = 0f;
        flashTimeLeft = 0f;
        if (car != null)
        {
            car.ClearStatusEffects();
        }
        if (carSetup != null)
        {
            carSetup.ApplyColor();
        }
    }

    void Wreck()
    {
        wreckTimeLeft = wreckDuration;
        if (car != null)
        {
            car.ClearStatusEffects();
            car.SetControlLocked(true);
        }
        OnWrecked?.Invoke();
    }

    void Respawn()
    {
        wreckTimeLeft = 0f;
        CurrentHealth = maxHealth;
        invulnerableTimeLeft = respawnInvulnerability;

        GetRespawnPose(out Vector3 pos, out Quaternion rot);
        if (car != null)
        {
            car.SetControlLocked(false);
            car.TeleportTo(pos, rot);
        }
        if (carSetup != null)
        {
            carSetup.ApplyColor();
        }
        OnRespawned?.Invoke();
    }

    void GetRespawnPose(out Vector3 position, out Quaternion rotation)
    {
        if (respawnWaypoints != null && respawnWaypoints.childCount > 0)
        {
            Transform nearest = respawnWaypoints.GetChild(0);
            float bestDist = float.MaxValue;
            for (int i = 0; i < respawnWaypoints.childCount; i++)
            {
                Transform wp = respawnWaypoints.GetChild(i);
                float d = (wp.position - transform.position).sqrMagnitude;
                if (d < bestDist)
                {
                    bestDist = d;
                    nearest = wp;
                }
            }
            position = nearest.position + Vector3.up * 0.25f;
            rotation = nearest.rotation;
            return;
        }

        position = fallbackRespawnPosition + Vector3.up * 0.25f;
        rotation = fallbackRespawnRotation;
    }

    void FlashBody(Color color, float duration)
    {
        flashColor = color;
        flashTimeLeft = Mathf.Max(flashTimeLeft, duration);
    }

    void Update()
    {
        if (wreckTimeLeft > 0f)
        {
            wreckTimeLeft -= Time.deltaTime;
            if (carSetup != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 16f);
                carSetup.SetBodyColor(Color.Lerp(new Color(0.12f, 0.12f, 0.12f), new Color(0.9f, 0.1f, 0.1f), pulse));
            }
            if (wreckTimeLeft <= 0f)
            {
                Respawn();
            }
            return;
        }

        if (invulnerableTimeLeft > 0f)
        {
            invulnerableTimeLeft -= Time.deltaTime;
            if (carSetup != null)
            {
                float blink = Mathf.PingPong(Time.time * 10f, 1f);
                carSetup.SetBodyColor(Color.Lerp(carSetup.color, Color.white, blink * 0.5f));
            }
            if (invulnerableTimeLeft <= 0f && carSetup != null)
            {
                carSetup.ApplyColor();
            }
            return;
        }

        if (flashTimeLeft > 0f)
        {
            flashTimeLeft -= Time.deltaTime;
            if (carSetup != null)
            {
                carSetup.SetBodyColor(flashColor);
                if (flashTimeLeft <= 0f)
                {
                    carSetup.ApplyColor();
                }
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (IsWrecked || IsInvulnerable || Time.time - lastCollisionDamageTime < collisionCooldown)
        {
            return;
        }

        // Ignore gentle ground contact (mostly vertical normal).
        if (collision.contactCount > 0 && collision.GetContact(0).normal.y > 0.7f)
        {
            return;
        }

        float impact = collision.relativeVelocity.magnitude;
        if (impact < collisionDamageThreshold)
        {
            return;
        }

        lastCollisionDamageTime = Time.time;
        float dmg = Mathf.Min(25f, (impact - collisionDamageThreshold) * collisionDamageScale);
        var otherCar = collision.collider.GetComponentInParent<CarHealth>();
        TakeDamage(dmg, otherCar != null ? otherCar.gameObject : null);
    }
}
