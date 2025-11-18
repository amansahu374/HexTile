using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour 
{
    #region Script's Summary
    //This script is generating the game board
    #endregion

    #region Variable Declaration
    //--------------------Variable Declaration-----------------------------

    public GameObject tilePrefab;

    public int width = 4;
    public int height = 4;

    public float xOffset = 0.5f;
    public float yOffset = 0.22f;

    public Color normalColor = Color.white;
    public Color highlightedColor = Color.green;
    public Color enemyColor = Color.red;

    public Node[,] nodes;

    //[HideInInspector]
    public List<Node> enemyNodes;

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------
    
    public void GenerateBoard()
    {
        nodes = new Node[height, width];

        if (!tilePrefab)
            return;
        
        float xBorder = 0f;
        float yBorder = 0f;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float xPos = 0;

                if (y % 2 == 1)
                {
                    xPos = xOffset;
                }

                GameObject tileInstance = Instantiate(tilePrefab, 
                    new Vector3(x + xPos - xBorder, 0, y - yBorder), Quaternion.identity,transform);

                xBorder += 0.1f;
                tileInstance.name = "Node (" + x + "," + y + ")";

                Node node = tileInstance.GetComponent<Node>();
                nodes[y, x] = node;

                if (node)
                {
                    node.InitNode(x,y, normalColor);
                }
            }
            yBorder += yOffset;
            xBorder = 0;
        }
        foreach (var node in nodes)
        {
            node.InitNeighbours();
        }
    }

    public Node IsValidNode(Vector2 position)
    {
        foreach (var n in nodes)
        {
            if (n.xIndex == position.x && n.yIndex == position.y)
            {
                return n;
            }
        }
        return null;
    }

    public void GenerateEnemies()
    {
        int randomHeight = -1;
        int randomWidth = -1;

        while (true)
        {
            randomHeight = Random.Range(0, height);
            randomWidth = Random.Range(0, width);

            Node enemyNode = IsValidNode(new Vector2(randomHeight, randomWidth));

            if (enemyNode && !enemyNodes.Contains(enemyNode))
            {
                enemyNodes.Add(enemyNode);
                break;
            }
        }
    }

    //----------------------------------------------------------------------

    #endregion
}
