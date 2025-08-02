using System.Collections;
using System.Collections.Generic;
using Firebase.Database;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGame : MonoBehaviour
{
    public Button newGameButton;
    public Button quitButton;
    public GameObject endgamemenu;
    public GameObject man04;
    private DatabaseReference dbReference;
    public AudioSource sound;

    void Start()
    {
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;
    }

    public void TriggerEndGame()
    {
        Time.timeScale = 0;
        man04.gameObject.SetActive(false);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        endgamemenu.gameObject.SetActive(true);
        sound.Play();
    }

    public async void NewGame()
    {
        await dbReference.Child("players").Child(UserIdManager.Instance.userId).RemoveValueAsync();

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
