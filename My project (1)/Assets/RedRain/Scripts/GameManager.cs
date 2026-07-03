/*
GameManager
Version 1.0

1. this script serves as a center of control for the game
2. states of the this script determines the state of the canvas
*/

using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour {

    #region Variables

    //possible states
    public enum States
    {
        MENU = 0,
        PLAY = 1,
        PAUSE = 2,
        WAVECOMPLETE = 3,
        GAMEOVER = 4,
    }

    /// <summary>
    /// current state
    /// </summary>
    public States State = States.MENU;

    /// <summary>
    /// maps the states to the methods
    /// </summary>
    protected Dictionary<States, Action> fms = new Dictionary<States, Action>();

    /// <summary>
    /// the playbutton/touchpenel
    /// </summary>
    public TouchController TController;

    /// <summary>
    /// the row of objects
    /// </summary>
    public RowOfObjects rowOfObjects;

    /// <summary>
    /// The enemy projectile spawner.
    /// </summary>
    public EnemyProjectileSpawner enemyProjectileSpawner;

    /// <summary>
    /// The canvas animator
    /// </summary>
    public Animator CanvasAnim;

    /// <summary>
    /// The text shown on wave complete
    /// </summary>
    public Text WaveCompleteTxt; 

    [Header("Sounds")]
    //sounds that this script is in charge of playing
    public AudioClip StartGameSound;
    public AudioClip GameOverSound;
    public AudioClip PauseSound;
    public AudioClip UnPauseSound;
    public AudioClip WaveCompleteSound;
    public AudioClip QuitSound;

    #endregion


    #region MonoMethods

    // Use this before initialization
    void Awake () 
    {
        AudioManager.Instance.gameObject.GetComponent<AudioSource>().mute = true;

        //map the states to the methods
        fms.Add (States.MENU,menu);
        fms.Add (States.PLAY,play);
        fms.Add (States.PAUSE,pause);
        fms.Add (States.WAVECOMPLETE,waveComplete);
        fms.Add (States.GAMEOVER,gameOver);

        //set reference to the Canvas animator
        CanvasAnim = GameObject.Find("Canvas").GetComponent<Animator>();

        //set the scores
        GameObject lScore = GameObject.Find("LastScore") as GameObject;
        GameObject bScore = GameObject.Find("BestScore") as GameObject;

        int ls = (PlayerPrefs.HasKey("LastScore"))?PlayerPrefs.GetInt("LastScore"):0;
        lScore.GetComponent<Text>().text = "Last: " + ls.ToString("0000000");

        int bs = (PlayerPrefs.HasKey("BestScore"))?PlayerPrefs.GetInt("BestScore"):0;
        bScore.GetComponent<Text>().text = "Best: " + bs.ToString("0000000");
    }



    void FixedUpdate () 
    {
        //invoke method based on the current state 
        fms[State].Invoke();
    }

    #endregion

    #region SetState

    //used to change the current state
    public void SetState(States NextState)
    {
        //do not set same State Twice;
        if (State == NextState)
        {
            return;
        }

        AudioManager.Instance.gameObject.GetComponent<AudioSource>().mute = false;

        //do not allow to switch to WaveComplete if not on Play
        if (
            State != States.PLAY
            && NextState == States.WAVECOMPLETE
            )
        {
            return;
        }

        //if the nextState is Gameover or Menu hide the cursor/crosshair
        if (
            NextState == States.GAMEOVER
            || NextState == States.MENU
            )
        {
            Cursor.Instance.Hidden = true;
        }
        else
        {
            Cursor.Instance.Hidden = false;
        }

        //if current state is WaveComplete, and NextState is Play...start next wave
        if (
            (
                State == States.WAVECOMPLETE
            )
            && NextState == States.PLAY
            )
        {
            enemyProjectileSpawner.NextWave();
        }

        //if current state is Menu,or GameOver, and NextState is Play
        if (
            (
                State == States.MENU
                || State == States.GAMEOVER
            )
            && NextState == States.PLAY
            )
        {
            //activate all locations
            foreach(Location l in Location.Locations)
            {
                l.active = true;
            }

            //reset points
            Points.Instance.points = 0;

            //reset the enemyProjectileSpawner
            enemyProjectileSpawner.Reset();
            enemyProjectileSpawner.StartSpawning();

            //set the state of the TouchPanel
            TController.SetState(TouchController.states.TouchPanel);

            //play some audio
            AudioManager.Instance.PlayAudio(StartGameSound);
        }

        //if current state is Menu, GameOver, or WaveComplete, and NextState is Play
        if (
            (
                State == States.WAVECOMPLETE
                || State == States.MENU
                || State == States.GAMEOVER
            )
            && NextState == States.PLAY
            )
        {
            //restock the bases
            foreach(Base b in Location.Bases)
            {
                b.Restock();
            }

            //unhide the row of objects
            rowOfObjects.Hidden = false;

            //start spawning
//            enemyProjectileSpawner.StartSpawning();
        }


        //if current state is Pause, and NextState is Menu
        if (
            State == States.PAUSE
            && NextState == States.MENU
            )
        {
            //hide the row of objects
            rowOfObjects.Hidden = true;

            //stop spawning
            enemyProjectileSpawner.StopSpawning();

            //turn back into a play button
            TController.SetState(TouchController.states.PlayButton);

            //destory all objects
            Projectile.destoryAllProjectile();
        }


        //set the next state
        State =  NextState;

        //if WaveComplete
        if (State == States.WAVECOMPLETE)
        {
            //set the text to show
            WaveCompleteTxt.text = "Bonus: \n     Missile Bonus: " + (Location.TotalMissiles() * 10).ToString() + " \n     City Bonus: " + (Location.activeCityCount() * 100).ToString()  + "\n\nNext:\n     Wave " + (enemyProjectileSpawner.waveNum + 1).ToString();

            //add the points
            Points.Instance.AddPoints(Location.TotalMissiles() * 10);
            Points.Instance.AddPoints(Location.activeCityCount() * 100);

            //play sound
            AudioManager.Instance.PlayAudio(WaveCompleteSound);
        }

        //if gameOver
        if (State == States.GAMEOVER)
        {
            //hide the row of objects
            rowOfObjects.Hidden = true;

            //stop spawning
            enemyProjectileSpawner.StopSpawning();

            //turn back into a play button
            TController.SetState(TouchController.states.PlayButton);

            //destory all projectiles
            Projectile.destoryAllProjectile();

            //play audio
            AudioManager.Instance.PlayAudio(GameOverSound);
        }

        //if the state is pause
        if (State == States.PAUSE)
        {
            //set time scale to zero
            Time.timeScale = 0f;
        }
        else
        {
            //else set time scale to 1
            Time.timeScale = 1f;
        }

        //set the state of the canvas animator
        CanvasAnim.SetInteger("State",(int)State);
    }
   
    #endregion

    #region StateMethods

    //execute this if state is MENU
    private void menu()
    {

    }

    //execute this if state is PLAY
    private void play()
    {
        //if no bases left...execute final wave
        if (Location.activeBaseCount() == 0)
        {
            enemyProjectileSpawner.FinalWave();
        }

        //end game if no locations exist
        if (Location.activeLocationCount() == 0)
        {
            enemyProjectileSpawner.StopSpawning();
            SetState(States.GAMEOVER);
        }
    }


    //execute this if state is PAUSE
    private void pause()
    {

    }

    //execute this if state is WAVECOMPLETE
    private void waveComplete()
    {

    }

    //execute this if state is GAMEOVER
    private void gameOver()
    {

        //set scores/save scores
        GameObject lScore = GameObject.Find("LastScore") as GameObject;
        int ls = Points.Instance.points;
        lScore.GetComponent<Text>().text = "Last: " + ls.ToString("0000000");
        PlayerPrefs.SetInt("LastScore",ls);

        GameObject bScore = GameObject.Find("BestScore") as GameObject;
        int bs = (PlayerPrefs.HasKey("BestScore"))?PlayerPrefs.GetInt("BestScore"):0;

        if (ls > bs)
        {
            bs = ls;
            PlayerPrefs.SetInt("BestScore",bs);
        }

        bScore.GetComponent<Text>().text = "Best: " + bs.ToString("0000000");

    }


    #endregion

    #region MiscMethods

    //used to pause the game
    public void Pause()
    {
        AudioManager.Instance.PlayAudio(PauseSound);
        SetState(States.PAUSE);
    }

    //used to unpause the game
    public void UnPause()
    {
        AudioManager.Instance.PlayAudio(UnPauseSound);
        SetState(States.PLAY);
    }

    //used to go back to menu
    public void Quit()
    {
        enemyProjectileSpawner.StopSpawning();
        Projectile.destoryAllProjectile();
        AudioManager.Instance.PlayAudio(QuitSound);
        SetState(States.MENU);
    }

    //used to see if currently pauased
    public bool isPaused()
    {
        return (State == States.PAUSE)?true:false;
    }

    #endregion

    //allows us to refer to this gameobject via a script with out referencing it in a variable
    #region SINGLETON PATTERN
    private static GameManager _instance;
    
    public static GameManager Instance
    {
        get {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<GameManager>();
                
                if (_instance == null)
                {
                    Debug.LogError("No GameManager Exists");
                }
            }
            
            return _instance;
        }
    }
    #endregion
}


    