using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LastScore : MonoBehaviour
{
    public static int BestScore = 0;
    public static int[] Lastscore = new int [10];

    public Text TopScore;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        TopScore.text = "Pontos: " + BestScore ;
    }


}
