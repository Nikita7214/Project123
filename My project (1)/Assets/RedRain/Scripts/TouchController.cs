/*
TouchController
Version 1.0

1. cool little thingie that switches between a playbutton and a touchpanel
*/

using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class TouchController : MonoBehaviour , IPointerUpHandler , IPointerDownHandler , IDragHandler 
{

    //possible states for this object
    public enum states
    {
        PlayButton,
        TouchPanel,
    }

    /// <summary>
    /// current state of the TouchController
    /// </summary>
    public states state = states.TouchPanel;

    /// <summary>
    /// speed factor between the draging and the cursor moving
    /// </summary>
    public float speedFactor = 1f;

    /// <summary>
    /// this animator.
    /// </summary>
    private Animator thisAnimator;

    /// <summary>
    /// The pointer's position during the up phase.
    /// </summary>
    private Vector2 pointerUpPos;

    /// <summary>
    /// The pointer's position during the down phase.
    /// </summary>
    private Vector2 pointerDownPos;

    /// <summary>
    /// The time when the your touch came up...when you took your finger off the screen.
    /// </summary>
    private float TouchUpTm = 0f;

    /// <summary>
    /// The index of the current base.
    /// </summary>
    public int iBase = 0;


	// Use this for initialization
	void Start () 
    {
        //get reference to this animator
        thisAnimator = GetComponent<Animator>();
	}

    //set the current state 
    public void SetState(states newState)
    {
        //do not change to the same state
        if (state == newState)
        {
            return;
        }

        state = newState;

        //set animator based on state
        if (state == states.PlayButton)
        {
            thisAnimator.SetBool("IsButton",true);
            thisAnimator.SetBool("Animate",true);
        }
        else 
        {
            thisAnimator.SetBool("IsButton",false);
            thisAnimator.SetBool("Animate",true);
        }
    }


    /// <summary>
    /// Raises the drag event.
    /// </summary>
    /// <param name="data">Data.</param>
    public  void OnDrag(PointerEventData data) 
    {
        //don't do anything if playbutton
        if (state == states.PlayButton)
        {
            return;
        }


        //if your touch is on this object
        if (data.pointerEnter == gameObject)
        {
            //change the position of the cursor
            Cursor.Instance.transform.position += ((Vector3)data.delta * speedFactor);

            //reset the Up Position, and Down Position
            pointerUpPos = new Vector2(-1000f,1000f);
            pointerDownPos = new Vector2(-1000f,1000f);

        }
    }

    /// <summary>
    /// Raises the pointer up event.
    /// </summary>
    /// <param name="data">Data.</param>
    public  void OnPointerUp(PointerEventData data)
    {
        //if play...set the state of the GameManger
        if (state == states.PlayButton)
        {
            //the GameManager will change the state of this object...so that it will become a TouchPanel
            GameManager.Instance.SetState(GameManager.States.PLAY); 
            return;
        }

        //set the current position of your touch
        pointerUpPos = data.position;

        //set the time of your touch
        TouchUpTm = Time.time;
    }

    /// <summary>
    /// Raises the pointer down event.
    /// </summary>
    /// <param name="data">Data.</param>
    public  void OnPointerDown (PointerEventData data) 
    {
        //don't do anything if playbutton
        if (state == states.PlayButton)
        {
            return;
        }


        if (
            (Time.time - TouchUpTm) < 0.5f //time between touches was 0.5 or less
            && Vector2.Distance(pointerUpPos,data.position) < 50f //if the distance bwteen touches is less than 50
            && Vector2.Distance(pointerDownPos,data.position) < 50f //if the distance bwteen touches is less than 50
            )
        {
            //fire!
            fire();

            //reset Up and Down Positions
            pointerUpPos = new Vector2(-1000f,1000f);
            pointerDownPos = new Vector2(-1000f,1000f);
        }
        else
        {
            //set the Down Position
            pointerDownPos = data.position;
        }

    }

    //fire a projectile!
    public void fire()
    {
        //get the next base
        Base NxtBase = Location.NextBase(ref iBase);

        //if base is not out of ammo and is active
        if (
            !NxtBase.outOfAmmo
            && NxtBase.active
            )
        {
            //used base to fire projectile
            NxtBase.fire();
        }

    }


    //allows us to refer to this gameobject via a script with out referencing it in a variable
    #region SINGLETON PATTERN
    private static TouchController _instance;
    
    public static TouchController Instance
    {
        get {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<TouchController>();
                
                if (_instance == null)
                {
                    Debug.LogError("No TouchController Exists");
                }
            }
            
            return _instance;
        }
    }
    #endregion



}
