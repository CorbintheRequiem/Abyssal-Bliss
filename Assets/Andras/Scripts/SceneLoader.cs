using Unity.Android.Gradle;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public string sceneName;
    private GameObject dataSaver;
    public DataSaver ds;
    public EachSceneManager sceneManager;

    private void Awake()
    {
        dataSaver = GameObject.Find("DataSaver");
        ds = dataSaver.GetComponent<DataSaver>();
    }

    public void LoadScene()
    {
        if (sceneManager.interiorScene)
        {
            SceneManager.LoadScene(ds.savedScene);
        } else
        {
            ds.SaveScene();
            SceneManager.LoadScene(sceneName);

            if (sceneName == "Packaging")
            {   
                gameObject.SetActive(false);
            }
        }
    }
}
