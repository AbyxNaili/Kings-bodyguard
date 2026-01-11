public class Upgrade
{
    private float _upgradeStep;

    public float UpgradeValue;
    public int UpgradeLevel = 0;

    public Upgrade(float baseCoef, float upgradeStep)
    {
        UpgradeValue = baseCoef;
        _upgradeStep = upgradeStep;
    }

    public void IncreaseUpgrade()
    {
        UpgradeValue += _upgradeStep;
        UpgradeLevel++;
    }
}
