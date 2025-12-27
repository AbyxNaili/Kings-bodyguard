using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MusicState
{
    Casual,
    Battle,
}

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Playlists")]
    public List<AudioClip> casualPlaylist;
    public List<AudioClip> battlePlaylist;

    [Header("Settings")]
    public AudioSource audioSource;
    public float transitionTime = 1.5f;
    public float maxVolume = 0.7f; // Adjust to your preferred mix level

    private List<AudioClip> currentPlaylist;
    private int currentTrackIndex = 0;
    public MusicState currentState;
    private Coroutine transitionCoroutine;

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

    void Start()
    {
        // Start with Casual music
        currentState = MusicState.Casual;
        currentPlaylist = casualPlaylist;

        if (currentPlaylist.Count > 0)
        {
            audioSource.clip = currentPlaylist[0];
            audioSource.volume = maxVolume;
            audioSource.Play();
        }
    }

    void Update()
    {
        // Auto-play next song in the current playlist
        if (!audioSource.isPlaying && transitionCoroutine == null)
        {
            PlayNextTrack();
        }
    }

    // --- Public Methods to Call from Other Scripts ---

    public void SwitchToBattle() => StartStateTransition(MusicState.Battle);

    public void SwitchToCasual() => StartStateTransition(MusicState.Casual);

    private void StartStateTransition(MusicState newState)
    {
        // Don't restart if we are already in that state
        if (newState == currentState)
            return;

        currentState = newState;

        // Stop any active transition and start a new one
        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);
        transitionCoroutine = StartCoroutine(TransitionRoutine());
    }

    private IEnumerator TransitionRoutine()
    {
        // 1. Fade Out
        yield return StartCoroutine(FadeVolume(0));

        // 2. Switch Playlist Logic
        currentPlaylist = (currentState == MusicState.Battle) ? battlePlaylist : casualPlaylist;
        currentTrackIndex = 0; // Start at the beginning of the new playlist

        if (currentPlaylist.Count > 0)
        {
            audioSource.clip = currentPlaylist[currentTrackIndex];
            audioSource.Play();
            // 3. Fade In
            yield return StartCoroutine(FadeVolume(maxVolume));
        }

        transitionCoroutine = null;
    }

    private void PlayNextTrack()
    {
        if (currentPlaylist.Count == 0)
            return;

        currentTrackIndex = (currentTrackIndex + 1) % currentPlaylist.Count;
        audioSource.clip = currentPlaylist[currentTrackIndex];
        audioSource.Play();
    }

    private IEnumerator FadeVolume(float targetVolume)
    {
        float startVolume = audioSource.volume;
        float timer = 0;

        while (timer < transitionTime)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, timer / transitionTime);
            yield return null;
        }
        audioSource.volume = targetVolume;
    }
}
