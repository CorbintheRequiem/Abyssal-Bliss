
using JetBrains.Annotations;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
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
    public bool prevpause = false;
    public Image ui;
    private void Awake()
    {
        timeLeft = OxygenAmount;
        if (!disableOnStart)
        {
            StartTimer();
        }
    }

    public PauseMenu pauseMenu;

    public void StartTimer()
    {
        timeElapsed = 0;
        timerRunning = true;
        start = false;
    }
    public void PauseTimer()
    {
        timerPaused = true;
    }
    public void UnPauseTimer()
    {

    }
    public void TimerStop()
    {
        stop = false;
        timerRunning = false;
    }
    private void Update()
    {
        if (stop == true)
        {
            TimerStop();
        }
        if (start)
        {
            StartTimer();
        }
        if (timerRunning && !timerPaused)
        {
            timeElapsed += Time.deltaTime;
        }
        timeLeft = OxygenAmount - timeElapsed;
        percentage = (timeLeft / OxygenAmount);
        ui.fillAmount = percentage;
    }

    private void StopTimer()
    {

    }
}
