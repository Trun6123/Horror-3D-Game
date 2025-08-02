using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class Man04Follow : MonoBehaviour
{
    public Transform player;  
    public float followDistance = 35f; 
    public float stoppingDistance = 15f; 
    public TextMeshProUGUI npcText;

    private NavMeshAgent man04;
    private Animator man04animator;

    void Start()
    {
        man04 = GetComponent<NavMeshAgent>();
        man04animator = GetComponent<Animator>();
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > stoppingDistance)
        {
            man04.SetDestination(player.position);
            man04animator.SetBool("isWalking", true);  
        }
        else
        {
            man04.SetDestination(transform.position);
            man04animator.SetBool("isWalking", false); 
        }
        CheckPlayerLookingAtNPC();
    }
    void CheckPlayerLookingAtNPC()
    {
        Vector3 directionToNPC = (transform.position - player.position).normalized;
        float dotProduct = Vector3.Dot(player.forward, directionToNPC);

        
        RaycastHit hit;
        bool isObstructed = Physics.Raycast(player.position, directionToNPC, out hit, Vector3.Distance(player.position, transform.position));

        
        if (dotProduct > 0.7f && (!isObstructed || hit.collider.gameObject == gameObject))
        {
            man04animator.SetBool("isLookingAt", true); 
            npcText.gameObject.SetActive(true); 
        }
        else
        {
            man04animator.SetBool("isLookingAt", false);
            npcText.gameObject.SetActive(false);
        }
    }

}