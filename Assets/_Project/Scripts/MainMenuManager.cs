using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    [Tooltip("Masukkan GameObject DimOverlay yang menampung BriefingPanel")]
    public GameObject briefingOverlay;

    [Header("Main Scene Elements")]
    [Tooltip("Masukkan GameObject karakter Pip utama yang ada di luar popup")]
    public GameObject mainPipCharacter;

    void Start()
    {
        // Default: sembunyikan Briefing saat Main Menu dibuka
        if (briefingOverlay != null)
        {
            briefingOverlay.SetActive(false);
        }

        // Default: tampilkan karakter Pip utama
        if (mainPipCharacter != null)
        {
            mainPipCharacter.SetActive(true);
        }

        // Jika pemain datang dari Level 1 untuk membaca Rules,
        // buka Briefing secara otomatis.
        if (ReturnConfirmation.OpenRulesAfterLoad)
        {
            OpenBriefing();

            // Reset flag agar Briefing tidak terbuka otomatis
            // lagi pada kunjungan berikutnya.
            ReturnConfirmation.OpenRulesAfterLoad = false;
        }
    }

    // Dipanggil oleh tombol Start / Play
    public void OpenBriefing()
    {
        if (briefingOverlay != null)
        {
            briefingOverlay.SetActive(true);
        }

        // Sembunyikan Pip utama saat Briefing terbuka
        if (mainPipCharacter != null)
        {
            mainPipCharacter.SetActive(false);
        }
    }

    // Dipanggil oleh tombol X / Close
    public void CloseBriefing()
    {
        if (briefingOverlay != null)
        {
            briefingOverlay.SetActive(false);
        }

        // Tampilkan kembali Pip utama
        if (mainPipCharacter != null)
        {
            mainPipCharacter.SetActive(true);
        }
    }

    // Dipanggil oleh tombol Continue / Play di Briefing Panel
    public void StartGame(string sceneName)
    {
        // Reset skor
        CityScoreManager.ResetScore();

        // Reset progres minigame sebelumnya
        PlayerPrefs.DeleteKey("Minigame_Froggie");
        PlayerPrefs.DeleteKey("Minigame_Benny");
        PlayerPrefs.DeleteKey("Minigame_Macy");
        PlayerPrefs.DeleteKey("FinalExamPopupShown");
        PlayerPrefs.Save();

        Debug.Log(
            "Skor dikembalikan ke 90% dan progres direset. Memuat scene: "
            + sceneName
        );

        SceneManager.LoadScene(sceneName);
    }
}