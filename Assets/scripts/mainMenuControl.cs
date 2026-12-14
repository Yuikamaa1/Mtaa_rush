using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class mainMenuControl : MonoBehaviour
{
    [SerializeField] GameObject fadeOut;

    [SerializeField] GameObject bounceText;
    [SerializeField] GameObject bigButton;
    [SerializeField] GameObject animCam;
    [SerializeField] GameObject mainCam;
    [SerializeField] GameObject menuControls;
    [SerializeField] AudioSource buttonSelect;
    [SerializeField] AudioSource mainMenuFX;
    public static bool hasClicked;
    [SerializeField] GameObject staticCam;
    [SerializeField] GameObject fadeIn;

    [SerializeField] int loadedCoins;
    [SerializeField] int loadedGems;
    [SerializeField] int loadedDistance;
    [SerializeField] GameObject coinDisplay;
    [SerializeField] GameObject gemDisplay;
    [SerializeField] GameObject distanceDisplay;

    [Header("HUD Visibility")]
    [SerializeField] GameObject mainMenuCurrencyHud;
    [SerializeField] GameObject[] extraHudObjects;

    [Header("Quit Confirmation UI")]
    [SerializeField] GameObject quitConfirmPanel;
    [SerializeField] float quitFadeDelay = 0.5f;

    void Start()
    {
        PlayMainMenuFX();

        if (quitConfirmPanel != null)
            quitConfirmPanel.SetActive(false);

        // Keep coin/gem/distance HUD hidden initially until triggered
        SetHudDisplaysVisible(hasClicked);
        StartCoroutine(FadeInTurnOff());

        if (hasClicked == true)
        {
            if (staticCam != null) staticCam.SetActive(true);
            if (animCam != null) animCam.SetActive(false);
            if (menuControls != null) menuControls.SetActive(true);
            if (bounceText != null) bounceText.SetActive(false);
            if (bigButton != null) bigButton.SetActive(false);
        }
    }

    void Update()
    {
    }

    private void PlayMainMenuFX()
    {
        if (mainMenuFX != null)
        {
            mainMenuFX.loop = true;
            if (!mainMenuFX.isPlaying)
                mainMenuFX.Play();
        }
    }

    public void MenuBeginButton()
    {
        StartCoroutine(AnimCam());
    }

    public void startGame()
    {
        SetHudDisplaysVisible(true);
        StartCoroutine(startButton());
    }

    // Hook this to the "Quit Game" button's OnClick()
    public void OpenQuitConfirmation()
    {
        if (buttonSelect != null)
            buttonSelect.Play();

        if (quitConfirmPanel != null)
            quitConfirmPanel.SetActive(true);
    }

    // Hook this to the "No / Cancel" button inside the confirmation popup
    public void CancelQuitGame()
    {
        if (buttonSelect != null)
            buttonSelect.Play();

        if (quitConfirmPanel != null)
            quitConfirmPanel.SetActive(false);
    }

    // Hook this to the "Yes / Confirm" button inside the confirmation popup
    public void ConfirmQuitGame()
    {
        StartCoroutine(QuitGameRoutine());
    }

    private IEnumerator QuitGameRoutine()
    {
        if (buttonSelect != null)
            buttonSelect.Play();

        if (mainMenuFX != null && mainMenuFX.isPlaying)
            mainMenuFX.Stop();

        if (fadeOut != null)
            fadeOut.SetActive(true);

        yield return new WaitForSecondsRealtime(quitFadeDelay);

        PlayerPrefs.Save();
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    IEnumerator startButton()
    {
        if (buttonSelect != null)
            buttonSelect.Play();

        if (mainMenuFX != null && mainMenuFX.isPlaying)
            mainMenuFX.Stop();

        if (fadeOut != null)
            fadeOut.SetActive(true);

        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("desertRun");
    }

    IEnumerator AnimCam()
    {
        if (animCam != null)
        {
            Animator camAnim = animCam.GetComponent<Animator>();
            if (camAnim != null)
                camAnim.Play("AnimMenuCam");
        }

        if (bounceText != null) bounceText.SetActive(false);
        if (bigButton != null) bigButton.SetActive(false);

        yield return new WaitForSeconds(1.5f);

        if (fadeIn != null) fadeIn.SetActive(false);
        if (mainCam != null) mainCam.SetActive(true);
        if (animCam != null) animCam.SetActive(false);
        if (menuControls != null) menuControls.SetActive(true);

        SetHudDisplaysVisible(true);
        hasClicked = true;
    }

    IEnumerator FadeInTurnOff()
    {
        yield return new WaitForSeconds(0.05f);
        RefreshHudTexts();

        yield return new WaitForSeconds(1);
        if (fadeIn != null) fadeIn.SetActive(false);
    }

    private void RefreshHudTexts()
    {
        loadedCoins = PlayerPrefs.GetInt("COINSAVE", 0);
        loadedGems = PlayerPrefs.GetInt("GEMSAVE", 0);
        loadedDistance = PlayerPrefs.GetInt("DISTANCESAVE", 0);

        if (coinDisplay != null)
        {
            var tmp = coinDisplay.GetComponentInChildren<TMPro.TMP_Text>(true);
            if (tmp != null) tmp.text = FormatCoins(loadedCoins);
        }

        if (gemDisplay != null)
        {
            var tmp = gemDisplay.GetComponentInChildren<TMPro.TMP_Text>(true);
            if (tmp != null) tmp.text = loadedGems.ToString();
        }

        if (distanceDisplay != null)
        {
            var tmp = distanceDisplay.GetComponentInChildren<TMPro.TMP_Text>(true);
            if (tmp != null) tmp.text = FormatDistance(loadedDistance);
        }
    }

    private void SetHudDisplaysVisible(bool visible)
    {
        if (mainMenuCurrencyHud != null)
            mainMenuCurrencyHud.SetActive(visible);

        if (coinDisplay != null) coinDisplay.SetActive(visible);
        if (gemDisplay != null) gemDisplay.SetActive(visible);
        if (distanceDisplay != null) distanceDisplay.SetActive(visible);

        if (extraHudObjects != null)
        {
            for (int i = 0; i < extraHudObjects.Length; i++)
            {
                if (extraHudObjects[i] != null)
                    extraHudObjects[i].SetActive(visible);
            }
        }

        if (visible)
            RefreshHudTexts();
    }

    private string FormatCoins(int coins)
    {
        if (coins >= 1000)
        {
            float inThousands = coins / 1000f;
            return inThousands.ToString("0.#") + "k";
        }
        return coins.ToString();
    }

    private string FormatDistance(int distance)
    {
        if (distance >= 1000)
        {
            float inKm = distance / 1000f;
            return inKm.ToString("0.#") + " km";
        }
        return distance.ToString() + " m";
    }
    public void OpenCharacterShop()
    {
        if (buttonSelect != null)
            buttonSelect.Play();

        if (mainMenuFX != null && mainMenuFX.isPlaying)
            mainMenuFX.Stop();

        SceneManager.LoadScene("chooseCharacter");
    }
}