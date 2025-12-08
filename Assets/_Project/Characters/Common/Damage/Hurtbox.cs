using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Hurtbox : MonoBehaviour
{
    #region Events

    /// <summary>
    /// Raised when a hitbox collider enters this hurtbox.
    /// Provides the causing hitbox as an event parameter.
    /// </summary>
    public event Action<Hitbox> Hit = (_) => { };

    #endregion
    #region Unity Messages

    public void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<Hitbox>(out var hitbox))
            return;

        Hit(hitbox);
    }

    #endregion
}
