using UnityEngine;

public class GlobalGameManager : MonoBehaviour
{
    public static GlobalGameManager Instance;

    public bool Paused = false;
    private int _currentSouls = 0;
    public int CurrentSouls
    {
        get { return _currentSouls; }
        set
        {
            _currentSouls = value;
            HudManager.Instance.DisplaySouls(_currentSouls);
        }
    }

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

    void Update() { }
}
