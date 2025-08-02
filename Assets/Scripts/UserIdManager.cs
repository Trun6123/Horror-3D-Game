using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserIdManager : MonoBehaviour
{
    public static UserIdManager Instance;
    public string userId;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadOrCreateUserId();
        }
        else
        {
            Destroy(gameObject); 
        }
    }

    void LoadOrCreateUserId()
    {
        if (PlayerPrefs.HasKey("userId"))
        {
            userId = PlayerPrefs.GetString("userId");
        }
        else
        {
            userId = Guid.NewGuid().ToString();
            PlayerPrefs.SetString("userId", userId);
            PlayerPrefs.Save(); 
        }
    }
}
