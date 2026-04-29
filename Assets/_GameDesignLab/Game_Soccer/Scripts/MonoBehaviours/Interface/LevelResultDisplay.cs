using FMOD.Studio;
using FMODUnity;
using System.Collections;
using TMPro;
using UnityEngine;

public class LevelResultDisplay : MonoBehaviour
{
    [TextArea] [SerializeField] private string successText;
    [TextArea] [SerializeField] private string failureText;
    [TextArea] [SerializeField] private string finalText;

    [SerializeField] private int questionsForSuccess = 6;
    private int pointsForSilver = 150;
    private int pointsForGold = 200;

    private TextMeshProUGUI display;
    private DOTweenUIMovement tween;

    private int index;

    //public Image[] badge;
    //public Image bigBadge;
    //public Sprite[] badgeSprite;

    public Animator alienGraphAC;


    [SerializeField] [EventRef] private string badgePath;
    private EventInstance badgeEvent;

    [SerializeField] [EventRef] private string textPath;
    private EventInstance textEvent;
    private PARAMETER_ID textParam;



    public static LevelResultDisplay Instance;
    private void Awake()
    {
        #region Singleton

        if (Instance != null)
        {
            Debug.Log($"There is another {typeof(LevelResultDisplay)}, so {name} was Destroyed");

            Destroy(this);
            return;
        }

        Instance = this;

        #endregion

        display = GetComponent<TextMeshProUGUI>();
        tween = GetComponent<DOTweenUIMovement>();

        badgeEvent = RuntimeManager.CreateInstance(badgePath);

        textEvent = RuntimeManager.CreateInstance(textPath);
        textParam = FmodExtensions.GetID(textEvent, "Parameter 1");


    }

    public void Clear()
    {
        display.text = "";
    }

    //Invoked when the display starts sliding towards the screen
    public void Display()
    {
        bool success = SoccerManager.Instance.CurrentLevel.CorrectAnswersCount >= questionsForSuccess;

        if (success)
        {
            StartCoroutine(DisplaySuccess());

            bool gold = ScoreDisplay.Instance.partialValue >= pointsForGold;

            if (gold)
            {
                DisplayGold();
            }
            else
            {

                bool silver = ScoreDisplay.Instance.partialValue >= pointsForSilver;

                if (silver)
                {
                    DisplaySilver();
                }

                else
                {
                    DisplayBronze();
                }
            }
        }
        else
        {
            StartCoroutine(DisplayFailure());
        }
    }

    private IEnumerator DisplaySuccess()
    {
        alienGraphAC.SetBool("Won", true);

        string newText = "";

        if (SoccerManager.endedGame == true)
        {
            for (int i = 0; i < successText.Length; i++)
            {
                //add a new character every frame
                newText += finalText[i];
                display.text = newText;
                yield return null;
            }
        }

        else
        {

            for (int i = 0; i < successText.Length; i++)
            {
                //add a new character every frame
                newText += successText[i];
                display.text = newText;
                yield return null;
            }
        }

    }

    private IEnumerator DisplayFailure()
    {
        alienGraphAC.SetBool("Won", false);

        string newText = "";
        for (int i = 0; i < failureText.Length; i++)
        {
            //add a new character every frame
            newText += failureText[i];
            display.text = newText;
            yield return null;
        }
    }

    private void DisplayGold()
    {
        index = SoccerManager.Instance.CurrentLevelIndex;
        //badge[index].enabled = true;
        //badge[index].sprite = badgeSprite[0];
        //bigBadge.enabled = true;
        //bigBadge.sprite = badgeSprite[0];
        Debug.Log("gold"); 

    }

    private void DisplaySilver()
    {
        index = SoccerManager.Instance.CurrentLevelIndex;
        //badge[index].enabled = true;
        //badge[index].sprite = badgeSprite[1];
        //bigBadge.enabled = true;
        //bigBadge.sprite = badgeSprite[1];
        Debug.Log("silver");
    }

    private void DisplayBronze()
    {
        index = SoccerManager.Instance.CurrentLevelIndex;
        //badge[index].enabled = true;
        //badge[index].sprite = badgeSprite[2];
        //bigBadge.enabled = true;
        //bigBadge.sprite = badgeSprite[2];
        Debug.Log("bronze");
    }
}
