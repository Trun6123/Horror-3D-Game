using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KeypadOB : MonoBehaviour
{
    public GameObject keypadOB;
    public TextMeshProUGUI keypadtxt;
    public GameObject keypadGUI;
    public AudioSource correct;
    public float detectionRange = 3f;
    public Pistol pistolScript;

    void Update()
    {
        CheckForKeypadOB();
        if (Keypad.doorkeypadOpen)
        {
            correct.Play();
            this.enabled = false;
        }
    }

    void CheckForKeypadOB()
    {
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;
        RaycastHit hit;
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, detectionRange))
        {
            if (hit.collider.gameObject == keypadOB)
            {
                keypadtxt.gameObject.SetActive(true);

                if (Input.GetButtonDown("E"))
                {
                    pistolScript.enabled = false;
                    keypadGUI.gameObject.SetActive(true);
                }
                return;
            }
        }
        pistolScript.enabled = true;
        keypadtxt.gameObject.SetActive(false);
    }
}
