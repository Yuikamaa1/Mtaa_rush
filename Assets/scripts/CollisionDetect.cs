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
    [SerializeField] segementGenerator segmentGen;

    [Header("Crash Animation")]
    [SerializeField] string fallBackStateName = "Falling Back Death";
    [SerializeField] string[] triggersToReset = { "Jump", "Slide", "Stumble" };

    [Header("Pause / End Panel")]
    [SerializeField] GameObject pauseMenuPanel;
    [SerializeField] GameObject pausedText;
    [SerializeField] GameObject gameOverHeaderText;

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
    private bool hasFallen = false;

    void Awake()
    {
        if (segmentGen == null)
            segmentGen = FindFirstObjectByType<segementGenerator>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (isHandlingCollision || hasFallen) return;

        // Find the playerMovement on the colliding object or its parents
        playerMovement hitMovement = other.GetComponentInParent<playerMovement>();
        if (hitMovement == null && thePlayer != null)
            hitMovement = thePlayer.GetComponent<playerMovement>();

        if (hitMovement == null) return;

        isHandlingCollision = true;
        hasFallen = true;

        if (segmentGen == null)
            segmentGen = FindFirstObjectByType<segementGenerator>();

        if (segmentGen != null)
        {
            segmentGen.SetGameOver(true);
            segmentGen.CleanupPassedSegments();
        }

        // Prefer the colliding character's own camera if available, else fallback to mainCam
        GameObject activeCam = mainCam;
        Camera hitCam = hitMovement.GetComponentInChildren<Camera>(true);
        if (hitCam != null)
            activeCam = hitCam.gameObject;

        CameraShake shake = activeCam != null ? activeCam.GetComponent<CameraShake>() : null;
        if (shake != null)
            shake.TriggerShockShake();

        SaveLoad.saveData = true;
        StartCoroutine(CollisionEnd(hitMovement, activeCam));
    }

    IEnumerator CollisionEnd(playerMovement hitMovement, GameObject activeCam)
    {
        if (collisionFX != null)
            collisionFX.Play();

        if (hitMovement != null)
            hitMovement.enabled = false;

        // Resolve Animator from the colliding character first, then fallback to playerAnim
        Animator targetAnim = null;
        if (hitMovement != null)
        {
            targetAnim = hitMovement.playerAnimator != null
                ? hitMovement.playerAnimator
                : hitMovement.GetComponentInChildren<Animator>(true);
        }

        if (targetAnim == null && playerAnim != null)
            targetAnim = playerAnim.GetComponent<Animator>();

        if (targetAnim != null)
        {
            // Ensure the mesh/animator GameObject is active so CrossFade/Play runs
            if (!targetAnim.gameObject.activeInHierarchy)
                targetAnim.gameObject.SetActive(true);

            targetAnim.applyRootMotion = false;
            ResetConflictingTriggers(targetAnim);
            targetAnim.CrossFadeInFixedTime(fallBackStateName, 0.08f, 0, 0f);
        }

        if (activeCam != null)
        {
            Animator camAnim = activeCam.GetComponent<Animator>();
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

    private void ResetConflictingTriggers(Animator anim)
    {
        if (anim == null || triggersToReset == null) return;

        for (int i = 0; i < triggersToReset.Length; i++)
        {
            string trig = triggersToReset[i];
            if (!string.IsNullOrEmpty(trig))
                anim.ResetTrigger(trig);
        }
    }
}