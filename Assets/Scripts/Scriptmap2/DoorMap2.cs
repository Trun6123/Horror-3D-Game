using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorMap2 : MonoBehaviour
{
    public NPCChase npcChaseScript;
    public TextMeshProUGUI doortxt;
    public AudioSource doorAudioSource;
    public AudioSource chasesound;
    public static bool playerInteract = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            doortxt.gameObject.SetActive(true);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            doortxt.gameObject.SetActive(false);
        }
    }
    private void Update()
    {
        if (doortxt.gameObject.activeSelf && Input.GetKeyDown(KeyCode.E))
        {
            playerInteract = true;
            doorAudioSource.Play();
            chasesound.Play();
        }
        if (playerInteract)
        {
            npcChaseScript.enabled = true;
        }
        else
        {
            npcChaseScript.enabled = false;
        }
    }

}
