/*
Base
Version 1.0

1. the script that handles the 3 bases in the game
2. manages ammo in each base
3. inherits from Location

*/

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Base : Location //inherits from Location (location is the parent (or base class) class for City and Base)
{

    /// <summary>
    /// The ammo text.
    /// </summary>
    public Text ammoTxt;

    /// <summary>
    /// The max ammo.
    /// </summary>
    public int maxAmmo = 9;

    //the Ammo Count
    private int _ammoCnt;
    public int ammoCnt
    {
        get { return _ammoCnt;} //return the ammoCnt
        set
        {


            _ammoCnt = value; //set new value
            _ammoCnt = Mathf.Clamp(_ammoCnt,0,maxAmmo); //makes sure the ammo is between 0 and Max
            ammoTxt.text = _ammoCnt.ToString();

            // used to have animation for updating ammo...but had issues with correct animation playing after it.
            //GetComponent<Animator>().SetTrigger("UpdateAmmo"); //trigger the update animation

            //depending on the value set the bools correctly
            if (_ammoCnt == 0)
            {
                outOfAmmo = true; 
            }
            else 
            {

                outOfAmmo = false;

                if (_ammoCnt == maxAmmo)
                {
                    ammoMaxed = true;
                }
                else
                {
                    ammoMaxed = false;
                }
            }

        }
    }

    //no longer used
    /*
    /// <summary>
    /// Updates the ammo text.
    /// </summary>
    public void UpdateAmmo()
    {
        ammoTxt.text = _ammoCnt.ToString();
    }
    */

    /// <summary>
    /// whether or not ammo is max.
    /// </summary>
    public bool ammoMaxed = true;

    /// <summary>
    /// whether or not ammo is zero.
    /// </summary>
    public bool outOfAmmo = false;

    /// <summary>
    /// The name of the projectile...used for the poolManager
    /// </summary>
    public string projectileName;

    /// <summary>
    /// The chev, little arrow thing on the base
    /// </summary>
    public GameObject chev;

    /// <summary>
    /// The turn speed or the chev.
    /// </summary>
    public float turnSpeed = 1f;

    /// <summary>
    /// The fire sound.
    /// </summary>
    public AudioClip fireSound;


    void Awake()
    {
        //set max ammo
        ammoCnt = maxAmmo;
    }


	void FixedUpdate () 
    {
        MoveChev(); //turn/move the base towards the cursor
	}

    //turn/move the base towards the cursor
    void MoveChev()
    {
        float Angle = 180 - Constants.GetAngleDirection(gameObject.transform.position,Cursor.Instance.transform.position);
        Quaternion newRot = Quaternion.Euler(new Vector3(0f,0f, Angle));

        chev.transform.rotation = Quaternion.Lerp(chev.transform.rotation,newRot,Time.deltaTime * turnSpeed);
    }


    /// <summary>
    /// Fire a projectile.
    /// </summary>
    public void fire()
    {
        GameObject p = PoolManager.Instance.Spawn(projectileName);
        p.transform.position = chev.transform.position;
        p.transform.rotation = chev.transform.rotation;
        p.GetComponent<PlayerProjectile>().target = Cursor.Instance.transform.position;

        ammoCnt--;

        AudioManager.Instance.PlayAudio(fireSound);
    }

    /// <summary>
    /// Restock the base with ammo
    /// </summary>
    public void Restock()
    {
        ammoCnt = maxAmmo;
    }

}
