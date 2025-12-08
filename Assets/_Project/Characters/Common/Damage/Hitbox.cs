using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Hitbox : MonoBehaviour
{
    #region Editor

    // ! TODO: this should come from a weapon/spell/other component, not from the hitbox itself!
    [SerializeField]
    [Min(0)]
    private int damage;
    public int Damage => damage;

    #endregion
    #region Events

    /// <summary>
    /// Raised when this hitbox collider enters a hurtbox.
    /// Provides the causing hurtbox as an event parameter.
    /// </summary>
    public event Action<Hurtbox> Hit = (_) => { };

    #endregion
    #region Unity Messages

    public void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<Hurtbox>(out var hurtbox))
            return;

        Hit(hurtbox);
    }

    #endregion
}
