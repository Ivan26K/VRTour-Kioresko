using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// Лаба 7 – Ray Interaction: двері на терасу відчиняються/зачиняються променем.
[RequireComponent(typeof(XRSimpleInteractable))]
public class DoorSwing : MonoBehaviour
{
    public Transform hinge;
    public float openAngle = -100f;
    public float speed = 3f;
    bool open;

    void Awake() => GetComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => open = !open);

    void Update()
    {
        var target = Quaternion.Euler(0, open ? openAngle : 0, 0);
        hinge.localRotation = Quaternion.Slerp(hinge.localRotation, target, Time.deltaTime * speed);
    }
}
