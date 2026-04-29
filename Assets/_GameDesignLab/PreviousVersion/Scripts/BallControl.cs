using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BallControl : MonoBehaviour
{
    public float Rodar;

    public ParticulaFire part;
    public Image ball;
    public GameObject original;
    bool inicial;
    public static bool defesa;

    float descer;
    float subir;

    public GameObject Fagulha;
    public AudioSource FagulhaS;
    public GameObject FagulhaFogo;
    public AudioSource FagulhaFogoS;
    public GameObject chuteSkill;
    public AudioSource chute;
    public GameObject chuteSkillFogo;
    public AudioSource chuteSkillFogoS;
    public GameObject fogao;
    public GameObject warp;
    public AudioSource warpS;

    public static bool fogo = true;
    public static float fogoT;
    public static bool acertou;


    public AudioSource rippleSound;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (fogo)
        {
            if(fogoT>=40)
            {
                fogo = false;
            }
            else
            {
                fogoT += 1 * Time.deltaTime;
            }
        }
        this.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + Mathf.Sin(1*Time.time)*0.005f);

        if (inicial)
        {
            Defesa();
        }
    }

    public void SomRipple()
    {
        rippleSound.Play();
    }

    void Defesa()
    {
        ball.transform.position = Vector3.Lerp(ball.transform.position, this.transform.position, 7 * Time.deltaTime);
        if (defesa)
        {
            StartCoroutine(Defendido());
        }
    }
    
    IEnumerator Semfogarel()
    {
        chuteSkill.GetComponent<Animator>().SetTrigger("Vez");
        yield return new WaitForSecondsRealtime(0.1f);
        fogao.SetActive(false);
        yield return new WaitForSecondsRealtime(0.15f);
        if(acertou)
        {
            warpS.Play();
            warp.GetComponent<Animator>().SetTrigger("Vez");
            ball.rectTransform.localScale = new Vector3(0,0,0);
        }
        else
        {
            FagulhaS.Play();
            Fagulha.GetComponent<Animator>().SetTrigger("Vez");
        }
    }

    IEnumerator fogarel()
    {
        chuteSkillFogo.GetComponent<Animator>().SetTrigger("Vez");
        fogao.SetActive(true);
        yield return new WaitForSecondsRealtime(0.45f);
        if (acertou)
        {
            ball.rectTransform.localScale = new Vector3(0, 0, 0);
        }
        if (acertou)
        {
            warpS.Play();
            warp.GetComponent<Animator>().SetTrigger("Vez");
        }
    }

    public void TrazerBola()
    {
        ball.transform.rotation = Quaternion.Euler(0, 0, Rodar);
        StartCoroutine(Ir());
        //ball.transform.parent = this.transform;
        StartCoroutine(voltar());
    }

    IEnumerator Defendido()
    {
        yield return new WaitForSecondsRealtime(0.3f);
        descer -= 3f * Time.deltaTime;
        ball.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + descer);
        ball.transform.rotation = Quaternion.Euler(0, 0, 180);
        yield return new WaitForSecondsRealtime(0.7f);
        descer = 0;
        ball.transform.position = original.transform.position;

    }

    IEnumerator Ir()
    {
        yield return new WaitForSecondsRealtime(0.3f);
        inicial = true;

        if (defesa)
        {
            fogoT = 200;
            fogo = false;
        }

        part.Inicio();

        if (fogo)
        {
            StartCoroutine(fogarel());
        }
        else
        {
            StartCoroutine(Semfogarel());
        }

        if (fogo)
        {
            chuteSkillFogoS.Play();
        }
        else
        {
            chute.Play();
        }

        yield break;
    }

    IEnumerator voltar()
    {
        yield return new WaitForSecondsRealtime(0.6f);
        part.Final();
        yield return new WaitForSecondsRealtime(0.3f);
        fogao.SetActive(false);
        yield return new WaitForSecondsRealtime(1.1f);
        //ball.transform.parent = original.transform;
        ball.transform.position = original.transform.position;
        ball.transform.localScale = new Vector3(0.6272f, 0.6272f, 0.6272f);
        inicial = false;
        defesa = false;
    }
}
