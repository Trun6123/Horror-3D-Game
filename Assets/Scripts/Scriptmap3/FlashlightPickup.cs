using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FlashlightPickup : MonoBehaviour
{
    public static bool hasFlashlight = false;
    public RawImage flhud;
    public GameObject flashlight;             
    public TextMeshProUGUI pickupTxt;        
    public float detectionRange = 3f;        

    void Update()
    {
        CheckForFlashlight();
        if(hasFlashlight == true)
        {
            flhud.gameObject.SetActive(true);
            flashlight.SetActive(false);
        }
    }

    void CheckForFlashlight()
    {
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;
        RaycastHit hit;
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, detectionRange))
        {
            if (hit.collider.gameObject == flashlight)
            {
                pickupTxt.gameObject.SetActive(true);

                if (Input.GetButtonDown("E"))
                {
                    PickupFlashlight();
                }
                return;
            }
        }
        pickupTxt.gameObject.SetActive(false);
    }

    void PickupFlashlight()
    {
        hasFlashlight = true;        
        flhud.gameObject.SetActive(true);
        flashlight.SetActive(false);  
        pickupTxt.gameObject.SetActive(false);
    }
    
}