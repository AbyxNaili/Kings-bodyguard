using UnityEngine;

public class ExitPoint : MonoBehaviour
{
	[SerializeField]
	private string nextSceneName;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			GameSceneManager.Instance.LoadScene(nextSceneName);
		}
	}
}
