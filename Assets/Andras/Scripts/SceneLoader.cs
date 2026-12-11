using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public string sceneName;
    private GameObject player;

    void Awake()
    {

    }
    public void LoadScene()
    {
        Debug.Log("Loading");
        if (SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Mesopelagic Zone") || SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Abyssopelagic Zone") || SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Hadalpelagic Zone"))
        {
            SceneManager.LoadScene(sceneName);
        } else
        {
            //SceneManager.LoadScene(DataSaver.oceanLevel.name);
        }

    }
}
