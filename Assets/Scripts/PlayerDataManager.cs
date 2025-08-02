using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Database;
using UnityEngine.SceneManagement;
using System;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance;
    public DatabaseReference dbReference;
    public Transform player;


    void Start()
    {
        if (UserIdManager.Instance == null)
        {
            Debug.LogError("GameManager is missing!");
            return;
        }

        dbReference = FirebaseDatabase.DefaultInstance.RootReference;

        string userId = UserIdManager.Instance.userId;

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }

        Debug.Log($"User ID: {userId}");
        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            StartCoroutine(LoadPlayerData());
            InvokeRepeating("SavePlayerData", 1f, 1f);
        }
    }

    void SavePlayerData()
    {
        if (player == null) return;
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "MainMenu")
        {
            return;
        }
        Vector3 position = player.position;
        bool hasTicket = TicketMachine.hasTicket;
        bool hasFlashlight = FlashlightPickup.hasFlashlight;
        bool playerInteract = DoorMap2.playerInteract;
        int currentAmmoInMag = Pistol.currentAmmoInMag;
        bool hasPistol = PistolPickUp.hasPistol;
        bool hasKeylastdoor = KeyPickUp.hasKeylastdoor;
        // Tạo đối tượng PlayerData
        PlayerData playerData = new PlayerData(position, sceneName, hasTicket, hasFlashlight, playerInteract,currentAmmoInMag, hasPistol, hasKeylastdoor);

        Dictionary<string, object> playerDataDict = new Dictionary<string, object>
        {
            { "position", new Dictionary<string, float> {
                { "x", playerData.position.x },
                { "y", playerData.position.y },
                { "z", playerData.position.z }
            }},
            { "scene", playerData.scene },
            { "hasTicket", playerData.hasTicket },
            { "hasFlashlight", playerData.hasFlashlight },
            { "playerInteract", playerData.playerInteract },
            { "Current Bullet in Pistol", playerData.currentAmmoInMag },
            { "Player has Pistol", playerData.hasPistol },
            { "Key Last Door", playerData.hasKeylastdoor }   
        };

        dbReference.Child("players").Child(UserIdManager.Instance.userId).SetValueAsync(playerDataDict);
    }

    public IEnumerator LoadPlayerData()
    {
        Debug.Log("Loading player data from Firebase...");

        var task = dbReference.Child("players").Child(UserIdManager.Instance.userId).GetValueAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Result.Exists)
        {
            Debug.Log("Player data found!");

            DataSnapshot snapshot = task.Result;
            float x = float.Parse(snapshot.Child("position").Child("x").Value.ToString());
            float y = float.Parse(snapshot.Child("position").Child("y").Value.ToString());
            float z = float.Parse(snapshot.Child("position").Child("z").Value.ToString());
            string sceneName = snapshot.Child("scene").Value.ToString();
            bool hasTicket = bool.Parse(snapshot.Child("hasTicket").Value.ToString());
            bool hasFlashlight = bool.Parse(snapshot.Child("hasFlashlight").Value.ToString());
            bool playerInteract = bool.Parse(snapshot.Child("playerInteract").Value.ToString());
            int currentAmmoInMag = int.Parse(snapshot.Child("Current Bullet in Pistol").Value.ToString());
            bool hasPistol = bool.Parse(snapshot.Child("Player has Pistol").Value.ToString());
            bool hasKeylastdoor = bool.Parse(snapshot.Child("Key Last Door").Value.ToString());
            Debug.Log($"Loaded data - Position: ({x}, {y}, {z}), Scene: {sceneName}, hasTicket: {hasTicket}, hasFlashlight: {hasFlashlight}, playerInteract: {playerInteract}, bullet: {currentAmmoInMag}, hasPistol: {hasPistol}, hasKeylastDoor: {hasKeylastdoor}");

            PlayerData loadedPlayerData = new PlayerData(new Vector3(x, y, z), sceneName, hasTicket, hasFlashlight, playerInteract, currentAmmoInMag, hasPistol, hasKeylastdoor);

            if (SceneManager.GetActiveScene().name == "MainMenu")
            {
                yield break;
            }

            if (SceneManager.GetActiveScene().name != loadedPlayerData.scene)
            {
              
                if (SceneManager.GetActiveScene().isLoaded)
                {
                    yield break;
                }
                SceneManager.LoadScene(loadedPlayerData.scene);
                yield return new WaitUntil(() => SceneManager.GetActiveScene().name == loadedPlayerData.scene);
            }

            StartCoroutine(SetPlayerPosition(loadedPlayerData));
        }
        else
        {
            Debug.Log("No existing player data found.");
        }
    }

    IEnumerator SetPlayerPosition(PlayerData playerData)
    {
        yield return new WaitUntil(() => GameObject.FindGameObjectWithTag("Player") != null);

        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player != null)
        {
            player.position = playerData.position;
            TicketMachine.hasTicket = playerData.hasTicket;
            FlashlightPickup.hasFlashlight = playerData.hasFlashlight;
            DoorMap2.playerInteract = playerData.playerInteract;
            Pistol.currentAmmoInMag = playerData.currentAmmoInMag;
            PistolPickUp.hasPistol = playerData.hasPistol;
            KeyPickUp.hasKeylastdoor = playerData.hasKeylastdoor;   
            Debug.Log($"Player position set to {playerData.position}");
        }
        else
        {
            Debug.LogError("Data Player không tồn tại!");
        }
    }
}
