using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NPCChase : MonoBehaviour
{
    public Transform player; 
    public float detectionRange = 100f; 
    public float catchDistance = 1.5f; 
    public float walkTime = 10f; 
    public Image fadeImage; 
    public Camera playerCamera;
    private NavMeshAgent agent;
    private Animator anim;
    private bool isChasing = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        this.enabled = false;
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (!isChasing && distance <= detectionRange)
        {
            StartCoroutine(StartChaseSequence());
        }

        if (isChasing && distance <= catchDistance)
        {
            StartCoroutine(CatchPlayer());
        }

        if (isChasing)
        {
            agent.SetDestination(player.position);
        }
    }


    IEnumerator StartChaseSequence()
    {
        isChasing = true;
        anim.SetBool("isWalking", true);
        agent.speed = 2f; // Đi bộ
        agent.SetDestination(player.position);

        yield return new WaitForSeconds(walkTime);

        anim.SetBool("isWalking", false);
        anim.SetBool("isChase", true);

        Debug.Log("isChase đã được set: " + anim.GetBool("isChase"));

        agent.speed = 4f;
    }


    IEnumerator CatchPlayer()
    {
        agent.isStopped = true;
        anim.SetBool("isChase", false);

        StartCoroutine(FadeToBlack());

        float duration = 2f;
        float time = 0;
        Quaternion startRotation = playerCamera.transform.rotation;
        Quaternion endRotation = Quaternion.Euler(90, startRotation.eulerAngles.y, 0);

        while (time < duration)
        {
            playerCamera.transform.rotation = Quaternion.Lerp(startRotation, endRotation, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        SceneManager.LoadScene("Map3");
        Debug.Log("Player bị bắt!");
    }

    IEnumerator FadeToBlack()
    {
        fadeImage.gameObject.SetActive(true);
        float duration = 2f;
        float time = 0;
        Color startColor = fadeImage.color;
        Color endColor = new Color(0, 0, 0, 1); 

        while (time < duration)
        {
            fadeImage.color = Color.Lerp(startColor, endColor, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
    }
}
