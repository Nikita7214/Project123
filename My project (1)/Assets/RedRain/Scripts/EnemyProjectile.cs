/*
EnemyProjectile
Version 1.0

1. This script controls the EnemyProjectile
2. also controls when these enemyProjectiles split.
3. inherits from Projectile

*/

using UnityEngine;
using System.Collections;

public class EnemyProjectile : Projectile //inherits from Projectile
{
    
    /// <summary>
    /// how often the projectile will try to split.
    /// </summary>
    public float splitTryFrequency = 5f;

    /// <summary>
    /// The last time the projectile tried to split.
    /// </summary>
    private float lastSplitTryTm = 0.0f;

    /// <summary>
    /// The last time the projectile tried to split.
    /// </summary>
    public float splitPossibility = 0.0f;


    /// <summary>
    /// Start this instance.
    /// </summary>
    void Start()
    {
        base.Start();
    }

    /// <summary>
    /// Raises the enable event.
    /// </summary>
    void OnEnable()
    {
        base.OnEnable();
    }


    void FixedUpdate()
    {

        Move(); //move this projectile
        FadeOutTrail(); //fade out the trail ...if inactive
        destoryIfClose(); //destory this object if it's close to it's target

        //if active try to split this projectile
        if (active)
        {
            if ( (Time.time - lastSplitTryTm) > splitTryFrequency)
            {
                float r = Random.Range(0f,1f);

                if (r > (1f - splitPossibility))
                {
                    Split();
                }

                lastSplitTryTm = Time.time;
            }
        }
    }

    /// <summary>
    /// Split this projectile.
    /// </summary>
    public void Split()
    {

        if (Location.activeLocationCount() > 0)
        {

            PoolManager pm = PoolManager.Instance;

            GameObject e = pm.Spawn("ExplosionSplit");
            e.transform.position = gameObject.transform.position;

            GameObject  p = pm.Spawn("EnemyProjectile");
            p.transform.position = gameObject.transform.position;
            p.transform.rotation = gameObject.transform.rotation;

            p.GetComponent<Projectile>().target = Location.getRandomLocation().transform.position;
            p.GetComponent<Projectile>().speed = speed;
            p.GetComponent<EnemyProjectile>().splitTryFrequency = splitTryFrequency + Random.Range(-splitTryFrequency/5f,splitTryFrequency/5f);
            p.GetComponent<EnemyProjectile>().splitPossibility = splitPossibility;

        }
    }

}



