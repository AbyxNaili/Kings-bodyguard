using UnityEngine;

public static class GameBootstrapper
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Initialize()
    {
        GameObject prefab = Resources.Load<GameObject>("GlobalManagers");

        if (prefab != null)
        {
            GameObject instance = Object.Instantiate(prefab);

            // This is the magic line that keeps the whole hierarchy alive
            Object.DontDestroyOnLoad(instance);
        }
    }
}
