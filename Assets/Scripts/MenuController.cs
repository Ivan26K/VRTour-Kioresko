using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;

/// Головне меню: «Почати», «Інфо», «Вихід».
/// Поки меню відкрите, усі провайдери руху (плавний рух, телепорт, поворот) вимкнені.
public class MenuController : MonoBehaviour
{
    public GameObject menuRoot;
    public GameObject infoPanel;
    public LocomotionProvider[] locomotionProviders;

    void Start()
    {
        if (infoPanel) infoPanel.SetActive(false);
        SetLocomotion(false);
    }

    public void StartExperience()
    {
        SetLocomotion(true);
        if (menuRoot) menuRoot.SetActive(false);
    }

    public void ToggleInfo()
    {
        if (infoPanel) infoPanel.SetActive(!infoPanel.activeSelf);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void SetLocomotion(bool enabled)
    {
        foreach (var provider in locomotionProviders)
            if (provider) provider.enabled = enabled;
    }
}
