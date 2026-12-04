using UnityEngine;

// Holds one power-up at a time and fires any of the 6 MVP power-ups:
//   Nitro  - instant speed boost + camera FOV kick
//   Shunt  - homing energy projectile targeting a racer ahead
//   Shield - temporary protective barrier absorbing incoming attacks
//   Shock  - radial electric pulse around the car that damages & slows nearby racers
//   Repair - restores vehicle health/integrity
//   Mine   - drops a proximity mine behind the car that explodes & spins out the next racer
//
// Fire uses FirePowerUp (Space on keyboard, A / Cross on gamepad) for players,
// or TryFireHeldPowerUp() when called by AIOpponent.
[RequireComponent(typeof(CarController))]
public class PowerUpHolder : MonoBehaviour
{
    [Header("General")]
    [Tooltip("Allow AI-driven cars to pick up and fire power-ups.")]
    public bool allowAIUse = true;

    [Header("Nitro")]
    [Tooltip("How long the boost lasts, in seconds.")]
    public float nitroDuration = 3f;
    [Tooltip("Top speed during the boost, as a multiple of the car's normal top speed.")]
    public float nitroTopSpeedMultiplier = 1.5f;
    [Tooltip("How fast the boost adds speed, in m/s per second.")]
    public float nitroAcceleration = 40f;
    [Tooltip("Extra camera field of view (degrees) while boosting.")]
    public float nitroFovKick = 15f;
    [Tooltip("Color the car body flashes while boosting.")]
    public Color nitroFlashColor = new Color(0.2f, 0.9f, 1f);

    [Header("Shield")]
    [Tooltip("Seconds the protective barrier lasts.")]
    public float shieldDuration = 5f;

    [Header("Repair")]
    [Tooltip("Health restored when firing Repair.")]
    public float repairAmount = 45f;

    [Header("Shock")]
    [Tooltip("Radius of the radial electric pulse (meters).")]
    public float shockRadius = 16f;
    [Tooltip("Damage dealt to nearby racers.")]
    public float shockDamage = 20f;
    [Tooltip("Top-speed multiplier applied to shocked racers.")]
    [Range(0.2f, 0.9f)]
    public float shockSlowMultiplier = 0.45f;
    [Tooltip("Seconds the slow effect lasts on hit racers.")]
    public float shockSlowDuration = 2.5f;

    [Header("Shunt")]
    [Tooltip("Max forward lock-on distance (meters).")]
    public float shuntLockRange = 95f;
    [Tooltip("Max half-angle (degrees) off the nose to acquire a homing target.")]
    public float shuntLockAngle = 55f;

    [Header("Mine")]
    [Tooltip("Distance behind the car where the mine drops (meters).")]
    public float mineDropDistance = 3.8f;

    public PowerUpType HeldPowerUp { get; private set; } = PowerUpType.None;
    public bool HasPowerUp => HeldPowerUp != PowerUpType.None;
    // Backwards-compatible helper used by Phase 0/1 scripts.
    public bool HasNitro => HeldPowerUp == PowerUpType.Nitro;
    public bool IsBoosting => boostTimeLeft > 0f;
    public bool IsShieldActive => shieldTimeLeft > 0f;

    CarController car;
    CarInput input;
    CarSetup carSetup;
    CarHealth carHealth;
    FollowCamera followCamera;

    float boostTimeLeft;
    float shieldTimeLeft;
    GameObject shieldBubble;
    Material shieldMat;

    void Awake()
    {
        car = GetComponent<CarController>();
        input = GetComponent<CarInput>();
        carSetup = GetComponent<CarSetup>();
        carHealth = GetComponent<CarHealth>();

        if (carHealth != null)
        {
            carHealth.ShieldAbsorbCheck = TryAbsorbShieldHit;
            carHealth.OnWrecked += OnCarWrecked;
        }
    }

    void OnDestroy()
    {
        if (carHealth != null)
        {
            if (carHealth.ShieldAbsorbCheck == TryAbsorbShieldHit)
            {
                carHealth.ShieldAbsorbCheck = null;
            }
            carHealth.OnWrecked -= OnCarWrecked;
        }
        if (shieldMat != null)
        {
            Destroy(shieldMat);
        }
    }

    void Start()
    {
        // Fallback for scenes without a SplitScreenManager: use the Main Camera's FollowCamera.
        if (followCamera == null && Camera.main != null)
        {
            followCamera = Camera.main.GetComponent<FollowCamera>();
        }
    }

    // The camera that gets the Nitro FOV kick (set by SplitScreenManager to this player's camera).
    public void SetCamera(FollowCamera playerCamera)
    {
        followCamera = playerCamera;
    }

    // Called by PowerUpPickup. Returns false if a power-up is already held (one slot at a time).
    public bool TryGivePowerUp(PowerUpType type)
    {
        if (type == PowerUpType.None || HasPowerUp)
        {
            return false;
        }
        if (carHealth != null && carHealth.IsWrecked)
        {
            return false;
        }
        bool isHuman = input != null && input.enabled;
        if (!isHuman && !allowAIUse)
        {
            return false;
        }
        HeldPowerUp = type;
        return true;
    }

    // Backwards-compatible entry point for NitroPickup.
    public bool TryGiveNitro()
    {
        return TryGivePowerUp(PowerUpType.Nitro);
    }

    // Fires whichever power-up is currently held. Returns true if fired.
    public bool TryFireHeldPowerUp()
    {
        if (!HasPowerUp)
        {
            return false;
        }
        if (car != null && car.IsControlLocked)
        {
            return false;
        }
        if (carHealth != null && carHealth.IsWrecked)
        {
            return false;
        }

        PowerUpType toFire = HeldPowerUp;
        if (toFire == PowerUpType.Nitro && boostTimeLeft > 0f)
        {
            return false;
        }

        HeldPowerUp = PowerUpType.None;
        switch (toFire)
        {
            case PowerUpType.Nitro:
                FireNitro();
                break;
            case PowerUpType.Shield:
                FireShield();
                break;
            case PowerUpType.Repair:
                FireRepair();
                break;
            case PowerUpType.Shock:
                FireShock();
                break;
            case PowerUpType.Shunt:
                FireShunt();
                break;
            case PowerUpType.Mine:
                FireMine();
                break;
        }
        return true;
    }

    public void ClearHeldAndEffects()
    {
        HeldPowerUp = PowerUpType.None;
        if (boostTimeLeft > 0f)
        {
            EndNitro();
        }
        if (shieldTimeLeft > 0f)
        {
            EndShield();
        }
    }

    // Finds the closest living enemy racer inside the forward lock cone for Shunt.
    public CarHealth FindBestShuntTarget()
    {
        var allCars = FindObjectsByType<CarHealth>(FindObjectsSortMode.None);
        CarHealth best = null;
        float bestScore = float.MaxValue;
        Vector3 flatFwd = transform.forward;
        flatFwd.y = 0f;
        flatFwd.Normalize();

        foreach (var candidate in allCars)
        {
            if (candidate == null || candidate.gameObject == gameObject || candidate.IsWrecked)
            {
                continue;
            }
            Vector3 toTarget = candidate.transform.position - transform.position;
            toTarget.y = 0f;
            float dist = toTarget.magnitude;
            if (dist < 1f || dist > shuntLockRange)
            {
                continue;
            }
            float angle = Vector3.Angle(flatFwd, toTarget / dist);
            if (angle > shuntLockAngle)
            {
                continue;
            }
            // Prefer closer targets aligned near the nose.
            float score = dist + angle * 0.5f;
            if (score < bestScore)
            {
                bestScore = score;
                best = candidate;
            }
        }
        return best;
    }

    void Update()
    {
        if (HasPowerUp && input != null && input.WasFirePressed())
        {
            TryFireHeldPowerUp();
        }

        if (boostTimeLeft > 0f)
        {
            boostTimeLeft -= Time.deltaTime;
            if (carSetup != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 20f);
                carSetup.SetBodyColor(Color.Lerp(carSetup.color, nitroFlashColor, pulse));
            }
            if (boostTimeLeft <= 0f)
            {
                EndNitro();
            }
        }

        if (shieldTimeLeft > 0f)
        {
            shieldTimeLeft -= Time.deltaTime;
            if (shieldBubble != null)
            {
                float pulse = 1f + 0.04f * Mathf.Sin(Time.time * 12f);
                shieldBubble.transform.localScale = new Vector3(3.1f * pulse, 2.2f * pulse, 5.0f * pulse);
            }
            if (shieldTimeLeft <= 0f)
            {
                EndShield();
            }
        }
    }

    void OnCarWrecked()
    {
        ClearHeldAndEffects();
    }

    bool TryAbsorbShieldHit()
    {
        return shieldTimeLeft > 0f;
    }

    void FireNitro()
    {
        boostTimeLeft = nitroDuration;
        car.StartBoost(nitroTopSpeedMultiplier, nitroAcceleration);
        if (followCamera != null)
        {
            followCamera.SetFovKick(nitroFovKick);
        }
    }

    void EndNitro()
    {
        boostTimeLeft = 0f;
        car.StopBoost();
        if (followCamera != null)
        {
            followCamera.SetFovKick(0f);
        }
        if (carSetup != null)
        {
            carSetup.ApplyColor();
        }
    }

    void FireShield()
    {
        shieldTimeLeft = shieldDuration;
        EnsureShieldBubble();
        if (shieldBubble != null)
        {
            shieldBubble.SetActive(true);
        }
    }

    void EndShield()
    {
        shieldTimeLeft = 0f;
        if (shieldBubble != null)
        {
            shieldBubble.SetActive(false);
        }
    }

    void EnsureShieldBubble()
    {
        if (shieldBubble != null)
        {
            return;
        }
        shieldBubble = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shieldBubble.name = "ShieldBubble";
        var col = shieldBubble.GetComponent<Collider>();
        if (col != null)
        {
            Destroy(col);
        }
        shieldBubble.transform.SetParent(transform, false);
        shieldBubble.transform.localPosition = new Vector3(0f, 0.7f, 0f);
        shieldBubble.transform.localScale = new Vector3(3.1f, 2.2f, 5.0f);

        Color c = PowerUpInfo.ColorFor(PowerUpType.Shield);
        c.a = 0.35f;
        shieldMat = PowerUpInfo.CreateRuntimeMaterial(c, transparent: true);
        var mr = shieldBubble.GetComponent<MeshRenderer>();
        if (mr != null)
        {
            mr.sharedMaterial = shieldMat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    void FireRepair()
    {
        if (carHealth != null)
        {
            carHealth.Heal(repairAmount);
        }
    }

    void FireShock()
    {
        ShockWaveEffect.Spawn(transform.position, shockRadius);
        var allCars = FindObjectsByType<CarHealth>(FindObjectsSortMode.None);
        float rSq = shockRadius * shockRadius;

        foreach (var victim in allCars)
        {
            if (victim == null || victim.gameObject == gameObject || victim.IsWrecked)
            {
                continue;
            }
            Vector3 delta = victim.transform.position - transform.position;
            delta.y = 0f;
            if (delta.sqrMagnitude > rSq)
            {
                continue;
            }

            bool hit = victim.TakeDamage(shockDamage, gameObject);
            if (hit && !victim.IsWrecked)
            {
                var victimCar = victim.GetComponent<CarController>();
                if (victimCar != null)
                {
                    victimCar.ApplySlow(shockSlowMultiplier, shockSlowDuration);
                }
            }
        }
    }

    void FireShunt()
    {
        CarHealth target = FindBestShuntTarget();
        Vector3 origin = transform.position + transform.forward * 3.0f + Vector3.up * 0.9f;
        ShuntProjectile.Spawn(gameObject, origin, transform.forward, target);
    }

    void FireMine()
    {
        Vector3 dropPos = transform.position - transform.forward * mineDropDistance;
        MineHazard.Spawn(gameObject, dropPos);
    }
}
