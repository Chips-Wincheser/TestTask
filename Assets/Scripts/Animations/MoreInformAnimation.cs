using DG.Tweening;
using UnityEngine;

public class MoreInformAnimation : MonoBehaviour
{
    [SerializeField] private RectTransform rect;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float duration = 0.25f;

    private void Start()
    {
        canvasGroup.alpha = 0f;
    }

    public void Show()
    {
        rect.DOScale(100f, duration).SetEase(Ease.OutBack);
        canvasGroup.DOFade(1f, duration);
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        rect.DOScale(0f, duration).SetEase(Ease.InBack);
        canvasGroup.DOFade(0f, duration);
        canvasGroup.blocksRaycasts = false;
    }
}
