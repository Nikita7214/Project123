/*
CameraBounds
Version 1.0

1. sets bounds to determine what is in the camera's view
*/

using UnityEngine;
using System.Collections;

public class CameraBounds : MonoBehaviour 
{

    /// <summary>
    /// The minimum bounds
    /// </summary>
    public static Vector3 Min;
    /// <summary>
    /// The maxium bounds
    /// </summary>
    public static Vector3 Max;

    /// <summary>
    /// The width.
    /// </summary>
    public static float Width;

    /// <summary>
    /// The height.
    /// </summary>
    public static float Height;

    /// <summary>
    /// The padding.
    /// </summary>
    public float padding = 0.2f;

	// Use this for initialization
	void Start () 
    {
        Camera c = GetComponent<Camera>();

        //temp variable...don't worry about it
	    Vector3 temp;

        float y = GameObject.Find("TopCenterMarker").transform.position.y; //get the y position based on this gameObject

        //set the min
        temp = new Vector3(0f,y,10f);
        Min = c.ScreenToWorldPoint(temp);
        Min.x -= padding;
        Min.y -= padding;

        //set the max
        temp = new Vector3((float)Screen.width,(float)Screen.height,10f);
        Max = c.ScreenToWorldPoint(temp);
        Max.x += padding;
        Max.y += padding;

        //find the width and height
        Width = Max.x - Min.x;
        Height = Max.y - Min.y;

	}
	

}
