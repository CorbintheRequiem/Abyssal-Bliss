using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Animations;

public class ButtonActions : MonoBehaviour

{
    public float StartTime = 1;
    public GameObject TransitionPrefab;

    public void Startbutton(string sceneName)
    {
        Time.timeScale = StartTime;

        StartCoroutine(loadscene(sceneName));
    }
    private IEnumerator loadscene(string sceneName)
    {
        Animator anim = Instantiate(TransitionPrefab).GetComponentInChildren<Animator>();
        DontDestroyOnLoad(anim.transform.parent.gameObject);
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).normalizedTime >0.99f && op.progress >= 0.9f);
        op.allowSceneActivation = true;
        anim.SetTrigger("Finished");
        
    }

    public void Quit()
    {
        Debug.Log("im outta here");
        Application.Quit();
    }
}
