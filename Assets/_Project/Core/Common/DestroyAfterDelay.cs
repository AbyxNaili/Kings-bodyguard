using UnityEngine;

public class DestroyAfterDelay : MonoBehaviour
{
    [Tooltip("Time in seconds before the object is destroyed.")]
    public float delay = 2.0f;

    void Start()
    {
        // This schedules the destruction of the GameObject (and children)
        // automatically when the script starts.
        Destroy(gameObject, delay);
    }
}
