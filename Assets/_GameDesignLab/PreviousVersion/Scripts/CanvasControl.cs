using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasControl : MonoBehaviour {

    int contador;
    public AudioSource botao;
    public AudioSource musica;
	// Update is called once per frame
	void Update ()
    {

	}

    public void Mapa()
    {
        DontDestroyOnLoad(GameObject.Find("Menu e outras coisas"));
        StartCoroutine(trade("Mapa"));
    }

    public void Voltar()
    {
        StartCoroutine(trade("Mapa"));
    }

    public void Personalizar()
    {
        DontDestroyOnLoad(musica);
        botao.Play();
        StartCoroutine(trade("Personalizar"));
    }

    public void Futebol()
    {
        botao.Play();
        StartCoroutine(trade("Futebol"));
    }

    IEnumerator trade(string missao)
    {
        yield return new WaitForSecondsRealtime(1);
        SceneManager.LoadScene(missao);
    }
}
