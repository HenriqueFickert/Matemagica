using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomStar : MonoBehaviour
{
    int random;
    Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void ComecarStar()
    {
        StartCoroutine(NewLuz());
    }

    IEnumerator NewLuz()
    {
        float randomizar = Random.Range(0.2f, 1.3f);
        yield return new WaitForSeconds(randomizar);
        random = Random.Range(1, 4);
        anim.SetInteger("num", random);
        yield return new WaitForSeconds(0.1f);
        random = 0;
        anim.SetInteger("num", random);

    }
}
