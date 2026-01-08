using UnityEngine;

public class DamageSource : MonoBehaviour
{
    #region Static

    // Every newly enabled instance of any damage source uses a new id, and therefore, its own invulnerability window.
    private static int attackIdOffset = 0;

    #endregion
    #region Editor

    [SerializeField]
    private AttackData baseAttackData;
    public AttackData BaseAttackData => baseAttackData;

    [Header("Audio Source")]
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField, Range(0.1f, 2f)]
    private float originalPitch = 1.0f;

    [SerializeField, Range(0.1f, 2f)]
    private float originalVolume = 1.0f;

    [Header("Sound Variation")]
    [SerializeField]
    private bool variateSwingSound;

    [SerializeField, Range(0.1f, 2f)]
    private float minPitch = 0.85f;

    [SerializeField, Range(0.1f, 2f)]
    private float maxPitch = 1.15f;

    [SerializeField, Range(0f, 1f)]
    private float minVolume = 0.8f;

    [SerializeField, Range(0f, 1f)]
    private float maxVolume = 1.0f;

    #endregion
    #region Private Values

    public AttackData CurrentAttackData { get; private set; }
    private bool hasHit;

    #endregion
    #region Unity Messages

    public void OnEnable()
    {
        audioSource.volume = originalVolume;
        audioSource.pitch = originalPitch;

        // Create a new attack instance
        CurrentAttackData = Instantiate(baseAttackData);
        CurrentAttackData.attackId = attackIdOffset;

        // Update the global offset
        attackIdOffset++;

        hasHit = false;
        if (audioSource != null && baseAttackData.swingSound != null)
        {
            if (variateSwingSound)
            {
                audioSource.volume = Random.Range(minVolume, maxVolume);
                audioSource.pitch = Random.Range(minPitch, maxPitch);
                audioSource.PlayOneShot(baseAttackData.swingSound);
                //audioSource.volume = originalVolume;
                //audioSource.pitch = originalPitch;
            }
            else
            {
                audioSource.PlayOneShot(baseAttackData.swingSound);
            }
        }
    }

    #endregion
    #region Public Methods

    public void OnHit()
    {
        if (hasHit)
            return;

        hasHit = true;
        if (baseAttackData.hitSound != null)
        {
            AudioSource.PlayClipAtPoint(baseAttackData.hitSound, transform.position);
        }
    }

    #endregion
}
