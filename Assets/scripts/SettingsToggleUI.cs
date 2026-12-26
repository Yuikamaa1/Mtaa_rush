using UnityEngine;
using UnityEngine.UI;

public class SettingsToggleUI : MonoBehaviour
{
    [Header("Panel & Buttons")]
    public GameObject settingsPanel;
    public Button openSettingsButton;
    public Button closeSettingsButton;

    [Header("Optional: Pause Game While Open")]
    public bool pauseTimeWhenOpen = false;
    private float previousTimeScale = 1f;

    [Header("Optional: Hide Other Panels When Opening")]
    public GameObject[] panelsToHideOnOpen;

    void Awake()
    {
        if (openSettingsButton != null)
        {
            openSettingsButton.onClick.RemoveAllListeners();
            openSettingsButton.onClick.AddListener(OpenSettings);
        }

        if (closeSettingsButton != null)
        {
            closeSettingsButton.onClick.RemoveAllListeners();
            closeSettingsButton.onClick.AddListener(CloseSettings);
        }

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (settingsPanel == null)
        {
            Debug.LogWarning("SettingsToggleUI: settingsPanel is not assigned.");
            return;
        }

        if (panelsToHideOnOpen != null)
        {
            foreach (GameObject panel in panelsToHideOnOpen)
            {
                if (panel != null)
                    panel.SetActive(false);
            }
        }

        if (pauseTimeWhenOpen)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }

        // Bring to front inside its Canvas
        settingsPanel.transform.SetAsLastSibling();
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pauseTimeWhenOpen)
            Time.timeScale = previousTimeScale;
    }
}