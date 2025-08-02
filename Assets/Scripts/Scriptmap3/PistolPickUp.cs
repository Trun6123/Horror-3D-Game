using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PistolPickUp : MonoBehaviour
{
    public static bool hasPistol = false;
    public RawImage gunhud;
    public GameObject gunarm;
    public GameObject pistol;
    public TextMeshProUGUI pickupTxt;
    public float detectionRange = 3f;

    void Update()
    {
        CheckForPistol();
        if (hasPistol == true)
        {
            gunhud.gameObject.SetActive(true);
            pistol.SetActive(false);
            gunarm.SetActive(true);
        }
        else
        {
            gunhud.gameObject.SetActive(false);
            pistol.SetActive(true);
            gunarm.SetActive(false);
        }
    }

    void CheckForPistol()
    {
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;
        RaycastHit hit;
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, detectionRange))
        {
            if (hit.collider.gameObject == pistol)
            {
                pickupTxt.gameObject.SetActive(true);

                if (Input.GetButtonDown("E"))
                {
                    PickupPistol();
                }
                return;
            }
        }
        pickupTxt.gameObject.SetActive(false);
    }

    void PickupPistol()
    {
        gunhud.gameObject.SetActive(true);
        hasPistol = true;
        pistol.SetActive(false);
        gunarm.SetActive(true) ;
        pickupTxt.gameObject.SetActive(false);
    }
}
