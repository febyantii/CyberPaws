
using UnityEngine;
using UnityEngine.SceneManagement;

public class FrankieGameManager : MonoBehaviour
{
    [Header("========== MAIN PANELS ==========")]
    [SerializeField] private GameObject characterProfilePanel;
    [SerializeField] private GameObject smsPanel;
    [SerializeField] private GameObject gameDetailPanel;

    [Header("========== RESULT PANELS ==========")]
    [SerializeField] private GameObject congratulationPanel;
    [SerializeField] private GameObject tryAgainPanel;

    [Header("========== MAIN PANEL MANAGER ==========")]
    [SerializeField] private MainPanelManager mainPanelManager;

    private void Start()
    {
        SetupFrankie();
    }

    private void SetupFrankie()
    {
        if (characterProfilePanel != null)
            characterProfilePanel.SetActive(true);

        if (smsPanel != null)
            smsPanel.SetActive(false);

        if (gameDetailPanel != null)
            gameDetailPanel.SetActive(false);

        if (congratulationPanel != null)
            congratulationPanel.SetActive(false);

        if (tryAgainPanel != null)
            tryAgainPanel.SetActive(false);
    }

    public void ContinueFromProfile()
    {
        if (characterProfilePanel != null)
            characterProfilePanel.SetActive(false);

        if (smsPanel != null)
            smsPanel.SetActive(true);

        Debug.Log("FRANKIE → SMS Panel");
    }

    public void CheckDevice()
    {
        if (smsPanel != null)
            smsPanel.SetActive(false);

        if (gameDetailPanel != null)
            gameDetailPanel.SetActive(true);

        Debug.Log("FRANKIE → Game Detail");
    }

    public void ShowTryAgain()
    {
        if (gameDetailPanel != null)
            gameDetailPanel.SetActive(false);

        if (tryAgainPanel != null)
            tryAgainPanel.SetActive(true);

        Debug.Log("FRANKIE → Try Again Panel");
    }

    public void TryAgain()
    {
        if (tryAgainPanel != null)
            tryAgainPanel.SetActive(false);

        if (gameDetailPanel != null)
            gameDetailPanel.SetActive(true);

        Debug.Log("FRANKIE → Game Detail Again");
    }

    public void ShowCongratulation()
    {
        if (gameDetailPanel != null)
            gameDetailPanel.SetActive(false);

        if (congratulationPanel != null)
            congratulationPanel.SetActive(true);

        Debug.Log("FRANKIE → CONGRATULATION!");
    }

    public void ResetFrankieGame()
    {
        SetupFrankie();

        Debug.Log("Frankie game reset to initial state.");
    }

    // CONGRATULATION → CLOSING SCENE ACT 1
    public void BackToHome()
    {
        Debug.Log("FRANKIE COMPLETED → ClosingSceneAct1");

        SceneManager.LoadScene("ClosingSceneAct1");
    }
}
