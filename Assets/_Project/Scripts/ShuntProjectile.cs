using UnityEngine;

// Homing energy projectile fired by the Shunt power-up.
// Locks onto a racer ahead, steers toward them at high speed, and deals damage + spin-out on hit.
public class ShuntProjectile : MonoBehaviour
{
    public GameObject owner;
    public CarHealth target;
    public float speed = 55f;
    public float turnRate = 260f;
    public float damage = 30f;
    public float spinOutDuration = 0.9f;
    public float lifetime = 4f;
    public float hitRadius = 2.2f;

    float age;
    Material runtimeMat;

    public static ShuntProjectile Spawn(GameObject owner, Vector3 origin, Vector3 forward, CarHealth target)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "ShuntProjectile";
        go.transform.position = origin;
        Vector3 flatFwd = forward;
        flatFwd.y = 0f;
        if (flatFwd.sqrMagnitude < 0.0001f)
        {
            flatFwd = Vector3.forward;
        }
        go.transform.rotation = Quaternion.LookRotation(flatFwd.normalized, Vector3.up);
        go.transform.localScale = new Vector3(0.8f, 0.8f, 1.8f);

        var col = go.GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        var mr = go.GetComponent<MeshRenderer>();
        var mat = PowerUpInfo.CreateRuntimeMaterial(PowerUpInfo.ColorFor(PowerUpType.Shunt));
        if (mr != null)
        {
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        var proj = go.AddComponent<ShuntProjectile>();
        proj.owner = owner;
        proj.target = target;
        proj.runtimeMat = mat;
        return proj;
    }

    void OnDestroy()
    {
        if (runtimeMat != null)
        {
            Destroy(runtimeMat);
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        age += dt;
        if (age >= lifetime)
        {
            Destroy(gameObject);
            return;
        }

        // Home toward target if alive and not wrecked.
        if (target != null && !target.IsWrecked)
        {
            Vector3 toTarget = (target.transform.position + Vector3.up * 0.8f) - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude > 0.01f)
            {
                Quaternion desired = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, turnRate * dt);
            }
        }

        Vector3 step = transform.forward * (speed * dt);

        // Raycast ahead so fast movement never tunnels through barriers or cars.
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, step.magnitude + 0.6f, ~0, QueryTriggerInteraction.Ignore))
        {
            var carHealth = hit.collider.GetComponentInParent<CarHealth>();
            if (carHealth != null)
            {
                if (carHealth.gameObject != owner)
                {
                    HitCar(carHealth);
                    return;
                }
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        transform.position += step;

        // Proximity check against locked target for reliable arcade hit feel.
        if (target != null && !target.IsWrecked && target.gameObject != owner)
        {
            Vector3 delta = target.transform.position - transform.position;
            delta.y = 0f;
            if (delta.sqrMagnitude <= hitRadius * hitRadius)
            {
                HitCar(target);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        var carHealth = other.GetComponentInParent<CarHealth>();
        if (carHealth != null && carHealth.gameObject != owner)
        {
            HitCar(carHealth);
        }
    }

    void HitCar(CarHealth victim)
    {
        victim.TakeDamage(damage, owner, triggerSpinOut: true, spinDuration: spinOutDuration);
        Destroy(gameObject);
    }
}
