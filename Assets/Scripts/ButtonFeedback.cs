using UnityEngine;
using UnityEngine.EventSystems;

/// Лаба 11 – візуальний (масштаб) і звуковий (клік) фідбек кнопки при наведенні променя та натисканні.
public class ButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public AudioSource clickSource;
    public float hoverScale = 1.08f, pressScale = 0.94f;
    Vector3 baseScale; float target = 1f;

    void Awake() => baseScale = transform.localScale;
    void OnDisable() { target = 1f; transform.localScale = baseScale; }

    public void OnPointerEnter(PointerEventData e) => target = hoverScale;
    public void OnPointerExit(PointerEventData e) => target = 1f;
    public void OnPointerDown(PointerEventData e)
    {
        target = pressScale;
        if (clickSource) clickSource.Play();
    }
    public void OnPointerUp(PointerEventData e) => target = hoverScale;

    void Update() => transform.localScale = Vector3.Lerp(transform.localScale, baseScale * target, Time.unscaledDeltaTime * 15f);
}
