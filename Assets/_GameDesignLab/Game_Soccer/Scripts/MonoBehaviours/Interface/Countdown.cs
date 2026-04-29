using FMOD.Studio;
using FMODUnity;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Countdown : MonoBehaviour
{
    [Tooltip("How many seconds the player has to complete the level")]
    [SerializeField]
    private int timeLimit;
    [HideInInspector]
    public float RemainingTime;

    private TextMeshProUGUI displayText;
    private int seconds;
    private int minutes;
    private float elapsed;
    public static bool timeOver;

    private bool counting = false;
    public bool Counting
    {
        get { return counting; }

        set
        {
            counting = value;
            if (counting)
            {
                //start clock
                Debug.Log($"Clock is COUNTING");


            }
            else
            {
                //stop clock
                Debug.Log($"Clock is PAUSED");
            }
        }
    }

    [SerializeField] private Image imageFill;
    [SerializeField] private float fillTime = .3f;


    //FMOD
    private bool playedRunningOutSound = false;
    private EventInstance timeRunningOutEvent;
    private EventInstance timeOverEvent;

    [SerializeField] private UnityEvent OnTimeOver;
    [SerializeField] private UnityEvent OnEndFill;
    [SerializeField] private UnityEvent OnEndEmpty;


    [SerializeField] private DOTweenUIMovement inTween;
    [SerializeField] private DOTweenUIMovement outTween;


    public static Countdown Instance;
    private void Awake()
    {
        #region Singleton

        if (Instance != null)
        {
            Debug.Log("There is another instance of the Singleton " + typeof(Countdown).ToString() + ", so this object destroyed itself: " + this.name);
            Destroy(this);
            return;
        }

        Instance = this;

        #endregion

        displayText = GetComponentInChildren<TextMeshProUGUI>();

        RemainingTime = timeLimit;

        timeRunningOutEvent = RuntimeManager.CreateInstance(StaticFmodRefs.SoccerRefs.PATH_TIMER_RUNNINGOUT);
        timeOverEvent = RuntimeManager.CreateInstance(StaticFmodRefs.SoccerRefs.PATH_TIMER_OVER);
    }

    //private void OnEnable()
    //{
    //    ResetClock();
    //    Fill();
    //}

    private void Update()
    {
        //#region Testing

        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    Counting = !Counting;
        //}
        //else if (Input.GetKeyDown(KeyCode.R))
        //{
        //    ResetClock();
        //}

        //#endregion

        if (Counting)
        {
            Count();
        }
    }


    private void Count()
    {
        elapsed += Time.deltaTime;
        RemainingTime -= Time.deltaTime;

        if (elapsed >= 1f)
        {
            elapsed = 0f;
            SubtractSecond();

            if (!playedRunningOutSound && ((int)RemainingTime) < (timeLimit / 2))
            {
                //half the time has passed
                timeRunningOutEvent.start();
                playedRunningOutSound = true;
            }
        }


        UpdateSlider();
    }

    private void SubtractSecond()
    {
        seconds--;
        if (seconds < 0)
        {
            SubtractMinute();
            if (minutes >= 0)
                seconds = 59;
        }

        if (Counting)
        {
            UpdateText();
        }
    }

    private void SubtractMinute()
    {
        minutes--;
        if (minutes < 0)
        {
            Finish();
        }
    }


    private void Finish()
    {
        OnTimeOver?.Invoke();
        Debug.Log("Time's Up");
        Counting = false;
        SoccerManager.Instance.EndLevel(); //todo: subscribe soccermanager to the onTimeOver delegate instead of this line
        timeOverEvent.start();


        Debug.Break();
    }

    public void ResetClock()
    {
        playedRunningOutSound = false;
        RemainingTime = timeLimit;
        minutes = (int)(RemainingTime / 60f);
        seconds = (int)(RemainingTime % 60);
        //UpdateSlider();
        UpdateText();
    }


    private void UpdateText()
    {
        string minText = minutes < 10 ? $"0{minutes}" : minutes.ToString();
        string secText = seconds < 10 ? $"0{seconds}" : seconds.ToString();

        displayText.text = $"{minText}:{secText}";
    }

    private void UpdateSlider()
    {
        imageFill.fillAmount = RemainingTime / timeLimit;
    }


    public void Empty()
    {
        StartCoroutine(EmptySlider());//there has to be a cleaner way... 
    }

    public void Fill()
    {
        StartCoroutine(FillSlider());
    }

    public IEnumerator EmptySlider()
    {
        float remainingTimePct = RemainingTime / timeLimit;

        for (float i = remainingTimePct * fillTime; i < fillTime; i += Time.deltaTime)
        {
            imageFill.fillAmount = 1f - (i / fillTime);
            yield return null;
        }
        imageFill.fillAmount = 0f;

        OnEndEmpty?.Invoke();

        TweenOut();
    }

    public IEnumerator FillSlider()
    {
        for (float i = 0; i < fillTime; i += Time.deltaTime)
        {
            imageFill.fillAmount = i / fillTime;
            yield return null;
        }
        imageFill.fillAmount = 1f;
        Counting = true;

        ResetClock();

        OnEndFill?.Invoke();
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
