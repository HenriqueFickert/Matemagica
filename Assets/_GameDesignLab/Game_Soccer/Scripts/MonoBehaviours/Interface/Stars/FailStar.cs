using UnityEngine;

public class FailStar : Star
{
    public override void Spawn()
    {
        base.Spawn();
        //do something disapointing

        //Debug.Log("Spawning Failed Star");
    }
}