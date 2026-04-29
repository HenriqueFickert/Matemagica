using System.Collections;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    private RectTransform rect;

    public DOTweenUIMovement InTweener;
    public DOTweenUIMovement OutTweener;


    private void Awake()
    {
        rect = GetComponent<RectTransform>();

        //set it so it launches once it finishes going back to its starting position
        OutTweener.OnCompleteTween.AddListener(() => InTweener.Play());
    }

    private void Start()
    {
        StartCoroutine(LateStart());
    }

    private IEnumerator LateStart()
    {
        yield return new WaitForEndOfFrame();

        OutTweener.SetCurrentPositionAsTarget();
    }
}
