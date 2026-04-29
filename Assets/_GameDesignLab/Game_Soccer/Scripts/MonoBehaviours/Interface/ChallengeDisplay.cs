using FMOD.Studio;
using FMODUnity;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChallengeDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI questionText;
    [SerializeField] private Transform goldenDisplay;
    [SerializeField] private GoldenLayout[] goldenDisplaySlots;

    public ObjectPooling GoldenPool;

    [SerializeField] private Transform answerParent;
    private AnswerSelection[] answerSelections;


    //FMOD
    private EventInstance startChallengeEvent;


    public static ChallengeDisplay Instance;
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

        answerSelections = answerParent.GetComponentsInChildren<AnswerSelection>();
        //goldenPool = GetComponentInChildren<ObjectPooling>();


        startChallengeEvent = RuntimeManager.CreateInstance(StaticFmodRefs.SoccerRefs.PATH_LEVEL_START);
    }

    private void Start()
    {
        DisplayChallenge(SoccerManager.Instance.CurrentChallenge);
    }

    public void DisplayChallenge(SoccerChallenge challenge)
    {
        SetAnswers(challenge);
        SetQuestion(challenge);


        StartCoroutine(challenge.QuickAnswerTimer());

        //startChallengeEvent.start();
    }


    private void SetAnswers(SoccerChallenge challenge)
    {
        //organize the answers and tell them to set themselves

        //get list from possible positions
        List<SoccerAnswer> availableAnswers = new List<SoccerAnswer>(challenge.PossibleAnswers);

        //loop through the button array
        for (int i = 0; i < answerSelections.Length; i++)
        {
            //get a random answer from the available answers in the list
            int randomIndex = Random.Range(0, availableAnswers.Count);
            SoccerAnswer currentAnswer = availableAnswers[randomIndex];

            answerSelections[i].SetAnswer(currentAnswer, challenge.ChallengeType);

            //remove the "used" position 
            availableAnswers.Remove(currentAnswer);
        }
    }


    #region Clear

    private void ClearQuestion()
    {
        ClearGolden();
        ClearText();
    }

    private void ClearText()
    {
        questionText.text = "";
    }

    private void ClearGolden()
    {
        //loop through every slot possibly containing golden objects
        for (int i = 0; i < goldenDisplaySlots.Length; i++)
        {
            goldenDisplaySlots[i].ClearLayout();
            Transform currentSlot = goldenDisplaySlots[i].transform;

            if (currentSlot.childCount < 1)
            {
                continue;
            }
            Transform[] goldInSlot = currentSlot.GetComponentsInChildren<Transform>();

            //loop through the current slot's children
            for (int j = 1; j < goldInSlot.Length; j++) //start at 1 so it doesn't include the parent object
            {
                //discard the children
                //^ dark af ^

                GameObject objToDiscard = goldInSlot[j].gameObject;
                if (!objToDiscard.Equals(currentSlot))
                {
                    objToDiscard.ReturnToPool(GoldenPool);
                }
            }
        }
    }

    #endregion



    #region SettingQuestion

    private void SetQuestion(SoccerChallenge challenge)
    {
        ClearQuestion();

        if (challenge.ChallengeType.Equals(ChallengeType.Golden))
        {
            SetGolden(challenge);
        }
        else
        {
            SetText(challenge);
        }
    }

    private void SetText(SoccerChallenge challenge)
    {
        string newText = "";

        if (challenge.IsSubtraction)
        {
            if (challenge.Variables[0] >= challenge.Variables[1])
            {
                newText += $"{challenge.Variables[0]} - {challenge.Variables[1]}";
            }
            else
            {
                newText += $"{challenge.Variables[1]} - {challenge.Variables[0]}";
            }
        }

        else
        {
            newText += $" {challenge.Variables[0]} + {challenge.Variables[1]}";
        }

        questionText.text = newText;
    }

    private void SetGolden(SoccerChallenge challenge)
    {
        //create a multidiensional array where x = number of variables to display
        GameObject[][] goldenObjs = new GameObject[challenge.Variables.Length][];

        //display first variable
        goldenObjs[0] = GoldenPool.GetAvailable(challenge.Variables[0]);
        for (int i = 0; i < goldenObjs[0].Length; i++)
        {
            //set each activated object's parent as the appropriate slot 
            goldenObjs[0][i].transform.SetParent(goldenDisplaySlots[0].transform);
        }

        //for every other variable, display "+ varialbes[i]"
        for (int i = 1; i < goldenObjs.Length; i++)
        {
            goldenObjs[i] = GoldenPool.GetAvailable(challenge.Variables[i]);
            for (int j = 0; j < goldenObjs[i].Length; j++)
            {
                //todo: instantiate a new Sign (positive, negative, multiplicative etc) object for every new varialbe
                //desnecessário na versão 2 do projeto pois todas as equações serão de apenas duas variáveis
                goldenObjs[i][j].transform.SetParent(goldenDisplaySlots[i].transform);
            }

        }

        //Fix layout
        for (int i = 0; i < goldenDisplaySlots.Length; i++)
        {
            goldenDisplaySlots[i].SetLayout(goldenObjs[i]);
        }

        questionText.text = "+";
    }

    #endregion

}
