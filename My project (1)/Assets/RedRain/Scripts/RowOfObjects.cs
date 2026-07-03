/*
RowOfObjects
Version 1.0

1. controlls the row of objects (Cities and Bases)

*/
using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class RowOfObjects : MonoBehaviour 
{

    /// <summary>
    /// the spacing between each item
    /// </summary>
    public float Spacing;

    /// <summary>
    /// The speed
    /// </summary>
    public float speed;

    /// <summary>
    /// whether to hide of not
    /// </summary>
    private bool _Hidden = true;
    public bool Hidden
    {
        get {return _Hidden;}
        set
        {
            _Hidden = value;

            //using Coroutine to animate these objects
            if (_Hidden)
            {
                animate = true;
                StopCoroutine("UnHide");
                StartCoroutine("Hide");
            }
            else
            {
                animate = true;
                StopCoroutine("Hide");
                StartCoroutine("UnHide");
            }
        }
    }

    /// <summary>
    /// used to store the y value
    /// </summary>
    private float y ; 

    /// <summary>
    /// The base y...the y value for this object's position
    /// </summary>
    private float baseY;

    /// <summary>
    /// The align object..used to align this object with the correct location on the screen.
    /// </summary>
    public GameObject AlignObject;

    /// <summary>
    /// whether or not to animate
    /// </summary>
    private bool animate = true;

	// Use this for initialization
	void Start () 
    {

        //set the position of this gameObject to appear in the correct location on the screen
        Vector3 V3 = new Vector3(AlignObject.transform.position.x,AlignObject.transform.position.y,10f);
        V3 = Camera.main.ScreenToWorldPoint(V3);
        V3.y += 0.5f;
        gameObject.transform.position = V3;

        //get the base Y
        baseY = gameObject.transform.position.y;

        //make sure it's hidden on start
        Hidden = true;
	}


    //animate all these objects to hide.
    private IEnumerator Hide()
    {
        while(animate)
        {
            int cc = gameObject.transform.childCount;
            int os = (cc%2 == 0)? 0:1;

            //for each child...
            for(int i = 0; i < cc; i++)
            {

                //move the child to a y position based on it's index number and the speed 

                y  = gameObject.transform.GetChild(i).position.y;
                float smooth = Mathf.Clamp(Mathf.Abs(y - baseY),0.01f,1);

                y -= speed * Time.deltaTime * smooth;
                y = Mathf.Clamp(y,-3f * ((cc + i) * 0.25f),baseY);

                gameObject.transform.GetChild(i).position = new Vector3((((cc-os) * Spacing) * -0.5f) + (i * Spacing),y,0f);
            }

            //see if all objects are in the correct position to be hidden
            bool allDone = true;
            for(int i = 0; i < cc; i++)
            {
                if (gameObject.transform.GetChild(i).position.y == -3f * ((cc + i) * 0.25f))
                {

                }
                else 
                {
                    allDone = false;
                }
            }

            //set animate to off if allDone is true
            animate = !allDone;

            yield return null;
        }

    }

    //animate all these objects to unhide.
    private IEnumerator UnHide()
    {
        while(animate)
        {
            //for each child...
            int cc = gameObject.transform.childCount;
            int os = (cc%2 == 0)? 0:1;

            for(int i = 0; i < cc; i++)
            {
                //move the child to a y position based on it's index number and the speed 

                y  = gameObject.transform.GetChild(i).position.y;
                float smooth = Mathf.Clamp(Mathf.Abs(y - baseY),0.01f,1);

                y += speed * Time.deltaTime * smooth;
                y = Mathf.Clamp(y,-3f * ((cc + i) * 0.25f),baseY);

                gameObject.transform.GetChild(i).position = new Vector3((((cc-os) * Spacing) * -0.5f) + (i * Spacing),y,0f);
            }

            //see if all objects are in the correct position to be unhidden
            bool allDone = true;
            for(int i = 0; i < cc; i++)
            {
                if (gameObject.transform.GetChild(i).position.y == baseY)
                {

                }
                else 
                {
                    allDone = false;
                }
            }

            //set animate to off if allDone is true
            animate = !allDone;


            yield return null;
        }


    }


	
}
