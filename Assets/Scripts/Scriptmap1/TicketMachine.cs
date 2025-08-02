using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TicketMachine : MonoBehaviour
{
    public static bool hasTicket = false;
    public TextMeshProUGUI buyticketText;
    public float detectionDistance = 3f;
    public Transform player;
    public AudioSource buySound;

    void Start()
    {
        buyticketText.gameObject.SetActive(false);
    }

    void Update()
    {
        float distance = Vector3.Distance(player.position, transform.position);
        if (distance <= detectionDistance)
        {
            buyticketText.gameObject.SetActive(true);
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("You have ticket!");
                hasTicket = true;
                buySound.Play();
                buyticketText.gameObject.SetActive(false);
            }
        }
        else
        {
            buyticketText.gameObject.SetActive(false);
        }
    }
}
