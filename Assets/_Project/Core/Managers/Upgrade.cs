public class Upgrade
{
    private float _upgradeStep;
    private int _basePrice;
    private int _baseCoef;

    public float UpgradeValue;
    public int UpgradeLevel = 0;
    public int UpgradePrice => _basePrice * (1 + (int)(UpgradeLevel * 0.1));

    public Upgrade(float baseCoef, float upgradeStep, int basePrice)
    {
        UpgradeValue = baseCoef;
        _basePrice = basePrice;
        _upgradeStep = upgradeStep;
    }

    public void IncreaseUpgrade()
    {
        GlobalGameManager.Instance.CurrentSouls -= UpgradePrice;
        UpgradeValue += _upgradeStep;
        UpgradeLevel++;
    }

    public void ResetUpgrade()
    {
        UpgradeValue = _baseCoef;
        UpgradeLevel = 0;
    }
}
