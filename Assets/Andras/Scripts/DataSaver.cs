using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataSaver : MonoBehaviour
{
    public GameObject player;

    public static DataSaver _dataSaver;

    [SerializeField] public String savedScene;
    public Vector2 savedPosition;
    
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
