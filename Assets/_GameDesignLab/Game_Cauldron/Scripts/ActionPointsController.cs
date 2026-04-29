using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionPointsController : MonoBehaviour
{

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void SetAnimatorValue(bool _estaAcesa)
    {
        anim.SetBool("EstaAcesa", _estaAcesa);
    }
}
