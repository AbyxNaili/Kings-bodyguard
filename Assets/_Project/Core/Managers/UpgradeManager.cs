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
        { UpgradeType.AttackDamage, new Upgrade(1f, 0.2f) },
        { UpgradeType.AttackSpeed, new Upgrade(1f, -0.1f) },
        { UpgradeType.AbilityDamage, new Upgrade(1f, 0.2f) },
        { UpgradeType.AbilitySpeed, new Upgrade(1f, -0.1f) },
        { UpgradeType.MaxHealth, new Upgrade(1f, 0.2f) }, // TODO implement
        { UpgradeType.DashCooldown, new Upgrade(1f, 0.2f) },
    };

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool TryIncreaseUpgrade(UpgradeType upgradeType)
    {
        var upgrade = _upgrades[upgradeType];
        if (upgrade.UpgradeLevel < MaxUpgrades)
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
