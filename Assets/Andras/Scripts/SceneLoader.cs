using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public string sceneName;
    public void LoadScene()
    {
        Debug.Log("Loading");
        SceneManager.LoadScene(sceneName);
    }
}
