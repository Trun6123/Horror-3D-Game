using UnityEngine;
using TMPro;
using System.Collections;

public class InvisibleWall : MonoBehaviour
{
    public TextMeshProUGUI warningText;

    private void Start()
    {
        warningText.gameObject.SetActive(false); 
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            warningText.gameObject.SetActive(true); 
            Invoke("HideText", 2f);
        }
    }




    private void HideText()
    {
        warningText.gameObject.SetActive(false);
    }
}
