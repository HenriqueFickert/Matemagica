using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DifficultyDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI questionIndexText;

    public static DifficultyDisplay Instance;

    public Image[] answerFeedback;

    private int answerIndex;
 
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


    public void DisplayQuestionNumber(SoccerLevel level)
    {
        //ClearIndex();
        UpdateQuestionNumber(level);
    }

    private void UpdateQuestionNumber(SoccerLevel level)
    {

        string newText = $"{level.CurrentChallengeIndex.ToString()} / {level.challengeCount}";
        questionIndexText.text = newText;
    }

}
