
using UnityEngine;
using UnityEngine.SceneManagement;

public class Act2LevelCompletion : MonoBehaviour
{
    [Header("Level Configuration")]
    public int levelNumber = 5;

    [Header("Scene Configuration")]
    public string act2HubSceneName = "Act2City";

    public void FinishLevel()
    {
        // Simpan progress level
        string progressKey = "Act2_Level" + levelNumber;

        PlayerPrefs.SetInt(progressKey, 1);
        PlayerPrefs.Save();

        Debug.Log("Act 2 Level " + levelNumber + " berhasil diselesaikan!");

        // Kembali ke kota Act 2
        Time.timeScale = 1f;
        SceneManager.LoadScene(act2HubSceneName);
    }
}
