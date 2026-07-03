/*
Cursor
Version 1.0

1. This is the Cursor or the CrossHair in the game.
*/

using UnityEngine;
using System.Collections;

public class Cursor : MonoBehaviour 
{

    //Whether of not to hide this Cursor
    private bool _Hidden = true;
    public bool Hidden
    {
        get{return _Hidden;} //get the value for cursor
        set
        {
            //do not assign the same value twice
            if (_Hidden == value) 
            {
                return;
            }

            _Hidden = value;
            thisAnim.SetBool("Hidden",_Hidden); //animate the hiding/unhiding

            if (!_Hidden)
            {
                resetPos(); //reset the position of the cursor
            }
        }
    }

    //the animator attached to the cursor
    private Animator thisAnim;


    void Awake()
    {
        //some values
        thisAnim = GetComponent<Animator>();
        Hidden = true;
    }

    /// <summary>
    /// The start position of the cursor
    /// </summary>
    public Vector3 startPos;

    /// <summary>
    /// Resets the position.
    /// </summary>
    public void resetPos()
    {
        transform.position = startPos;
    }

	
	//make sure the cursor stays on screen...via looping
	void Update () 
    {

        Vector3 Pos = gameObject.transform.position;

        bool  change = false;


        if (Pos.x >= CameraBounds.Max.x)
        {
            Pos.x -= CameraBounds.Width;
            change = true;
        }
        if (Pos.x <= CameraBounds.Min.x)
        {
            Pos.x += CameraBounds.Width;
            change = true;
        }

        if (Pos.y >= CameraBounds.Max.y)
        {
            Pos.y -= CameraBounds.Height;
            change = true;
        }
        if (Pos.y <= CameraBounds.Min.y)
        {
            Pos.y += CameraBounds.Height;
            change = true;
        }

        if (change)
        {
            gameObject.transform.position = Pos;
        }

	}

    //allows us to refer to this gameobject via a script with out referencing it in a variable
    #region SINGLETON PATTERN
    private static Cursor _instance;
    public static Cursor Instance
    {
        get {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<Cursor>();
                
                if (_instance == null)
                {
                    Debug.LogError("No Cursor Exists");
                }
            }
            
            return _instance;
        }
    }
    #endregion
}
