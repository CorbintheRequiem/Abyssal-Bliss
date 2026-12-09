using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public GameObject player;
    private O2Timer timer;
    private bool _isPaused;

    [SerializeField] private GameObject _pauseMenu;

    public void Pause()
    {
        timer.StopTimer();
        _isPaused = true;
        _pauseMenu.SetActive(true);

        Time.timeScale = 0;
    }

    public void Resume()
    {
        _isPaused = false;
        _pauseMenu.SetActive(false);

        Time.timeScale = 1;
    }

    public void Toggle()
    {
        Debug.Log("Hello");
        _isPaused = !_isPaused;
        _pauseMenu.SetActive(_isPaused);

        Time.timeScale = _isPaused ? 0 : 1;
    }

    public void Quit()
    {
        Application.Quit();
    }
}
