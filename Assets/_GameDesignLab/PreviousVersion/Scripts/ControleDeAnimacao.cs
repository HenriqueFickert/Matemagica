using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ControleDeAnimacao : MonoBehaviour
{
    public GameObject goleiro;
    public GameObject goleiroM;
    public GameObject fundopadrao;

    public GameObject DifImage;
    public GameObject DifImageI;
    public GameObject DifImageF;

    public GameObject bakcMenu;
    public GameObject backMenuI;
    public GameObject backMenuF;

    public GameObject slider;
    public GameObject sliderI;
    public GameObject sliderF;

    public GameObject score;
    public GameObject scoreI;
    public GameObject scoreF;

    public GameObject aro1;
    public GameObject aro1R;
    public GameObject aro1I;
    public GameObject aro1F;

    public GameObject aro2;
    public GameObject aro2R;
    public GameObject aro2I;
    public GameObject aro2F;

    public GameObject aro3;
    public GameObject aro3R;
    public GameObject aro3I;
    public GameObject aro3F;

    public GameObject aro4;
    public GameObject aro4R;
    public GameObject aro4I;
    public GameObject aro4F;

    public GameObject conta;

    public GameObject mundoReal;
    public GameObject mundoSpacial;
    public GameObject Bola;

    public GameObject gamemanager;
    public Slider sliderTempo;

    public AudioSource apito;

    float oi = 1;

    bool acabou;

    int objetos;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(ChamarFase());
        mundoReal.GetComponent<Animator>().SetBool("Vez", true);
    }

    // Update is called once per frame
    void Update()
    {
        if(!acabou)
        {
            Click();
        }


        if (objetos==1)
        {
            Mudanca(DifImage, DifImageF,7);
        }
        else if (objetos == 2)
        {
            Mudanca(bakcMenu, backMenuF,7);
        }
        else if (objetos == 3)
        {
            Mudanca(slider, sliderF,7);
        }
        else if (objetos == 4)
        {
            Mudanca(score, scoreF,7);
        }
        else if (objetos == 5)
        {
            Mudanca(aro1, aro1F,2);
            Mudanca(aro2, aro2F,2);
            Mudanca(aro3, aro3F,2);
            Mudanca(aro4, aro4F,2);
        }
        else if (objetos == 6)
        {
            oi+=1*Time.deltaTime;
            sliderTempo.value = oi / 3;
        }
        else if (objetos == 7)
        {
            aro1.GetComponent<Animator>().SetTrigger("Vez");
            aro2.GetComponent<Animator>().SetTrigger("Vez");
            aro3.GetComponent<Animator>().SetTrigger("Vez");
            aro4.GetComponent<Animator>().SetTrigger("Vez");
        }
        else if (objetos == 8)
        {
            aro1R.SetActive(true);
            aro2R.SetActive(true);
            aro3R.SetActive(true);
            aro4R.SetActive(true);
            conta.SetActive(true);
            gamemanager.SetActive(true);
            apito.Play();
        }
        else if (objetos == 8)
        {
            apito.Stop();
            acabou = true;
        }
    }

    void Mudanca(GameObject objeto,GameObject posi1, int tempo)
    {
        objeto.transform.position = Vector3.Lerp(objeto.transform.position, posi1.transform.position, tempo * Time.deltaTime);
    }

    void Click()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            StopAllCoroutines();
            mundoReal.GetComponent<Animator>().SetBool("Vez", false);
            mundoSpacial.GetComponent<Animator>().SetTrigger("Drop");
            DifImage.transform.position = DifImageF.transform.position;
            bakcMenu.transform.position = backMenuF.transform.position;
            slider.transform.position = new Vector3(sliderF.transform.position.x-0.01f, sliderF.transform.position.y+0.09f, sliderF.transform.position.z);
            score.transform.position = scoreF.transform.position;
            aro1.transform.position = aro1F.transform.position;
            aro3.transform.position = aro3F.transform.position;
            aro2.transform.position = aro2F.transform.position;
            aro4.transform.position = aro4F.transform.position;
            sliderTempo.value = 120;
            aro1.GetComponent<Animator>().SetTrigger("Vez");
            aro2.GetComponent<Animator>().SetTrigger("Vez");
            aro3.GetComponent<Animator>().SetTrigger("Vez");
            aro4.GetComponent<Animator>().SetTrigger("Vez");
            aro1R.SetActive(true);
            aro2R.SetActive(true);
            aro3R.SetActive(true);
            aro4R.SetActive(true);
            conta.SetActive(true);
            gamemanager.SetActive(true);
            apito.Play();
            fundopadrao.SetActive(false);
            acabou = true;
            Bola.SetActive(true);
            BallControl.fogo = true;
            BallControl.fogoT = 0;
        }
    }

    IEnumerator ChamarFase()
    {
        goleiro.GetComponent<Animator>().SetTrigger("Vez");
        yield return new WaitForSecondsRealtime(1.9f);
        fundopadrao.GetComponent<Animator>().SetTrigger("Vez");
        yield return new WaitForSecondsRealtime(1.3f);
        //placa que eu nao sei o que é
        yield return new WaitForSecondsRealtime(1.3f);
        mundoReal.GetComponent<Animator>().SetBool("Vez", false);
        fundopadrao.SetActive(false);
        goleiroM.GetComponent<Animator>().SetTrigger("Vez");
        yield return new WaitForSecondsRealtime(1.4f);
        mundoSpacial.GetComponent<Animator>().SetTrigger("Drop");
        objetos = 1;
        yield return new WaitForSecondsRealtime(0.4f);
        objetos = 2;
        yield return new WaitForSecondsRealtime(0.4f);
        objetos = 3;
        Bola.SetActive(true);
        yield return new WaitForSecondsRealtime(0.4f);
        objetos = 4;
        yield return new WaitForSecondsRealtime(0.7f);
        objetos = 5;
        yield return new WaitForSecondsRealtime(1.7f);
        objetos = 6;
        yield return new WaitForSecondsRealtime(1.4f);
        objetos = 7;
        yield return new WaitForSecondsRealtime(0.01f);
        objetos = 8;
        yield return new WaitForSecondsRealtime(0.1f);
        objetos = 9;
        BallControl.fogo = true;
        BallControl.fogoT = 0;
    }

    IEnumerator FinalizarFase()
    {
        yield return new WaitForSecondsRealtime(1.1f);
    }
}
