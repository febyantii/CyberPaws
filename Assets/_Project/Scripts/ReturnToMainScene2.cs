
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMainScene2 : MonoBehaviour
{
    [Header("Scene Configuration")]
    public string mainAreaSceneName = "Level2";

    [Header("Save Configuration")]
    public string minigameKey;

    public void CompleteMinigameAndReturn()
    {
        // Simpan status minigame selesai
        if (!string.IsNullOrEmpty(minigameKey))
        {
            PlayerPrefs.SetInt(minigameKey, 1);
            PlayerPrefs.Save();
        }

        // Kembali ke Main Scene (Level 2)
        SceneManager.LoadScene(mainAreaSceneName);
    }
}
