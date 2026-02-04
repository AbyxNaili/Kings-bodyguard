using TMPro;
using UnityEngine;

public class HudManager : MonoBehaviour
{
	public static HudManager Instance { get; private set; }
	[SerializeField]
	private GameObject playing;
	[SerializeField]
	private GameObject upgrade;

	[SerializeField]
	private TextMeshProUGUI upgradeSouls;
	[SerializeField]
	private TextMeshProUGUI gameSouls;

	private void Awake()
	{
		// Check, if we do not have any instance yet.    
		if (Instance == null)
		{
			// 'this' is the first instance created => save it.
			Instance = this;

			// We want to keep the UI always present
			DontDestroyOnLoad(gameObject);
		}
		else if (Instance != this)
		{
			// Destroy 'this' object as there exist another instance
			Destroy(this.gameObject);
		}
	}

	public void SwitchPlaying()
	{
		playing.SetActive(true);
		upgrade.SetActive(false);
		GameSceneManager.Instance.Restart();
	}

	public void SwitchUpgrade()
	{
		upgrade.SetActive(true);
		playing.SetActive(false);
	}

	public void UpgradeAttackDamage()
	{
		UpgradeManager.Instance.TryIncreaseUpgrade(UpgradeType.AttackDamage);
	}

	public void UpgradeSpellDamage()
	{
		UpgradeManager.Instance.TryIncreaseUpgrade(UpgradeType.AbilityDamage);
	}

	public void UpgradeHealth()
	{
		UpgradeManager.Instance.TryIncreaseUpgrade(UpgradeType.MaxHealth);
	}

	public void UpgradeAttackSpeed()
	{
		UpgradeManager.Instance.TryIncreaseUpgrade(UpgradeType.AttackSpeed);
	}

	public void UpgradeAbilitySpeed()
	{
		UpgradeManager.Instance.TryIncreaseUpgrade(UpgradeType.AbilitySpeed);
	}

	public void UpgradeDash()
	{
		UpgradeManager.Instance.TryIncreaseUpgrade(UpgradeType.DashCooldown);
	}

	public void DisplaySouls(int newSoulCount)
	{
		upgradeSouls.text = newSoulCount.ToString();
		gameSouls.text += newSoulCount.ToString();
	}
}
