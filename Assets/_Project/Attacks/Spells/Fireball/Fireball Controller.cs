using UnityEngine;

public class FireballController : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private ProjectileController projectileController;

    void OnTriggerEnter(Collider other)
    {
        Explode();
    }

    private void Explode()
    {
        animator.SetTrigger("Impact");
    }

    private void Destroy()
    {
        GameObject.Destroy(gameObject);
    }

    public void SetTarget(Vector3 target)
    {
        projectileController.SetTarget(target);
    }
}
