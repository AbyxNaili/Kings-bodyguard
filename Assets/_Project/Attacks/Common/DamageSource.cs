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

    #endregion
    #region Private Values

    public AttackData CurrentAttackData { get; private set; }

    #endregion
    #region Unity Messages

    public void OnEnable()
    {
        // Create a new attack instance
        CurrentAttackData = Instantiate(baseAttackData);
        CurrentAttackData.attackId = attackIdOffset;

        // Update the global offset
        attackIdOffset++;
    }

    #endregion
}
