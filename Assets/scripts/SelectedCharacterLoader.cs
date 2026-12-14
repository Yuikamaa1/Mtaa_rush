using UnityEngine;

public class SelectedCharacterLoader : MonoBehaviour
{
    public const string SELECTED_CHARACTER_KEY = "SELECTED_CHARACTER_INDEX";

    [Header("Order Must Match Shop: 0 = Minneh, 1 = Granny, 2 = Claire, 3 = Lola")]
    [SerializeField] private GameObject[] characterModels = new GameObject[4];

    void Awake()
    {
        ApplySelectedCharacter();
    }

    public void ApplySelectedCharacter()
    {
        if (characterModels == null || characterModels.Length == 0)
            return;

        int selectedIndex = PlayerPrefs.GetInt(SELECTED_CHARACTER_KEY, 0);
        selectedIndex = Mathf.Clamp(selectedIndex, 0, characterModels.Length - 1);

        for (int i = 0; i < characterModels.Length; i++)
        {
            if (characterModels[i] != null)
                characterModels[i].SetActive(i == selectedIndex);
        }
    }
}