using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AskVhsNpc : MonoBehaviour
{
    public GameObject[] talkPanels;
    public GameObject talkPrompt; 

    bool playerInRange = false;
    bool isTalking = false;

    void Start()
    {
        foreach (var panel in talkPanels)
            panel.SetActive(false);

        if (talkPrompt != null)
            talkPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && !isTalking)
        {
            if (talkPrompt != null)
                talkPrompt.SetActive(true);

            if (Input.GetButtonDown("E"))
            {
                if (talkPrompt != null)
                    talkPrompt.SetActive(false);
                StartCoroutine(DoDialogue());
            }
        }
        else
        {
            if (talkPrompt != null)
                talkPrompt.SetActive(false);
        }
    }

    IEnumerator DoDialogue()
    {
        isTalking = true;
        yield return null;
        for (int i = 0; i < talkPanels.Length; i++)
        {
            talkPanels[i].SetActive(true);
            yield return new WaitUntil(() => Input.GetButtonDown("E"));
            yield return null;
            talkPanels[i].SetActive(false);
        }

        isTalking = false;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
            playerInRange = false;
    }
}
