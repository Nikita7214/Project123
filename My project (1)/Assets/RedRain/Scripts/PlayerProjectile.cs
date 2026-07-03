/*
PlayerProjectile
Version 1.0

1. used to control the player's projectile
2. inherts from projectile
 
*/

using UnityEngine;
using System.Collections;

public class PlayerProjectile : Projectile //inherts from projectile
{

    //used base start
    void Start()
    {
        base.Start();
    }

    //used base OnEnable
    void OnEnable()
    {
        base.OnEnable();
    }


    void FixedUpdate()
    {

        Move(); //move
        FadeOutTrail(); //fade out trail if inactive
        ExplodeIfClose(); //explode if close to target
    }

}



