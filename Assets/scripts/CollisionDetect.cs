using System.Collections;
using TMPro;
using UnityEngine;

public class CollisionDetect : MonoBehaviour
{
    [SerializeField] GameObject thePlayer;
    [SerializeField] GameObject playerAnim;
    [SerializeField] AudioSource collisionFX;
    [SerializeField] AudioSource gameFX;
    [SerializeField] AudioSource gameEndFX;
    [SerializeField] GameObject mainCam;
    [SerializeField] GameObject fadeOut;
    [SerializeField] segementGenerator segmentGen; // Optional: assign in Inspector, or auto-found at runtime

    [Header("Pause / End Panel")]
    [SerializeField] GameObject pauseMenuPanel;
    [SerializeField] GameObject pausedText; // Drag PausedText here
    [SerializeField] GameObject gameOverHeaderText; // Optional: drag your collision/game-over text here

    [Header("Collision Buttons (Only Play Again + Back)")]
    [SerializeField] GameObject playAgainButton;
    [SerializeField] GameObject backToMainMenuButton;
    [SerializeField] GameObject restartButton;
    [SerializeField] GameObject continueButton;

    [Header("Source HUD Counts (On Canvas)")]
    [SerializeField] TMP_Text hudCoinCount;
    [SerializeField] TMP_Text hudGemCount;
    [SerializeField] TMP_Text hudDistanceCount;

    [Header("Target Pause Panel Counts")]
    [SerializeField] TMP_Text coinsText;
    [SerializeField] TMP_Text gemsText;
    [SerializeField] TMP_Text distanceText;

    [SerializeField] bool pauseTimeOnOpen = false;

    private bool isHandlingCollision = false;

    void Awake()
    {
        if (segmentGen == null)
            segmentGen = FindFirstObjectByType<segementGenerator>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (isHandlingCollision) return;

        playerMovement movement = thePlayer != null ? thePlayer.GetComponent<playerMovement>() : null;
        if (movement == null)
            movement = other.GetComponentInParent<playerMovement>();

        if (movement == null) return;

        if (segmentGen == null)
            segmentGen = FindFirstObjectByType<segementGenerator>();

        if (segmentGen != null)
        {
            segmentGen.SetGameOver(true);
            segmentGen.CleanupPassedSegments();
        }

        CameraShake shake = mainCam != null ? mainCam.GetComponent<CameraShake>() : null;
        if (shake != null)
            shake.TriggerShockShake();

        isHandlingCollision = true;
        SaveLoad.saveData = true;
        StartCoroutine(CollisionEnd());
    }

    IEnumerator CollisionEnd()
    {
        if (collisionFX != null)
            collisionFX.Play();

        if (thePlayer != null)
        {
            playerMovement movement = thePlayer.GetComponent<playerMovement>();
            if (movement != null)
                movement.enabled = false;
        }

        if (playerAnim != null)
        {
            Animator anim = playerAnim.GetComponent<Animator>();
            if (anim != null)
                anim.Play("Falling Back Death");
        }

        if (mainCam != null)
        {
            Animator camAnim = mainCam.GetComponent<Animator>();
            if (camAnim != null)
                camAnim.Play("collisionCam");
        }

        yield return new WaitForSeconds(1f);

        if (fadeOut != null)
            fadeOut.SetActive(true);

        yield return new WaitForSeconds(3f);

        if (fadeOut != null)
            fadeOut.SetActive(false);

        if (gameFX != null)
            gameFX.Pause();

        if (gameEndFX != null)
            gameEndFX.Play();

        if (pausedText != null)
            pausedText.SetActive(false);

        if (gameOverHeaderText != null)
            gameOverHeaderText.SetActive(true);

        if (playAgainButton != null) playAgainButton.SetActive(true);
        if (backToMainMenuButton != null) backToMainMenuButton.SetActive(true);
        if (restartButton != null) restartButton.SetActive(false);
        if (continueButton != null) continueButton.SetActive(false);

        if (coinsText != null && hudCoinCount != null)
            coinsText.text = hudCoinCount.text;

        if (gemsText != null && hudGemCount != null)
            gemsText.text = hudGemCount.text;

        if (distanceText != null && hudDistanceCount != null)
            distanceText.text = hudDistanceCount.text;

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);

        if (pauseTimeOnOpen)
            Time.timeScale = 0f;
    }
}