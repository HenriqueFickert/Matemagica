using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallManager : MonoBehaviour
{
    public Animator buttons01AC;
    public Animator buttons02AC;
    public Animator buttons03AC;
    public Animator buttons04AC;


    public GameObject fire;

    private void Update()
    {
        if(SoccerChallenge.fireBall == true)
        {
            fire.SetActive(true);
        }

        else
        {
            fire.SetActive(false);
        }

        if (SoccerManager.startLevel == true)
        {
            NewLevel();
        }


    }

    public void NewLevel()
    {
        buttons01AC.SetTrigger("NewLevel");
        buttons02AC.SetTrigger("NewLevel");
        buttons03AC.SetTrigger("NewLevel");
        buttons04AC.SetTrigger("NewLevel");
        SoccerManager.startLevel = false;
    }


    void Shoot()
    {
        buttons01AC.SetTrigger("Shoot");
        buttons02AC.SetTrigger("Shoot");
        buttons03AC.SetTrigger("Shoot");
        buttons04AC.SetTrigger("Shoot");
    }


    void EndShoot()
    {
        buttons01AC.SetTrigger("Clicked");
        buttons02AC.SetTrigger("Clicked");
        buttons03AC.SetTrigger("Clicked");
        buttons04AC.SetTrigger("Clicked");

        fire.SetActive(false);

        SoccerChallenge.fireBall = false;

        SoccerManager.Instance.NextChallenge();
    }
}
