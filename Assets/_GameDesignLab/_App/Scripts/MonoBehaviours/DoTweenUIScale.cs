using DG.Tweening;
using UnityEngine;

public class DoTweenUIScale : DOTweenUI
{
    [SerializeField] private Vector2 targetScale;
    protected RectTransform rect;


    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    protected override void SetTweener()
    {
        Tweener = rect.DOScale(targetScale, tweenDuration);
        base.SetTweener();
    }

    public void SetTweenerWithTarget(Vector2 targetScale)
    {
        this.targetScale = targetScale;
        SetTweener();
    }





#if UNITY_EDITOR
    public void SetCurrentPositionAsTarget()
    {
        targetScale = GetComponent<RectTransform>().anchoredPosition;
    }
#endif
}
