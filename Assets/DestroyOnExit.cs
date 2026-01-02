using UnityEngine;

public class DestroyOnExit : StateMachineBehaviour
{
    // This fires automatically when the state machine finishes the animation
    override public void OnStateEnter(
        Animator animator,
        AnimatorStateInfo stateInfo,
        int layerIndex
    )
    {
        // Destroy the parent GameObject (the Fireball)
        Destroy(animator.gameObject, stateInfo.length);
    }
}
