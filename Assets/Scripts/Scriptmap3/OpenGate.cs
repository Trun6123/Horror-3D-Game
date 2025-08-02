using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OpenGate : MonoBehaviour
{
    public Animator gate;
    public TextMeshProUGUI openText;
    public AudioSource gateSound;
    public GameObject gateController;
    public float detectionRange = 5f;
    private bool isGateOpen = false;

    void Update()
    {
        CheckForButton();
    }

    void CheckForButton()
    {
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;

        RaycastHit hit;
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, detectionRange))
        {
            if (hit.collider.gameObject == gateController)
            {
                openText.gameObject.SetActive(true);
                if (Input.GetButtonDown("E"))
                {
                    if (!isGateOpen)
                    {
                        DoorOpens();
                    }
                    else
                    {
                        DoorCloses();
                    }
                }
                return;

            }
        }
        openText.gameObject.SetActive(false);
    }

    void DoorOpens()
    {
        gate.SetBool("gateopen", true);
        gateSound.Play();
        isGateOpen = true;
    }

    void DoorCloses()
    {
        gate.SetBool("gateopen", false);
        gateSound.Play();
        isGateOpen = false;
    }
}
