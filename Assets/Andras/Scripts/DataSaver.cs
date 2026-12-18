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
    public List<int> pipeNumbers = new();
    public int pipewie;
    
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
        ZonePipes.Clear();
        ObjecivesList.Clear();
        player = GameObject.Find("Player");
        crackList = GameObject.Find("Cracks");
        if (crackList != null)
        {
            foreach (Transform child in crackList.transform)
            {
                ZonePipes.Add(child.gameObject);
            }
        }
        if (gameObject.GetComponent<ObjectiveGenerator>().generatedObjectives == false)
        {
            gameObject.GetComponent<ObjectiveGenerator>().Generate();
        } else
        {
            for (int i = 0; i < pipeNumbers.Count; i++)
            {
                ObjecivesList.Add(ZonePipes[pipeNumbers[i]]);
            }
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    void Update()
    {
        if (ZonePipes.Count > 0)
        {
            for (int i = 0; i < ZonePipes.Count; i++)
            {
                for (int b = 0; b < pipeNumbers.Count; b++)
                {

                    if (ZonePipes[i] != null && ZonePipes[i] == ZonePipes[pipeNumbers[b]])
                    {
                        ZonePipes[i].SetActive(true);
                    }
                }

            }
        }
    }

    public void SaveScene()
    {
        savedPosition = player.transform.position;
        savedScene = player.scene.name;
    }
}
