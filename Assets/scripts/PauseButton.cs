using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseButton : MonoBehaviour
{
    [Header("Panel To Open")]
    [SerializeField] private GameObject pauseMenuPanel;

    [Header("Header UI")]
    [SerializeField] private GameObject pausedText;
    [SerializeField] private GameObject gameOverHeaderText;

    [Header("Audio")]
    [SerializeField] private AudioSource gameMusic;
    [SerializeField] private AudioSource pauseFX;

    [Header("Pause Buttons (Shown on Pause)")]
    [SerializeField] private GameObject restartButton;
    [SerializeField] private GameObject continueButton;
    [SerializeField] private GameObject backToMainMenuButton;

    [Header("Collision-Only Button (Hidden on Pause)")]
    [SerializeField] private GameObject playAgainButton;

    [Header("Source HUD Counts (On Canvas)")]
    [SerializeField] private TMP_Text hudCoinCount;
    [SerializeField] private TMP_Text hudGemCount;
    [SerializeField] private TMP_Text hudDistanceCount;

    [Header("Target Pause Panel Counts")]
    [SerializeField] private TMP_Text pauseCoinCount;
    [SerializeField] private TMP_Text pauseGemCount;
    [SerializeField] private TMP_Text pauseDistanceCount;

    void Start()
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        if (pauseFX != null)
            pauseFX.Stop();
    }

    public void OnPauseClicked()
    {
        if (pauseMenuPanel != null && pauseMenuPanel.activeSelf)
            return;

        RunStats.lastGameplayScene = SceneManager.GetActiveScene().name;
        Time.timeScale = 0f;

        // Pause gameplay music and play PauseFX
        if (gameMusic != null && gameMusic.isPlaying)
            gameMusic.Pause();

        if (pauseFX != null)
            pauseFX.Play();

        if (pausedText != null) pausedText.SetActive(true);
        if (gameOverHeaderText != null) gameOverHeaderText.SetActive(false);

        if (restartButton != null) restartButton.SetActive(true);
        if (continueButton != null) continueButton.SetActive(true);
        if (backToMainMenuButton != null) backToMainMenuButton.SetActive(true);
        if (playAgainButton != null) playAgainButton.SetActive(false);

        if (pauseCoinCount != null && hudCoinCount != null)
            pauseCoinCount.text = hudCoinCount.text;

        if (pauseGemCount != null && hudGemCount != null)
            pauseGemCount.text = hudGemCount.text;

        if (pauseDistanceCount != null && hudDistanceCount != null)
            pauseDistanceCount.text = hudDistanceCount.text;

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);
    }
}