using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GerenDeContas : MonoBehaviour
{
    public static int resposta, errada1, errada2, errada3;

    public static int num1, num2, num11, num22,valor1,valor2;

    public static int pontos;

    public static int[] respostas = new int[4];
    public static int Rcertas;
    public static int numRespostas;


    public static bool feito;

    public static int dificuldade;
    public static bool positivo;

    int ultimoValor;
    int espacos;

    public Text DifTexto;

    public GameObject telaNext;
    public GameObject telaNextFundo;
    public GameObject botaoNext;
    public GameObject botaoRetry;

    public Sprite perder;
    public Sprite Tempo;
    public Sprite ganhar;
    public Sprite final;

    public GameObject[] fases = new GameObject[5];

    public GameObject alienVitoria;
    public GameObject alienDerrota;
    public Text NivelVitoria;
    public Text NivelDerrota;

    public CanvasControlGame canvas;

    // Start is called before the first frame update
    void Start()
    {
        dificuldade = 1;
        pontos = 0;
        Rcertas =0;
        numRespostas =0;
        telaNextFundo.GetComponent<Image>().sprite = Tempo;
        alienDerrota.SetActive(true);
        alienVitoria.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        DifTexto.text = "" + dificuldade;

        if (numRespostas >= 10 && Rcertas >= 6)
        {
            StartCoroutine(UltimoAcerto());
        }
        else if(numRespostas >= 10 && Rcertas < 6)
        {
            StartCoroutine(UltimoAcerto2());
        }

        if (!feito)
        {
            if (dificuldade == 1)
            {
                dificuldade1();
            }
            else if (dificuldade == 2)
            {
                dificuldade2();
            }
            else if (dificuldade == 3)
            {
                dificuldade3();
            }
            else if (dificuldade == 4)
            {
                dificuldade4();
            }
            else if (dificuldade == 5)
            {
                dificuldade5();
            }else
            {
                TimeCount.tempoPausado = true;
            }
        }
    }

    IEnumerator UltimoAcerto()
    {
        yield return new WaitForSecondsRealtime(2f);
        TimeCount.Restart();
        NivelVitoria.text = "" + dificuldade;
        alienVitoria.SetActive(true);
        alienDerrota.SetActive(false);
        telaNext.SetActive(true);
        if (dificuldade < 5)
        {
            telaNextFundo.GetComponent<Image>().sprite = ganhar;
            botaoNext.SetActive(true);
        }else
        {
            telaNextFundo.GetComponent<Image>().sprite = final;
            botaoNext.SetActive(false);
        }
        botaoRetry.SetActive(false);
        TimeCount.pausado = true;
        fases[dificuldade - 1].GetComponent<Animator>().SetTrigger("Inicio");
        fases[dificuldade - 1].GetComponent<Animator>().SetInteger("Voa", Rcertas);
        yield break;
    }

    IEnumerator UltimoAcerto2()
    {
        yield return new WaitForSecondsRealtime(2f);
        if (dificuldade < 5)
        {
            telaNextFundo.GetComponent<Image>().sprite = perder;
        }
        else
        {
            telaNextFundo.GetComponent<Image>().sprite = final;
        }
        NivelDerrota.text = "" + dificuldade;
        alienDerrota.SetActive(true);
        alienVitoria.SetActive(false);
        TimeCount.Perdeu();
        TimeCount.pausado = true;
        fases[dificuldade - 1].GetComponent<Animator>().SetTrigger("Inicio");
        fases[dificuldade - 1].GetComponent<Animator>().SetInteger("Voa", Rcertas);
        yield break;
    }

    public void NextLevel()
    {
        StartCoroutine(ProximoLevel());
    }

    IEnumerator ProximoLevel()
    {
        TimeCount.Restart();
        Rcertas = 0;
        numRespostas = 0;
        pontos = 0;
        dificuldade += 1;
        CanvasControlGame.SemMaterial();
        canvas.ProxContaPause();
        yield return new WaitForSecondsRealtime(0.15f);
        TimeCount.musica = true;
        TimeCount.tocou[0] = false;
        TimeCount.tocou[1] = false;
        TimeCount.tocou[2] = false;
        TimeCount.tocou[3] = false;
        TimeCount.tocou[4] = false;
        alienDerrota.SetActive(true);
        alienVitoria.SetActive(false);
        telaNext.SetActive(false);
        StopAllCoroutines();
    }

    void dificuldade1()
    {
        num1 = Random.Range(1, 6);
        num2 = Random.Range(1, 6);
        resposta = num1 + num2;
        errada1 = 0;
        //adicionar valores errados
        while (resposta == errada1 || resposta == errada2 || resposta == errada3 || errada1 == 0)
        {
            errada1 = num1 + num2 + Random.Range(-3, 3);
            errada2 = num1 + num2 + Random.Range(-3, 3);
            errada3 = num1 + num2 + Random.Range(-3, 3);
            while (errada1 <= 0|| errada1>10)
            {
                errada1 = num1 + num2 + Random.Range(-3, 3);
            }
            while (errada2 == errada1 || errada2<=0|| errada2 > 10)
            {
                errada2 = num1 + num2 + Random.Range(-3, 3);
            }
            while (errada3 == errada1 || errada3 == errada2||errada3<=0|| errada3 > 10)
            {
                errada3 = num1 + num2 + Random.Range(-3, 3);
            }
        }

        //random dos lugares da conta
        ultimoValor = espacos;
        espacos = Random.Range(0, 4);
        if (espacos == 0 && espacos != ultimoValor)
        {
            respostas[0] = resposta;
            respostas[1] = errada1;
            respostas[2] = errada2;
            respostas[3] = errada3;
        }
        else if (espacos == 1 && espacos != ultimoValor)
        {
            respostas[1] = resposta;
            respostas[2] = errada1;
            respostas[3] = errada2;
            respostas[0] = errada3;
        }
        else if (espacos == 2 && espacos != ultimoValor)
        {
            respostas[2] = resposta;
            respostas[3] = errada1;
            respostas[0] = errada2;
            respostas[1] = errada3;
        }
        else
        {
            respostas[3] = resposta;
            respostas[0] = errada1;
            respostas[1] = errada2;
            respostas[2] = errada3;
        }

        feito = true;
    }

    void dificuldade2()
    {
        //sortear numero
        num1 = Random.Range(0, 11);
        num2 = Random.Range(0, 11);
        resposta = num1 + num2;
        errada1 = 0;
        //adicionar valores errados
        while (resposta == errada1 || resposta == errada2 || resposta == errada3 || errada1 == 0)
        {
            errada1 = num1 + num2 + Random.Range(-3, 3);
            errada2 = num1 + num2 + Random.Range(-3, 3);
            errada3 = num1 + num2 + Random.Range(-3, 3);
            while (errada1 < 0)
            {
                errada1 = num1 + num2 + Random.Range(-3, 3);
            }
                while (errada2 == errada1|| errada2 < 0)
            {
                errada2 = num1 + num2 + Random.Range(-3, 3);
            }
            while (errada3 == errada1 || errada3 == errada2 || errada3< 0)
            {
                errada3 = num1 + num2 + Random.Range(-3, 3);
            }
        }

        //random dos lugares da conta
        ultimoValor = espacos;
        espacos = Random.Range(0, 4);
        if (espacos == 0 && espacos != ultimoValor)
        {
            respostas[0] = resposta;
            respostas[1] = errada1;
            respostas[2] = errada2;
            respostas[3] = errada3;
        }
        else if (espacos == 1 && espacos != ultimoValor)
        {
            respostas[1] = resposta;
            respostas[2] = errada1;
            respostas[3] = errada2;
            respostas[0] = errada3;
        }
        else if (espacos == 2 && espacos != ultimoValor)
        {
            respostas[2] = resposta;
            respostas[3] = errada1;
            respostas[0] = errada2;
            respostas[1] = errada3;
        }
        else
        {
            respostas[3] = resposta;
            respostas[0] = errada1;
            respostas[1] = errada2;
            respostas[2] = errada3;
        }

        feito = true;
    }

    void dificuldade3()
    {
        if (numRespostas <= 5)
        {
            print("lvl1");
            num1 = Random.Range(1, 5);
            num2 = Random.Range(1, 5);
            num11 = Random.Range(0, 5);
            num22 = Random.Range(0, 5);
            valor1 = (num1 * 10) + num11;
            valor2 = (num2 * 10) + num22;
            resposta = valor1 + valor2;
            errada1 = 0;
            //adicionar valores errados
            while (resposta == errada1 || resposta == errada2 || resposta == errada3 || errada1 == 0)
            {
                errada1 = valor1 + valor2 + Random.Range(-6, 6);
                errada2 = valor1 + valor2 + Random.Range(-6, 6);
                errada3 = valor1 + valor2 + Random.Range(-6, 6);
                while (errada1 < 0)
                {
                    errada1 = valor1 + valor2 + Random.Range(-6, 6);
                }
                while (errada2 == errada1 || errada2<0)
                {
                    errada2 = valor1 + valor2 + Random.Range(-6, 6);
                }
                while (errada3 == errada1 || errada3 == errada2 || errada3 <0)
                {
                    errada3 = valor1 + valor2 + Random.Range(-6, 6);
                }
            }

            //random dos lugares da conta
            ultimoValor = espacos;
            espacos = Random.Range(0, 4);
            if (espacos == 0 && espacos != ultimoValor)
            {
                print("1");
                respostas[0] = resposta;
                respostas[1] = errada1;
                respostas[2] = errada2;
                respostas[3] = errada3;
            }
            else if (espacos == 1 && espacos != ultimoValor)
            {
                print("2");
                respostas[1] = resposta;
                respostas[2] = errada1;
                respostas[3] = errada2;
                respostas[0] = errada3;
            }
            else if (espacos == 2 && espacos != ultimoValor)
            {
                print("3");
                respostas[2] = resposta;
                respostas[3] = errada1;
                respostas[0] = errada2;
                respostas[1] = errada3;
            }
            else
            {
                print("4");
                respostas[3] = resposta;
                respostas[0] = errada1;
                respostas[1] = errada2;
                respostas[2] = errada3;
            }

            feito = true;
        }
        else
        {
            num1 = Random.Range(1, 5);
            num2 = Random.Range(1, 5);
            num11 = Random.Range(5, 10);
            num22 = Random.Range(5, 10);
            valor1 = (num1 * 10) + num11;
            valor2 = (num2 * 10) + num22;
            resposta = valor1 + valor2;
            errada1 = 0;
            //adicionar valores errados
            while (resposta == errada1 || resposta == errada2 || resposta == errada3 || errada1 == 0)
            {
                errada1 = valor1 + valor2 + Random.Range(-6, 6);
                errada2 = valor1 + valor2 + Random.Range(-6, 6);
                errada3 = valor1 + valor2 + Random.Range(-6, 6);
                while (errada1 < 0)
                {
                    errada1 = valor1 + valor2 + Random.Range(-6, 6);
                }
                while (errada2 == errada1 || errada2 < 0)
                {
                    errada2 = valor1 + valor2 + Random.Range(-6, 6);
                }
                while (errada3 == errada1 || errada3 == errada2 || errada3 < 0)
                {
                    errada3 = valor1 + valor2 + Random.Range(-6, 6);
                }
            }

            //random dos lugares da conta
            ultimoValor = espacos;
            espacos = Random.Range(0, 4);
            if (espacos == 0 && espacos != ultimoValor)
            {
                respostas[0] = resposta;
                respostas[1] = errada1;
                respostas[2] = errada2;
                respostas[3] = errada3;
            }
            else if (espacos == 1 && espacos != ultimoValor)
            {
                respostas[1] = resposta;
                respostas[2] = errada1;
                respostas[3] = errada2;
                respostas[0] = errada3;
            }
            else if (espacos == 2 && espacos != ultimoValor)
            {
                respostas[2] = resposta;
                respostas[3] = errada1;
                respostas[0] = errada2;
                respostas[1] = errada3;
            }
            else
            {
                respostas[3] = resposta;
                respostas[0] = errada1;
                respostas[1] = errada2;
                respostas[2] = errada3;
            }

            feito = true;
        }
    }

    void dificuldade4()
    {
        //sortear numero
        num1 = Random.Range(0, 11);
        num2 = Random.Range(0, 11);

        if (num1 > num2)
        {
            resposta = num1 - num2;
            positivo = true;
        }
        else
        {
            resposta = num2 - num1;
            positivo = false;
        }

        errada1 = 0;
        //adicionar valores errados

        while (resposta == errada1 || resposta == errada2 || resposta == errada3 || errada1 == 0)
        {
            if (positivo)
            {
                errada1 = num1 - num2 + Random.Range(-3, 8);
                while (errada1 < 0)
                {
                    errada1 = num1 - num2 + Random.Range(-3, 8);
                }
                errada2 = num1 - num2 + Random.Range(-3, 8);
                while (errada2 < 0|| errada2 == errada1)
                {
                    errada2 = num1 - num2 + Random.Range(-3, 8);
                }
                errada3 = num1 - num2 + Random.Range(-3, 8);
                while (errada3 < 0|| errada3 == errada1 || errada3 == errada2)
                {
                    errada3 = num1 - num2 + Random.Range(-3, 8);
                }
            }
            else
            {
                errada1 = num2 - num1 + Random.Range(-3, 8);
                while (errada1 < 0)
                {
                    errada1 = num2 - num1 + Random.Range(-3, 8);
                }
                errada2 = num2 - num1 + Random.Range(-3, 8);
                while (errada2 < 0|| errada2 == errada1)
                {
                    errada2 = num2 - num1 + Random.Range(-3, 8);
                }
                errada3 = num2 - num1 + Random.Range(-3, 8);
                while (errada3 < 0|| errada3 == errada1 || errada3 == errada2)
                {
                    errada3 = num2 - num1 + Random.Range(-3, 8);
                }
            }
        }

        //random dos lugares da conta
        ultimoValor = espacos;
        espacos = Random.Range(0, 4);
        if (espacos == 0 && espacos != ultimoValor)
        {
            respostas[0] = resposta;
            respostas[1] = errada1;
            respostas[2] = errada2;
            respostas[3] = errada3;
        }
        else if (espacos == 1 && espacos != ultimoValor)
        {
            respostas[1] = resposta;
            respostas[2] = errada1;
            respostas[3] = errada2;
            respostas[0] = errada3;
        }
        else if (espacos == 2 && espacos != ultimoValor)
        {
            respostas[2] = resposta;
            respostas[3] = errada1;
            respostas[0] = errada2;
            respostas[1] = errada3;
        }
        else
        {
            respostas[3] = resposta;
            respostas[0] = errada1;
            respostas[1] = errada2;
            respostas[2] = errada3;
        }

        feito = true;
    }

    void dificuldade5()
    {
        if (numRespostas <= 5)
        {
            //sortear numero
            num1 = Random.Range(1, 5);
            num2 = Random.Range(1, 5);
            num11 = Random.Range(0, 5);
            num22 = Random.Range(0, 5);
            valor1 = (num1 * 10) + num11;
            valor2 = (num2 * 10) + num22;

            if (valor1 > valor2)
            {
                resposta = valor1 - valor2;
                positivo = true;
            }
            else
            {
                resposta = valor2 - valor1;
                positivo = false;
            }

            errada1 = 0;
            //adicionar valores errados

            while (resposta == errada1 || resposta == errada2 || resposta == errada3 || errada1 == 0)
            {
                if (positivo)
                {
                    errada1 = valor1 - valor2 + Random.Range(-8, 8);
                    while (errada1 < 0)
                    {
                        errada1 = valor1 - valor2 + Random.Range(-8, 8);
                    }
                    errada2 = valor1 - valor2 + Random.Range(-8, 8);
                    while (errada2 < 0|| errada2 == errada1)
                    {
                        errada2 = valor1 - valor2 + Random.Range(-8, 8);
                    }
                    errada3 = valor1 - valor2 + Random.Range(-8, 8);
                    while (errada3 < 0|| errada3 == errada1 || errada3 == errada2)
                    {
                        errada3 = valor1 - valor2 + Random.Range(-8, 8);
                    }
                }
                else
                {
                    errada1 = valor2 - valor1 + Random.Range(-8, 8);
                    while (errada1 < 0)
                    {
                        errada1 = valor2 - valor1 + Random.Range(-8, 8);
                    }
                    errada2 = valor2 - valor1 + Random.Range(-8, 8);
                    while (errada2 < 0|| errada2 == errada1)
                    {
                        errada2 = valor2 - valor1 + Random.Range(-8, 8);
                    }
                    errada3 = valor2 - valor1 + Random.Range(-8, 8);
                    while (errada3 < 0|| errada3 == errada1 || errada3 == errada2)
                    {
                        errada3 = valor2 - valor1 + Random.Range(-8, 8);
                    }
                }
            }

            //random dos lugares da conta
            ultimoValor = espacos;
            espacos = Random.Range(0, 4);
            if (espacos == 0 && espacos != ultimoValor)
            {
                respostas[0] = resposta;
                respostas[1] = errada1;
                respostas[2] = errada2;
                respostas[3] = errada3;
            }
            else if (espacos == 1 && espacos != ultimoValor)
            {
                respostas[1] = resposta;
                respostas[2] = errada1;
                respostas[3] = errada2;
                respostas[0] = errada3;
            }
            else if (espacos == 2 && espacos != ultimoValor)
            {
                respostas[2] = resposta;
                respostas[3] = errada1;
                respostas[0] = errada2;
                respostas[1] = errada3;
            }
            else
            {
                respostas[3] = resposta;
                respostas[0] = errada1;
                respostas[1] = errada2;
                respostas[2] = errada3;
            }

            feito = true;
        }
    }
}
