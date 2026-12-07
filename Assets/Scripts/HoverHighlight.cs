using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// Підсвічування інтерактивного об'єкта, коли на нього наведено промінь/руку.
public class HoverHighlight : MonoBehaviour
{
    public Color highlight = new Color(0.25f, 0.5f, 1f);
    Renderer[] rends;

    void Awake()
    {
        rends = GetComponentsInChildren<Renderer>();
        var i = GetComponent<XRBaseInteractable>();
        if (!i) return;
        i.hoverEntered.AddListener(_ => Set(true));
        i.hoverExited.AddListener(_ => Set(false));
    }

    void Set(bool on)
    {
        foreach (var r in rends)
        {
            if (r is ParticleSystemRenderer) continue;
            var m = r.material;
            if (!m.HasProperty("_Color")) continue;
            if (on) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", highlight * 0.6f); }
            else if (!m.name.Contains("Emissive")) m.SetColor("_EmissionColor", Color.black);
        }
    }
}
