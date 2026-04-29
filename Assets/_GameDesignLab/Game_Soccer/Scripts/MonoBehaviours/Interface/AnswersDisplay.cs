using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnswersDisplay : MonoBehaviour
{

    public Image[] answerFeedback;

    public int answerIndex;


    // Start is called before the first frame update
    void Awake()
    {
    }

    // Update is called once per frame
   /* void Update()
    {
        if (SoccerChallenge.blocked == true)
        {
            WrongAnswer();
        }

        if (SoccerChallenge.floped == true)
        {
            CorrectAnswer();
        }

        if(SoccerManager.clearIndexAnswer == true)
        {
            Debug.Log("Limpou");
            ClearIndex();
        }

    }
    

    void CorrectAnswer()
    {
        answerFeedback[answerIndex].color = Color.green;
        Debug.Log("verde");
        answerIndex++;
        SoccerChallenge.floped = false;
    }

    void WrongAnswer()
    {
        Debug.Log("vermelho");
        answerFeedback[answerIndex].color = Color.red;
        answerIndex++;
        SoccerChallenge.blocked = false;
    }

    void ClearIndex()
    {
        answerIndex = 0;

        for (int i = 0; i < answerFeedback.Length; i++)
        {
            answerFeedback[i].color = Color.gray;
        }

        SoccerManager.clearIndexAnswer = false;
        Debug.Log("limpou");
    }*/
}
