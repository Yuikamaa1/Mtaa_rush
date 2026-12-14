using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterCardUI : MonoBehaviour
{
    [Header("Avatar (Assign Image OR RawImage)")]
    [SerializeField] private Image avatarImage;
    [SerializeField] private RawImage avatarRawImage;

    [Header("Card Text & Visuals")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private GameObject selectedBorder;
    [SerializeField] private Image cardBackground;

    [Header("Card Colors")]
    [SerializeField] private Color normalColor = new Color(0.12f, 0.16f, 0.25f, 0.95f);
    [SerializeField] private Color previewingColor = new Color(0.20f, 0.28f, 0.42f, 1f);

    public void SetupCard(
        string displayName,
        Sprite spriteAvatar,
        Texture textureAvatar,
        bool isOwned,
        int coinPrice,
        bool isEquipped,
        bool isPreviewing)
    {
        if (nameText != null)
            nameText.text = displayName;

        if (avatarImage != null && spriteAvatar != null)
            avatarImage.sprite = spriteAvatar;

        if (avatarRawImage != null)
        {
            if (textureAvatar != null)
                avatarRawImage.texture = textureAvatar;
            else if (spriteAvatar != null && spriteAvatar.texture != null)
                avatarRawImage.texture = spriteAvatar.texture;
        }

        if (lockIcon != null)
            lockIcon.SetActive(!isOwned);

        if (selectedBorder != null)
            selectedBorder.SetActive(isPreviewing);

        if (cardBackground != null)
            cardBackground.color = isPreviewing ? previewingColor : normalColor;

        if (statusText != null)
        {
            if (isEquipped)
            {
                statusText.text = "EQUIPPED";
                statusText.color = Color.green;
            }
            else if (isOwned)
            {
                statusText.text = "FREE / OWNED";
                statusText.color = Color.cyan;
            }
            else
            {
                statusText.text = $"{coinPrice:N0} COINS";
                statusText.color = Color.yellow;
            }
        }
    }
}