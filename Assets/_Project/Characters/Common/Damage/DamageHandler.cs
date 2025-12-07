using UnityEngine;

public class DamageHandler : MonoBehaviour
{
    #region Editor

    // ! TODO: this could be a list
    [SerializeField]
    [Tooltip("The hurtbox that registers collisions for this damage handler.")]
    private Hurtbox hurtbox;

    [SerializeField]
    [Tooltip("Health to deal damage to.")]
    private Health health;

    #endregion
    #region Unity Messages

    public void Start()
    {
        if (hurtbox != null)
            hurtbox.Hit += OnHit;
        else
            Debug.LogWarning("No hurtbox assigned!");

        if (health == null)
            Debug.LogWarning("No health component assigned!");
    }

    #endregion
    #region Private Methods

    private void OnHit(Hitbox hitbox)
    {
        // ! TODO: invulnerability checks, damage mitigation/resistance checks, etc.
        // ! TODO: knockback?
        health.Damage(hitbox.AttackData.damage);
    }

    #endregion
}
