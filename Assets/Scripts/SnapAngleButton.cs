using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

/// Лаба 8 – Snap Turning: кнопка на стіні задає кут повороту (30°/45°/90°).
[RequireComponent(typeof(XRSimpleInteractable))]
public class SnapAngleButton : MonoBehaviour
{
    public float angle = 45f;
    public TextMesh statusLabel;
    static SnapAngleButton[] all;

    void Awake() => GetComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => Apply());

    void Start() { if (Mathf.Approximately(angle, 45f)) Apply(); }

    public void Apply()
    {
        foreach (var p in FindObjectsByType<SnapTurnProvider>(FindObjectsSortMode.None)) p.turnAmount = angle;
        if (statusLabel) statusLabel.text = "Snap Turn: " + angle + "°";
        foreach (var b in FindObjectsByType<SnapAngleButton>(FindObjectsSortMode.None))
            b.GetComponent<Renderer>().material.color = b == this ? new Color(0.2f, 0.8f, 0.3f) : new Color(0.35f, 0.25f, 0.15f);
    }
}
