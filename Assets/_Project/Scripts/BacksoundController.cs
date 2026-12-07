using System.Collections;
using UnityEngine;

public class BacksoundController : MonoBehaviour
{
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioClip[] bgmClips;
    [SerializeField] private float minDelayBetweenTracks = 4f;
    [SerializeField] private float maxDelayBetweenTracks = 10f;
    [SerializeField] private float baseVolume = 0.25f;

    private int lastIndex = -1;

    void Start()
    {
        if (bgmSource != null)
        {
            bgmSource.playOnAwake = false;
            bgmSource.loop = false;
            bgmSource.volume = baseVolume;
        }

        StartCoroutine(PlayBacksoundRoutine());
    }

    private IEnumerator PlayBacksoundRoutine()
    {
        yield return new WaitForSeconds(1f);

        while (true)
        {
            if (bgmSource != null && bgmClips != null && bgmClips.Length > 0)
            {
                int nextIndex = GetNextClipIndex();
                bgmSource.clip = bgmClips[nextIndex];
                bgmSource.Play();

                yield return new WaitWhile(() => bgmSource.isPlaying);

                float pauseDuration = Random.Range(minDelayBetweenTracks, maxDelayBetweenTracks);
                yield return new WaitForSeconds(pauseDuration);
            }
            else
            {
                yield return null;
            }
        }
    }

    private int GetNextClipIndex()
    {
        if (bgmClips.Length == 1) return 0;

        int index;
        do
        {
            index = Random.Range(0, bgmClips.Length);
        } while (index == lastIndex);

        lastIndex = index;
        return index;
    }

    public void SetDucked(bool isDucked)
    {
        if (bgmSource == null) return;
        bgmSource.volume = isDucked ? baseVolume * 0.35f : baseVolume;
    }
}