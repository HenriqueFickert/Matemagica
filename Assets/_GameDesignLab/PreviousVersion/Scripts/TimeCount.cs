using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TimeCount : MonoBehaviour
{
    private static float tempo;
    [SerializeField]
    private static float tempomax = 0;

    public GameObject telaFinal;
    public Text NivelV;
    public Text NivelD;
    public GameObject botaoNext;
    public GameObject botaoRetry;
    public AudioSource relogio;
    private bool tocar;

    public AudioSource musicaVitoria;
    public AudioSource musicaDerrota;

    public static bool musica;
    public AudioSource musicaGame;

    public AudioSource[] SStars = new AudioSource[3];
    public GameObject[] starFaseF = new GameObject[3];
    public GameObject[] starFaseT = new GameObject[3];
    public GameObject[] starL1 = new GameObject[3];
    public GameObject[] starL2 = new GameObject[3];
    public GameObject[] starL3 = new GameObject[3];
    public GameObject[] starL4 = new GameObject[3];
    public GameObject[] starL5 = new GameObject[3];

    public GameObject NumRespostasGame;

    public Slider sliderTempo;

    public static bool tempoPausado = false;

    public Text minutos;
    public Text segundos;
    private float minutosT;
    private float SegundosT;
    private float pontosStar;
    public static bool[] tocou = new bool[5];
    public static bool pausado;

    // Start is called before the first frame update
    private void Start()
    {
        tocou[0] = false;
        tocou[1] = false;
        tocou[2] = false;
        tocou[3] = false;
        tocou[4] = false;
        musica = true;
        tempoPausado = false;
        telaFinal.SetActive(false);
        tempo = 150;
        NumRespostasGame.SetActive(true);
    }

    // Update is called once per frame
    private void Update()
    {
        //print(pausado);
        //print(musica);

        if (musica)
        {
            musicaGame.volume = 0.257f;
        }
        else
        {
            musicaGame.volume = 0;
        }

        sliderTempo.value = tempo / 150;

        minutosT = Mathf.Floor(tempo / 60);
        SegundosT = (int)tempo % 60;
        minutos.text = minutosT.ToString();
        segundos.text = SegundosT.ToString();

        if (GerenDeContas.dificuldade == 1)
        {
            if (GerenDeContas.pontos > 0)
            {
                starL1[0].SetActive(true);
                starL1[0].SetActive(true);

            }
            if (GerenDeContas.pontos >= 30)
            {
                starL1[1].SetActive(true);
                starL1[1].SetActive(true);
            }
            if (GerenDeContas.pontos >= 45)
            {
                starL1[2].SetActive(true);
                starL1[2].SetActive(true);
            }
        }
        else if (GerenDeContas.dificuldade == 2)
        {
            if (GerenDeContas.pontos > 0)
            {
                starL2[0].SetActive(true);
                starL2[0].SetActive(true);

            }
            if (GerenDeContas.pontos >= 30)
            {
                starL2[1].SetActive(true);
                starL2[1].SetActive(true);
            }
            if (GerenDeContas.pontos >= 45)
            {
                starL2[2].SetActive(true);
                starL2[2].SetActive(true);
            }
        }
        else if (GerenDeContas.dificuldade == 3)
        {
            if (GerenDeContas.pontos > 0)
            {
                starL3[0].SetActive(true);
                starL3[0].SetActive(true);

            }
            if (GerenDeContas.pontos >= 30)
            {
                starL3[1].SetActive(true);
                starL3[1].SetActive(true);
            }
            if (GerenDeContas.pontos >= 45)
            {
                starL3[2].SetActive(true);
                starL3[2].SetActive(true);
            }
        }
        else if (GerenDeContas.dificuldade == 4)
        {
            if (GerenDeContas.pontos > 0)
            {
                starL4[0].SetActive(true);
                starL4[0].SetActive(true);

            }
            if (GerenDeContas.pontos >= 30)
            {
                starL4[1].SetActive(true);
                starL4[1].SetActive(true);
            }
            if (GerenDeContas.pontos >= 45)
            {
                starL4[2].SetActive(true);
                starL4[2].SetActive(true);
            }
        }
        else if (GerenDeContas.dificuldade == 5)
        {
            if (GerenDeContas.pontos > 0)
            {
                starL5[0].SetActive(true);
                starL5[0].SetActive(true);

            }
            if (GerenDeContas.pontos >= 30)
            {
                starL5[1].SetActive(true);
                starL5[1].SetActive(true);
            }
            if (GerenDeContas.pontos >= 45)
            {
                starL5[2].SetActive(true);
                starL5[2].SetActive(true);
            }
        }


        if (tempo <= tempomax)
        {
            if (LastScore.BestScore < GerenciadorDeContas.pontos)
            {
                LastScore.BestScore = GerenciadorDeContas.pontos;
            }

            for (int i = 0; i == LastScore.Lastscore.Length; i++)
            {
                if (LastScore.Lastscore[i] == 0)
                {
                    LastScore.Lastscore[i] = GerenciadorDeContas.pontos;
                    break;
                }
            }
            telaFinal.SetActive(true);
            botaoNext.SetActive(false);
            botaoRetry.SetActive(true);
            NivelV.text = "" + GerenDeContas.dificuldade;
            NivelD.text = "" + GerenDeContas.dificuldade;
        }
        else if (!tempoPausado)
        {
            tempo -= Time.deltaTime;
        }

        if (pausado)
        {
            ContarEstrelinhas();

            if (GerenDeContas.pontos >= 30)
            {
                if (tocou[3] == false)
                {
                    musicaVitoria.Play();
                    tocou[3] = true;
                    tocou[4] = true;
                }
                musica = false;
            }
            else
            {
                if (tocou[4] == false)
                {
                    musicaDerrota.Play();
                    tocou[3] = true;
                    tocou[4] = true;
                }
                musica = false;
            }
        }
        else
        {
            musicaVitoria.Stop();
            musicaDerrota.Stop();
        }


    }

    private void ContarEstrelinhas()
    {
        StartCoroutine(Comecar());

        if (pontosStar > 0)
        {
            if (tocou[0] == false)
            {
                SStars[0].Play();
                tocou[0] = true;
            }
            starFaseF[0].SetActive(true);
            starFaseT[0].SetActive(true);
        }
        if (pontosStar >= 30)
        {
            if (tocou[1] == false)
            {
                SStars[1].Play();
                tocou[1] = true;
            }
            starFaseF[1].SetActive(true);
            starFaseT[1].SetActive(true);
        }
        if (pontosStar >= 45)
        {
            StartCoroutine(TresEstrelas());
            pausado = false;
        }
    }

    private IEnumerator TresEstrelas()
    {
        if (tocou[2] == false)
        {
            SStars[2].Play();
            tocou[2] = true;
        }
        starFaseF[2].SetActive(true);
        starFaseT[2].SetActive(true);
        yield return new WaitForSecondsRealtime(0.2f);
        pausado = false;
        pontosStar = 0;
        StopAllCoroutines();

    }

    private IEnumerator Comecar()
    {
        yield return new WaitForSecondsRealtime(0.7f);
        if (pontosStar < GerenDeContas.pontos)
        {
            pontosStar += 15 * Time.deltaTime;
        }
        else
        {
            tocou[0] = true;
            tocou[1] = true;
            tocou[2] = true;
            tocou[3] = true;
            tocou[4] = true;
            pausado = false;
            pontosStar = 0;
        }
    }

    public static void Restart()
    {
        tempo = 150;
    }

    public static void Perdeu()
    {
        tempo = tempomax;
    }
}
