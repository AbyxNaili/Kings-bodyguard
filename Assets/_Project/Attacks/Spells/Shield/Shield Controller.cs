using UnityEngine;

public class ShieldController : MonoBehaviour
{
    private void Destroy()
    {
        GameObject.Destroy(gameObject);
    }
}
