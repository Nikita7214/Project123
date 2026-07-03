//Variables and methods that can be used in other scripts.

using UnityEngine;
using System.Collections;

public static class Constants  {

    #region Variables


    #endregion


    #region Methods

    /// <summary>
    /// Gets the XY direction.
    /// </summary>
    /// <returns>The XY direction.</returns>
    /// <param name="angle">Angle.</param>
    /// <param name="magnitude">Magnitude.</param>
    public static Vector2 GetXYDirection( float angle, float magnitude)
    {
        angle *= -1f;
        angle += 90f;
        return new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) * magnitude;
    }

    /// <summary>
    /// Gets the angle direction.
    /// </summary>
    /// <returns>The angle direction.</returns>
    /// <param name="point1">Point1.</param>
    /// <param name="point2">Point2.</param>
    public static float GetAngleDirection( Vector2 point1, Vector2 point2)
    {
        Vector2 v = point1 - point2;
        
        return (float)Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg; 
    }
    #endregion
}
