using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TicketGate : MonoBehaviour
{
    public TextMeshProUGUI textGate;
    public GameObject theTrain;
    public AudioSource trainsound;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CheckTicket(collision);
            Invoke("HideText", 1.5f);
        }
    }

    void CheckTicket(Collision player)
    {
        if (TicketMachine.hasTicket)
        {
            Debug.Log("Bạn có vé, cổng mở!");
            Destroy(GetComponent<BoxCollider>());
            textGate.gameObject.SetActive(false);
            theTrain.GetComponent<Animation>().Play("trainanim");
            trainsound.Play();
        }
        else
        {
            Debug.Log("Bạn chưa có vé!");
            textGate.gameObject.SetActive(true);
        }
    }

    void HideText()
    {
        textGate.gameObject.SetActive(false);
    }

}

