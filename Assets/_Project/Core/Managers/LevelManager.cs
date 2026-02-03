using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public int PlayerHealth { get; private set; } = 100;
    public int PlayerMaxHealth { get; private set; } = 100;

    [Header("Level State")]
    private int enemyCount;
    private GameObject exitTrigger;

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

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;

    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 1. Reset/Count enemies
        enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;

        // 2. Find the Exit with a tag
        exitTrigger = GameObject.FindWithTag("ExitTrigger");

        // 3. Hide the exit at the start (if it exists)
        if (exitTrigger != null)
        {
            exitTrigger.SetActive(false);
        }

        Debug.Log($"Level {scene.name} loaded. Enemies found: {enemyCount}");
    }

    public void EnemyKilled()
    {
        enemyCount--;

        if (enemyCount <= 0)
        {
            UnlockExit();
        }
    }

    public void Reset()
    {
        PlayerHealth = PlayerMaxHealth;
    }

    void UnlockExit()
    {
        if (exitTrigger != null)
        {
            exitTrigger.SetActive(true);

            // If the exit has an animator (e.g., doors opening)
            if (exitTrigger.TryGetComponent(out Animator anim))
            {
                anim.SetTrigger("Open");
            }
            Debug.Log("Level Clear! Exit is open.");
        }
        else
        {
            Debug.LogWarning("No exit trigger found in the scene to unlock.");
        }
        var playerHealth = GameObject.FindWithTag("Player").GetComponent<Health>();
        PlayerMaxHealth = playerHealth.MaxHealth;
        PlayerHealth = playerHealth.CurrentHealth;
    }
}
