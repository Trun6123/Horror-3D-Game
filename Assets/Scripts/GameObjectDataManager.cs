using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Database;
using UnityEngine.SceneManagement;

public class GameObjectDataManager : MonoBehaviour
{
    private DatabaseReference dbReference;
    private string userId;
    private Transform gameobject;

    void Start()
    {
        userId = UserIdManager.Instance.userId;
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;


        if (gameobject == null)
        {
            gameobject = GameObject.FindGameObjectWithTag("gameObjects")?.transform;
        }

        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            StartCoroutine(LoadGameObjectData());
            InvokeRepeating("SaveGameObjectsData", 1f, 2f);
        }
    }

    void SaveGameObjectsData()
    {
        if (gameobject == null) return;
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "MainMenu")
        {
            return;
        }
        Vector3 position = gameobject.position;

        Dictionary<string, object> gameObjectData = new Dictionary<string, object>
    {
        { "position", new Dictionary<string, float> {
            { "x", position.x },
            { "y", position.y },
            { "z", position.z }
        }},
        { "scene", sceneName }
    };

        dbReference.Child("players").Child(userId).Child("gameObjects").SetValueAsync(gameObjectData);
        Debug.Log("🔥 Lưu dữ liệu GameObject vào Firebase");
    }

    public IEnumerator LoadGameObjectData()
    {
        Debug.Log("Loading GO data from Firebase...");

        var task = dbReference.Child("players").Child(userId).Child("gameObjects").GetValueAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Result.Exists)
        {
            Debug.Log("GO data found!");

            DataSnapshot snapshot = task.Result;
            float x = float.Parse(snapshot.Child("position").Child("x").Value.ToString());
            float y = float.Parse(snapshot.Child("position").Child("y").Value.ToString());
            float z = float.Parse(snapshot.Child("position").Child("z").Value.ToString());
            string sceneName = snapshot.Child("scene").Value.ToString();

            Debug.Log($"Loaded data - Position: ({x}, {y}, {z}), Scene: {sceneName}");

            if (SceneManager.GetActiveScene().name == "MainMenu")
            {

                yield break;
            }
            if (SceneManager.GetActiveScene().name != sceneName)
            {
                // Nếu SceneManager đang load một scene, không thực hiện chuyển đổi
                if (SceneManager.GetActiveScene().isLoaded)
                {
                    yield break;
                }
                SceneManager.LoadScene(sceneName);
                yield return new WaitUntil(() => SceneManager.GetActiveScene().name == sceneName);
            }
            StartCoroutine(SetGameObjectPosition(new Vector3(x, y, z)));
        }
        else
        {
            Debug.Log("No existing player data found.");
        }
    }


    IEnumerator SetGameObjectPosition(Vector3 position)
    {
        yield return new WaitUntil(() => GameObject.FindGameObjectWithTag("gameObjects") != null);

        gameobject = GameObject.FindGameObjectWithTag("gameObjects")?.transform;
        if (gameobject != null)
        {
            gameobject.position = position;
            Debug.Log($"GO position set to {position}");
        }
        else
        {
            Debug.LogError("GO không tồn tại!");
        }
    }

    void OnApplicationQuit()
    {
        SaveGameObjectsData();
        Debug.Log("🔥 Đã lưu dữ liệu trước khi thoát game.");
    }


}