/*
Projectile
Version 1.0

1. parent class (base class for PlayerProjectile and EnemyProjectile)
*/
using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour 
{

    /// <summary>
    /// The target for this projectile
    /// </summary>
    public Vector3 target;

    /// <summary>
    /// The speed.
    /// </summary>
    public float speed = 0.1f;

    /// <summary>
    /// whether or not this projectile is active
    /// </summary>
    public bool active = false;

    /// <summary>
    /// The name of the explosion, that can be spawned
    /// </summary>
    public string ExplosionName;

    /// <summary>
    /// The threshold of how close the projectile should be to the target before exploding
    /// </summary>
    public float threshold = 0.1f;

    /// <summary>
    /// The trail material.
    /// </summary>
    private Material trailMaterial;

    /// <summary>
    /// The sprite renderer.
    /// </summary>
    private SpriteRenderer spriteRenderer;

    /// <summary>
    /// The trail renderer.
    /// </summary>
    private TrailRenderer trailRenderer;

    /// <summary>
    /// The this collider.
    /// </summary>
    private Collider2D thisCollider;

    //the color for this projectile
    public Color color;
    private Color _color;

    //on start set color
    public void Start()
    {
        _color = new Color(color.r,color.g,color.b,0f);
    }

    //OnEnable
    public void OnEnable()
    {
        //set the components
        getComponents();

        //set active to true
        active = true;

        //enable the sprite & set the color
        spriteRenderer.enabled = true;
        spriteRenderer.color = color;

        //clear the trailRenderer && set the color
        trailRenderer.Clear();
        trailMaterial.color = color;

        //enable the collider
        thisCollider.enabled = true;

    }

    //set references to components
    void getComponents()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        trailRenderer = gameObject.transform.Find("Trail").gameObject.GetComponent<TrailRenderer>();
        trailMaterial = trailRenderer.material;
        thisCollider = GetComponent<Collider2D>();
    }

    //move the projectile to the target
    protected void Move()
    {

        float s = (active)?speed:0f;
        Vector3 Pos = transform.position;   
        transform.position = Vector3.MoveTowards(Pos,target,s);

    }


    //fade out the trail if !active
    protected void FadeOutTrail()
    {
        if (!active)
        {
            trailMaterial.color  = Color.Lerp(trailMaterial.color,_color,Time.deltaTime * 2.5f);
        }
    }


    //explode if close to target
    protected void ExplodeIfClose()
    {
        if (
            Vector3.Distance(transform.position,target) < threshold
            && active == true
            )
        {

            PoolManager PM = PoolManager.Instance;

            GameObject E = PM.Spawn(ExplosionName);
            E.gameObject.transform.position = transform.position;
            E.GetComponent<Explosion>().Gen = 1;

            active = false;
            destoryPorjectile();
        }
    }

    //destory if close to target
    protected void destoryIfClose()
    {
        if (
            Vector3.Distance(transform.position,target) < threshold
            && active == true
            )
        {
            active = false;
            destoryPorjectile();
        }
    }

    //destory the projectile
    public void destoryPorjectile()
    {
        active = false; //this means the trail will fade out
        spriteRenderer.enabled = false;
        thisCollider.enabled = false;
        Invoke("RecycleProjectile",5f); //recycle projectile after 5 seconds
    }

    //destory all the projectiles
    public static void destoryAllProjectile()
    {
        Projectile[] all = GameObject.FindObjectsOfType<Projectile>();

        for (int i = 0; i < all.Length ;i++)
        {
            all[i].destoryPorjectile();
        }
    }

    //recycle the projectile 
    void RecycleProjectile()
    {
        transform.position =  new Vector3(0f,1000f,0f);
        PoolManager.Instance.Recycle(gameObject.name.Replace("(Clone)",""),gameObject);
    }
}
