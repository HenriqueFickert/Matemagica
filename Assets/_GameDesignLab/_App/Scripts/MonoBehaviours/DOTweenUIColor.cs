using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class DOTweenUIColor : DOTweenUI
{
    [SerializeField] private Color targetColor;
    private Image image;


    private void Awake()
    {
        image = GetComponent<Image>();
    }

    protected override void SetTweener()
    {
        Tweener = image.DOColor(targetColor, tweenDuration);
        base.SetTweener();
    }



#if UNITY_EDITOR
    public void SetCurrentColorAsTarget()
    {
        targetColor = GetComponent<Image>().color;
    }
#endif
}
