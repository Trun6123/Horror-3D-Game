using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenInMap2 : MonoBehaviour
{
    public RawImage fadeScreenIn;
    public GameObject playerScript;
    public TextMeshProUGUI screenInText;
    void Start()
    {
        playerScript.GetComponent<FirstPersonMovement>().enabled = false;
        StartCoroutine(ScenceMap2());
    }
    IEnumerator ScenceMap2()
    {
        yield return new WaitForSeconds(2f);
        fadeScreenIn.gameObject.SetActive(false);
        screenInText.gameObject.SetActive(true);
        yield return new WaitForSeconds(3f);
        screenInText.gameObject.SetActive(false);
        playerScript.GetComponent<FirstPersonMovement>().enabled = true;
    }
}
