using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class MagoController : MonoBehaviour
{


    public enum Estados
    {
        IDLE, VITORIA, DERROTA, MAGIAPONTOSDEACAO
    }

    public Estados estado;

    private Animator anim;

    public bool estaMagia;
    public bool estaVitoria;
    public bool estaDerrota;

    public StudioEventEmitter explosao;

    private CauldronControllerNew caldeiraoControler;

    void Start()
    {
        anim = GetComponent<Animator>();
        caldeiraoControler = FindObjectOfType<CauldronControllerNew>();
    }

    void Update()
    {
        switch (estado)
        {
            case Estados.IDLE:
                Idle();
                break;
            case Estados.MAGIAPONTOSDEACAO:
                break;
            case Estados.VITORIA:
                break;
            case Estados.DERROTA:
                break;
        }
        anim.SetInteger("Estado", (int)estado);
    }

    void Idle()
    {
        if (estaVitoria)
        {
            estado = Estados.VITORIA;
        }
        else if (estaDerrota)
        {
            estado = Estados.DERROTA;
        }
        else if (estaMagia)
        {
            estado = Estados.MAGIAPONTOSDEACAO;
        }
    }

    public void MagiaPontosAcao()
    {
        estado = Estados.IDLE;
        estaMagia = false;
    }

    public void AnimVitoria()
    {
        estado = Estados.IDLE;
        estaVitoria = false;
    }

    public void AnimDerrota()
    {
        estaDerrota = false;
        estado = Estados.IDLE;
    }

    public void TocarExplosao()
    {
        explosao.Play();
    }

    public void ReadyActionPoints()
    {
        caldeiraoControler.SetReadyActionPoints();
    }
}
