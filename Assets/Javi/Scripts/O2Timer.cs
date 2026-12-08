using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class O2Timer : MonoBehaviour
{
    public float Speed;
    public float StartTime;
    public float EndTime;
    private float currentTime;

    public Image ui;
    private void Awake()
    {
        currentTime = StartTime;
    }
    private void Update()
    {
        currentTime += Time.deltaTime * Speed;

        ui.fillAmount = (StartTime - currentTime) / EndTime;

        if(currentTime <= EndTime)
        {
            SceneManager.LoadScene("Game Over");
        }
    }
}
