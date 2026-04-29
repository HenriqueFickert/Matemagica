using UnityEngine;

public class StarHolder : MonoBehaviour
{
    private SuccessStar success;
    private FailStar fail;

    private void Awake()
    {
        success = GetComponentInChildren<SuccessStar>(true);
        fail = GetComponentInChildren<FailStar>(true);
    }

    internal void Spawn(bool successfull)
    {
        if (successfull)
        {
            success.gameObject.SetActive(true);
            success.Spawn();
        }
        else
        {
            fail.gameObject.SetActive(true);
            fail.Spawn();
        }
    }
}