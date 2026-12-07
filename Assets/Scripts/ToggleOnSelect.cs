using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// Лаба 7 – Ray Interaction: об'єкт активується дистанційно (промінь + Grip/Trigger).
[RequireComponent(typeof(XRSimpleInteractable))]
public class ToggleOnSelect : MonoBehaviour
{
    public Light[] lights;
    public GameObject[] toggleObjects;
    public Renderer emissiveRenderer;
    public Color emissionOn = new Color(1f, 0.6f, 0.2f) * 2f;
    public AudioSource audioSource;
    public bool isOn = true;

    void Awake()
    {
        GetComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => Toggle());
        Apply();
    }

    public void Toggle() { isOn = !isOn; Apply(); }

    void Apply()
    {
        if (lights != null) foreach (var l in lights) if (l) l.enabled = isOn;
        if (toggleObjects != null) foreach (var g in toggleObjects) if (g) g.SetActive(isOn);
        if (emissiveRenderer)
        {
            var m = emissiveRenderer.material;
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", isOn ? emissionOn : Color.black);
        }
        if (audioSource) { if (isOn) audioSource.Play(); else audioSource.Stop(); }
    }
}
