using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class GameOverNPCMan04 : MonoBehaviour
{
    public GameObject gameOverMenu;
    public Transform player;
    public Transform npc;
    public LastDoor lastdoor;
    public Vector3 playerRespawnPos = new Vector3(-41.16f, 0.189f, 72.99f);
    public Vector3 npcRespawnPos = new Vector3(22.3f, -0.37f, 33.73f);

    void Start()
    {
        gameOverMenu.SetActive(false);
    }

    public void TriggerGameOver()
    {
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        gameOverMenu.SetActive(true);
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;
        gameOverMenu.SetActive(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        player.position = playerRespawnPos;
        NavMeshAgent agent = npc.GetComponent<NavMeshAgent>();
        EnemyHealth.currentHealth = 100;
        Pistol.currentAmmoInMag = 20;
        PistolPickUp.hasPistol = false;
        KeyPickUp.hasKeylastdoor = false;
        if (agent != null)
        {
            agent.enabled = false; 
            npc.position = npcRespawnPos;
            agent.enabled = true;  
        }
        else
        {
            npc.position = npcRespawnPos;
        }

    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); 
    }
}
