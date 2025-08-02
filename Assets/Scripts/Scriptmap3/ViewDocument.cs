using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ViewDocument : MonoBehaviour
{
    public TextMeshProUGUI viewtxt;
    public RawImage documentimg;
    public GameObject document;
    public float detectionRange = 4f;
    private bool isDocumentVisible = false;
    public GameObject playerScript;
    private void Update()
    {
        CheckForDoc();
        CheckForToggle();
    }

    void CheckForDoc()
    {
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;
        RaycastHit hit;
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, detectionRange))
        {
            if (hit.collider.gameObject == document)
            {
                viewtxt.gameObject.SetActive(true);
                return;
            }
        }

        viewtxt.gameObject.SetActive(false);
    }

    void CheckForToggle()
    {
        if ((viewtxt.gameObject.activeSelf || isDocumentVisible) && Input.GetButtonDown("E"))
        {
            ToggleDocument();
        }
    }


    void ToggleDocument()
    {
        isDocumentVisible = !isDocumentVisible;
        documentimg.gameObject.SetActive(isDocumentVisible);
        if (playerScript!= null)
        {
            playerScript.GetComponent<FirstPersonMovement>().enabled = !isDocumentVisible;
        }
    }
}
