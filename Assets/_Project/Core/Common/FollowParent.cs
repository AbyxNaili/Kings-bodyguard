using UnityEngine;

public class FollowParent : MonoBehaviour
{
    public void Initialize(Transform parentTransform)
    {
        transform.SetParent(parentTransform);
        //transform.localPosition = Vector3.zero; // Center on player
        transform.localRotation = Quaternion.identity;
    }
}
