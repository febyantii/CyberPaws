
using UnityEngine;

public class MissionPopupManager : MonoBehaviour
{
    [Header("Popup Panel")]
    public GameObject popupPanel;

    private void Awake()
    {
        // PAKSA popup nonaktif setiap kali scene map dibuka
        if (popupPanel != null)
        {
            popupPanel.SetActive(false);
        }
    }

    private void Start()
    {
        // Popup hanya muncul jika memang dipanggil dari minigame
        if (PlayerPrefs.GetInt("ShowMissionPopup", 0) == 1)
        {
            PlayerPrefs.SetInt("ShowMissionPopup", 0);
            PlayerPrefs.Save();

            if (popupPanel != null)
            {
                popupPanel.SetActive(true);
            }
        }
    }

    public void ClosePopup()
    {
        if (popupPanel != null)
        {
            popupPanel.SetActive(false);
        }
    }

    public static void PreparePopup()
    {
        PlayerPrefs.SetInt("ShowMissionPopup", 1);
        PlayerPrefs.Save();
    }
}
