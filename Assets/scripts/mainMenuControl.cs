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
    public static bool hasClicked;
    [SerializeField] GameObject staticCam;
    [SerializeField] GameObject fadeIn;


    [SerializeField] int loadedCoins;
    [SerializeField] int loadedGems;
    [SerializeField] int loadedDistance;
    [SerializeField] GameObject coinDisplay;
    [SerializeField] GameObject gemDisplay;
    [SerializeField] GameObject distanceDisplay;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartCoroutine(FadeInTurnOff());

        if (hasClicked == true)
        {
            staticCam.SetActive(true);
            animCam.SetActive(false);
            menuControls.SetActive(true);
            bounceText.SetActive(false);
            bigButton.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void MenuBeginButton()
    {
        StartCoroutine(AnimCam());
    }
    public void startGame()
    {
        StartCoroutine(startButton());
    }

    IEnumerator startButton()
    {
        buttonSelect.Play();
        fadeOut.SetActive(true);
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(3); //current scene was 2
    }
    IEnumerator AnimCam()
    {
        animCam.GetComponent<Animator>().Play("AnimMenuCam");
        bounceText.SetActive(false);
        bigButton.SetActive(false);
        yield return new WaitForSeconds(1.5f);
        fadeIn.SetActive(false);
        mainCam.SetActive(true);
        animCam.SetActive(false);
        menuControls.SetActive(true);
        hasClicked = true;
    }
    IEnumerator FadeInTurnOff()
    {
        yield return new WaitForSeconds(0.05f);

        loadedCoins = PlayerPrefs.GetInt("COINSAVE");
        loadedGems = PlayerPrefs.GetInt("GEMSAVE");
        loadedDistance = PlayerPrefs.GetInt("DISTANCESAVE");

        coinDisplay.GetComponent<TMPro.TMP_Text>().text = FormatCoins(loadedCoins);
        gemDisplay.GetComponent<TMPro.TMP_Text>().text = "" + loadedGems;
        distanceDisplay.GetComponent<TMPro.TMP_Text>().text = FormatDistance(loadedDistance);


        yield return new WaitForSeconds(1);
        fadeIn.SetActive(false);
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
}