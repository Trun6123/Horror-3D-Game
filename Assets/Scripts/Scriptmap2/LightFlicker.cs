using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light lightOB; 
    public AudioSource lightSound; 
    public float minTime = 0.1f; 
    public float maxTime = 0.5f; 
    public float minIntensity = 0.7f; 
    public float maxIntensity = 2.5f; 
    public bool isFlickering = false; 

    void Start()
    {
        StartCoroutine(FlickerLight()); 
    }

    IEnumerator FlickerLight()
    {
        while (true) 
        {
            float waitTime = Random.Range(minTime, maxTime); 
            yield return new WaitForSeconds(waitTime);

            if (Random.value > 0.7f) 
            {
                lightOB.enabled = false;
                if (lightSound != null) lightSound.Play();
                yield return new WaitForSeconds(Random.Range(0.2f, 1f)); 
                lightOB.enabled = true;
            }
            else 
            {
                lightOB.intensity = Random.Range(minIntensity, maxIntensity);
                if (lightSound != null && Random.value > 0.5f) lightSound.Play();
            }
        }
    }
}
