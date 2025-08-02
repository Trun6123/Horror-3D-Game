using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public Light spotlight;
    public AudioSource switchsound;
    public GameObject lightswitchTxt;
    public bool isturnOn = false;
    public bool inReach;
    void Start()
    {
        inReach = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            inReach = true;
            lightswitchTxt.SetActive(true);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            inReach = false;
            lightswitchTxt.SetActive(false);
        }
    }
    void Update()
    {
        if (inReach && Input.GetKeyDown(KeyCode.E))
        {
            if (!isturnOn)
            {
                lightOn();
            }
            else
            {
                lightOff();
            }
        }
    }

    void lightOff()
    {
        switchsound.Play();
        spotlight.gameObject.SetActive(false);
        isturnOn = false;
    }
    
    void lightOn()
    {
        switchsound.Play();
        spotlight.gameObject.SetActive(true);
        isturnOn = true;
    }
}
