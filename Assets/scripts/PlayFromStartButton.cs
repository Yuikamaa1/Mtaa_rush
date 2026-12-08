using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayFromStartButton : MonoBehaviour
{
    public void PlayFromStart()
    {
        Time.timeScale = 1f;
        masterInfo.coinCount = 0;
        RunStats.coinsCollected = 0;
        RunStats.gemsCollected = 0;

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}