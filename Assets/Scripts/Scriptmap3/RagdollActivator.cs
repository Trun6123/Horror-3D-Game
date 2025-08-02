using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RagdollActivator : MonoBehaviour
{
    private Rigidbody[] rigidbodies;
    private Collider[] colliders;
    private Animator animator;
    private CapsuleCollider capsuleCollider;

    void Awake()
    {
        rigidbodies = GetComponentsInChildren<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();

        animator = GetComponent<Animator>();
        capsuleCollider = GetComponent<CapsuleCollider>();

        SetRagdollState(false);
    }

    public void ActivateRagdoll()
    {
        if (animator != null)
            animator.enabled = false;

        if (capsuleCollider != null)
            capsuleCollider.enabled = false;
        SetRagdollState(true);
    }

    private void SetRagdollState(bool state)
    {
        foreach (var rb in rigidbodies)
        {
            rb.isKinematic = !state;
        }

        foreach (var col in colliders)
        {
            if (col != capsuleCollider) 
            {
                col.enabled = state;
            }
        }
    }
}
