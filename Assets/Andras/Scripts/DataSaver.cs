using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using Scene = UnityEngine.SceneManagement.Scene;

public class DataSaver : MonoBehaviour
{
    public static Vector2 oceanPosition;
    public static UnityEngine.SceneManagement.Scene oceanLevel;
    public static Scene Mesopelagic;
    public  static Scene Abyssopelagic;
    public static Scene Hadalpelagic;
    public Vector2 stuff;
    public Scene scene;
    
    // Start is calle before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Mesopelagic = SceneManager.GetSceneByName("Mesopelagic Zone");
        Abyssopelagic = SceneManager.GetSceneByName("Abyssopelagic Zone");
        Hadalpelagic = SceneManager.GetSceneByName("Hadalpelagic");
        oceanPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (SceneManager.GetActiveScene() == Mesopelagic || SceneManager.GetActiveScene() == Abyssopelagic || SceneManager.GetActiveScene() == Hadalpelagic)
        {
            Debug.Log("Updating");
            oceanLevel = SceneManager.GetActiveScene();
            scene = oceanLevel;
            Debug.Log(oceanLevel.name);
            oceanPosition = transform.position;
            Debug.Log(oceanPosition);
        }
    }
}
