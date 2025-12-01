using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Hitbox : MonoBehaviour
{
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
