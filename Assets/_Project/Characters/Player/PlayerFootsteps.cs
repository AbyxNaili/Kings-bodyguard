using System.Collections.Generic;
using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Setup")]
    public AudioSource footstepSource;
    public List<AudioClip> stepClips;

    [Header("Timing")]
    public float timeBetweenSteps = 0.5f;
    private float stepTimer;

    [Header("Randomization")]
    [Range(0.8f, 1.2f)]
    public float minPitch = 0.95f;

    [Range(0.8f, 1.2f)]
    public float maxPitch = 1.05f;

    // Call this from your Movement Script
    public void PlayFootsteps(bool isMoving)
    {
        if (!isMoving)
        {
            stepTimer = 0; // Reset timer so footsteps start instantly when moving again
            return;
        }

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0)
        {
            PlayRandomStep();
            stepTimer = timeBetweenSteps;
        }
    }

    private void PlayRandomStep()
    {
        if (stepClips.Count == 0)
            return;

        // 1. Pick a random clip
        int randomIndex = Random.Range(0, stepClips.Count);
        AudioClip clip = stepClips[randomIndex];

        // 2. Randomize pitch slightly (makes it sound more organic)
        footstepSource.pitch = Random.Range(minPitch, maxPitch);

        // 3. Play the sound once
        footstepSource.PlayOneShot(clip);
    }
}
