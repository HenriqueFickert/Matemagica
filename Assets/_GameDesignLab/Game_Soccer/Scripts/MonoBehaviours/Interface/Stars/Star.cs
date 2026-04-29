using DG.Tweening;
using UnityEngine;

public abstract class Star : MonoBehaviour
{
    [SerializeField] private Vector2 tweenPunch;
    [SerializeField] private int tweenPunchVibrato = 2;
    [SerializeField] private float tweenRotation;
    [SerializeField] private float tweenDuration;

    private RectTransform rec;
    private Tween punchTween;
    private Tween rotateTween;

    private void Awake()
    {
        rec = GetComponent<RectTransform>();
        rotateTween = rec.DORotate(Vector3.forward * tweenRotation, tweenDuration, RotateMode.FastBeyond360);
        punchTween = rec.DOPunchScale(tweenPunch, tweenDuration, tweenPunchVibrato);
        rotateTween.SetEase(Ease.OutFlash);
    }

    public virtual void Spawn()
    {
        punchTween.Play();
        rotateTween.Play();
    }
}
