
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AntivirusPurgeController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject dialoguePanel;
    public GameObject antivirusPurgePanel;
    public GameObject correctPanel;
    public GameObject tryAgainPanel;

    [Header("Purge UI")]
    public PurgeHandleResult handleResult;

    [Header("Scene Configuration")]
    public string mapSceneName = "Level1";
    public string completionKey = "Minigame_Macy";

    void Start()
    {
        dialoguePanel.SetActive(true);
        antivirusPurgePanel.SetActive(false);
        correctPanel.SetActive(false);
        tryAgainPanel.SetActive(false);
    }

    public void OpenAntivirusPurge()
    {
        dialoguePanel.SetActive(false);
        antivirusPurgePanel.SetActive(true);
        correctPanel.SetActive(false);
        tryAgainPanel.SetActive(false);

        if (handleResult != null && handleResult.slider != null)
        {
            handleResult.slider.value = 0f;
        }
    }

    public void CheckResult(bool correct)
    {
        if (correct)
        {
            ShowCorrectPanel();
        }
        else
        {
            ShowTryAgainPanel();
        }
    }

    void ShowCorrectPanel()
    {
        antivirusPurgePanel.SetActive(false);
        correctPanel.SetActive(true);
        tryAgainPanel.SetActive(false);

        int bonus = Random.Range(5, 6);
        CityScoreManager.ModifyScore(bonus);

        Debug.Log($"Purge Berhasil! Security Score bertambah {bonus}%");
    }

    void ShowTryAgainPanel()
    {
        antivirusPurgePanel.SetActive(false);
        correctPanel.SetActive(false);
        tryAgainPanel.SetActive(true);

        int penalty = Random.Range(5, 6);
        CityScoreManager.ModifyScore(-penalty);

        Debug.Log($"Purge Gagal! Security Score berkurang {penalty}%");
    }

    public void TryAgain()
    {
        tryAgainPanel.SetActive(false);
        correctPanel.SetActive(false);
        antivirusPurgePanel.SetActive(true);

        if (handleResult != null && handleResult.slider != null)
        {
            handleResult.slider.value = 0f;
        }
    }

    // CORRECT PANEL → OK → MAP ACT 1
    public void PressOK()
    {
        // Simpan progress MiniGame 3
        PlayerPrefs.SetInt(completionKey, 1);
        PlayerPrefs.Save();

        // Persiapkan popup misi biasa
        MissionPopupManager.PreparePopup();

        Debug.Log("MiniGame 3 selesai!");
        Debug.Log("Progress tersimpan: " + completionKey);

        SceneManager.LoadScene(mapSceneName);
    }
}
