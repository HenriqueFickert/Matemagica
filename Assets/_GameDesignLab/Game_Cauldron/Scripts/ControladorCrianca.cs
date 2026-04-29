using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControladorCrianca : MonoBehaviour
{
    public enum Estados
    {
        IDLE, MAGIACOMECO, MAGIAIDLE, MAGIAFIM, VITORIA, DERROTA
    }

    public Estados estado;

    private Animator anim;

    public bool estaMagia;
    public bool estaVitoria;
    public bool estaDerrota;


    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        switch (estado)
        {
            case Estados.IDLE:
                Idle();
                break;
            case Estados.MAGIACOMECO:
                break;
            case Estados.MAGIAIDLE:
                MagiaIdle();
                break;
            case Estados.MAGIAFIM:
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
        }else if (estaDerrota)
        {
            estado = Estados.DERROTA;
        }
        else if (estaMagia)
        {
            estado = Estados.MAGIACOMECO;
        } 
    }

   public void AnimMagiaComeco()
    {
        if (estaMagia)
        {
            estado = Estados.MAGIAIDLE;
        }else
        {
            estado = Estados.MAGIAFIM;
        }
    }

    void MagiaIdle()
    {
        if (!estaMagia)
        {
            estado = Estados.MAGIAFIM;
        }
    }

    public void AnimMagiaVolta()
    {
        estado = Estados.IDLE;
    }

    public void AnimVitoria()
    {
        estado = Estados.IDLE;
        estaVitoria = false;
    }

    public void AnimDerrota()
    {
        estado = Estados.IDLE;
        estaDerrota = false;
    }

}
