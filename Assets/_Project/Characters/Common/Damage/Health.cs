using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    #region Editor

    [SerializeField]
    [Min(0)]
    private int maxHealth;

    #endregion
    #region Events

    /// <summary>
    /// Raised any time health reaches 0.
    /// </summary>
    public event Action Died = () => { };

    /// <summary>
    /// Raised any time the health changes for any reason. <br/>
    /// Provides the delta as an event parameter.
    /// </summary>
    public event Action<int> HealthChanged = (_) => { };

    #endregion
    #region Private Values

    // ======================
    // >>> Private values <<<
    // ======================
    private int _currentHealth;
    public int CurrentHealth
    {
        get => _currentHealth;
        private set
        {
            int rawDelta = value - _currentHealth;
            int delta = Math.Clamp(rawDelta, 0, (int)maxHealth);

            if (delta == 0)
                return;

            _currentHealth += delta;

            HealthChanged(delta);
            if (value <= 0)
                Died();
        }
    }

    #endregion
    #region Unity Messages

    // ======================
    // >>> Unity Messages <<<
    // ======================
    public void Awake()
    {
        Restore();
    }

    #endregion
    #region Public Methods

    // ======================
    // >>> Public Methods <<<
    // ======================

    /// <summary>
    /// Restore health to full.
    /// </summary>
    public void Restore()
    {
        CurrentHealth = maxHealth;
    }

    /// <summary>
    /// Reduce health by the specified (non-negative) amount.
    /// <i>Can't reduce beyond zero.</i>
    /// </summary>
    public void Damage(int amount)
    {
        CurrentHealth -= Math.Max(0, amount);
    }

    /// <summary>
    /// Increase health by the specified (non-negative) amount. <br/>
    /// <i>Can't increase beyond the maximum.</i>
    /// </summary>
    public void Heal(int amount)
    {
        CurrentHealth += Math.Max(0, amount);
    }

    #endregion
}
