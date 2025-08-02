using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Firebase.Database;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    public Button newGameButton;
    public Button continueButton;
    private DatabaseReference dbReference;

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        dbReference = FirebaseDatabase.DefaultInstance.RootReference;

        if (UserIdManager.Instance != null)
        {
            CheckPlayerData();
        }

        newGameButton.onClick.AddListener(NewGame);
        continueButton.onClick.AddListener(ContinueGame);
    }

    void CheckPlayerData()
    {
        string userId = UserIdManager.Instance.userId;

        dbReference.Child("players").Child(userId).GetValueAsync().ContinueWith(task =>
        {
            if (task.IsCompleted && task.Result.Exists)
            {
                continueButton.gameObject.SetActive(true);
            }
        });
    }

    public void NewGame()
    {
        dbReference.Child("players").Child(UserIdManager.Instance.userId).RemoveValueAsync();
        SceneManager.LoadScene("Map01");
    }

    public void ContinueGame()
    {
        StartCoroutine(LoadGameData());
    }

    private IEnumerator LoadGameData()
    {
        string userId = UserIdManager.Instance.userId;
        var task = dbReference.Child("players").Child(userId).GetValueAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Result.Exists)
        {
            DataSnapshot snapshot = task.Result;
            string sceneName = snapshot.Child("scene").Value.ToString();

            Debug.Log($"Loading Scene: {sceneName}");

            SceneManager.LoadScene(sceneName);

            yield return new WaitUntil(() => SceneManager.GetActiveScene().name == sceneName);

            PlayerDataManager playerDataManager = FindObjectOfType<PlayerDataManager>();
            if (playerDataManager != null)
            {
                StartCoroutine(playerDataManager.LoadPlayerData());
            }
            else
            {
                Debug.LogError("Không tìm thấy PlayerDataManager sau khi chuyển Scene!");
            }
        }
        else
        {
            Debug.Log("Không tìm thấy dữ liệu để tiếp tục!");
        }
    }

}