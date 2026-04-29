using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class AnswerButtonsLayer : MonoBehaviour
{
    public Canvas myCanvas;
    public Button[] answerButton;
    public bool changedLayer;

    public GameObject[] textObj;



    void ShowText()
    {
        for(int i =0; i < textObj.Length; i++)
        {
            textObj[i].SetActive(true);
        }

        ChallengeDisplay.Instance.DisplayChallenge(SoccerManager.Instance.CurrentChallenge);
    }

    void HideText()
    {
        for (int i = 0; i < textObj.Length; i++)
        {
            textObj[i].SetActive(false);
        }
    }

    private void ChangeDownLayer()
    {

        myCanvas.sortingOrder = -2;

    }

    private void ChangeUpLayer()
    {
        myCanvas.sortingOrder = 0;

        for (int i = 0; i < answerButton.Length; i++)
        {
            answerButton[i].enabled = true;
        }
    }


}
