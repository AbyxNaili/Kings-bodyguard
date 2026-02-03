using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance;

    [Header("Transition Settings")]
    [SerializeField]
    private CanvasGroup faderCanvasGroup;

    [SerializeField]
    private float fadeDuration = 1f;

    private void Start()
    {
        faderCanvasGroup.alpha = 1;

        // Start fading to clear
        StartCoroutine(Fade(0));
    }

    private void Awake()
    {
        // Setup Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Call this from your Exit Trigger: GameSceneManager.Instance.LoadNextLevel();
    /// </summary>
    public void LoadNextLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            StartCoroutine(LoadSceneRoutine(nextIndex));
        }
        else
        {
            Debug.LogWarning("No more scenes in Build Settings!");
        }
    }

    /// <summary>
    /// Call this for specific scenes (like "MainMenu"): GameSceneManager.Instance.LoadScene("MainMenu");
    /// </summary>
    public void Restart()
    {
        StartCoroutine(LoadSceneRoutine(0));
    }

    /// <summary>
    /// Call this for specific scenes (like "MainMenu"): GameSceneManager.Instance.LoadScene("MainMenu");
    /// </summary>
    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    // Logic for loading by Index
    private IEnumerator LoadSceneRoutine(int index)
    {
        yield return StartCoroutine(Fade(1)); // Fade to Black
        yield return SceneManager.LoadSceneAsync(index); // Load Scene

        GlobalGameManager.Instance.Paused = false;
        if (SceneManager.GetActiveScene().name == "throne room")
        {
            MusicManager.Instance.SwitchToBattle();
        }
        else
        {
            MusicManager.Instance.SwitchToCasual();
        }

        yield return StartCoroutine(Fade(0)); // Fade to Clear
    }

    // Overload logic for loading by Name
    private IEnumerator LoadSceneRoutine(string name)
    {
        yield return StartCoroutine(Fade(1));
        yield return SceneManager.LoadSceneAsync(name);

        GlobalGameManager.Instance.Paused = false;
        if (SceneManager.GetActiveScene().name == "throne room")
        {
            MusicManager.Instance.SwitchToBattle();
        }
        else
        {
            MusicManager.Instance.SwitchToCasual();
        }

        yield return StartCoroutine(Fade(0));
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = faderCanvasGroup.alpha;
        float timer = 0;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            faderCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / fadeDuration);
            yield return null;
        }

        faderCanvasGroup.alpha = targetAlpha;
    }
}
