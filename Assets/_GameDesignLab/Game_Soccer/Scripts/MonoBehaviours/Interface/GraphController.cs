using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GraphController : MonoBehaviour
{
    //todo: move these properties into a different class
    [SerializeField] private int maxPoints;
    private RectTransform rect;

    [SerializeField] private GameObject rocketPrefab;
    [SerializeField] private RectTransform rocketsParent;
    private Rocket[] rockets;
    [SerializeField] private float timeBetweenRockets;

    [SerializeField] private float graphHeight;
    [SerializeField] private float launchHeight = -960f;

    public Sprite[] rocketSprites;


    [SerializeField] private UnityEvent OnRocketLaunch;
    [SerializeField] private UnityEvent OnRocketReachDestination;


    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        rockets = GetRockets();
        StartCoroutine(LateStart());
    }

    private IEnumerator LateStart()
    {
        yield return null;
        rocketsParent.GetComponent<HorizontalLayoutGroup>().enabled = false;
    }

    private Rocket[] GetRockets()
    {
        List<Rocket> newRockets = new List<Rocket>();
        for (int i = 0; i < SoccerManager.Instance.Levels.Length; i++)
        {
            //create rocket
            rocketPrefab.GetComponent<Image>().sprite = rocketSprites[i];
            Rocket newRocket = Instantiate(rocketPrefab, rocketsParent).GetComponent<Rocket>();
            newRocket.name += i.ToString();



            //add rocket to list
            newRockets.Add(newRocket);
        }
        return newRockets.ToArray();
    }

    //invoked when the graph is done sliding into position
    public void LaunchNextRocket()
    {
        //Debug.Log("Rocket Break");
        //Debug.Break();

        int currentRocketIndex = SoccerManager.Instance.CurrentLevelIndex;
        int correctAnswersInLevel = SoccerManager.Instance.CurrentLevel.CorrectAnswersCount;

        Launch(rockets[currentRocketIndex], correctAnswersInLevel);
        Debug.Log($"current rocket index: {currentRocketIndex} --- rocket name: {rockets[currentRocketIndex].name} --- correct answers in Level: {correctAnswersInLevel}");
    }

    private void Launch(Rocket rocketToLaunch, int correctAnswersCount)
    {
        Debug.Log($"Launching: {rocketToLaunch.gameObject.name}");

        //the percentage of the graph's height that the rocket must reach
        //conversion necessary. pct returns 0 otherwise
        float heightPct = (float)correctAnswersCount / (float)SoccerManager.Instance.CurrentLevel.Challenges.Count;

        //get the rocket's target position
        Vector2 currentPosition = rocketToLaunch.GetComponent<RectTransform>().anchoredPosition;
        float targetX = currentPosition.x;
        float targetY = launchHeight + graphHeight * heightPct;
        Vector2 targetPosition = new Vector2(targetX, targetY);

        //update rocket end value and launches it
        rocketToLaunch.InTweener.SetTweenerWithTarget(targetPosition);
        rocketToLaunch.InTweener.OnCompleteTween.AddListener(() => OnRocketReachDestination?.Invoke());

        //play the outTweener to make sure the rocket will first be placed in its starting position
        rocketToLaunch.OutTweener.Play();

        OnRocketLaunch?.Invoke();
    }
}
