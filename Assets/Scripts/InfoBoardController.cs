using UnityEngine;

/// Інформаційна панель приміщення: кнопка «i» на стіні відкриває/закриває її, кнопка «Закрити» ховає.
public class InfoBoardController : MonoBehaviour
{
    public GameObject panel;

    void Start() { if (panel) panel.SetActive(false); }

    public void Toggle() { if (panel) panel.SetActive(!panel.activeSelf); }
    public void Close() { if (panel) panel.SetActive(false); }
}
