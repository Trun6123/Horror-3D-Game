using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Train : MonoBehaviour
{
    public TextMeshProUGUI trainTxt;
    private bool isPlayerNear = false; 
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            trainTxt.gameObject.SetActive(true);
            isPlayerNear = true; 
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            trainTxt.gameObject.SetActive(false);
            isPlayerNear = false; 
        }
    }

    private void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E key pressed - Loading Map2");
            SceneManager.LoadScene("Map2");
        }
    }

}

