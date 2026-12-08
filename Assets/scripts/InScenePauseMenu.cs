using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InScenePauseMenu : MonoBehaviour
{
    [Header("Panel & Header References")]
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject pausedText;
    [SerializeField] private GameObject gameOverHeaderText;

    [Header("Countdown UI")]
    [SerializeField] private GameObject countdownObject;
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private float stepDuration = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource gameMusic;
    [SerializeField] private AudioSource pauseFX;
    [SerializeField] private AudioSource countdownFX;
    [SerializeField] private bool playCountdownFXEveryTick = true;

    [Header("Run Stats UI (Optional)")]
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text gemsText;

    [Header("Scene Names")]
    [SerializeField] private string mainMenuSceneName = "mainMenu";

    private bool isResuming = false;
    private string initialCountdownValue = "3";

    void Awake()
    {
        if (countdownText != null && !string.IsNullOrWhiteSpace(countdownText.text))
            initialCountdownValue = countdownText.text.Trim();
    }

    void Start()
    {
        Time.timeScale = 1f;

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        if (countdownObject != null)
            countdownObject.SetActive(false);

        if (pauseFX != null)
            pauseFX.Stop();

        if (countdownFX != null)
            countdownFX.Stop();
    }

    public void PauseGame()
    {
        if (isResuming) return;

        Time.timeScale = 0f;

        if (countdownFX != null && countdownFX.isPlaying)
            countdownFX.Stop();

        if (gameMusic != null && gameMusic.isPlaying)
            gameMusic.Pause();

        if (pauseFX != null)
            pauseFX.Play();

        if (pausedText != null)
            pausedText.SetActive(true);

        if (gameOverHeaderText != null)
            gameOverHeaderText.SetActive(false);

        if (countdownText != null)
            countdownText.text = initialCountdownValue;

        if (countdownObject != null)
            countdownObject.SetActive(false);

        if (coinsText != null)
            coinsText.text = RunStats.coinsCollected.ToString();

        if (gemsText != null)
            gemsText.text = RunStats.gemsCollected.ToString();

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);
    }

    public void ContinueGame()
    {
        if (isResuming) return;
        StartCoroutine(ResumeCountdownRoutine());
    }

    private IEnumerator ResumeCountdownRoutine()
    {
        isResuming = true;

        // Stop PauseFX immediately when leaving the pause menu for countdown
        if (pauseFX != null && pauseFX.isPlaying)
            pauseFX.Stop();

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        if (countdownObject != null)
            countdownObject.SetActive(true);

        int startNumber = 3;
        if (countdownText != null && int.TryParse(countdownText.text.Trim(), out int parsed))
            startNumber = Mathf.Max(1, parsed);

        if (!playCountdownFXEveryTick && countdownFX != null)
            countdownFX.Play();

        for (int current = startNumber; current >= 1; current--)
        {
            if (countdownText != null)
                countdownText.text = current.ToString();

            if (playCountdownFXEveryTick && countdownFX != null)
            {
                countdownFX.Stop();
                countdownFX.Play();
            }

            yield return new WaitForSecondsRealtime(stepDuration);
        }

        if (countdownFX != null && countdownFX.isPlaying)
            countdownFX.Stop();

        if (countdownObject != null)
            countdownObject.SetActive(false);

        if (countdownText != null)
            countdownText.text = initialCountdownValue;

        if (gameMusic != null)
            gameMusic.UnPause();

        Time.timeScale = 1f;
        isResuming = false;
    }

    public void RestartGame()
    {
        StopAllCoroutines();
        isResuming = false;

        if (countdownObject != null)
            countdownObject.SetActive(false);

        if (countdownText != null)
            countdownText.text = initialCountdownValue;

        if (pauseFX != null && pauseFX.isPlaying)
            pauseFX.Stop();

        if (countdownFX != null && countdownFX.isPlaying)
            countdownFX.Stop();

        Time.timeScale = 1f;
        RunStats.ResetRun();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
    }

    public void BackToMainMenu()
    {
        StopAllCoroutines();
        isResuming = false;

        if (countdownObject != null)
            countdownObject.SetActive(false);

        if (countdownText != null)
            countdownText.text = initialCountdownValue;

        if (pauseFX != null && pauseFX.isPlaying)
            pauseFX.Stop();

        if (countdownFX != null && countdownFX.isPlaying)
            countdownFX.Stop();

        Time.timeScale = 1f;
        RunStats.ResetRun();
        SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
    }
}