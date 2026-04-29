using UnityEngine;
using UnityEngine.UI;

public class BadgeDisplay : MonoBehaviour
{
    [SerializeField] private int scoreForGold;
    [SerializeField] private Sprite goldBadgeSprite;

    [SerializeField] private int scoreForSilver;
    [SerializeField] private Sprite silverBadgeSprite;

    [SerializeField] private int scoreForBronze;
    [SerializeField] private Sprite bronzeBadgeSprite;

    [SerializeField] private Sprite failureSprite;


    [SerializeField] private Image badgeDisplayImage;
    [SerializeField] private Image[] smallBadgeDisplayImage;
    [SerializeField] private DoTweenUIScale badgeScaleTween;

    public static BadgeDisplay Instance;
    private void Awake()
    {
        #region Singleton
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        #endregion
    }


    public void DisplayBadge()
    {
        int score = SoccerManager.Instance.CurrentLevel.PointsReceived;
        Sprite spriteToDisplay;

        if (score >= scoreForGold)
        {
            spriteToDisplay = goldBadgeSprite;
        }
        else if (score >= scoreForSilver)
        {
            spriteToDisplay = silverBadgeSprite;
        }
        else if (score >= scoreForBronze)
        {
            spriteToDisplay = bronzeBadgeSprite;
        }
        else
        {
            spriteToDisplay = failureSprite;

        }

        smallBadgeDisplayImage[SoccerManager.Instance.CurrentLevelIndex].sprite = spriteToDisplay;
        smallBadgeDisplayImage[SoccerManager.Instance.CurrentLevelIndex].enabled = true;
        Color buttonColor = smallBadgeDisplayImage[SoccerManager.Instance.CurrentLevelIndex].color;
        buttonColor.a = 1f;
        smallBadgeDisplayImage[SoccerManager.Instance.CurrentLevelIndex].color = buttonColor;

        badgeDisplayImage.color = buttonColor;
        badgeDisplayImage.sprite = spriteToDisplay;
        badgeScaleTween.Play();
    }

    public void ResetBigBadge()
    {
        

        Color buttonColorOff = badgeDisplayImage.color;
        buttonColorOff.a = 0f;
        badgeDisplayImage.color = buttonColorOff;

        Color buttonColor = smallBadgeDisplayImage[SoccerManager.Instance.CurrentLevelIndex].color;
        buttonColor.a = 1f;
        smallBadgeDisplayImage[SoccerManager.Instance.CurrentLevelIndex].color = buttonColorOff;
    }


    //invoked when the badge disappears so it's scale up tween can work
    public void ScaleBadgeDown()
    {
        badgeDisplayImage.GetComponent<RectTransform>().localScale = Vector3.forward;
    }

}
