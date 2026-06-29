using UnityEngine;

// Starts rain and darker fog while the car is inside the zone.
public class WeatherZone : MonoBehaviour
{
    public ParticleSystem rain;
    public Color rainyFog = new Color(0.28f, 0.32f, 0.36f);
    Color originalFog; bool originalFogEnabled;

    void Start() { originalFog = RenderSettings.fogColor; originalFogEnabled = RenderSettings.fog; if (rain) rain.Stop(); }
    void OnTriggerEnter(Collider other)
    {
        if (!other.GetComponentInParent<CarController>()) return;
        if (rain) rain.Play();
        RenderSettings.fog = true; RenderSettings.fogColor = rainyFog; RenderSettings.fogDensity = 0.018f;
    }
    void OnTriggerExit(Collider other)
    {
        if (!other.GetComponentInParent<CarController>()) return;
        if (rain) rain.Stop();
        RenderSettings.fog = originalFogEnabled; RenderSettings.fogColor = originalFog;
    }
}
