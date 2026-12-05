
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public static class Act2PlayModeReset
{
    [InitializeOnEnterPlayMode]
    private static void ResetOnPlay(EnterPlayModeOptions options)
    {
        // Reset progress Act 2
        PlayerPrefs.DeleteKey("Level5");
        PlayerPrefs.DeleteKey("Level6");
        PlayerPrefs.DeleteKey("Level7");

        // Reset status popup Final Exam
        PlayerPrefs.DeleteKey("Act2_FinalExamPopupShown");

        PlayerPrefs.Save();

        Debug.Log("[ACT 2 RESET] Semua progress berhasil di-reset!");
    }
}
#endif
