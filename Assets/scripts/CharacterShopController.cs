using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

[Serializable]
public class CharacterData
{
    public string characterID;               // "minneh", "granny", "claire", "lola"
    public string displayName;               // "Minneh", "Granny", "Claire", "Lola"
    public GameObject prefab;                // 3D character prefab placed at spawnPoint
    public string previewAnimState = "Idle"; // Animator state name to play when shown
    public Sprite avatarSprite;              // Used if Card uses Image
    public Texture avatarTexture;            // Used if Card uses RawImage
    public int coinPrice;
    public bool isFreeByDefault;
}

public class CharacterShopController : MonoBehaviour
{
    [Header("4 Characters (Minneh & Granny Free + Claire & Lola Paid)")]
    [SerializeField] private CharacterData[] characters = new CharacterData[4];
    [SerializeField] private Transform spawnPoint;

    [Header("Currency HUD")]
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text gemText;

    [Header("Action / Equip / Buy UI")]
    [SerializeField] private TMP_Text selectedNameText;
    [SerializeField] private TMP_Text statusInfoText;
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionButtonText;

    [Header("Optional Not Enough Coins Popup")]
    [SerializeField] private GameObject notEnoughCoinsPopup;
    [SerializeField] private TMP_Text notEnoughCoinsPopupText;

    [Header("4 Character Cards")]
    [SerializeField] private CharacterCardUI[] characterCards = new CharacterCardUI[4];

    [Header("Audio / Background Music")]
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private AudioClip shopBackgroundMusic;
    [Range(0f, 1f)][SerializeField] private float musicVolume = 0.5f;
    [SerializeField] private bool loopMusic = true;

    [Header("Scene Navigation")]
    [SerializeField] private string mainMenuSceneName = "mainMenu";

    private GameObject[] spawnedModels;
    private int previewIndex = 0;
    private int playerCoins;
    private int playerGems;
    private Coroutine popupCoroutine;

    void Start()
    {
        SetupBackgroundMusic();

        playerCoins = PlayerPrefs.GetInt("COINSAVE", 0);
        playerGems = PlayerPrefs.GetInt("GEMSAVE", 0);

        if (notEnoughCoinsPopup != null)
            notEnoughCoinsPopup.SetActive(false);

        for (int i = 0; i < characters.Length; i++)
        {
            if (characters[i] != null && characters[i].isFreeByDefault && !string.IsNullOrEmpty(characters[i].characterID))
            {
                PlayerPrefs.SetInt("OWNED_" + characters[i].characterID, 1);
            }
        }

        SpawnAllModelsAtPedestal();
        WireCardButtons();

        int savedEquipped = PlayerPrefs.GetInt(SelectedCharacterLoader.SELECTED_CHARACTER_KEY, 0);
        previewIndex = Mathf.Clamp(savedEquipped, 0, Mathf.Max(0, characters.Length - 1));

        UpdateCurrencyUI();
        SelectCharacter(previewIndex);
    }

    private void SetupBackgroundMusic()
    {
        if (bgmAudioSource == null)
        {
            bgmAudioSource = GetComponent<AudioSource>();
            if (bgmAudioSource == null)
                bgmAudioSource = gameObject.AddComponent<AudioSource>();
        }

        bgmAudioSource.playOnAwake = false;
        bgmAudioSource.loop = loopMusic;
        bgmAudioSource.volume = musicVolume;

        if (shopBackgroundMusic != null)
        {
            bgmAudioSource.clip = shopBackgroundMusic;
            if (!bgmAudioSource.isPlaying)
                bgmAudioSource.Play();
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (bgmAudioSource != null)
            bgmAudioSource.volume = musicVolume;
    }

    private void SpawnAllModelsAtPedestal()
    {
        int count = characters != null ? characters.Length : 0;
        spawnedModels = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            CharacterData c = characters[i];
            if (c != null && c.prefab != null && spawnPoint != null)
            {
                GameObject instance = Instantiate(c.prefab, spawnPoint.position, spawnPoint.rotation, spawnPoint);
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                instance.SetActive(false);
                spawnedModels[i] = instance;
            }
        }
    }

    private void WireCardButtons()
    {
        if (characterCards == null) return;

        for (int i = 0; i < characterCards.Length; i++)
        {
            if (characterCards[i] == null) continue;
            int capturedIndex = i;
            Button btn = characterCards[i].GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => SelectCharacter(capturedIndex));
            }
        }
    }

    public void SelectCharacter(int index)
    {
        if (characters == null || characters.Length == 0) return;

        previewIndex = Mathf.Clamp(index, 0, characters.Length - 1);
        CharacterData selected = characters[previewIndex];
        if (selected == null) return;

        for (int i = 0; i < spawnedModels.Length; i++)
        {
            if (spawnedModels[i] == null) continue;
            bool shouldShow = (i == previewIndex);
            spawnedModels[i].SetActive(shouldShow);

            if (shouldShow && !string.IsNullOrEmpty(selected.previewAnimState))
            {
                Animator anim = spawnedModels[i].GetComponentInChildren<Animator>();
                if (anim != null && anim.runtimeAnimatorController != null)
                {
                    anim.Play(selected.previewAnimState, 0, 0f);
                }
            }
        }

        if (selectedNameText != null)
            selectedNameText.text = selected.displayName;

        UpdateActionButton(selected);
        RefreshAllCards();
    }

    private bool IsCharacterOwned(CharacterData c)
    {
        if (c == null) return false;
        if (c.isFreeByDefault) return true;
        if (string.IsNullOrEmpty(c.characterID)) return false;
        return PlayerPrefs.GetInt("OWNED_" + c.characterID, 0) == 1;
    }

    private void UpdateActionButton(CharacterData c)
    {
        bool owned = IsCharacterOwned(c);
        int equippedIndex = PlayerPrefs.GetInt(SelectedCharacterLoader.SELECTED_CHARACTER_KEY, 0);
        bool isEquipped = owned && equippedIndex == previewIndex;

        if (owned)
        {
            if (statusInfoText != null)
            {
                statusInfoText.color = Color.white;
                statusInfoText.text = c.isFreeByDefault ? "FREE / OWNED" : "OWNED";
            }

            if (actionButtonText != null)
                actionButtonText.text = isEquipped ? "EQUIPPED" : "EQUIP";

            if (actionButton != null)
                actionButton.interactable = !isEquipped;
        }
        else
        {
            if (statusInfoText != null)
            {
                statusInfoText.color = Color.white;
                statusInfoText.text = $"UNLOCK FOR {c.coinPrice:N0} COINS";
            }

            if (actionButtonText != null)
                actionButtonText.text = "BUY";

            if (actionButton != null)
                actionButton.interactable = true;
        }
    }

    private void RefreshAllCards()
    {
        if (characterCards == null || characters == null) return;
        int equippedIndex = PlayerPrefs.GetInt(SelectedCharacterLoader.SELECTED_CHARACTER_KEY, 0);

        for (int i = 0; i < characterCards.Length; i++)
        {
            if (characterCards[i] == null || i >= characters.Length || characters[i] == null) continue;

            CharacterData c = characters[i];
            bool owned = IsCharacterOwned(c);
            bool isEquipped = owned && equippedIndex == i;
            bool isPreviewing = (i == previewIndex);

            characterCards[i].SetupCard(
                c.displayName,
                c.avatarSprite,
                c.avatarTexture,
                owned,
                c.coinPrice,
                isEquipped,
                isPreviewing
            );
        }
    }

    public void OnEquipOrBuyClicked()
    {
        if (characters == null || characters.Length == 0) return;
        CharacterData c = characters[previewIndex];
        if (c == null) return;

        bool owned = IsCharacterOwned(c);

        if (!owned)
        {
            if (playerCoins >= c.coinPrice)
            {
                playerCoins -= c.coinPrice;
                PlayerPrefs.SetInt("COINSAVE", playerCoins);

                if (!string.IsNullOrEmpty(c.characterID))
                    PlayerPrefs.SetInt("OWNED_" + c.characterID, 1);

                PlayerPrefs.SetInt(SelectedCharacterLoader.SELECTED_CHARACTER_KEY, previewIndex);
                PlayerPrefs.Save();

                UpdateCurrencyUI();
                SelectCharacter(previewIndex);
            }
            else
            {
                ShowNotEnoughCoinsMessage();
            }
        }
        else
        {
            PlayerPrefs.SetInt(SelectedCharacterLoader.SELECTED_CHARACTER_KEY, previewIndex);
            PlayerPrefs.Save();
            SelectCharacter(previewIndex);
        }
    }

    private void ShowNotEnoughCoinsMessage()
    {
        if (statusInfoText != null)
        {
            statusInfoText.color = Color.red;
            statusInfoText.text = "No enough coins";
        }

        if (notEnoughCoinsPopup != null)
        {
            if (notEnoughCoinsPopupText != null)
                notEnoughCoinsPopupText.text = "No enough coins";

            if (popupCoroutine != null)
                StopCoroutine(popupCoroutine);

            popupCoroutine = StartCoroutine(HidePopupAfterDelay(1.5f));
        }
    }

    private IEnumerator HidePopupAfterDelay(float delay)
    {
        notEnoughCoinsPopup.SetActive(true);
        yield return new WaitForSeconds(delay);
        notEnoughCoinsPopup.SetActive(false);
    }

    public void GoBackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void UpdateCurrencyUI()
    {
        if (coinText != null) coinText.text = playerCoins.ToString("N0");
        if (gemText != null) gemText.text = playerGems.ToString("N0");
    }
}