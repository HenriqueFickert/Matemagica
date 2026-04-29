using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;

public class Utilities : MonoBehaviour{
	public static bool muted = true;
    public Sprite[] image;
    public Image buttonImage;

    private void Start()
    {
        if (muted)
        {
            buttonImage.sprite = image[1];
        }
        else
        {
            buttonImage.sprite = image[0];
        }
    }

    public void ToggleMute(){
		
		print("toggle mute");

		/*
		if(muted){
			RuntimeManager.GetBus("bus:/").setVolume(1f);
		}else{
			RuntimeManager.GetBus("bus:/").setVolume(0f);
		}
		*/

		#if UNITY_EDITOR
			UnityEditor.EditorUtility.audioMasterMute = muted;
		#else
			RuntimeManager.MuteAllEvents(muted);
		#endif

		muted = !muted;

        if (muted)
        {
            buttonImage.sprite = image[1];
        }else
        {
            buttonImage.sprite = image[0];
        }
		
	}

}
