using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using static Dreamteck.Splines.SplineSampleModifier;

public class LastDoor : MonoBehaviour
{
    public GameObject lastdoor;
    public TextMeshProUGUI opendoorTxt;
    public TextMeshProUGUI lockedtxt;
    public AudioSource unlockSound;
    public AudioSource lockedSound;
    public Animator animator;
    public float detectionRange = 5f;

    void Update()
    {
        CheckForDoor();
    }
    void CheckForDoor()
    {
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;
        RaycastHit hit;
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, detectionRange))
        {
            if (hit.collider.gameObject == lastdoor)
            {
                opendoorTxt.gameObject.SetActive(true);

                if (Input.GetButtonDown("E"))
                {
                    if (KeyPickUp.hasKeylastdoor)
                    {
                        animator.SetBool("open", true);
                        unlockSound.Play();
                        this.enabled = false;
                        lastdoor.GetComponent<BoxCollider>().enabled = false;
                        opendoorTxt.gameObject.SetActive(false);
                    }
                    else
                    {
                        animator.SetBool("lock", true);
                        lockedSound.Play();
                        opendoorTxt.gameObject.SetActive(false);
                        lockedtxt.gameObject.SetActive(true);
                        Invoke("HideText", 1.5f);   
                    }
                }
                return;
            }
        }
        opendoorTxt.gameObject.SetActive(false);
    }
    private void HideText()
    {
       lockedtxt.gameObject.SetActive(false);
    }
}
