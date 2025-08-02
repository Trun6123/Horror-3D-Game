using Firebase.Database;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NPCDataManager : MonoBehaviour
{
    public static NPCDataManager Instance;
    public DatabaseReference dbReference;
    public Transform npc;

    void Start()
    {
        if (UserIdManager.Instance == null)
        {
            Debug.LogError("UserIdManager is missing!");
            return;
        }

        dbReference = FirebaseDatabase.DefaultInstance.RootReference;

        string userId = UserIdManager.Instance.userId;

        if (npc == null)
        {
            npc = GameObject.FindGameObjectWithTag("NPC")?.transform;
        }

        Debug.Log($"NPC Data Manager initialized for user: {userId}");
        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            StartCoroutine(LoadNPCData());
            InvokeRepeating("SaveNPCData", 1f, 1f);
        }
    }

    public void SaveNPCData()
    {
        if (npc == null) return;
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "MainMenu")
        {
            return;
        }

        Vector3 position = npc.position;
        int currenthealth = EnemyHealth.currentHealth;

        Dictionary<string, object> npcData = new Dictionary<string, object>
        {
            { "position", new Dictionary<string, float> {
                { "x", position.x },
                { "y", position.y },
                { "z", position.z }
            }},
            { "scene", sceneName },
            { "hp", currenthealth }
        };

        dbReference.Child("players").Child(UserIdManager.Instance.userId).Child("NPC").SetValueAsync(npcData)
            .ContinueWith(task =>
            {
                if (task.IsCompleted)
                {
                    Debug.Log("NPC data saved successfully.");
                }
                else
                {
                    Debug.LogError("Failed to save NPC data: " + task.Exception);
                }
            });
    }

    public IEnumerator LoadNPCData()
    {
        string userId = UserIdManager.Instance.userId;
        var task = dbReference.Child("players").Child(userId).Child("NPC").GetValueAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Result.Exists)
        {
            DataSnapshot snapshot = task.Result;
            float x = float.Parse(snapshot.Child("position").Child("x").Value.ToString());
            float y = float.Parse(snapshot.Child("position").Child("y").Value.ToString());
            float z = float.Parse(snapshot.Child("position").Child("z").Value.ToString());
            string sceneName = snapshot.Child("scene").Value.ToString();
            int currenthealth = int.Parse(snapshot.Child("hp").Value.ToString());
            EnemyHealth.currentHealth = currenthealth;

            Debug.Log($"Loaded NPC data - Position: ({x}, {y}, {z}), Scene: {sceneName}, Health: {currenthealth}");

            if (npc == null)
            {
                npc = GameObject.FindGameObjectWithTag("NPC")?.transform;
            }

            if (npc != null)
            {
                npc.position = new Vector3(x, y, z);
            }
            if (currenthealth <= 0)
            {
                EnemyHealth.isDead = true;

                if (npc != null)
                {
                    var agent = npc.GetComponent<UnityEngine.AI.NavMeshAgent>();
                    var ragdoll = npc.GetComponent<RagdollActivator>();
                    if (ragdoll != null) ragdoll.ActivateRagdoll();
                    if (agent != null) agent.isStopped = true;
                }
            }
        }
        else
        {
            EnemyHealth.currentHealth = 100;
            Debug.Log("No NPC data found.");
        }
    }
    private void OnApplicationQuit()
    {
        SaveNPCData();
    }
   
}
