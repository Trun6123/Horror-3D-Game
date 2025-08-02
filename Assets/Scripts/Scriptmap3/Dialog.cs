using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Dialog : MonoBehaviour
{
    public TextMeshProUGUI dialogtxt;
    public GameObject Activator;
    public string dialogue = "Dialogue";

    public float timer = 1f;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            dialogtxt.gameObject.SetActive(true);
            dialogtxt.text = dialogue.ToString();
            StartCoroutine(DisableText());
        }
    }

    IEnumerator DisableText()
    {
        yield return new WaitForSeconds(timer);
        dialogtxt.gameObject.SetActive(false);
        Destroy(Activator);
    }

}
