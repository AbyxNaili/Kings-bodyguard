using System.Collections.Generic;
using UnityEngine;

public enum UpgradeType
{
    AttackDamage,
    AttackSpeed,
    AbilityDamage,
    AbilitySpeed,
    MaxHealth,
    DashCooldown,
}

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;
    public const int MaxUpgrades = 5;

    private Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>()
    {
        { UpgradeType.AttackDamage, new Upgrade(1f, 0.2f, 20) },
        { UpgradeType.AttackSpeed, new Upgrade(1f, -0.1f, 20) },
        { UpgradeType.AbilityDamage, new Upgrade(1f, 0.2f, 20) },
        { UpgradeType.AbilitySpeed, new Upgrade(1f, -0.1f, 20) },
        { UpgradeType.MaxHealth, new Upgrade(1f, 0.2f, 20) }, // TODO implement
        { UpgradeType.DashCooldown, new Upgrade(1f, 0.2f, 20) },
    };

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ResetUpgrades()
    {
        foreach (var upgrade in _upgrades.Values)
        {
            upgrade.ResetUpgrade();
        }
    }

    public bool TryIncreaseUpgrade(UpgradeType upgradeType)
    {
        var upgrade = _upgrades[upgradeType];
        if (
            upgrade.UpgradeLevel < MaxUpgrades
            && upgrade.UpgradePrice >= GlobalGameManager.Instance.CurrentSouls
        )
        {
            upgrade.IncreaseUpgrade();
            return true;
        }
        return false;
    }

    public float GetUpgradeCoeficient(UpgradeType upgradeType)
    {
        return _upgrades[upgradeType].UpgradeValue;
    }
}
