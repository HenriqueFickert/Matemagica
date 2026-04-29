using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] [EventRef] private string musicPath;
    private EventInstance musicEvent;
    private PARAMETER_ID graphParam;

    public static MusicManager Instance;
    private void Awake()
    {
        #region Singleton

        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        #endregion

        musicEvent = RuntimeManager.CreateInstance(musicPath);
        graphParam = FmodExtensions.GetID(musicEvent, "No Grafico");
    }

    private void Start()
    {
        musicEvent.start();
    }

    public void SwitchToGame()
    {
        musicEvent.setParameterByID(graphParam, 0f);
    }

    public void SwitchToPerformance()
    {
        musicEvent.setParameterByID(graphParam, 1f);
    }
}
