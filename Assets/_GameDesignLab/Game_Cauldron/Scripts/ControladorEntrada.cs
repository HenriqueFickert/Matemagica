using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;


public class ControladorEntrada : MonoBehaviour
{

    public GameObject botaoPause;
    public GameObject telaJogo;

    private void Start()
    {
        StartCoroutine(AguardaComeco());
        Time.timeScale = 0;
    }



    IEnumerator AguardaComeco()
    {
        float timer = 0;

        while (timer < 1f)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        StartCoroutine(PuxaFade());
    }

    IEnumerator PuxaFade()
    {
        float timer = 0;

        while (timer < 1.5f)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        MenuController.FadesSemTrocarScene();
        StartCoroutine(PuxaChangeImage());
    }

    IEnumerator PuxaChangeImage()
    {
        float timer = 0;

        while (timer < 1.5f)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        Time.timeScale = 1;
        OpenMenu();
        telaJogo.SetActive(true);
        this.gameObject.SetActive(false);
    }


    public void OpenMenu()
    {
        botaoPause.transform.DOScaleY(1, 0.3f).SetUpdate(true);
        botaoPause.transform.DOScaleX(1, 0.3f).SetUpdate(true);
    }
}
