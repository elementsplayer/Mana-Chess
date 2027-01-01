using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToastItem : MonoBehaviour
{
    [SerializeField] Sprite successIcon;
    [SerializeField] Sprite warningIcon;
    [SerializeField] Sprite errorIcon;

    [SerializeField] Image toastIcon;
    [SerializeField] TMP_Text toastText;
    [SerializeField] Button closeBtn;
    [SerializeField] Image progressBarImage;

    float t = 0f;
    CanvasGroup toast = new CanvasGroup();

    void Start()
    {
        toast = gameObject.GetComponent<CanvasGroup>();

        closeBtn.onClick.AddListener(CloseToast);

        Play();
    }

    public void SpawnToast(string toastType, string message, Transform parentTransform)
    {
        switch (toastType)
        {
            case "Success":
                toastIcon.sprite = successIcon;
                progressBarImage.color = Color.green;
                break;
            case "Warning":
                toastIcon.sprite = warningIcon;
                progressBarImage.color = Color.gold;
                break;
            case "Error":
                toastIcon.sprite = errorIcon;
                progressBarImage.color = Color.red;
                break;            
            default:
                Debug.Log($"{toastType} is not a toastType.");
                break;
        }
        toastText.text = $"{toastType}: {message}";

        Instantiate(gameObject, parentTransform);
    }

    public void Play()
    {
        StopAllCoroutines();
        StartCoroutine(PlayFadeAnimation());
        StartCoroutine(PlayProgressBarAnimation());
    }

    IEnumerator PlayFadeAnimation()
    {
        yield return FadeInAnimation();
        yield return new WaitForSecondsRealtime(4.5f);
        yield return FadeOutAnimation();
    }


    IEnumerator PlayProgressBarAnimation()
    {
        float t = 0f;
        RectTransform rect = progressBarImage.GetComponent<RectTransform>();
        float initalWidth = rect.rect.width;

        while (t < 5f)
        {
            t += Time.unscaledDeltaTime;
            float ratio = 1f - Mathf.Clamp01(t / 5f);

            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, initalWidth * ratio);
            yield return null;
        }   

        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0f);
    }

    void CloseToast()
    {
        StartCoroutine(FadeOutAnimation());
    }

    IEnumerator FadeInAnimation()
    {
        while (t < 0.25f)
        {
            t += Time.unscaledDeltaTime;
            toast.alpha = Mathf.Clamp01(t / 0.25f);
            yield return null;
        }

        toast.alpha = 1f;
        t = 0f;
    }

    IEnumerator FadeOutAnimation()
    {
        while (t < 0.25f)
        {
            t += Time.unscaledDeltaTime;
            toast.alpha = 1f - Mathf.Clamp01(t / 0.25f);
            yield return null;
        }

        toast.alpha = 0f;
        Destroy(gameObject);
    }
}