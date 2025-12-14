using UnityEngine;

public class LightningBoltController : MonoBehaviour
{
    private void Destroy()
    {
        GameObject.Destroy(gameObject);
    }
}
