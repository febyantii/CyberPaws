
using UnityEngine;
using UnityEngine.UI;

public class MainPanelManager8 : MonoBehaviour
{
    [Header("MAIN GAME PANEL")]
    public GameObject mainGamePanel;

    [Header("CHARACTER PANELS")]
    public GameObject paulaGamePanel;
    public GameObject kevinGamePanel;
    public GameObject bellaGamePanel;

    [Header("TRY AGAIN PANEL")]
    public GameObject tryAgainPanel;

    [Header("CHARACTER BUTTONS")]
    public Button paulaButton;
    public Button kevinButton;
    public Button bellaButton;

    [Header("TIMER MANAGER")]
    public GameTimerManager timerManager;

    [Header("PAULA MANAGER")]
    public PaulaGameManager paulaManager;

    private bool paulaCompleted = false;
    private bool kevinCompleted = false;
    private bool bellaCompleted = false;

    private bool tryAgainShown = false;

    private void Start()
    {
        paulaButton.onClick.AddListener(StartPaula);
        kevinButton.onClick.AddListener(StartKevin);
        bellaButton.onClick.AddListener(StartBella);

        // Hide Try Again panel at the beginning
        if (tryAgainPanel != null)
            tryAgainPanel.SetActive(false);

        ShowMainGamePanel();
    }

    private void Update()
    {
        // Check whether the timer has run out
        if (timerManager != null &&
            timerManager.IsGameFailed &&
            !bellaCompleted &&
            !tryAgainShown)
        {
            ShowTryAgainPanel();
        }
    }

    // =====================================
    // MAIN PANEL
    // =====================================

    public void ShowMainGamePanel()
    {
        if (timerManager != null && timerManager.IsGameFailed)
        {
            ShowTryAgainPanel();
            return;
        }

        mainGamePanel.SetActive(true);

        paulaGamePanel.SetActive(false);
        kevinGamePanel.SetActive(false);
        bellaGamePanel.SetActive(false);

        UpdateCharacterButtons();
    }

    // =====================================
    // START CHARACTER
    // =====================================

    public void StartPaula()
    {
        if (timerManager.IsGameFailed || paulaCompleted)
            return;

        mainGamePanel.SetActive(false);
        paulaGamePanel.SetActive(true);
    }

    public void StartKevin()
    {
        if (timerManager.IsGameFailed ||
            !paulaCompleted || kevinCompleted)
            return;

        mainGamePanel.SetActive(false);
        kevinGamePanel.SetActive(true);
    }

    public void StartBella()
    {
        if (timerManager.IsGameFailed ||
            !kevinCompleted || bellaCompleted)
            return;

        mainGamePanel.SetActive(false);
        bellaGamePanel.SetActive(true);
    }

    // =====================================
    // CHARACTER COMPLETION
    // =====================================

    public void MarkPaulaCompleted()
    {
        if (timerManager.IsGameFailed)
            return;

        paulaCompleted = true;

        ShowMainGamePanel();
    }

    public void MarkKevinCompleted()
    {
        if (timerManager.IsGameFailed || !paulaCompleted)
            return;

        kevinCompleted = true;

        ShowMainGamePanel();
    }

    public void MarkBellaCompleted()
    {
        if (timerManager.IsGameFailed || !kevinCompleted)
            return;

        bellaCompleted = true;

        // Stop timer when all characters are rescued
        timerManager.StopTimer();

        ShowMainGamePanel();
    }

    // =====================================
    // TRY AGAIN / GAME OVER
    // =====================================

    public void ShowTryAgainPanel()
    {
        if (tryAgainShown || bellaCompleted)
            return;

        tryAgainShown = true;

        // Hide all game panels
        mainGamePanel.SetActive(false);
        paulaGamePanel.SetActive(false);
        kevinGamePanel.SetActive(false);
        bellaGamePanel.SetActive(false);

        // Show Try Again panel
        if (tryAgainPanel != null)
        {
            tryAgainPanel.SetActive(true);
        }

        // Disable character buttons
        paulaButton.interactable = false;
        kevinButton.interactable = false;
        bellaButton.interactable = false;

        Debug.Log("GAME OVER! Failed to rescue Paula, Kevin, and Bella.");
    }

    // =====================================
    // CHARACTER BUTTON INTERACTION
    // =====================================

    private void UpdateCharacterButtons()
    {
        paulaButton.interactable =
            !paulaCompleted && !timerManager.IsGameFailed;

        kevinButton.interactable =
            paulaCompleted &&
            !kevinCompleted &&
            !timerManager.IsGameFailed;

        bellaButton.interactable =
            kevinCompleted &&
            !bellaCompleted &&
            !timerManager.IsGameFailed;
    }

    // =====================================
    // RESET GAME PROGRESS
    // =====================================

    public void ResetProgressForRestart()
    {
        paulaCompleted = false;
        kevinCompleted = false;
        bellaCompleted = false;

        tryAgainShown = false;

        if (tryAgainPanel != null)
            tryAgainPanel.SetActive(false);

        if (paulaManager != null)
        {
            paulaManager.ResetPaulaProgress();
        }

        ShowMainGamePanel();
    }
}
