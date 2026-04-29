using UnityEngine;
using UnityEngine.UI;

public class FeedbackImage : MonoBehaviour
{
    [SerializeField] private Sprite correctSprite;
    [SerializeField] private Sprite wrongSprite;

    private Image image;

    [SerializeField] private DOTweenUIMovement correctTween;
    [SerializeField] private DOTweenUIMovement wrongTween;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    //invoked by the panel doTweenUiMovement on End
    public void Spawn(bool win)
    {
        if (win)
        {
            Correct();
        }
        else
        {
            Wrong();
        }
    }

    private void Correct()
    {
        image.sprite = correctSprite;

    }

    private void Wrong()
    {
        image.sprite = wrongSprite;

    }
}
