using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetMoves : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is finding the valid moves of a player
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public static readonly Vector2[] neighbourPositionEven = new Vector2[]
    {
        new Vector2(1,0),
        new Vector2(0,-1),
        new Vector2(-1,-1),
        new Vector2(-1,0),
        new Vector2(-1,1),
        new Vector2(0,1)
    };

    public static readonly Vector2[] neighbourPositionOdd = new Vector2[]
    {
        new Vector2(1,0),
        new Vector2(1,-1),
        new Vector2(0,-1),
        new Vector2(-1,0),
        new Vector2(0,1),
        new Vector2(1,1)
    };

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    //--------------------------------------
    #endregion
}
