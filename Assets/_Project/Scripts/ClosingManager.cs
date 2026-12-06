
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ClosingManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Score Texts (Opsional)")]
    public TextMeshProUGUI winScoreText;
    public TextMeshProUGUI loseScoreText;

    [Header("Scene Configuration")]
    public string act2SceneName = "Act2_ShoppingDistrict";
    public string mainMenuSceneName = "MainMenu";

    private void Start()
    {
        // Matikan kedua panel di awal
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        ShowResult();
    }

    private void ShowResult()
    {
        int finalScore = CityScoreManager.GetScore();

        if (finalScore >= 80)
        {
            if (winPanel != null) winPanel.SetActive(true);

            if (winScoreText != null)
                winScoreText.text = $"{finalScore}%";
        }
        else
        {
            if (losePanel != null) losePanel.SetActive(true);

            if (loseScoreText != null)
                loseScoreText.text = $"{finalScore}%";
        }
    }

    // Tombol Continue setelah menang Act 1
    public void GoToAct2()
    {
        SceneManager.LoadScene(act2SceneName);
    }

    // Tombol Back to Menu
    public void ReturnToMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
