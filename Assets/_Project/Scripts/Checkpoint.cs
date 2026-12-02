using UnityEngine;

// A trigger across the road. Index 0 is the start/finish line; 1, 2, 3... follow in driving order.
// LapTimer only counts a lap when the checkpoints are passed in this order.
[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    public int index;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }
}
