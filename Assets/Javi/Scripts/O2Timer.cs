
using JetBrains.Annotations;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class O2Timer : MonoBehaviour
{
    private float Speed;
    private long StartTime;
    public float OxygenAmount;
    public long currentTime;
    public float timeElapsed;
    public float timeLeft;
    public bool timerRunning = false;
    public float percentage;
    public bool start = false;
    public bool stop = false;
    public bool disableOnStart = false;
    public long pauseBeginning;
    public long pauseCurrent;
    public long pauseElapsed;
    public bool timerPaused = false;
    public Image ui;
    private void Awake()
    {
        if (!disableOnStart)
        {
            StartTimer();
        }
    }

    public PauseMenu pauseMenu;

    public void StartTimer()
    {
        StartTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        timerRunning = true;
        start = false;
    }
    public void PauseTimer()
    {
        timerRunning = false;
        timerPaused = true;
        pauseBeginning = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    }
    public void UnPauseTimer()
    {
        timerRunning = true;
        timerPaused = false;
    }
    public void StopTimer(bool v)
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
        if (timerPaused)
        {
            pauseCurrent = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            pauseElapsed = pauseCurrent - pauseBeginning;
            currentTime += pauseElapsed;
            StartTime += pauseElapsed;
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

        if ( timeLeft <= 0)
        {
            SceneManager.LoadScene("Game Over");
        }
    }

    private void StopTimer()
    {
        throw new NotImplementedException();
    }
}
