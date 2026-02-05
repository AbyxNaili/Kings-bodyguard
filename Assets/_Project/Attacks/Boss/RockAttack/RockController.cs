using UnityEngine;

public class RockController : MonoBehaviour
{
    [SerializeField]
    private Transform controlledTransform;

    [SerializeField]
    private DamageSource damageSource;

    [SerializeField]
    private float speed;

    [SerializeField]
    private Hitbox _hitbox;

    [SerializeField]
    private GameObject particlePrefab;

    void OnEnable()
    {
        _hitbox.Hit += (_) => Destroy(gameObject);
    }

    void OnDisable()
    {
        _hitbox.Hit -= (_) => Destroy(gameObject);
    }

    void Update()
    {
        PerformForwardMotion();
    }

    public void SetTarget(Vector3 target)
    {
        RotateTowardsTarget(target);
    }

    private void PerformForwardMotion()
    {
        controlledTransform.Translate(speed * Time.deltaTime * Vector3.forward);
    }

    private void RotateTowardsTarget(Vector3 target)
    {
        controlledTransform.LookAt(target, Vector3.up);
    }

    private void OnDestroy()
    {
        Instantiate(particlePrefab, controlledTransform.position, Quaternion.identity);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<Hurtbox>(out var hurtbox))
        {
            damageSource.OnHit();
            Destroy(gameObject);
        }
    }
}
