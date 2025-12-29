using UnityEngine;

public class SpellHud : MonoBehaviour
{
	[SerializeField]
	private RectTransform SpellBackground;
	private float castMax = 1;
	private float castCurr = 0;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		SetFillLevel(castCurr / castMax);
	}

	// Update is called once per frame
	void Update()
	{
		if (castCurr == 0)
			return;
		castCurr -= Time.deltaTime;
		castCurr = Mathf.Max(castCurr, 0);
		SetFillLevel(castCurr / castMax);
	}

	public void Cast(float cd)
	{
		castCurr = cd;
		castMax = cd;
		SetFillLevel(1);
	}

	public bool IsAvailable() => castCurr == 0;

	// Sets the new percentage of the health bar fill 
	public void SetFillLevel(float newFilLevel)
	{
		SpellBackground.localScale = new Vector3(Mathf.Clamp(newFilLevel / 1.0f, 0.0f, 1.0f), 1.0f, 1.0f);
	}
}
