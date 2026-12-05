using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PausePlayButtons : MonoBehaviour
{
    [Header("Collected Items UI (Optional)")]
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text gemsText;

    [Header("Scene Names")]
    [SerializeField] private string pauseSceneName = "pausePlay";
    [SerializeField] private string mainMenuSceneName = "mainMenu";
    [SerializeField] private string fallbackGameplayScene = "desertRun";

    void Start()
    {
        Time.timeScale = 0f;

        if (coinsText != null)
            coinsText.text = RunStats.coinsCollected.ToString();

        if (gemsText != null)
            gemsText.text = RunStats.gemsCollected.ToString();
    }

    // 1. CONTINUE BUTTON: Unloads pausePlay if loaded additively over gameplay,
    // or falls back to loading the gameplay scene if pausePlay is the only scene open.
    public void ContinueGame()
    {
        Time.timeScale = 1f;

        if (SceneManager.sceneCount > 1 && SceneManager.GetSceneByName(pauseSceneName).isLoaded)
        {
            SceneManager.UnloadSceneAsync(pauseSceneName);
        }
        else
        {
            string targetScene = string.IsNullOrEmpty(RunStats.lastGameplayScene)
                ? fallbackGameplayScene
                : RunStats.lastGameplayScene;

            SceneManager.LoadScene(targetScene, LoadSceneMode.Single);
        }
    }

    // 2. RESTART BUTTON: Resets run stats and reloads the gameplay scene from the start
    public void RestartGame()
    {
        Time.timeScale = 1f;
        RunStats.ResetRun();

        string targetScene = string.IsNullOrEmpty(RunStats.lastGameplayScene)
            ? fallbackGameplayScene
            : RunStats.lastGameplayScene;

        SceneManager.LoadScene(targetScene, LoadSceneMode.Single);
    }

    // 3. BACK BUTTON: Resets run stats and returns to mainMenu
    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        RunStats.ResetRun();
        SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
    }
}