using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// Лаба 8 – візуальний індикатор валідної зони телепортації:
/// зона м'яко пульсує, а при наведенні променя телепорту – яскраво світиться.
public class TeleportZoneIndicator : MonoBehaviour
{
    public Color idle = new Color(0.2f, 0.6f, 1f, 0.35f);
    public Color hover = new Color(0.2f, 1f, 0.4f, 0.7f);
    Material mat; bool hovered;

    void Awake()
    {
        mat = GetComponent<Renderer>().material;
        var i = GetComponent<XRBaseInteractable>();
        if (i) { i.hoverEntered.AddListener(_ => hovered = true); i.hoverExited.AddListener(_ => hovered = false); }
    }

    void Update()
    {
        float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * 3f);
        var c = hovered ? hover : idle * new Color(1, 1, 1, pulse);
        mat.color = c;
        mat.SetColor("_EmissionColor", (Color)(c * (hovered ? 1.5f : 0.6f)));
    }
}
