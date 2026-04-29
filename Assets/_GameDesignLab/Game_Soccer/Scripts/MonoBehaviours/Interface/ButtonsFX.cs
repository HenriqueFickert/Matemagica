using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonsFX : MonoBehaviour
{

    public Animator fxAC;

    public bool isSelected;

    public int index;



    void FX()
    {
        if (isSelected)
        {
            if (SoccerChallenge.fireBall == false)
            {
                fxAC.SetBool("Special", false);
            }

            else
            {
                fxAC.SetBool("Special", true);
            }

            fxAC.SetTrigger("Shoot");

            isSelected = false;
        }

    }
}
