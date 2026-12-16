using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightPulse : MonoBehaviour
{
    private float Intensity;
    private Light2D light;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        light = GetComponent<Light2D>();
        Intensity = light.intensity;
    }

    // Update is called once per frame
    void Update()
    {
        float LerpVal = Mathf.Sin(Time.time) * 0.5f + 0.5f;
        light.intensity = Mathf.Lerp(Intensity * 0.7f, Intensity * 1.5f, LerpVal);
    }
}
