/*
Points
Version 1.0

1. used to control the points during the current game
*/

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Points : MonoBehaviour 
{
    /// <summary>
    /// The point text.
    /// </summary>
    public Text pointTxt;

    /// <summary>
    /// the animator on this gameobject
    /// </summary>
    private Animator thisAnim;

    /// <summary>
    /// The points.
    /// </summary>
    private int _points;
    public int points
    {
        get {return _points;}
        set 
        {
            _points = value;
            thisAnim.SetTrigger("Play"); //when the points change play a small animation
        }
    }

    //set variables to components
	void Start () 
    {
	    pointTxt = GetComponent<Text>();   
        thisAnim = GetComponent<Animator>();
	}

    //update the point text to be displayed
    public void UpdatePoints()
    {
        pointTxt.text = _points.ToString("0000000");
    }

    //add more points
    public void AddPoints(int value)
    {
        points += value;
    }

    //allows us to refer to this gameobject via a script with out referencing it in a variable
    #region SINGLETON PATTERN
    private static Points _instance;
    
    public static Points Instance
    {
        get {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<Points>();
                
                if (_instance == null)
                {
                    Debug.LogError("No Points?!?!");
                }
            }
            
            return _instance;
        }
    }
    #endregion
}
