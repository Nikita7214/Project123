/*
Explosion
Version 1.0

1. This script controls the explosions that occur, when a missile blows up, a missile splits, or a location is hit
2. gen (short for generation counts the chain reactions of explosions), more points are provided based on this value.
3. if explosion has a trigger collider the explosion will interact with projectiles.

  
*/

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Explosion : MonoBehaviour {

    /// <summary>
    /// The generation of this explosion (increments for chained reactions)
    /// </summary>
    public int Gen = 1;

    /// <summary>
    /// The sound.
    /// </summary>
    public AudioClip sound;

    //OnEnable only play sound if past 1 second   
    void OnEnable()
    {
        if (Time.time > 1f)
        {
            AudioManager.Instance.PlayAudio(sound,0.5f);
        }
    }

    //OnTriggerEnter2D..only if collider is enabled
    void OnTriggerEnter2D(Collider2D other) 
    {
        //get the PoolManager
        PoolManager pm = PoolManager.Instance;

        //spawn explosion, set position, set gen.
        GameObject E = pm.Spawn("Explosion");
        E.gameObject.transform.position = other.gameObject.transform.position;
        E.GetComponent<Explosion>().Gen = Gen + 1;

        //if it was an EnemyProjectile
        if (other.gameObject.tag == "EnemyProjectile")
        {
            //add Points
            int points = 50 * (Gen * 1);
            Points.Instance.AddPoints(points);

            //tell the projectile to destory itsself 
            other.GetComponent<EnemyProjectile>().destoryPorjectile();

            //spawn PointParticle 
            GameObject pp = pm.Spawn("PointParticle");
            pp.transform.position = other.transform.position;
            pp.GetComponent<Text>().text = "+" + points.ToString();

            //increment the generation of this explosion
            Gen += 1;
        }

        //if it was a PlayerProjectile
        if (other.gameObject.tag == "PlayerProjectile")
        {
            //tell the projectile to destory itsself
            other.GetComponent<PlayerProjectile>().destoryPorjectile();
        }

    }

    //Recycle Explosion
    public void RecycleExplosion()
    {
        //see pull manager for more info.
        PoolManager.Instance.Recycle(gameObject.name.Replace("(Clone)",""),gameObject);
    }
}
