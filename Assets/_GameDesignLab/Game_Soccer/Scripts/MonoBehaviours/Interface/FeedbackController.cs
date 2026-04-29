using UnityEngine;

public class FeedbackController : MonoBehaviour
{
    [SerializeField] private GameObject feedbackImagePrefab;

    private FeedbackImage[] feedbacks;
    [SerializeField] private int pointsForSucces;

    private void Awake()
    {
        feedbacks = new FeedbackImage[SoccerManager.Instance.Levels.Length];
    }

    //invoked when this panel finishes sliding into position
    public void SpawnNextFeedback()
    {
        int currentFeedbackIndex = SoccerManager.Instance.CurrentLevelIndex;
        bool successInLevel = SoccerManager.Instance.CurrentLevel.PointsReceived < pointsForSucces;

        SpawnFeedback(currentFeedbackIndex, successInLevel);
    }

    private void SpawnFeedback(int index, bool succes)
    {
        //todo: add particles and whatnot

        feedbacks[index] = Instantiate(feedbackImagePrefab, transform).GetComponent<FeedbackImage>();
        feedbacks[index].Spawn(succes);
    }
}
