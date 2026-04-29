using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnswerSelection : MonoBehaviour
{
    [SerializeField] private Transform goldenLayoutTrans;
    public SoccerAnswer answer;
    private TextMeshProUGUI display;
    public Animator buttonAC;
    public Animator ballAC;
    public Animator playerAC;

    public GameObject[] FX;

    public ButtonsFX[] buttonsFX;

    private GoldenLayout goldenLayout;

    public Button answerButton;

    private static bool buttonOff;

    public int buttonIndex;

    private void Awake()
    {
        display = GetComponentInChildren<TextMeshProUGUI>();

        goldenLayout = GetComponentInChildren<GoldenLayout>();

    }

    private void Update()
    {
        if(buttonOff == true)
        {
            answerButton.enabled = false;
        }

        else
        {
            answerButton.enabled = true;
        }
    }


    public void Select()
    {

        //Answer();
        buttonOff = true;
        StartCoroutine("EndAnswer");

    }

    private IEnumerator EndAnswer()
    {
        playerAC.SetTrigger("Shoot");
        yield return new WaitForSeconds(0.5f);
        Answer();
    }



    public void Answer()
    {

        SoccerManager.Instance.CurrentChallenge.SelectAnswer(answer);

        buttonsFX[buttonIndex - 1].isSelected = true;

        if (buttonIndex == 1)
        {
            ballAC.SetTrigger("RightTop");
        }

        else if (buttonIndex == 2)
        {
            ballAC.SetTrigger("LeftTop");
        }

        else if (buttonIndex == 3)
        {
            ballAC.SetTrigger("RightBottom");
        }
        else if (buttonIndex == 4)
        {
            ballAC.SetTrigger("LeftBottom");
        }
        StopCoroutine("EndAnswer");
    }


    #region Clear

    public void ClearDisplay()
    {   
        ClearGolden();
        ClearText();
    }

    private void ClearText()
    {
        display.text = "";
    }

    private void ClearGolden()
    {
        if (goldenLayoutTrans.childCount < 1)
        {
            return;
        }

        goldenLayout.ClearLayout();

        Transform[] goldChildren = goldenLayoutTrans.GetComponentsInChildren<Transform>();

        //loop through the current slot's children
        for (int i = 1; i < goldChildren.Length; i++) //start at 1 so it doesn't include the parent
        {
            //discard the children
            //^ dark af ^


            //voltar daqui. Erro bizarro deixando passar o caso de querer remover o item parent
            GameObject objToDiscard = goldChildren[i].gameObject;
            if (objToDiscard != goldenLayoutTrans)
            {
                objToDiscard.ReturnToPool(ChallengeDisplay.Instance.GoldenPool);
            }
        }
    }

    #endregion



    #region Setters

    public void SetAnswer(SoccerAnswer answer, ChallengeType challengeType)
    {
        ClearDisplay();
        buttonOff = false;

        this.answer = answer;
        if (challengeType.Equals(ChallengeType.Golden))
        {
            SetGolden(answer);
        }
        else
        {
            SetText(answer);
        }
    }

    private void SetText(SoccerAnswer answer)
    {
        //display the answer as text
        if(answer.Value < 0)
        {
            answer.Value *= -1;
        }
        display.text = answer.Value.ToString();
    }

    private void SetGolden(SoccerAnswer answer)
    {
        //coleta e ativa os objetos que devem ser instanciados
        GameObject[] goldenObjs = ChallengeDisplay.Instance.GoldenPool.GetAvailable(answer.Value);
        for (int i = 0; i < goldenObjs.Length; i++)
        {
            //os coloca no lugar
            goldenObjs[i].transform.SetParent(goldenLayoutTrans);
        }

        goldenLayout.SetLayout(goldenObjs);
    }

    #endregion

}
