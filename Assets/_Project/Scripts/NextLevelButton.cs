
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelButton : MonoBehaviour
{
    [Header("Next Level Configuration")]
    public string nextSceneName;

    public void GoToNextLevel()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("Next Scene Name belum diisi!");
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
