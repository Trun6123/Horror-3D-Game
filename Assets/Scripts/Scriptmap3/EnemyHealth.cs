using UnityEngine;
using UnityEngine.AI;
public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public static int currentHealth;
    public GameObject npc;
    public AudioSource dieSound;
    public static bool isDead = false;

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        if (currentHealth <= 0)
        {
            Die();
            dieSound.Play();
        }
    }


    private void Die()
    {
        isDead = true;
/*        gameObject.GetComponent<Animator>().SetBool("Death", true);
        npc.GetComponent<CapsuleCollider>().enabled = false;*/
        RagdollActivator ragdoll = GetComponent<RagdollActivator>();
        if (ragdoll != null)
        {   
            ragdoll.ActivateRagdoll();
        }
    }
}
