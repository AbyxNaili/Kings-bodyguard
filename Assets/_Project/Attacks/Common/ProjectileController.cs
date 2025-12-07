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
        animator.SetTrigger("Impact");
    }
}
