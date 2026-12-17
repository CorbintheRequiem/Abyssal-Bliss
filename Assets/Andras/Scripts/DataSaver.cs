using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataSaver : MonoBehaviour
{
    public GameObject player;

    public static DataSaver _dataSaver;

    [SerializeField] public String savedScene;
    public Vector2 savedPosition;
    public List<GameObject> ZonePipes = new();
    private GameObject crackList;
    public List<GameObject> ObjecivesList = new();
    
    void Awake()
    {

        if (_dataSaver == null)
        {
            _dataSaver = this;
            DontDestroyOnLoad(this.gameObject);

            SceneManager.sceneLoaded += OnSceneLoaded;
        } else
        {
            Destroy(gameObject);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        player = GameObject.Find("Player");
        crackList = GameObject.Find("Cracks");
        if (crackList != null)
        {
            foreach (Transform child in crackList.transform)
            {
                ZonePipes.Add(child.gameObject);
            }
        }

    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void SaveScene()
    {
        savedPosition = player.transform.position;
        savedScene = player.scene.name;
    }
}
