using UnityEngine;
using UnityEngine.UI;

public class AutoButtonClickSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickClip;

    void Awake()
    {
        Button[] buttons = FindObjectsOfType<Button>(true);

        foreach (Button btn in buttons)
        {
            btn.onClick.AddListener(PlayClick);
        }
    }

    public void PlayClick()
    {
        if (audioSource == null || clickClip == null) return;

        audioSource.pitch = Random.Range(0.95f, 1.05f);
        audioSource.PlayOneShot(clickClip);
    }
}