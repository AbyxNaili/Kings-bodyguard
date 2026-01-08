using System.Collections;
using UnityEngine;

public class ShieldController : MonoBehaviour
{
    private DamageHandler _damageHandler;
    private Hurtbox _hurtbox;

    public float baseDuration = 10.0f;
    public float upgradeMultiplier = 1.0f; // TODO for upgrade

    public void Initialize(DamageHandler damageHandler, Hurtbox hurtbox)
    {
        _damageHandler = damageHandler;
        _hurtbox = hurtbox;
        _hurtbox.Hit += OnHit;
        CastShield();
    }

    private void Destroy()
    {
        _hurtbox.Hit -= OnHit;
        _damageHandler.Invincible = false;
        Destroy(this.gameObject);
    }

    public void CastShield()
    {
        float currentDuration = baseDuration * upgradeMultiplier;
        StartCoroutine(HandleShieldRoutine(currentDuration));
    }

    private IEnumerator HandleShieldRoutine(float duration)
    {
        _damageHandler.Invincible = true;
        yield return new WaitForSeconds(duration);

        _damageHandler.Invincible = false;
        Destroy();
    }

    private void OnHit(Hitbox hitbox)
    {
        Destroy();
    }
}
