using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CanvasControlGame : MonoBehaviour
{
    private bool desaparecer;
    public Text conta, conta2, resp, pontos;
    private Text temp;
    public Text[] textoresp = new Text[4];
    public Button[] botoes = new Button[4];
    public AudioSource aplausos;

    public GameObject[] materialDourado1 = new GameObject[20];
    private int numMaterial1;
    public GameObject[] materialDourado2 = new GameObject[20];
    private int numMaterial2;
    public GameObject[] materialDourado3 = new GameObject[20];
    private int numMaterial3;
    public GameObject[] materialDourado4 = new GameObject[20];
    private int numMaterial4;

    public GameObject[] materialDourado5 = new GameObject[10];
    private int numMaterial5;

    public GameObject[] materialDourado6 = new GameObject[10];
    private int numMaterial6;

    public static bool semMaterial;
    private bool umavez = false;

    public Text numResp;
    public Text numPerg;

    public AudioSource vitoria;
    public AudioSource derrota;
    public AudioSource rindo;
    public AudioSource chorando;

    public static bool verificando;

    // public GameObject fade;
    public Image TelaAntes;

    public GameObject Alienplacar;

    // Use this for initialization
    private void Start()
    {
        semMaterial = false;
        verificando = false;
        numPerg.text = "10";
        numResp.text = "1";
    }

    // Update is called once per frame
    private void Update()
    {
        if (GerenDeContas.numRespostas < 10)
        {
            numResp.text = "" + (GerenDeContas.numRespostas + 1);
        }

        if (GerenDeContas.dificuldade == 1)
        {
            for (int i = 0; i < 5; i++)
            {
                materialDourado5[i].SetActive(false);
                materialDourado6[i].SetActive(false);
            }

            for (int i = 0; i < 10; i++)
            {
                materialDourado1[i].SetActive(false);
                materialDourado2[i].SetActive(false);
                materialDourado3[i].SetActive(false);
                materialDourado4[i].SetActive(false);
            }

            numMaterial1 = GerenDeContas.respostas[0];
            numMaterial2 = GerenDeContas.respostas[1];
            numMaterial3 = GerenDeContas.respostas[2];
            numMaterial4 = GerenDeContas.respostas[3];

            for (int i = 0; i < numMaterial1; i++)
            {
                if (!desaparecer)
                {
                    materialDourado1[i].SetActive(true);
                }
            }

            for (int i = 0; i < numMaterial2; i++)
            {
                if (!desaparecer)
                {
                    materialDourado2[i].SetActive(true);
                }
            }

            for (int i = 0; i < numMaterial3; i++)
            {
                if (!desaparecer)
                {
                    materialDourado3[i].SetActive(true);
                }
            }

            for (int i = 0; i < numMaterial4; i++)
            {
                if (!desaparecer)
                {
                    materialDourado4[i].SetActive(true);
                }
                else
                {
                    materialDourado4[i].SetActive(false);
                }
            }
        }

        if (GerenDeContas.dificuldade == 1)
        {
            textoresp[0].transform.localPosition = new Vector2(400, 400);
            textoresp[1].transform.localPosition = new Vector2(400, 400);
            textoresp[2].transform.localPosition = new Vector2(400, 400);
            textoresp[3].transform.localPosition = new Vector2(400, 400);
        }
        else
        {
            textoresp[0].transform.localPosition = new Vector2(0, 0);
            textoresp[1].transform.localPosition = new Vector2(0, 0);
            textoresp[2].transform.localPosition = new Vector2(0, 0);
            textoresp[3].transform.localPosition = new Vector2(0, 0);
        }

        for (int i = 0; i < textoresp.Length; i++)
        {

            if (!desaparecer)
            {
                textoresp[i].text = "" + GerenDeContas.respostas[i];
            }
            else
            {
                textoresp[i].text = "";
            }
        }


        if (!desaparecer)
        {
            if (GerenDeContas.dificuldade == 5)
            {
                if (GerenDeContas.positivo)
                {
                    conta.text = GerenDeContas.valor1 + " - " + GerenDeContas.valor2;
                    conta2.text = GerenDeContas.valor1 + " - " + GerenDeContas.valor2;
                    resp.text = "= " + (GerenDeContas.valor1 - GerenDeContas.valor2);
                }
                else
                {
                    conta.text = GerenDeContas.valor2 + " - " + GerenDeContas.valor1;
                    conta2.text = GerenDeContas.valor2 + " - " + GerenDeContas.valor1;
                    resp.text = "= " + (GerenDeContas.valor2 - GerenDeContas.valor1);
                }

            }
            else if (GerenDeContas.dificuldade == 4)
            {
                if (GerenDeContas.positivo)
                {
                    conta.text = GerenDeContas.num1 + " - " + GerenDeContas.num2;
                    conta2.text = GerenDeContas.num1 + " - " + GerenDeContas.num2;
                    resp.text = "= " + (GerenDeContas.num1 - GerenDeContas.num2);
                }
                else
                {
                    conta.text = GerenDeContas.num2 + " - " + GerenDeContas.num1;
                    conta2.text = GerenDeContas.num2 + " - " + GerenDeContas.num1;
                    resp.text = "= " + (GerenDeContas.num2 - GerenDeContas.num1);
                }

            }
            else if (GerenDeContas.dificuldade == 3)
            {
                conta.text = GerenDeContas.valor1 + " + " + GerenDeContas.valor2;
                conta2.text = GerenDeContas.valor1 + " + " + GerenDeContas.valor2;
                resp.text = "= " + (GerenDeContas.valor1 + GerenDeContas.valor2);
            }
            else if (GerenDeContas.dificuldade == 1)
            {
                numMaterial5 = GerenDeContas.num1;
                for (int i = 0; i < numMaterial5; i++)
                {
                    if (!desaparecer)
                    {
                        materialDourado5[i].SetActive(true);
                    }
                }

                numMaterial6 = GerenDeContas.num2;
                for (int i = 0; i < numMaterial6; i++)
                {
                    if (!desaparecer)
                    {
                        materialDourado6[i].SetActive(true);
                    }
                }

                conta.text = " + ";
                conta2.text = GerenDeContas.num1 + " + " + GerenDeContas.num2;
                resp.text = "= " + (GerenDeContas.num1 + GerenDeContas.num2);
            }
            else
            {
                conta.text = GerenDeContas.num1 + " + " + GerenDeContas.num2;
                conta2.text = GerenDeContas.num1 + " + " + GerenDeContas.num2;
                resp.text = "= " + (GerenDeContas.num1 + GerenDeContas.num2);
            }
        }

        pontos.text = "" + GerenDeContas.pontos;

        if (verificando)
        {
            for (int i = 0; i < botoes.Length; i++)
                botoes[i].interactable = false;
        }
        else
        {
            for (int i = 0; i < botoes.Length; i++)
                botoes[i].interactable = true;
        }


        if (semMaterial)
        {
            for (int i = 0; i < 5; i++)
            {
                materialDourado5[i].SetActive(false);
                materialDourado6[i].SetActive(false);
            }

            for (int i = 0; i < 10; i++)
            {
                materialDourado1[i].SetActive(false);
                materialDourado2[i].SetActive(false);
                materialDourado3[i].SetActive(false);
                materialDourado4[i].SetActive(false);
            }
        }
    }

    public static void SemMaterial()
    {
        semMaterial = true;
    }

    public void Verificar(Button b)
    {
        if (!verificando)
        {
            verificando = true;
            Anim_Personagem.Kick();
            GerenDeContas.numRespostas += 1;

            //ver se acertou e dar pontos
            temp = b.GetComponentInChildren<Text>();
            if (GerenDeContas.dificuldade == 5)
            {
                if (GerenDeContas.positivo)
                {
                    if (int.Parse(temp.text) == GerenDeContas.valor1 - GerenDeContas.valor2)
                    {
                        //    Debug.Log("ACERTOU");
                        desaparecer = true;
                        conta.text = "";
                        GerenDeContas.pontos += 5;
                        GerenDeContas.Rcertas += 1;
                        vitoria.Play();
                        aplausos.Play();
                        chorando.Play();
                        Monstro.anim.SetBool("triste", true);
                        Anim_Personagem.Win();
                        BallControl.acertou = true;
                    }
                    else
                    {
                        desaparecer = true;
                        conta.text = "";
                        derrota.Play();
                        rindo.Play();
                        BallControl.defesa = true;
                        Monstro.anim.SetBool("feliz", true);
                        BallControl.acertou = false;
                    }
                }
                else
                {
                    if (int.Parse(temp.text) == GerenDeContas.valor2 - GerenDeContas.valor1)
                    {
                        desaparecer = true;
                        conta.text = "";
                        //    Debug.Log("ACERTOU");
                        GerenDeContas.pontos += 5;
                        GerenDeContas.Rcertas += 1;
                        chorando.Play();
                        vitoria.Play();
                        aplausos.Play();
                        Monstro.anim.SetBool("triste", true);
                        Anim_Personagem.Win();
                        BallControl.acertou = true;
                    }
                    else
                    {
                        desaparecer = true;
                        conta.text = "";
                        derrota.Play();
                        rindo.Play();
                        BallControl.defesa = true;
                        Monstro.anim.SetBool("feliz", true);
                        BallControl.acertou = false;
                    }
                }
            }
            else if (GerenDeContas.dificuldade == 4)
            {
                if (GerenDeContas.positivo)
                {
                    if (int.Parse(temp.text) == GerenDeContas.num1 - GerenDeContas.num2)
                    {
                        //    Debug.Log("ACERTOU");
                        desaparecer = true;
                        conta.text = "";
                        GerenDeContas.pontos += 5;
                        GerenDeContas.Rcertas += 1;
                        vitoria.Play();
                        aplausos.Play();
                        chorando.Play();
                        Monstro.anim.SetBool("triste", true);
                        Anim_Personagem.Win();
                        BallControl.acertou = true;
                    }
                    else
                    {
                        desaparecer = true;
                        conta.text = "";
                        derrota.Play();
                        rindo.Play();
                        BallControl.defesa = true;
                        Monstro.anim.SetBool("feliz", true);
                        BallControl.acertou = false;
                    }
                }
                else
                {
                    if (int.Parse(temp.text) == GerenDeContas.num2 - GerenDeContas.num1)
                    {
                        desaparecer = true;
                        conta.text = "";
                        //    Debug.Log("ACERTOU");
                        GerenDeContas.pontos += 5;
                        GerenDeContas.Rcertas += 1;
                        chorando.Play();
                        vitoria.Play();
                        aplausos.Play();
                        Monstro.anim.SetBool("triste", true);
                        Anim_Personagem.Win();
                        BallControl.acertou = true;
                    }
                    else
                    {
                        desaparecer = true;
                        conta.text = "";
                        derrota.Play();
                        rindo.Play();
                        BallControl.defesa = true;
                        Monstro.anim.SetBool("feliz", true);
                        BallControl.acertou = false;
                    }
                }
            }
            else if (GerenDeContas.dificuldade == 3)
            {
                if (int.Parse(temp.text) == GerenDeContas.valor1 + GerenDeContas.valor2)
                {
                    desaparecer = true;
                    conta.text = "";
                    //    Debug.Log("ACERTOU");
                    GerenDeContas.pontos += 5;
                    GerenDeContas.Rcertas += 1;
                    vitoria.Play();
                    aplausos.Play();
                    chorando.Play();
                    Monstro.anim.SetBool("triste", true);
                    Anim_Personagem.Win();
                    BallControl.acertou = true;
                }
                else
                {
                    desaparecer = true;
                    conta.text = "";
                    derrota.Play();
                    rindo.Play();
                    BallControl.defesa = true;
                    Monstro.anim.SetBool("feliz", true);
                    BallControl.acertou = false;
                }
            }
            else if (GerenDeContas.dificuldade == 1)
            {
                numMaterial1 = GerenDeContas.respostas[0];
                numMaterial2 = GerenDeContas.respostas[1];
                numMaterial3 = GerenDeContas.respostas[2];
                numMaterial4 = GerenDeContas.respostas[3];
                if (int.Parse(temp.text) == GerenDeContas.num1 + GerenDeContas.num2)
                {
                    desaparecer = true;
                    conta.text = "";
                    //    Debug.Log("ACERTOU");
                    GerenDeContas.pontos += 5;
                    GerenDeContas.Rcertas += 1;
                    vitoria.Play();
                    aplausos.Play();
                    chorando.Play();
                    Monstro.anim.SetBool("triste", true);
                    Anim_Personagem.Win();
                    BallControl.acertou = true;
                }
                else
                {
                    desaparecer = true;
                    conta.text = "";
                    derrota.Play();
                    rindo.Play();
                    BallControl.defesa = true;
                    Monstro.anim.SetBool("feliz", true);
                    BallControl.acertou = false;
                }
            }
            else
            {
                if (int.Parse(temp.text) == GerenDeContas.num1 + GerenDeContas.num2)
                {
                    desaparecer = true;
                    conta.text = "";
                    //    Debug.Log("ACERTOU");
                    GerenDeContas.pontos += 5;
                    GerenDeContas.Rcertas += 1;
                    vitoria.Play();
                    aplausos.Play();
                    chorando.Play();
                    Monstro.anim.SetBool("triste", true);
                    Anim_Personagem.Win();
                    BallControl.acertou = true;
                }
                else
                {
                    desaparecer = true;
                    conta.text = "";
                    derrota.Play();
                    rindo.Play();
                    BallControl.defesa = true;
                    Monstro.anim.SetBool("feliz", true);
                    BallControl.acertou = false;
                }
            }
            StartCoroutine(Trocarconta());
        }
    }

    public void ProxConta()
    {
        StartCoroutine(Trocarconta());
    }

    private IEnumerator Trocarconta()
    {
        yield return new WaitForSecondsRealtime(1f);
        Alienplacar.GetComponent<Animator>().SetTrigger("Vez");
        yield return new WaitForSecondsRealtime(3.2f);
        for (int i = 0; i < botoes.Length; i++)
        {
            botoes[i].GetComponent<Animator>().SetTrigger("Vez");
        }
        yield return new WaitForSecondsRealtime(0.4f);
        GerenDeContas.feito = false;
        desaparecer = false;
        verificando = false;
        BallControl.fogo = true;
        BallControl.fogoT = 0;
        umavez = true;
    }

    public void ProxContaPause()
    {
        StartCoroutine(TrocarcontaPause());
    }

    private IEnumerator TrocarcontaPause()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        for (int i = 0; i < botoes.Length; i++)
        {
            botoes[i].GetComponent<Animator>().SetTrigger("Vez");
        }
        yield return new WaitForSecondsRealtime(0.2f);
        GerenDeContas.feito = false;
        desaparecer = false;
        verificando = false;
        BallControl.fogo = true;
        BallControl.fogoT = 0;
        umavez = true;
    }

    public void Reiniciar()
    {
        TimeCount.Restart();
        Application.LoadLevel(Application.loadedLevel);
    }

}
