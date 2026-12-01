using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class TriggerZone : MonoBehaviour
{
    public UnityEvent onEnter;
    public UnityEvent onExit;
    public float timerTime;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (CompareTag("Timed"))
        {
            StartCoroutine(EnterDelay());
        } else
        {
            onEnter.Invoke();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        onExit.Invoke();
    }

    IEnumerator EnterDelay()
    {
        yield return new WaitForSeconds(timerTime);
        onEnter.Invoke();
    }
}
