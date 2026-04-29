using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IconControl : MonoBehaviour
{

    public GameObject Personagem;

    public Sprite[] meninosImage = new Sprite[5];
    public Sprite[] meninasImage = new Sprite[5];

    public AudioSource botao;

    // Update is called once per frame
    void Update()
    {
        if(IconPlayer.menino)
        {
            Personagem.GetComponent<Image>().sprite = meninosImage[0];
        }
        else
        {
            Personagem.GetComponent<Image>().sprite = meninasImage[0];
        }
    }

    public void ChangePersoBoy()
    {
        botao.Play();
        IconPlayer.menino = true;
    }

    public void ChangePersoGirl()
    {
        botao.Play();
        IconPlayer.menino = false;
    }
}
