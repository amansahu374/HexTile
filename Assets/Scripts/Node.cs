using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Node : MonoBehaviour 
{
    #region Script's Summary
    //This script is managing single tile
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public int xIndex = 0;
    public int yIndex = 0;
        
    public List<Node> neighbours = new List<Node>();
    public GameObject tile;
    public GameObject border;
    public bool isOpen = false;

    Board m_board;

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    public void InitNode(int x, int y, Color color)
    {
        m_board = GetComponentInParent<Board>();
        xIndex = x;
        yIndex = y;

        if (tile == null)
            return;

        Renderer tileRenderer = tile.GetComponentInChildren<Renderer>();
        
        tileRenderer.material.color = color;
    }

    public void InitNeighbours()
    {
        if (!m_board)
            return;

        neighbours.Clear();

        Vector2 currentPos = new Vector2(xIndex, yIndex);

        foreach (var position in GetNeighbourPositionArray())
        {
            Node node = m_board.IsValidNode(position + currentPos);

            if (node != null)
            {
                neighbours.Add(node);
            }
        }
    }
    
    public void HighlightNode(Color color)
    {
        GetComponentInChildren<Renderer>().material.color = color;
        isOpen = true;
    }

    Vector2[] GetNeighbourPositionArray()
    {
        if (yIndex % 2 == 0)
            return GetMoves.neighbourPositionEven;

        return GetMoves.neighbourPositionOdd;
    }

    //----------------------------------------------------------------------

    #endregion
}
