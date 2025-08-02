using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WarningText : MonoBehaviour
{
    public TextMeshProUGUI warningTxt;
    public float pushForce = 500f;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            warningTxt.gameObject.SetActive(true);
            Invoke("HideText", 1.5f);

            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                Vector3 pushDirection = collision.transform.position - transform.position;
                pushDirection.y = 0;
                playerRb.AddForce(pushDirection.normalized * pushForce);
            }
        }
    }

    void HideText()
    {
        warningTxt.gameObject.SetActive(false);
    }
}
