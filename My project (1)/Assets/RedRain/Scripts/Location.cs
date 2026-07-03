/*
Location
Version 1.0

1. this is the parent class (base class for City and Base)
*/

using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Location : MonoBehaviour 
{
    /// <summary>
    /// whether it's active or not active
    /// </summary>
    private bool _active = true;
    public bool active
    {
        get { return _active; }
        set 
        {
            _active = value;

            //set animation
            GetComponent<Animator>().SetBool("active",value);

            //show small explosion when the active value changed
            GameObject es = PoolManager.Instance.Spawn("ExplosionSmall");
            es.transform.position = transform.position;

            //if not active play sound
            if (!_active)
            {
                AudioManager.Instance.PlayAudio(deactiveSound);
            }

        }
    }

    /// <summary>
    /// The deactive sound.
    /// </summary>
    public AudioClip deactiveSound;

    //Static variables...will make sense later
    public static List<Base> Bases = new List<Base>();
    public static List<City> Cities = new List<City>();
    public static List<Location> Locations = new List<Location>();
    public static List<Location> activeLocations =  new List<Location>();

    //on awake create all the static lists
    void Awake()
    {
        CreateLists();
    }

    //create all the static lists
    void CreateLists()
    {
        Bases.Clear();
        Cities.Clear();
        Locations.Clear();

        Base[] Bl = GameObject.FindObjectsOfType<Base>();
        for (int i = 0; i < Bl.Length ;i++)
        {
            Bases.Add(Bl[i]);
        }

        City[] Cl = GameObject.FindObjectsOfType<City>();
        for (int i = 0; i < Cl.Length ;i++)
        {
            Cities.Add(Cl[i]);
        }

        Location[] Ll = GameObject.FindObjectsOfType<Location>();
        for (int i = 0; i < Ll.Length ;i++)
        {
            Locations.Add(Ll[i]);
        }
    }


    //if collides with an enemy projectile
    void OnTriggerEnter2D(Collider2D other) 
    {

        if (other.tag == "EnemyProjectile")
        {
            active = false;

            other.GetComponent<Projectile>().destoryPorjectile();
        }

    }

    //returns the next base to fire from
    public static Base NextBase(ref int currentBase)
    {
        //no bases...top here and return the first base.
        if (!hasBases())
        {
            Debug.LogWarning("No Bases Left!");
            return Bases[0]; // return first base so no return error occurs;
        }

        currentBase ++;
        currentBase = currentBase % Bases.Count;

        //do not return a base that is not active, or doesn't have ammo
        while(
            !Bases[currentBase].active 
            || Bases[currentBase].outOfAmmo
            )
        {
            currentBase ++;
            currentBase = currentBase % Bases.Count;
        }

        return Bases[currentBase];
    }

    //returns the number of usable bases
    public static int UseableBaseCount()
    {
        int result = 0;

        foreach(Base b in Bases)
        {
            if (b.active && !b.outOfAmmo)
            {
                result ++;
            }
        }

        return result;
    }

    //returns true if has a atlast 1 useable base
    public static bool hasBases()
    {
        bool result = (UseableBaseCount() > 0 )?true:false;
        return result;
    }

    //returns number of active bases...doesn't matter about the ammo
    public static int activeBaseCount()
    {
        int result = 0;

        foreach(Base b in Bases)
        {
            if (b.active)
            {
                result ++;
            }
        }

        return result;
    }

    //returns number of active cties
    public static int activeCityCount()
    {
        int result = 0;

        foreach(City c in Cities)
        {
            if (c.active)
            {
                result ++;
            }
        }

        return result;
    }

    //returns number of active locations (cities and bases)
    public static int activeLocationCount()
    {
        int result = 0;

        result += activeCityCount();
        result += activeBaseCount();

        return result;
    }

    //update the list of active locations
    public static void UpdateActiveLocations()
    {

        activeLocations.Clear();

        foreach(Base b in Bases)
        {
            if (b.active && !b.outOfAmmo)
            {
                activeLocations.Add(b);
            }
        }

        foreach(City c in Cities)
        {
            if (c.active)
            {
                activeLocations.Add(c);
            }
        }

    }

    //get a random (active) location...for missile targets
    public static Location getRandomLocation()
    {
        UpdateActiveLocations();

        return activeLocations[Random.Range(0,activeLocations.Count-1)];
    }

    //get the total number of missiles the player has
    public static int TotalMissiles()
    {

        int result = 0;

        foreach(Base b in Bases)
        {
            if (b.active)
            {
                result += b.ammoCnt;
            }
        }

        return result;
    }

}
