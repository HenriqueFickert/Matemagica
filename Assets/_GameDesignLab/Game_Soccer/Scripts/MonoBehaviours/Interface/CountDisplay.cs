using TMPro;
using UnityEngine;

public class CountDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countText;

    public static CountDisplay Instance;

    [SerializeField] private DOTweenUIMovement inTween;
    [SerializeField] private DOTweenUIMovement outTween;


    private void Awake()
    {
        #region Singleton

        if (Instance != null)
        {
            Debug.Log($"There was a {typeof(ChallengeDisplay)} already, so the {name} object was destroyed");
            Destroy(this);
            return;
        }

        Instance = this;

        #endregion
    }

    public void DisplayCount(SoccerChallenge challenge)
    {
        UpdateCount(challenge);
    }

    private void ClearCount()
    {
        countText.text = "";
    }

    private void UpdateCount(SoccerChallenge challenge)
    {
        ClearCount();

        string newText = "";
        if (challenge.IsSubtraction)
        {
            if (challenge.Variables[0] >= challenge.Variables[1])
            {
                newText += $"{challenge.Variables[0]} - {challenge.Variables[1]} = {challenge.CorrectAnswer.Value}";
            }
            else
            {
                newText += $"{challenge.Variables[1]} - {challenge.Variables[0]} = {challenge.CorrectAnswer.Value}";
            }
        }
        else
        {
            newText += $"{challenge.Variables[0]} + {challenge.Variables[1]} = {challenge.CorrectAnswer.Value}";
        }

        countText.text = newText;

        TweenIn();
    }


    public void TweenIn()
    {
        inTween.Play();
    }

    public void TweenOut()
    {
        outTween.Play();
    }
}
