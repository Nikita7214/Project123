/*
EnemyProjectileSpawner
Version 1.0

1. Spawns enemyProjectiles
2. Controls number of projectiles,speed, and the split frequency, and split possibility.
3. increments projectile variables to make the game harder for each wave.

*/
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class EnemyProjectileSpawner : MonoBehaviour 
{

    //possible states
    public enum States
    {
        IDEL = 0,
        SPAWNING = 1,
        NEXTWAVE = 2,
        FINALWAVE = 3,
    }

    //current state
    public States State = States.IDEL;

    //this maps the states to methods to be used
    protected Dictionary<States, Action> fms = new Dictionary<States, Action>();

    //time the state got switched
    private float stateSwitchTm = 0;

    /// <summary>
    /// The wave number.
    /// </summary>
    public int waveNum;

    /// <summary>
    /// The projectiles made.
    /// </summary>
    public int projectilesMade = 0;

    /// <summary>
    /// The projectiles per wave. (Default,Current,Increment, min and max);
    /// </summary>
    public Var1 projectilesPerWave;

    /// <summary>
    /// The spawn delay. (Default,Current,Increment, min and max);
    /// </summary>
    public Var0 spawnDelay;

    /// <summary>
    /// The spawn fluctuation.
    /// </summary>
    private float spawnFluctuation;

    /// <summary>
    /// The speed. (Default,Current,Increment, min and max);
    /// </summary>
    public Var0 speed;

    /// <summary>
    /// how often the projectile will try to split. (Default,Current,Increment, min and max);
    /// </summary>
    public Var0 splitTryFrequency;

    /// <summary>
    /// The last time the projectile tried to split. (Default,Current,Increment, min and max);
    /// </summary>
    public Var0 splitPossibility;

    /// <summary>
    /// The name of the projectile.
    /// </summary>
    public string projectileName;

    /// <summary>
    /// time before the first projectile get made
    /// </summary>
    public float startDelay = 3f;

    /// <summary>
    /// The last time a projectile was spawned.
    /// </summary>
    private float lastSpawnTm = 0f;

    /// <summary>
    /// Whether the final wave occured.
    /// </summary>
    private bool didFinalWave = false;


    //structed to contain Default,Current,Increment, etc
    [System.Serializable]
    public struct Var0
    {
        public float Default;
        public float Current;
        public float Increment;
        public float min;
        public float max;
    }

    //structed to contain Default,Current,Increment, etc
    [System.Serializable]
    public struct Var1
    {
        public int Default;
        public int Current;
        public float Increment;
        public int min;
        public int max;
    }

    void Awake()
    {
        //map the states to the methods
        fms.Add(States.IDEL,idel);
        fms.Add(States.SPAWNING,spawning);
        fms.Add(States.NEXTWAVE,nextWave);
        fms.Add(States.FINALWAVE,finalWave);

        //set times
        stateSwitchTm = Time.time;
        lastSpawnTm = Time.time;
    }



    void FixedUpdate () 
    {
        //invoke method based on current state
        fms[State].Invoke();
    }

    //set new state
    public void SetState(States NextState)
    {
        //do not allow to switch to the same state twice
        if (State == NextState)
        {
            return;
        }

        stateSwitchTm = Time.time;
        State = NextState;
    }


    #region StateMethods

    //do nothing while idel
    void idel()
    {
        //do nothing
    }

    //spawn projectiles on spawning
    void spawning()
    {
        //wait for after the start delay
        if ( Time.time - stateSwitchTm <  startDelay)
        {
            return;
        }


        //if we have not made enough projectiles yet.
        if (projectilesMade < projectilesPerWave.Current)
        {

            //make sure enough time has passed since last Spawn Time
            if(
                (Time.time - lastSpawnTm) > (spawnDelay.Current + spawnFluctuation)
                )
            {
                //only spawn if there are active locations to target
                if (Location.activeLocationCount() > 0 )
                {
                    
                    Vector3 spawnPosition = new Vector3 (UnityEngine.Random.Range (-3f, 3f), transform.position.y, transform.position.z);

                    GameObject  p = PoolManager.Instance.Spawn(projectileName);
                    p.transform.position = spawnPosition;
                    p.transform.rotation = Quaternion.identity;

                    //set target,speed,splitTryFrequency, and splitPossibility
                    p.GetComponent<Projectile>().target = Location.getRandomLocation().transform.position;
                    p.GetComponent<Projectile>().speed = speed.Current;
                    p.GetComponent<EnemyProjectile>().splitTryFrequency = splitTryFrequency.Current + UnityEngine.Random.Range(-splitTryFrequency.Current/4f,splitTryFrequency.Current/4f);
                    p.GetComponent<EnemyProjectile>().splitPossibility = splitPossibility.Current;

                    //calculate the spawn fluctuation
                    spawnFluctuation = UnityEngine.Random.Range(-spawnDelay.Current/4f,spawnDelay.Current/4f);

                    //set the lastSpawnTm
                    lastSpawnTm = Time.time;

                    //increment the projectilesMade
                    projectilesMade++;
                }
            }

        }
        else
        {

            //if all the projectiles have been made, check to see if zero are on the screen...then go to WaveComplete

            GameObject[] ep = GameObject.FindGameObjectsWithTag("EnemyProjectile");

            if (ep.Length == 0)
            {
                GameManager.Instance.SetState(GameManager.States.WAVECOMPLETE);
                SetState(States.IDEL);
            }
        }

    }

    //increment variables and start the next wave 
    void nextWave()
    {
        waveNum ++;
        projectilesPerWave.Current = (int)(projectilesPerWave.Current * projectilesPerWave.Increment);
        projectilesMade = 0;

        spawnDelay.Current -= spawnDelay.Increment;
        spawnDelay.Current = Mathf.Clamp(spawnDelay.Current,spawnDelay.min,spawnDelay.max);

        speed.Current *= speed.Increment;
        speed.Current = Mathf.Clamp(speed.Current,speed.min,speed.max);

        splitTryFrequency.Current -= splitTryFrequency.Increment;
        splitTryFrequency.Current = Mathf.Clamp(splitTryFrequency.Current,splitTryFrequency.min,splitTryFrequency.max);

        splitPossibility.Current += splitPossibility.Increment;
        splitPossibility.Current = Mathf.Clamp(splitPossibility.Current,splitPossibility.min,splitPossibility.max);

        SetState(States.SPAWNING);
    }

    //perform the final wave and then set state to idel
    void finalWave()
    {

        if (didFinalWave)
        {
            return;
        }

        for(int i = 0; i < 3; i++)
        {
            foreach(Location l in Location.Locations )
            {
                Vector3 spawnPosition = new Vector3 (UnityEngine.Random.Range (-3f, 3f), transform.position.y, transform.position.z);
                Quaternion spawnRotation = Quaternion.identity;

                GameObject p = PoolManager.Instance.Spawn(projectileName);
                p.transform.position = spawnPosition;
                p.transform.rotation = spawnRotation;

                p.GetComponent<Projectile>().target = l.transform.position;
                p.GetComponent<Projectile>().speed = speed.Current * 10f;
                p.GetComponent<EnemyProjectile>().splitTryFrequency = splitTryFrequency.Current + UnityEngine.Random.Range(-splitTryFrequency.Current/5f,splitTryFrequency.Current/5f);
                p.GetComponent<EnemyProjectile>().splitPossibility = splitPossibility.Current ;
            }
        }

        SetState(States.IDEL);
        didFinalWave = true;
    }

    #endregion

    //start spawning 
    public void StartSpawning()
    {
        SetState(States.SPAWNING);
    }

    //stop spawning
    public void StopSpawning()
    {
        SetState(States.IDEL);
    }

    //set state to final wave
    public void FinalWave()
    {
        SetState(States.FINALWAVE);
    }

    //start next wave
    public void NextWave()
    {
        SetState(States.NEXTWAVE);
    }

    //reset all the variables
    public void Reset()
    {
        waveNum = 1;

        projectilesMade = 0;

        projectilesPerWave.Current = projectilesPerWave.Default;
        spawnDelay.Current = spawnDelay.Default;
        speed.Current = speed.Default;
        splitTryFrequency.Current = splitTryFrequency.Default;
        splitPossibility.Current = splitPossibility.Default;

        didFinalWave = false;

    }

    //allows us to refer to this gameobject via a script with out referencing it in a variable
    #region SINGLETON PATTERN
    public static EnemyProjectileSpawner _instance;
    
    public static EnemyProjectileSpawner Instance
    {
        get {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<EnemyProjectileSpawner>();
                
                if (_instance == null)
                {
                    Debug.LogError("No EnemyProjectileSpawner Exists");
                }
            }
            
            return _instance;
        }
    }
    #endregion

}
