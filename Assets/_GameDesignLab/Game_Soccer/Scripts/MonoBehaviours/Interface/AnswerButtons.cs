using UnityEngine;

public class AnswerButtons : MonoBehaviour
{
    public void CorrectAnswer()
    {
        QuestionsGenerator.correctAnswer++;
        QuestionsGenerator.totalAnswer++;
        QuestionsGenerator.done = false;
        Debug.Log("Acertou");
    }

    public void WrongAnswer()
    {
        QuestionsGenerator.totalAnswer++;
        QuestionsGenerator.done = false;
        Debug.Log("Errou");
    }
}
