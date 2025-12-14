using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    [SerializeField]
    private Transform controlledTransform;

    [SerializeField]
    private ProjectileType projectileType;

    [SerializeField]
    private float speed;

    private Vector3 target;

    void Update()
    {
        if (projectileType == ProjectileType.Forward)
            PerformForwardMotion();

        if (projectileType == ProjectileType.Target)
            PerformTargetMotion(target);
    }

    public void SetTarget(Vector3 target)
    {
        this.target = target;
        RotateTowardsTarget(target);
    }

    private void PerformForwardMotion()
    {
        controlledTransform.Translate(speed * Time.deltaTime * Vector3.forward);
    }

    private void PerformTargetMotion(Vector3 target)
    {
        if (target == null)
        {
            Debug.LogWarning("A projectile tried to perform target motion without a target!");
            return;
        }

        controlledTransform.LookAt(target, Vector3.up);
        PerformForwardMotion();
    }

    private void RotateTowardsTarget(Vector3 target)
    {
        controlledTransform.LookAt(target, Vector3.up);
    }
}

public enum ProjectileType
{
    /// <summary>
    /// Linear forward motion unaffected by external forces.
    /// </summary>
    Forward,

    /// <summary>
    /// Linear motion towards a target, unaffected by external forces.
    /// Also rotates towards the target.
    /// </summary>
    Target,
}
