
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGame1UI : MonoBehaviour
{
    public GameObject DialoguePanel;
    public GameObject ScamQuestionPanel;
    public GameObject CorrectPanel;
    public GameObject WrongPanel;

    [Header("Scene Configuration")]
    public string mapSceneName = "Level1";
    public string completionKey = "Minigame_Froggie";

    void Start()
    {
        ShowDialogue();
    }

    void HideAllPanels()
    {
        DialoguePanel.SetActive(false);
        ScamQuestionPanel.SetActive(false);
        CorrectPanel.SetActive(false);
        WrongPanel.SetActive(false);
    }

    public void ShowDialogue()
    {
        HideAllPanels();
        DialoguePanel.SetActive(true);
    }

    public void OpenMessage()
    {
        HideAllPanels();
        ScamQuestionPanel.SetActive(true);
    }

    // PILIH LEGIT = SALAH
    public void ChooseLegit()
    {
        HideAllPanels();
        WrongPanel.SetActive(true);

        int penalty = Random.Range(5, 6);
        CityScoreManager.ModifyScore(-penalty);

        Debug.Log($"Pilihan Salah! Security Score berkurang {penalty}%");
    }

    // PILIH SCAM = BENAR
    public void ChooseScam()
    {
        HideAllPanels();
        CorrectPanel.SetActive(true);

        int bonus = Random.Range(5, 6);
        CityScoreManager.ModifyScore(bonus);

        Debug.Log($"Pilihan Benar! Security Score bertambah {bonus}%");
    }

    public void TryAgain()
    {
        HideAllPanels();
        ScamQuestionPanel.SetActive(true);
    }

    // CORRECT PANEL → CONTINUE → MAP ACT 1
    public void FinishMiniGame()
    {
        // Simpan progress MiniGame 1
        PlayerPrefs.SetInt(completionKey, 1);
        PlayerPrefs.Save();

        // Persiapkan popup misi biasa
        MissionPopupManager.PreparePopup();

        Debug.Log("MiniGame 1 selesai!");
        Debug.Log("Progress tersimpan: " + completionKey);

        SceneManager.LoadScene(mapSceneName);
    }
}
