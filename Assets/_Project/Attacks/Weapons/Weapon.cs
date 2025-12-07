using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Weapon : MonoBehaviour
{
    #region Editor

    [SerializeField]
    private AttackData baseAttackData;
    public AttackData BaseAttackData => baseAttackData;

    [SerializeField]
    private Hitbox[] hitboxes;

    #endregion
    #region Components

    private Animator animator;

    #endregion
    #region Private Values

    int attackIdOffset = 0;

    #endregion
    #region Unity Messages

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    #endregion
    #region Public Methods

    public void Attack()
    {
        // Create a new attack instance
        var activeAttackData = Instantiate(baseAttackData);
        activeAttackData.attackId = attackIdOffset;
        attackIdOffset += 1;

        // Update hitboxes to reflect this new current instance
        UpdateHitboxData(activeAttackData);

        // TODO: start playing the animation
    }

    #endregion
    #region Private Methods

    public void UpdateHitboxData(AttackData activeAttackData)
    {
        foreach (var hitbox in GetComponentsInChildren<Hitbox>())
            hitbox.SetAttackData(activeAttackData);
    }

    #endregion
}
