using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flashlight : MonoBehaviour
{
    public GameObject flashlight;
    public AudioSource turnOn;
    public AudioSource turnOff;
    public Animator animator; 

    private bool isOn = false;

    void Start()
    {
        flashlight.SetActive(false);
        isOn = false;
    }

    void Update()
    {
        if (FlashlightPickup.hasFlashlight)
        {
            if (Input.GetButtonDown("F"))
            {
                ToggleFlashlight();
            }
        }
    }

    void ToggleFlashlight()
    {
        isOn = !isOn;
        flashlight.SetActive(isOn);

        if (isOn)
        {
            turnOn.Play();
            animator.SetBool("isFlashlightOn", true);
            animator.SetBool("isFlashlightOff", false);
        }
        else
        {
            turnOff.Play();
            animator.SetBool("isFlashlightOn", false);
            animator.SetBool("isFlashlightOff", true);
        }
    }
}
