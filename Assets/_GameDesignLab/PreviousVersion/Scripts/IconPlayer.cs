using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IconPlayer : MonoBehaviour {

    public static bool menino = true;
    public GameObject Imagem;
    public GameObject mundoReal;

    public Sprite[] meninosImageBack = new Sprite[5];
    public Sprite[] meninasImageBack = new Sprite[5];

    public Sprite[] meninosImageBackNormal = new Sprite[5];
    public Sprite[] meninasImageBackNormal = new Sprite[5];

    public RuntimeAnimatorController[] meninosAnim = new RuntimeAnimatorController[5];
    public RuntimeAnimatorController[] meninasAnim = new RuntimeAnimatorController[5];

    // Use this for initialization
    void Start ()
    {

        if (menino==true)
        {
            Imagem.GetComponent<Animator>().runtimeAnimatorController = meninosAnim[0];
            mundoReal.GetComponent<Animator>().runtimeAnimatorController = meninosAnim[0];
            Imagem.GetComponent<Image>().sprite = meninosImageBack[0];
            Imagem.GetComponent<Image>().sprite = meninosImageBackNormal[0];
        }
        else
        {
            Imagem.GetComponent<Animator>().runtimeAnimatorController = meninasAnim[0];
            mundoReal.GetComponent<Animator>().runtimeAnimatorController = meninasAnim[0];
            Imagem.GetComponent<Image>().sprite = meninasImageBack[0];
            Imagem.GetComponent<Image>().sprite = meninasImageBackNormal[0];
        }
    }
}
