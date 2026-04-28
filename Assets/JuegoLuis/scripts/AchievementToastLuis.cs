using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementToastLuis : MonoBehaviour
{
    public static AchievementToastLuis Instance;

    [Header("Toast refs")]
    [SerializeField] private RectTransform toastRoot;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI subtitleText;

    [Header("Animation")]
    [SerializeField] private float slideDuration = 0.35f;
    [SerializeField] private float holdDuration = 5f;
    [SerializeField] private float offscreenOffset = 400f;

    private Vector2 onscreenPos;
    private Vector2 offscreenPos;
    private Queue<AchievementLuis> queue = new Queue<AchievementLuis>();
    private bool isShowing = false;

    void Awake()
    {
        Instance = this;
        if (toastRoot != null)
        {
            onscreenPos = toastRoot.anchoredPosition;
            offscreenPos = onscreenPos + new Vector2(0f, offscreenOffset);
            toastRoot.anchoredPosition = offscreenPos;
            toastRoot.gameObject.SetActive(false);
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Enqueue(AchievementLuis achievement)
    {
        if (achievement == null) return;
        queue.Enqueue(achievement);
        if (!isShowing) StartCoroutine(ProcessQueue());
    }

    IEnumerator ProcessQueue()
    {
        isShowing = true;
        while (queue.Count > 0)
        {
            yield return ShowOne(queue.Dequeue());
            yield return new WaitForSecondsRealtime(0.2f);
        }
        isShowing = false;
    }

    IEnumerator ShowOne(AchievementLuis a)
    {
        if (toastRoot == null) yield break;

        if (titleText != null) titleText.text = a.name;
        if (subtitleText != null) subtitleText.text = "+" + a.points + " pts";

        Sprite icon = AchievementsAPIClientLuis.Instance != null
            ? AchievementsAPIClientLuis.Instance.GetSprite(a.image_url)
            : null;
        if (iconImage != null && icon != null) iconImage.sprite = icon;

        toastRoot.gameObject.SetActive(true);
        toastRoot.anchoredPosition = offscreenPos;

        if (SFXManagerLuis.Instance != null)
            SFXManagerLuis.Instance.PlayAchievement();

        yield return Slide(offscreenPos, onscreenPos, slideDuration);
        yield return new WaitForSecondsRealtime(holdDuration);
        yield return Slide(onscreenPos, offscreenPos, slideDuration);

        toastRoot.gameObject.SetActive(false);
    }

    IEnumerator Slide(Vector2 from, Vector2 to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float e = Mathf.SmoothStep(0f, 1f, t / duration);
            toastRoot.anchoredPosition = Vector2.Lerp(from, to, e);
            yield return null;
        }
        toastRoot.anchoredPosition = to;
    }
}
