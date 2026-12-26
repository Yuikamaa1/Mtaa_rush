using UnityEngine;
using UnityEngine.UI;

public class TermsPanelController : MonoBehaviour
{
    [Header("Panels & Buttons")]
    public GameObject termsPanel;
    public Button openTermsButton;
    public Button closeTermsButton;

    [Header("Optional: Reset Scroll to Top on Open")]
    public ScrollRect termsScrollRect;

    private void Awake()
    {
        if (openTermsButton != null)
        {
            openTermsButton.onClick.RemoveListener(OpenTerms);
            openTermsButton.onClick.AddListener(OpenTerms);
        }

        if (closeTermsButton != null)
        {
            closeTermsButton.onClick.RemoveListener(CloseTerms);
            closeTermsButton.onClick.AddListener(CloseTerms);
        }

        if (termsPanel != null)
            termsPanel.SetActive(false);
    }

    public void OpenTerms()
    {
        if (termsPanel == null) return;

        termsPanel.transform.SetAsLastSibling();
        termsPanel.SetActive(true);

        if (termsScrollRect != null)
            termsScrollRect.verticalNormalizedPosition = 1f; // Scroll to top
    }

    public void CloseTerms()
    {
        if (termsPanel != null)
            termsPanel.SetActive(false);
    }
}