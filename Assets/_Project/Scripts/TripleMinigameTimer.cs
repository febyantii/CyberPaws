
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TripleMinigameTimer : MonoBehaviour
{
    [Header("Timer")]
    public TextMeshProUGUI timerText;
    public float timeLimit = 120f;

    [Header("Result Panels")]
    public GameObject timeoutPanel;
    public GameObject successPanel;

    [Header("Next Scene")]
    public string nextSceneName;

    private float remainingTime;
    private bool isRunning;
    private bool[] completed = new bool[3];
    private int completedCount = 0;

    private void Start()
    {
        remainingTime = timeLimit;
        isRunning = false;

        if (timeoutPanel != null)
            timeoutPanel.SetActive(false);

        if (successPanel != null)
            successPanel.SetActive(false);

        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (!isRunning) return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0)
        {
            remainingTime = 0;
            UpdateTimerDisplay();
            TimeOut();
            return;
        }

        UpdateTimerDisplay();
    }

    public void StartTimer()
    {
        if (isRunning) return;

        remainingTime = timeLimit;
        isRunning = true;

        Debug.Log("Final mission timer started!");
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        int seconds = Mathf.CeilToInt(remainingTime);

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        timerText.text = $"{minutes:00}:{remainingSeconds:00}";
    }

    public void RegisterCompleted(int npcIndex)
    {
        if (!isRunning) return;

        if (npcIndex < 0 || npcIndex >= completed.Length)
            return;

        if (completed[npcIndex]) return;

        completed[npcIndex] = true;
        completedCount++;

        Debug.Log("NPC completed: " + completedCount + "/3");

        if (completedCount >= 3)
        {
            isRunning = false;

            if (successPanel != null)
                successPanel.SetActive(true);

            Debug.Log("ALL THREE MINIGAMES COMPLETED!");
        }
    }

    private void TimeOut()
    {
        isRunning = false;

        if (timeoutPanel != null)
            timeoutPanel.SetActive(true);

        Debug.Log("TIME'S UP! Mission failed.");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ContinueToNextScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("Next Scene Name belum diisi!");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}
