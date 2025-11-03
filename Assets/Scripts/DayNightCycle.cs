using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sunLight;
    public float cycleDuration = 60f; // 60 sec full cycle

    [Header("Colors")]
    public Color sunriseColor = new Color(1.0f, 0.65f, 0.4f); // orange soft
    public Color noonColor = Color.white;
    public Color sunsetColor = new Color(1.0f, 0.45f, 0.25f); // deep orange red
    public Color nightColor = new Color(0.3f, 0.35f, 0.5f); // blue tone

    private float timeCounter = 0f;

    void Update()
    {
        timeCounter += Time.deltaTime;
        float t = (timeCounter / cycleDuration) % 1f;

        transform.rotation = Quaternion.Euler(new Vector3(t * 360f - 90f, 170f, 0f));

        // affect intensity
        float intensity = Mathf.Clamp01(Mathf.Cos(t * Mathf.PI * 2f) * 0.5f + 0.5f) * 1.5f;
        sunLight.intensity = intensity;

        // color blend:
        Color targetColor;

        if (t < 0.25f) // sunrise
            targetColor = Color.Lerp(nightColor, sunriseColor, t / 0.25f);
        else if (t < 0.50f) // noon
            targetColor = Color.Lerp(sunriseColor, noonColor, (t - 0.25f) / 0.25f);
        else if (t < 0.75f) // sunset
            targetColor = Color.Lerp(noonColor, sunsetColor, (t - 0.50f) / 0.25f);
        else // night
            targetColor = Color.Lerp(sunsetColor, nightColor, (t - 0.75f) / 0.25f);

        sunLight.color = targetColor;
    }
}
