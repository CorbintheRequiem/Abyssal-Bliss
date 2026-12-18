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
        if (gameObject.GetComponent<PipeInfo>() != null)
        {
            Debug.Log("hi");
            for (int i = 0; i < ds.ZonePipes.Count; i++)
            {
                Debug.Log("Salve");
                if (gameObject == ds.ZonePipes[i])
                {
                    Debug.Log("Ni Hao");
                    ds.pipewie = i;
                }
            }
        }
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
