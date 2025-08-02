using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UseChestKey : MonoBehaviour
{
    public GameObject chest;
    public TextMeshProUGUI openChesttxt;
    public KeyPickUp script;
    public Animator animator;
    public float detectionRange = 5f;
    private bool isOpened = false;
    void Update()
    {
        if (!isOpened)
        {
            CheckForKey();
        }
    }

    void CheckForKey()
    {
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;
        RaycastHit hit;
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, detectionRange))
        {
            if (hit.collider.gameObject == chest)
            {
                openChesttxt.gameObject.SetActive(true);
                if (Input.GetButtonDown("E"))
                {
                    animator.SetBool("open", true);
                    chest.GetComponent<BoxCollider>().enabled = false;
                    script.enabled = true;
                    openChesttxt.gameObject.SetActive(false);
                    isOpened = true;
                }
                return;
            }
        }
        openChesttxt.gameObject.SetActive(false);
    }
}
