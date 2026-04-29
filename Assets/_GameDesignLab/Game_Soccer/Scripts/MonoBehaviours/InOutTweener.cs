using UnityEngine;

public class InOutTweener : MonoBehaviour
{
    //essa classe n sei n ein...

    [SerializeField] private DOTweenUI inTween;
    [SerializeField] private DOTweenUI outTween;


    public void TweenIn()
    {
        inTween.Play();
    }
    public void TweenOut()
    {
        outTween.Play();
    }
}
