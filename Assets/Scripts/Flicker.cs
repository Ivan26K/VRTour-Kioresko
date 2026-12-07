using UnityEngine;

/// Мерехтіння вогню в каміні та гасовій лампі.
public class Flicker : MonoBehaviour
{
    public float baseIntensity = 1.5f, amount = 0.4f;
    Light l; float seed;
    void Awake() { l = GetComponent<Light>(); seed = Random.value * 10f; }
    void Update() { if (l) l.intensity = baseIntensity + (Mathf.PerlinNoise(seed, Time.time * 4f) - 0.5f) * 2f * amount; }
}
