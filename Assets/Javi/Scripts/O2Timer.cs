
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class O2Timer : MonoBehaviour
{
    public float Speed;
    public long StartTime;
    public float OxygenAmount;
    public long currentTime;
    public float timeElapsed;
    public float timeLeft;
    public bool timerRunning = false;
    public float percentage;
    public bool start = false;
    public bool stop = false;
    public bool disableOnStart = false;
    public Image ui;
    private void Awake()
    {
        if (!disableOnStart)
        {
            StartTimer();
        }
    }
    public void StartTimer()
    {
        StartTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        timerRunning = true;
        start = false;
    }
    public void StopTimer()
    {
        timerRunning = false;
        stop = false;
        ui.GetComponent<Image>().fillAmount = 1;
    }
    private void Update()
    {
        if (start)
        {
            StartTimer();
        }
        if (stop)
        {
            StopTimer();
        }
        if (timerRunning)
        {
            Debug.Log("Draining");
            currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            timeElapsed = Mathf.Floor((currentTime - StartTime) / 1000);
            timeLeft = OxygenAmount - timeElapsed;
            percentage = (timeLeft / OxygenAmount);
            ui.GetComponent<Image>().fillAmount = percentage;
        }

    }
}
