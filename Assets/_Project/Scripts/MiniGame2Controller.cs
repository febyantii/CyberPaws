
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGame2Controller : MonoBehaviour
{
    public static MiniGame2Controller Instance;

    [Header("Pages")]
    public GameObject DialoguePanel;
    public GameObject InspeksiPanel;
    public GameObject PageBenar;
    public GameObject PageSalah;

    [Header("Drop Zones")]
    public DropZone ServerDropZone;
    public DropZone TrashDropZone;

    [Header("Scene Configuration")]
    public string mapSceneName = "Level1";

    private DraggableLink[] allLinks;

    public int TotalLinks
    {
        get
        {
            return allLinks != null ? allLinks.Length : 0;
        }
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        InspeksiPanel.SetActive(true);

        allLinks =
            InspeksiPanel.GetComponentsInChildren<DraggableLink>(true);

        Debug.Log("Total link: " + TotalLinks);

        ShowDialogue();
    }

    // AWAL GAME
    public void ShowDialogue()
    {
        DialoguePanel.SetActive(true);
        InspeksiPanel.SetActive(false);
        PageBenar.SetActive(false);
        PageSalah.SetActive(false);

        ResetGame();
    }

    // KLIK INSPEKSI
    public void OpenInspection()
    {
        DialoguePanel.SetActive(false);
        InspeksiPanel.SetActive(true);
        PageBenar.SetActive(false);
        PageSalah.SetActive(false);

        ResetGame();
    }

    // SALAH
    public void ShowWrong()
    {
        InspeksiPanel.SetActive(false);
        PageSalah.SetActive(true);

        int penalty = Random.Range(5, 6);
        CityScoreManager.ModifyScore(-penalty);

        Debug.Log($"Ada link yang salah! Security Score berkurang {penalty}%");
    }

    // SEMUA BENAR
    public void ShowCorrect()
    {
        InspeksiPanel.SetActive(false);
        PageBenar.SetActive(true);

        int bonus = Random.Range(5, 6);
        CityScoreManager.ModifyScore(bonus);

        Debug.Log($"Semua link benar! Security Score bertambah {bonus}%");
    }

    // TRY AGAIN
    public void Retry()
    {
        PageSalah.SetActive(false);
        InspeksiPanel.SetActive(true);

        ResetGame();
    }

    // RESET GAME
    private void ResetGame()
    {
        DropZone.ResetAllResults();

        if (ServerDropZone != null)
        {
            ServerDropZone.ClearPlacedItems();
        }

        if (TrashDropZone != null)
        {
            TrashDropZone.ClearPlacedItems();
        }

        if (allLinks != null)
        {
            foreach (DraggableLink link in allLinks)
            {
                if (link != null)
                {
                    link.ResetPosition();
                }
            }
        }
    }

    // PAGE BENAR → OK → MAP
    public void FinishLevel()
    {
        MissionPopupManager.PreparePopup();

        Debug.Log("LEVEL 2 SELESAI! Kembali ke Map Act 1.");

        SceneManager.LoadScene(mapSceneName);
    }
}
