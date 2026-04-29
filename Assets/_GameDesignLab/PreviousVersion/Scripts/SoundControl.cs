using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundControl : MonoBehaviour
{
    public AudioSource audio;
    public AudioClip click;

    public void Clicar()
    {
        audio.clip = click;
        audio.Play();
    }
}
