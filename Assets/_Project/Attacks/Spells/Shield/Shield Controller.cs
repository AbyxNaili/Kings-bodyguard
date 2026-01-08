using System.Collections;
using UnityEngine;

public class ShieldController : MonoBehaviour
{
    public float baseDuration = 2.0f;
    public float upgradeMultiplier = 1.0f; // TODO for upgrade

    private void Awake()
    {
        CastShield();
    }

    private void Destroy()
    {
        GameObject.Destroy(gameObject);
    }

    public void CastShield()
    {
        float currentDuration = baseDuration * upgradeMultiplier;
        StartCoroutine(HandleShieldRoutine(currentDuration));
    }

    private IEnumerator HandleShieldRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);

        Destroy();
    }
}
