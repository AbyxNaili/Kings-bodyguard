using UnityEngine;

[CreateAssetMenu(fileName = "Attack Data", menuName = "Scriptable Objects/AttackData")]
public class AttackData : ScriptableObject
{
    #region Editor

    [Min(0)]
    public int damage;

    [Min(0)]
    [Range(0, 1)]
    public float knockback;

    public AttackType attackType;

    [Header("Audio")]
    public AudioClip swingSound;
    public AudioClip hitSound;

    [Tooltip("Used to differentiate different attacks for invulnerability frame purposes.")]
    public string attackName;

    // Set in runtime. Useful for ignoring subsequent hits of the same attack on the same enemy.
    [HideInInspector]
    public int attackId = 0;

    #endregion
}

public enum AttackType
{
    PlayerAttack,
    PlayerAbility,
    EnemyAttack,
    EnemyAbility,
}
