using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SmoothClosingSequence : MonoBehaviour
{
    [SerializeField] private GameObject introPanel;
    [SerializeField] private CanvasGroup introCanvasGroup;
    [SerializeField] private Graphic sequenceGraphic;
    [SerializeField] private Graphic crossfadeGraphic;
    [SerializeField] private Sprite[] introSprites;

    [SerializeField] private float totalIntroDuration = 65f;
    [SerializeField] private float holdLastFrameDuration = 2f;
    [SerializeField] private float crossfadeRatio = 0.45f;
    [SerializeField] private float introZoomScale = 1.06f;

    [SerializeField] private GameObject bookPopupPanel;
    [SerializeField] private Button nextButton;
    [SerializeField] private float bookTweenDuration = 0.35f;

    private CanvasGroup primaryGroup;
    private CanvasGroup secondaryGroup;

    void Start()
    {
        if (introPanel != null)
        {
            introPanel.SetActive(true);
        }

        if (introCanvasGroup != null)
        {
            introCanvasGroup.alpha = 1f;
        }

        if (sequenceGraphic != null)
        {
            sequenceGraphic.transform.localScale = Vector3.one;
            primaryGroup = sequenceGraphic.GetComponent<CanvasGroup>();
            if (primaryGroup == null)
            {
                primaryGroup = sequenceGraphic.gameObject.AddComponent<CanvasGroup>();
            }
            primaryGroup.alpha = 1f;
            primaryGroup.blocksRaycasts = false;
            primaryGroup.interactable = false;
        }

        if (crossfadeGraphic != null)
        {
            crossfadeGraphic.transform.localScale = Vector3.one;
            secondaryGroup = crossfadeGraphic.GetComponent<CanvasGroup>();
            if (secondaryGroup == null)
            {
                secondaryGroup = crossfadeGraphic.gameObject.AddComponent<CanvasGroup>();
            }
            secondaryGroup.alpha = 0f;
            secondaryGroup.blocksRaycasts = false;
            secondaryGroup.interactable = false;
            crossfadeGraphic.gameObject.SetActive(false);
        }

        if (bookPopupPanel != null)
        {
            bookPopupPanel.SetActive(false);
            bookPopupPanel.transform.localScale = Vector3.zero;
        }

        if (nextButton != null)
        {
            nextButton.interactable = false;
        }

        StartCoroutine(RunSmoothSequence());
    }

    private IEnumerator RunSmoothSequence()
    {
        List<Sprite> validSprites = new List<Sprite>();
        if (introSprites != null)
        {
            foreach (Sprite sp in introSprites)
            {
                if (sp != null)
                {
                    validSprites.Add(sp);
                }
            }
        }

        float safeTotalDuration = Mathf.Max(60.01f, totalIntroDuration);
        float activeSequenceTime = Mathf.Max(1f, safeTotalDuration - holdLastFrameDuration);
        float perFrameTime = (validSprites.Count > 0) ? activeSequenceTime / validSprites.Count : activeSequenceTime;

        if (sequenceGraphic != null)
        {
            iTween.Stop(sequenceGraphic.gameObject);
            iTween.ScaleTo(sequenceGraphic.gameObject, iTween.Hash(
                "scale", new Vector3(introZoomScale, introZoomScale, 1f),
                "time", safeTotalDuration,
                "easetype", iTween.EaseType.easeInOutSine
            ));
        }

        if (crossfadeGraphic != null)
        {
            iTween.Stop(crossfadeGraphic.gameObject);
            iTween.ScaleTo(crossfadeGraphic.gameObject, iTween.Hash(
                "scale", new Vector3(introZoomScale, introZoomScale, 1f),
                "time", safeTotalDuration,
                "easetype", iTween.EaseType.easeInOutSine
            ));
        }

        if (sequenceGraphic != null && validSprites.Count > 0)
        {
            SetSpriteToGraphic(sequenceGraphic, validSprites[0]);
            if (primaryGroup != null)
            {
                primaryGroup.alpha = 1f;
            }

            if (validSprites.Count == 1)
            {
                yield return new WaitForSeconds(perFrameTime);
            }
            else if (crossfadeGraphic != null && secondaryGroup != null)
            {
                crossfadeGraphic.gameObject.SetActive(true);

                Graphic activeGraphic = sequenceGraphic;
                Graphic incomingGraphic = crossfadeGraphic;
                CanvasGroup activeGroup = primaryGroup;
                CanvasGroup incomingGroup = secondaryGroup;

                float fadeTime = Mathf.Clamp(perFrameTime * crossfadeRatio, 0.1f, perFrameTime * 0.7f);
                float holdTime = Mathf.Max(0f, perFrameTime - fadeTime);

                for (int i = 1; i < validSprites.Count; i++)
                {
                    if (holdTime > 0f)
                    {
                        yield return new WaitForSeconds(holdTime);
                    }

                    SetSpriteToGraphic(incomingGraphic, validSprites[i]);
                    incomingGroup.alpha = 0f;
                    activeGroup.alpha = 1f;

                    float elapsed = 0f;
                    while (elapsed < fadeTime)
                    {
                        elapsed += Time.deltaTime;
                        float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fadeTime));
                        incomingGroup.alpha = t;
                        activeGroup.alpha = 1f - t;
                        yield return null;
                    }

                    incomingGroup.alpha = 1f;
                    activeGroup.alpha = 0f;

                    Graphic tempGraphic = activeGraphic;
                    activeGraphic = incomingGraphic;
                    incomingGraphic = tempGraphic;

                    CanvasGroup tempGroup = activeGroup;
                    activeGroup = incomingGroup;
                    incomingGroup = tempGroup;
                }
            }
            else
            {
                float fadeTime = Mathf.Clamp(perFrameTime * crossfadeRatio, 0.1f, perFrameTime * 0.45f);
                float holdTime = Mathf.Max(0f, perFrameTime - (fadeTime * 2f));

                for (int i = 0; i < validSprites.Count; i++)
                {
                    SetSpriteToGraphic(sequenceGraphic, validSprites[i]);

                    float elapsed = 0f;
                    while (elapsed < fadeTime)
                    {
                        elapsed += Time.deltaTime;
                        float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fadeTime));
                        if (primaryGroup != null)
                        {
                            primaryGroup.alpha = t;
                        }
                        yield return null;
                    }

                    if (primaryGroup != null)
                    {
                        primaryGroup.alpha = 1f;
                    }

                    if (holdTime > 0f)
                    {
                        yield return new WaitForSeconds(holdTime);
                    }

                    if (i < validSprites.Count - 1)
                    {
                        elapsed = 0f;
                        while (elapsed < fadeTime)
                        {
                            elapsed += Time.deltaTime;
                            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fadeTime));
                            if (primaryGroup != null)
                            {
                                primaryGroup.alpha = 1f - t;
                            }
                            yield return null;
                        }

                        if (primaryGroup != null)
                        {
                            primaryGroup.alpha = 0f;
                        }
                    }
                }
            }

            if (holdLastFrameDuration > 0f)
            {
                yield return new WaitForSeconds(holdLastFrameDuration);
            }
        }
        else
        {
            yield return new WaitForSeconds(safeTotalDuration);
        }

        if (introCanvasGroup != null)
        {
            float fadeDuration = 0.45f;
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                introCanvasGroup.alpha = Mathf.Lerp(1f, 0f, Mathf.Clamp01(elapsed / fadeDuration));
                yield return null;
            }
            introCanvasGroup.alpha = 0f;
        }

        if (introPanel != null)
        {
            introPanel.SetActive(false);
        }

        if (bookPopupPanel != null)
        {
            bookPopupPanel.SetActive(true);
            iTween.Stop(bookPopupPanel);
            bookPopupPanel.transform.localScale = Vector3.zero;

            iTween.ScaleTo(bookPopupPanel, iTween.Hash(
                "scale", Vector3.one,
                "time", bookTweenDuration,
                "easetype", iTween.EaseType.easeOutBack,
                "oncomplete", nameof(OnBookOpened),
                "oncompletetarget", gameObject
            ));
        }
    }

    private void SetSpriteToGraphic(Graphic target, Sprite sprite)
    {
        if (target == null || sprite == null)
        {
            return;
        }

        if (target is Image img)
        {
            img.sprite = sprite;
        }
        else if (target is RawImage rawImg)
        {
            rawImg.texture = sprite.texture;
        }
    }

    private void OnBookOpened()
    {
        if (bookPopupPanel != null)
        {
            bookPopupPanel.transform.localScale = Vector3.one;
        }

        if (nextButton != null)
        {
            nextButton.interactable = true;
        }
    }
}