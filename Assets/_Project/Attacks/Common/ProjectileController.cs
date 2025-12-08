using System;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private float speed;

    void Update()
    {
        transform.Translate(speed * Time.deltaTime * Vector3.forward);
    }

    void OnTriggerEnter(Collider collider)
    {
        // TODO: trigger an external function / an event, instead of directly interfacing with the animator
        animator.SetTrigger("Impact");
    }
}
