using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public string sceneName;
    public GameObject dataSaver;
    public DataSaver ds;
    public bool interiorScene;

    private void Awake()
    {
        dataSaver = GameObject.Find("DataSaver");
        ds = dataSaver.GetComponent<DataSaver>();
    }

    public void LoadScene()
    {
        if (interiorScene)
        {
            SceneManager.LoadScene(ds.savedScene);
        } else
        {
            ds.SaveScene();
            SceneManager.LoadScene(sceneName);
        }
    }
}
