using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monstro : MonoBehaviour
{

    public AudioSource grito;
    public static Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void gritao()
    {
        grito.Play();
    }

    public void EncerraAnimacao()
    {
        anim.SetBool("feliz", false);
        anim.SetBool("triste", false);
        GerenciadorDeContas.Reseta();
    }
}
