using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenInMap1 : MonoBehaviour
{
    public GameObject playerScript;
    public RawImage fadeScreenIn;
    public TextMeshProUGUI screenInText;
    public GameObject bus;
    void Start()
    {
        playerScript.GetComponent<FirstPersonMovement>().enabled = false;
        StartCoroutine(ScenceMap1());
    }
    IEnumerator ScenceMap1()
    {
        yield return new WaitForSeconds(2f);
        fadeScreenIn.gameObject.SetActive(false);
        screenInText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        screenInText.gameObject.SetActive(false);
        bus.GetComponent<Animation>().Play("busanim");
        bus.GetComponent<AudioSource>().Play();
        playerScript.GetComponent<FirstPersonMovement>().enabled = true;
    }
}
