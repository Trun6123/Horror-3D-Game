using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;


public class Keypad : MonoBehaviour
{
    public GameObject player;
    public GameObject keypadGUI;
    public Animator animator;
    public Text textOB;
    public string answer = "73545";

    public AudioSource button;
    public AudioSource wrong;
    public static bool doorkeypadOpen = false;

    public void Number(int number)
    {
        if (textOB.text.Length < 5) 
        {
            textOB.text += number.ToString();
            button.Play();
        }
    }
    public void Execute()
    {
        if (textOB.text == answer)
        {
            textOB.text = "Right";
            doorkeypadOpen = true;
        }
        else
        {
            wrong.Play();
            textOB.text = "Wrong";
            StartCoroutine(ClearAfterWrong(1f));
        }
    }

    IEnumerator ClearAfterWrong(float delay)
    {
        yield return new WaitForSeconds(delay);
        textOB.text = "";
    }

    public void Clear()
    {
        {
            textOB.text = "";
            button.Play();
        }
    }

    public void Exit()
    {
        keypadGUI.SetActive(false);
        player.GetComponent<FirstPersonMovement>().enabled = true;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Update()
    {
        if (doorkeypadOpen)
        {
            animator.SetBool("openKeypaddoor", true);
            keypadGUI.SetActive(false);
            player.GetComponent<FirstPersonMovement>().enabled = true; 
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        if(keypadGUI.activeSelf)
        {
            player.GetComponent<FirstPersonMovement>().enabled = false;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

    }


}
