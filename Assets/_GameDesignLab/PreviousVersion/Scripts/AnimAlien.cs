using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimAlien : MonoBehaviour
{
    public float altura = 0.005f;
    public float velocidade = 1;
    public float rotacao = 2;
    // Update is called once per frame
    void Update()
    {
        this.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + Mathf.Sin(velocidade * Time.time) * altura);
        this.transform.rotation = Quaternion.Euler(0,0,Mathf.Sin(5 * Time.time)* rotacao);
    }
}
