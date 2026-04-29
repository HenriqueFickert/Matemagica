using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GerenciadorDeContas : MonoBehaviour {

    public static int num1, num2, rcerta;

    public static int valorsorteado;

    public static List<int> respostas = new List<int>();

    public static int pontos;


    // public int[] respostas;


    // Use this for initialization
    void Start () {

        pontos = 0;

        num1 = Random.Range(0, 11);
        num2 = Random.Range(0, 11);
    }
	
	// Update is called once per frame
	void Update ()
    {

        rcerta = num1 + num2;

        while (respostas.Count < 3)
        {
            if(rcerta >= 3 && rcerta <= 17)
            valorsorteado = Random.Range(rcerta-3, rcerta+3);
            else
                valorsorteado = Random.Range(0, 21);

            if (!respostas.Contains(valorsorteado) && valorsorteado != rcerta)
                respostas.Add(valorsorteado);

            if(respostas.Count == 3)
            {
                respostas.Add(rcerta);
                /*
                for (int k = 0; k < respostas.Count; k++)
                {
                    Debug.Log(respostas[k]);
                }
                */

                for (int j = respostas.Count - 1; j > 0; j--)
                {
                    // Randomize a number between 0 and i (so that the range decreases each time)
                    int rnd = Random.Range(0, j);

                    // Save the value of the current i, otherwise it'll overwrite when we swap the values
                    int temp = respostas[j];

                    // Swap the new and old values
                    respostas[j] = respostas[rnd];
                    respostas[rnd] = temp;
                }
            }
        }

      //  Debug.Log(num1);
   //     Debug.Log(num2);
     //   Debug.Log(rcerta);

      //  Debug.Log(respostas[0]);
     //   Debug.Log(respostas[1]);
      //  Debug.Log(respostas[2]);

    }

    public static void Reseta()
    {

        // Sorteio dos valores da conta
        num1 = Random.Range(0, 11);
        num2 = Random.Range(0, 11);

        respostas.Clear(); 

    }
}
