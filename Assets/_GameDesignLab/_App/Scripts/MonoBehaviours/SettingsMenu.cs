using UnityEngine;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Settings storedSettings;
    [SerializeField] private Settings defaultSettings;

    #region Audio Properties

    //[SerializeField]
    //private Slider masterSlider;
    //[SerializeField]
    //private Slider musicSlider;
    //[SerializeField]
    //private Slider effectsSlider;

    private float masterVolume;
    //private float musicVolume;
    //private float effectsVolume;

    #endregion

    #region Video Properties

    //[SerializeField]
    //private Toggle fullScreenToggle;

    //[SerializeField]
    //private TMP_Dropdown resolutionDropdown;
    //[SerializeField]
    //private TMP_Dropdown qualityDropdown;

    //private Resolution[] resolutions;

    #endregion

    private void Awake()
    {
        //resolutions = Screen.resolutions;
        //resolutionDropdown.ClearOptions();

        //List<string> options = new List<string>();
        //for (int i = 0; i < resolutions.Length; i++)
        //{
        //    string option = $"{resolutions[i].width} x {resolutions[i].height}";
        //    options.Add(option);

        //    if (resolutions[i].height.Equals(Screen.currentResolution.height) &&
        //        resolutions[i].width.Equals(Screen.currentResolution.width))
        //    {
        //        storedSettings.ResolutionIndex = i;
        //    }
        //}
        //resolutionDropdown.AddOptions(options);
        //resolutionDropdown.value = storedSettings.ResolutionIndex;

        //resolutionDropdown.RefreshShownValue();
        //qualityDropdown.RefreshShownValue();

        //SetValues(storedSettings);
    }

    //private void OnEnable()
    //{
    //    SetValues(storedSettings);
    //}

    //public void SetValues(Settings settings)
    //{
    //    fullScreenToggle.isOn = settings.IsFullScreen;

    //    resolutionDropdown.value = settings.ResolutionIndex;
    //    qualityDropdown.value = settings.QualityIndex;

    //    masterSlider.value = settings.MasterVolume;
    //    musicSlider.value = settings.MusicVolume;
    //    effectsSlider.value = settings.EffectsVolume;
    //}


    #region Audio Methods

    public void SetMute(bool mute)
    {
        if (mute)
        {
            SetMasterVolume(0f);
        }
        else
        {
            SetMasterVolume(0.5f);
        }
    }

    //talvez seja melhor transformas num Dicionary de sliders e bus
    public void SetMasterVolume(float value)
    {
        Debug.Log($"Setting MasterVolume to {value}");
        storedSettings.MasterVolume = value;
        masterVolume = value;
        AudioManager.Instance.masterBus.setVolume(masterVolume);

        Debug.Log($"masterVolume = {masterVolume} --- StoredSettings.MasterVolume = {storedSettings.MasterVolume}");
    }
    //public void SetMusicVolume(float value)
    //{
    //    storedSettings.MusicVolume = value;

    //    musicVolume = value;
    //    AudioManager.Instance.musicBus.setVolume(musicVolume);
    //}
    //public void SetEffectsVolume(float value)
    //{
    //    storedSettings.EffectsVolume = value;

    //    effectsVolume = value;
    //    AudioManager.Instance.effectsBus.setVolume(effectsVolume);
    //}

    #endregion

    #region Visual Methods

    //public void SetFullScreen(bool value)
    //{
    //    Screen.fullScreen = value;
    //    storedSettings.IsFullScreen = value;
    //}

    //public void SetQuality(int qualityIndex)
    //{
    //    QualitySettings.SetQualityLevel(qualityIndex);
    //    storedSettings.QualityIndex = qualityIndex;
    //}

    //public void SetResolution(int resolutionIndex)
    //{
    //    storedSettings.ResolutionIndex = resolutionIndex;
    //    Screen.SetResolution(
    //        resolutions[resolutionIndex].width,
    //        resolutions[resolutionIndex].height,
    //        storedSettings.IsFullScreen);
    //}

    #endregion

}
