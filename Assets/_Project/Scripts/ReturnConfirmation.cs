using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnConfirmation : MonoBehaviour
{
    [Header("Confirmation Panels")]
    public GameObject returnHomeConfirmationPanel;
    public GameObject returnRulesConfirmationPanel;

    public static bool OpenRulesAfterLoad = false;

    private void Awake()
    {
        // PAKSA KEDUA POPUP MATI SAAT LEVEL DIMUAT
        if (returnHomeConfirmationPanel != null)
            returnHomeConfirmationPanel.SetActive(false);

        if (returnRulesConfirmationPanel != null)
            returnRulesConfirmationPanel.SetActive(false);
    }

    // HOME BUTTON
    public void ShowHomeConfirmation()
    {
        if (returnHomeConfirmationPanel != null)
            returnHomeConfirmationPanel.SetActive(true);
    }

    // RULES BUTTON
    public void ShowRulesConfirmation()
    {
        if (returnRulesConfirmationPanel != null)
            returnRulesConfirmationPanel.SetActive(true);
    }

    // CANCEL HOME
    public void CancelHomeReturn()
    {
        if (returnHomeConfirmationPanel != null)
            returnHomeConfirmationPanel.SetActive(false);
    }

    // CANCEL RULES
    public void CancelRulesReturn()
    {
        if (returnRulesConfirmationPanel != null)
            returnRulesConfirmationPanel.SetActive(false);
    }

    // CONFIRM HOME
    public void ConfirmHomeReturn()
    {
        OpenRulesAfterLoad = false;
        SceneManager.LoadScene("MainMenu");
    }

    // CONFIRM RULES
    public void ConfirmRulesReturn()
    {
        OpenRulesAfterLoad = true;
        SceneManager.LoadScene("MainMenu");
    }
}