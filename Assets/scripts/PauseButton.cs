using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseButton : MonoBehaviour
{
    [SerializeField] private string pauseSceneName = "pausePlay";

    public void OnPauseClicked()
    {
        if (SceneManager.GetSceneByName(pauseSceneName).isLoaded)
            return;

        RunStats.lastGameplayScene = SceneManager.GetActiveScene().name;
        Time.timeScale = 0f;
        SceneManager.LoadScene(pauseSceneName, LoadSceneMode.Additive);
    }
}