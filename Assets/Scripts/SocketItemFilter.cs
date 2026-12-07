using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// Фільтр сокета: приймає тільки предмети зі списку allowedItems (гасова лампа на гачку).
/// Непідходящий предмет не підсвічує сокет і не фіксується в ньому.
public class SocketItemFilter : MonoBehaviour, IXRSelectFilter, IXRHoverFilter
{
    public XRGrabInteractable[] allowedItems;

    public bool canProcess => isActiveAndEnabled;

    public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => IsAllowed(interactable.transform);
    public bool Process(IXRHoverInteractor interactor, IXRHoverInteractable interactable) => IsAllowed(interactable.transform);

    bool IsAllowed(Transform item)
    {
        foreach (var allowed in allowedItems)
            if (allowed && allowed.transform == item) return true;
        return false;
    }
}
