
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Act2FinalExamManager : MonoBehaviour
{
    [Header("UI Components")]
    public GameObject finalExamPopupPanel;
    public Button nextButton;

    [Header("Scene Configuration")]
    public string finalExamSceneName = "Level8";

    [Header("Delay Settings")]
    public float popupDelay = 1.5f;

    private void Start()
    {
        Time.timeScale = 1f;

        if (finalExamPopupPanel != null)
        {
            finalExamPopupPanel.SetActive(false);
        }

        StartCoroutine(CheckProgressWithDelay());
    }

    private IEnumerator CheckProgressWithDelay()
    {
        yield return new WaitForSeconds(popupDelay);

        int level5 = PlayerPrefs.GetInt("Level5", 0);
        int level6 = PlayerPrefs.GetInt("Level6", 0);
        int level7 = PlayerPrefs.GetInt("Level7", 0);

        int popupShown = PlayerPrefs.GetInt(
            "Act2_FinalExamPopupShown", 0
        );

        Debug.Log(
            $"[ACT 2] Level 5: {level5} | " +
            $"Level 6: {level6} | Level 7: {level7} | " +
            $"Popup: {popupShown}"
        );

        if (level5 == 1 && level6 == 1 &&
            level7 == 1 && popupShown == 0)
        {
            ShowPopup();
        }
    }

    private void ShowPopup()
    {
        if (finalExamPopupPanel == null)
        {
            Debug.LogError("Popup Panel belum di-assign!");
            return;
        }

        finalExamPopupPanel.SetActive(true);

        Time.timeScale = 0f;

        if (nextButton != null)
        {
            nextButton.onClick.RemoveListener(OnNextButtonClicked);
            nextButton.onClick.AddListener(OnNextButtonClicked);
        }
    }

    private void OnNextButtonClicked()
    {
        Time.timeScale = 1f;

        PlayerPrefs.SetInt("Act2_FinalExamPopupShown", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene(finalExamSceneName);
    }

    [ContextMenu("Reset Act 2 Progress")]
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("Level5");
        PlayerPrefs.DeleteKey("Level6");
        PlayerPrefs.DeleteKey("Level7");
        PlayerPrefs.DeleteKey("Act2_FinalExamPopupShown");

        PlayerPrefs.Save();

        Debug.Log("Act 2 Progress berhasil di-reset!");
    }
}
