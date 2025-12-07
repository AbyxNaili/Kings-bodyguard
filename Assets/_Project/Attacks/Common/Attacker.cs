using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Attacker : MonoBehaviour
{
    #region Editor

    [SerializeField]
    private AttackData baseAttackData;

    [SerializeField]
    [Tooltip("The orchestrating animator.")]
    private Animator animator;

    #endregion
    #region Private Values

    public AttackData CurrentAttackData { get; private set; }

    #endregion
    #region Public Methods

    public void Attack()
    {
        // Create a new attack instance
        var newOffset = CurrentAttackData.attackId + 1;
        CurrentAttackData = Instantiate(baseAttackData);
        CurrentAttackData.attackId = newOffset;

        // Start playing the orchestrating animation
        // TODO: this is a little bit buggy at the moment
        animator.SetTrigger("Attack");
    }

    #endregion
}
