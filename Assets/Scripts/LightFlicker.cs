using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light lightSource;
    public float minIntensity = 0.5f;
    public float maxIntensity = 1.5f;
    public float flickerInterval = 0.05f; // time between flickers

    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            lightSource.intensity = Random.Range(minIntensity, maxIntensity);
            timer = flickerInterval;
        }
    }
}
