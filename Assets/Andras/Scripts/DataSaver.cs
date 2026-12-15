using System;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataSaver : MonoBehaviour
{
    public GameObject player;
    public SceneLoader sceneloader;

    [SerializeField] public String savedScene;
    public Vector2 savedPosition;
    
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    public void SaveScene()
    {
        savedPosition = player.transform.position;
        savedScene = player.scene.name;
    }
}
