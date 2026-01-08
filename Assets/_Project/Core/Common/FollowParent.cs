using UnityEngine;

public class FollowParent : MonoBehaviour
{
    private Transform _targetToFollow;

    public void Initialize(Transform targetTransform)
    {
        _targetToFollow = targetTransform;
    }

    void LateUpdate()
    {
        if (_targetToFollow == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = _targetToFollow.position + new Vector3(0, 1, 0);
    }
}
