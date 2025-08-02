using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeyPickUp : MonoBehaviour
{
    public static bool hasKeylastdoor = false;
    public GameObject key;
    public RawImage keyhud;
    public TextMeshProUGUI pickupTxt;
    public float detectionRange = 3f;

    void Update()
    {
        CheckForKey();
        if (hasKeylastdoor == true)
        {
            keyhud.gameObject.SetActive(true);
            key.SetActive(false);
            pickupTxt.gameObject.SetActive(false);
        }
        else
        {
            keyhud.gameObject.SetActive(false);
            key.SetActive(true);
        }
    }

    void CheckForKey()
    {
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;
        RaycastHit hit;
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, detectionRange))
        {
            if (hit.collider.gameObject == key)
            {
                pickupTxt.gameObject.SetActive(true);

                if (Input.GetButtonDown("E"))
                {
                    PickupKey();
                }
                return;
            }
        }
        pickupTxt.gameObject.SetActive(false);
    }

    void PickupKey()
    {
        hasKeylastdoor = true;
        key.SetActive(false);
        keyhud.gameObject.SetActive(true);
        pickupTxt.gameObject.SetActive(false);
    }
}
