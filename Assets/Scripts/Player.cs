using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerType
{
    Rook,
    Bishop,
    Knight
}

[RequireComponent(typeof(ClickToMove))]
public class Player : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is managing the player
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public bool isTurn = false;
    public bool hasWon = false;
    [HideInInspector]
    public int turnCount = 0;
    [HideInInspector]
    public int enemyCount = 0;

    ClickToMove m_clickToMove;
    GetMoves m_getMoves;
    Board m_board;
    EnemyManager m_enemyManager;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
	void Awake()
	{
        m_clickToMove = GetComponent<ClickToMove>();
	}

    public void InitPlayer(Board b, EnemyManager em)
    {
        m_board = b;
        m_enemyManager = em;
    }

    void Update () 
	{
        if (Input.GetMouseButtonDown(0) && isTurn)
        {
            Node node = m_clickToMove.FindClickedNode(Input.mousePosition, m_board);

            if (node != null && !node.isOpen)
            {
                HighlightNode(node);
                turnCount++;
            }
        }
	}

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    void HighlightNode(Node node)
    {
        if (!node.isOpen)
        {
            if (m_enemyManager.DidEnemyExist(node))
            {
                node.HighlightNode(m_board.enemyColor);
                enemyCount++;
            }
            else
            {
                node.HighlightNode(m_board.highlightedColor);
            }
        }

        foreach (var n in node.neighbours)
        {
            if (!n.isOpen)
            {
                if (m_enemyManager.DidEnemyExist(n))
                {
                    n.HighlightNode(m_board.enemyColor);
                    enemyCount++;
                }
                else
                {
                    n.HighlightNode(m_board.highlightedColor);
                }
            }
        }
    }
    
    public bool hasPlayerWon(int totalTurn, int totalEnemies)
    {
        if (turnCount <= totalTurn && enemyCount >= totalTurn)
            return true;

        return false;
    }

    public bool hasPlayerLost(int totalTurn, int totalEnemies)
    {
        if (turnCount >= totalTurn && enemyCount < totalTurn)
            return true;

        return false;
    }

    //--------------------------------------
    #endregion
}
