using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Hitbox : MonoBehaviour
{
    #region Editor
    [SerializeField]
    private DamageSource damageSource;
    #endregion
    #region Events

    /// <summary>
    /// Raised when this hitbox collider enters a hurtbox.
    /// Provides the causing hurtbox as an event parameter.
    /// </summary>
    public event Action<Hurtbox> Hit = (_) => { };

    #endregion
    #region Private Values

    public AttackData AttackData { get; private set; }

    #endregion
    #region Unity Messages

    public void OnEnable()
    {
        if (damageSource == null)
        {
            Debug.LogError(
                "Hitbox without an attacker parent was enabled! Unable to get attack data."
            );
        }
        else
        {
            AttackData = damageSource.CurrentAttackData;
            if (AttackData == null)
                AttackData = damageSource.BaseAttackData;
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<Hurtbox>(out var hurtbox))
            return;

        if (damageSource != null)
        {
            damageSource.OnHit();
        }

        // TODO: only call this if the hit actually goes through?
        // It is confusing to have 2 different components register hits
        Hit(hurtbox);
    }

    #endregion
    #region Public Methods

    public void SetAttackData(AttackData attackData)
    {
        AttackData = attackData;
    }

    #endregion
}
