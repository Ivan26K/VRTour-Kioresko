using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// Звуки взаємодії з предметом: захоплення рукою та удар/падіння (гучність залежить від швидкості).
[RequireComponent(typeof(XRGrabInteractable), typeof(AudioSource))]
public class GrabSounds : MonoBehaviour
{
    public AudioClip grabClip;
    public AudioClip impactClip;
    public float minImpactSpeed = 0.8f;
    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        GetComponent<XRGrabInteractable>().selectEntered.AddListener(_ => Play(grabClip, 0.6f));
    }

    void OnCollisionEnter(Collision collision)
    {
        float speed = collision.relativeVelocity.magnitude;
        if (speed >= minImpactSpeed) Play(impactClip, Mathf.Clamp01(speed / 5f));
    }

    void Play(AudioClip clip, float volume)
    {
        if (clip) source.PlayOneShot(clip, volume);
    }
}
