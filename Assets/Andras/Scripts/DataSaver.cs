using System;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataSaver : MonoBehaviour
{
    public GameObject player;
    public SceneLoader sceneloader;

    private static DataSaver _dataSaver;

    [SerializeField] public String savedScene;
    public Vector2 savedPosition;
    
    void Awake()
    {
        if (_dataSaver == null)
        {
            _dataSaver = this;
            DontDestroyOnLoad(this.gameObject);
        } else
        {
            Destroy(gameObject);
        }
    }

    public void SaveScene()
    {
        savedPosition = player.transform.position;
        savedScene = player.scene.name;
    }
}
