using System;
using System.Collections;
using System.Collections.Generic;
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
    #region Private Values

    // ? Maybe a list, since this won't be large?
    readonly private HashSet<(string name, int id)> ignoredAttackIds = new();

    #endregion
    #region Unity Messages

    public void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<Hitbox>(out var hitbox))
            return;

        if (ignoredAttackIds.Contains((hitbox.AttackData.name, hitbox.AttackData.attackId)))
            return;

        // TODO: register OnHit to the self.Hit event
        OnHit(hitbox);
        Hit(hitbox);
    }

    #endregion
    #region Private Methods

    private void OnHit(Hitbox hitbox)
    {
        StartCoroutine(
            SetIgnoreAttack(
                hitbox.AttackData,
                1.0f // TODO: this should either be a reasonable number or come from somewhere
            )
        );
    }

    private IEnumerator SetIgnoreAttack(AttackData attackData, float delaySeconds)
    {
        var attackFullId = (attackData.name, attackData.attackId);
        ignoredAttackIds.Add(attackFullId);
        yield return new WaitForSeconds(delaySeconds);
        ignoredAttackIds.Remove(attackFullId);
    }

    #endregion
}
