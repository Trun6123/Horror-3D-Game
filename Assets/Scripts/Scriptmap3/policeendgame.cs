using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Policeendgame : MonoBehaviour
{
    public EndGame endGame;

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            endGame.TriggerEndGame();
        }
    }
}
