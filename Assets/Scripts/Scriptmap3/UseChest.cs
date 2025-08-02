using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UseChest : MonoBehaviour
{
    public GameObject chest;
    public TextMeshProUGUI openChesttxt;
    public Animator animator;
    public float detectionRange = 5f;
    private bool isOpened = false;
    void Update()
    {
        if (!isOpened)
        {
            CheckForChest();
        }
    }

    void CheckForChest()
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
                    openChesttxt.gameObject.SetActive(false);
                    isOpened = true;
                }
                return;
            }
        }
        openChesttxt.gameObject.SetActive(false);
    }
}
