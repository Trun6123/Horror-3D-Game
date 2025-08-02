using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Doors : MonoBehaviour
{
    public Animator door;
    public GameObject openText;
    public AudioSource doorSound;

    private bool inReach;
    private bool isDoorOpen = false; 

    void Start()
    {
        inReach = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            inReach = true;
            openText.SetActive(true);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            inReach = false;
            openText.SetActive(false);
        }
    }

    void Update()
    {
        if (inReach && Input.GetKeyDown(KeyCode.E))
        {
            if (!isDoorOpen)
            {
                DoorOpens();
            }
            else
            {
                DoorCloses();
            }
        }
    }

    void DoorOpens()
    {
        Debug.Log("DoorOpen");
        door.SetBool("dooropen", true);
        door.SetBool("doorclose", false);
        doorSound.Play();
        isDoorOpen = true; 
    }

    void DoorCloses()
    {
        Debug.Log("DoorClose");
        door.SetBool("dooropen", false);
        door.SetBool("doorclose", true);
        doorSound.Play();
        isDoorOpen = false; 
    }
}
