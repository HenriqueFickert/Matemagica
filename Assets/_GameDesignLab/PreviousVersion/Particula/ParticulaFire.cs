using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticulaFire : MonoBehaviour
{
    public ParticleSystem particula;

    // Start is called before the first frame update
    void Start()
    {
        particula.Stop();
    }

    public void Inicio()
    {
        particula.Play();
    }

    public void Final()
    {
        particula.Stop();
    }
}
